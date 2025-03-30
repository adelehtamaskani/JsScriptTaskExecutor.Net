using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace ScriptTaskExecutor.Net.Models.Attributes
{
    
    public class UniquePropertyAttribute : ValidationAttribute
    {
        private readonly string _propertyName;

        // Constructor takes the name of the property to check for uniqueness
        public UniquePropertyAttribute(string propertyName)
            : base("The property must have unique values.")
        {
            _propertyName = propertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success; // No validation needed if the list is null
            }

            if (value is IList list && list.Count > 0)
            {
                // Check if the list contains objects or primitives
                if (list[0] is object)
                {
                    // Check for uniqueness based on the specified property in the list of objects
                    var propertyValues = new HashSet<object>();

                    foreach (var item in list)
                    {
                        var propertyValue = GetPropertyValue(item, _propertyName);

                        if (propertyValues.Contains(propertyValue))
                        {
                            return new ValidationResult($"The property '{_propertyName}' must have unique values.");
                        }

                        propertyValues.Add(propertyValue);
                    }
                }
                else
                {
                    // Check for uniqueness in a list of primitives
                    var primitiveValues = new HashSet<object>();

                    foreach (var item in list)
                    {
                        if (primitiveValues.Contains(item))
                        {
                            return new ValidationResult($"The list contains duplicate values.");
                        }

                        primitiveValues.Add(item);
                    }
                }
            }

            return ValidationResult.Success;
        }

        // Helper method to get the value of a specified property
        private object GetPropertyValue(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property == null)
            {
                throw new ArgumentException($"Property '{propertyName}' not found on type '{obj.GetType().Name}'.");
            }

            return property.GetValue(obj);
        }
    }

}
