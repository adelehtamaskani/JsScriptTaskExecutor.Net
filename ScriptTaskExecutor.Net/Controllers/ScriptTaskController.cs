using Microsoft.AspNetCore.Mvc;
using ScriptTaskExecutor.Net.Models.Extensions;
using ScriptTaskExecutor.Net.Models.ScriptExecutor;
using ScriptTaskExecutor.Net.Models.Services.ScriptTasks;

namespace ScriptTaskExecutor.Net.Controllers
{
    public class ScriptTaskController(IScriptTasksServices _scriptTaskServices) : Controller
    {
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
        public async Task<ActionResult> Create(ScriptTaskDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Failed = true;
                ViewBag.Message = $"form data is not valid:<br>{ModelState.GetModelStateErrors().Replace("\n", "<br>")}";

                return View(model);
            }

            var result = await _scriptTaskServices.Add(model);
            ViewBag.Failed = result.Failed;
            ViewBag.Message = result.Message;
            return View(model);
        }

        public async Task<ActionResult> Edit(int id)
        {
            var result = await _scriptTaskServices.Get(id);
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ScriptTaskDto model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Failed = true;
                ViewBag.Message = $"form data is not valid:<br>{ModelState.GetModelStateErrors().Replace("\n", "<br>")}";

                return View(model);
            }

            var result = await _scriptTaskServices.Update(model);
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

    }
}
