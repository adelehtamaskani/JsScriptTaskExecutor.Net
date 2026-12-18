using Microsoft.AspNetCore.Mvc;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net.Helpers.Extensions;
using ScriptTaskExecutor.Net.Models;
using ScriptTaskExecutor.Net.Services.ScriptTasks;

namespace ScriptTaskExecutor.Net.Controllers
{
    public class ScriptTaskController(IScriptTasksServices _scriptTaskServices, ScriptTaskSettingsDto settings) : Controller
    {
        private readonly string _libraryFolderPath = settings.LibrariesPath;
        private readonly List<string> AllowedExtensions = settings.AllowedExtensions;
        private readonly long MaxFileSizeBytes = settings.MaxFileSizeBytes;

        // GET: ScriptTaskController
        public async Task<ActionResult> Index()
        {
            var result = await _scriptTaskServices.GetAll();
            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(result.Data);
        }

        // GET: ScriptTaskController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var result = await _scriptTaskServices.Get(id);
            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(result.Data);
        }

        public async Task<ActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ScriptTaskViewModel model)
        {
            if (model.UploadedLibraries != null && model.UploadedLibraries.Any())
            {
                ValidateFiles(model.UploadedLibraries);

            }

            if (!ModelState.IsValid)
            {
                ViewBag.Failed = true;
                ViewBag.Message = $"form data is not valid:<br>{ModelState.GetModelStateErrors().Replace("\n", "<br>")}";

                return View(model);
            }

            var fileNames = new List<string>();
            if(model.UploadedLibraries != null && model.UploadedLibraries.Any())
            {
                fileNames = await UploadFiles(model.UploadedLibraries);
            }

            var result = await _scriptTaskServices.Add(new ScriptTaskDto
            {
                Name = model.Name,
                Statement = model.Statement,
                Variables = model.Variables,
                Libraries = fileNames,
            });
            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(model);
        }

        private void ValidateFiles(List<IFormFile> files)
        {
            foreach (var file in files)
            {
                var extension = Path.GetExtension(file.FileName.ToLowerInvariant());
                if (!AllowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("Libraries", $"File Type {extension} is not allowed.");
                    continue;
                }

                if (file.Length > MaxFileSizeBytes)
                {
                    var maxMb = MaxFileSizeBytes / (1024d * 1024d);
                    ModelState.AddModelError("Libraries", $"File {file.FileName} exceeds {maxMb:0.##}MB limit.");
                    continue;
                }
            }
        }

        private async Task<List<string>> UploadFiles(List<IFormFile> files)
        {
            var fileNames = new List<string>();
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), _libraryFolderPath);
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            foreach (var file in files)
            {
                var uniqueFileName = Guid.NewGuid() + "_" + file.FileName;
                var filePath = Path.Combine(uploadFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                fileNames.Add(uniqueFileName);
            }

            return fileNames;
        }

        public async Task<ActionResult> Edit(int id)
        {
            var result = await _scriptTaskServices.Get(id);
            var scriptTask = result.Data;
            return View(new ScriptTaskViewModel
            {
                Id = scriptTask.Id,
                Name = scriptTask.Name,
                Statement = scriptTask.Statement,
                Variables = scriptTask.Variables,
                Libraries = scriptTask.Libraries,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ScriptTaskViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (model.UploadedLibraries != null && model.UploadedLibraries.Any())
            {
                ValidateFiles(model.UploadedLibraries);

            }

            if (!ModelState.IsValid)
            {
                ViewBag.Failed = true;
                ViewBag.Message = $"form data is not valid:<br>{ModelState.GetModelStateErrors().Replace("\n", "<br>")}";

                return View(model);
            }

            var fileNames = new List<string>();
            if (model.UploadedLibraries != null && model.UploadedLibraries.Any())
            {
                fileNames = await UploadFiles(model.UploadedLibraries);
            }

            if (model.Libraries != null && model.Libraries.Any())
                fileNames.AddRange(model.Libraries);

            var result = await _scriptTaskServices.Update(new ScriptTaskDto
            {
                Id = model.Id,
                Name = model.Name,
                Statement = model.Statement,
                Variables = model.Variables,
                Libraries = fileNames,
            });

            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(model);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _scriptTaskServices.Delete(id);
            return Json(result);
        }

        public async Task<ActionResult> Execute(int id)
        {
            var result = await _scriptTaskServices.Get(id);
            if (result.Failed) return View(null);

            var viewModel = new ScriptTaskOutputDto
            {
                ScriptTask = result.Data,
                InputValues = result.Data.Variables.Where(x => x.Input).Select(x => new InputVarValueDto
                {
                    Id = x.Id,
                }).ToList(),
                OutputVariables = new List<ExecVariableDto>() // Empty list initially for output variables
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Execute(ScriptTaskOutputDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Failed = true;
                ViewBag.Message = $"form data is not valid:<br>{ModelState.GetModelStateErrors().Replace("\n", "<br>")}";

                return View(model);
            }

            var result = await _scriptTaskServices.Execute(model.ScriptTask.Id, model.InputValues);
            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(result.Failed ? model : result.Data);
        }

        [HttpGet("DownloadFile")]
        public IActionResult DownloadFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("Invalid file name.");

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), _libraryFolderPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, fileName.Split('_')[1]);
        }

    }
}
