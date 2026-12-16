using System;
using System.Reflection;
using System.Runtime.CompilerServices;
namespace DllExplorer.Core
{
    public class Core
    {
        public clsValidationResult ValidatePath(string path)
        {
            var result = new clsValidationResult();
            path = path.Trim(' ', '"');
            if (string.IsNullOrEmpty(path))
            {
                result.AddError("Path is null or empty.");
                return result;
            }
            if (!Directory.Exists(path))
            {
                result.AddError("Directory does not exist.");
                return result;
            }
            if(!path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                result.AddError("Path does not point to a .dll file.");
                return result;
            }
            if(!File.Exists(path))
            {
                result.AddError("File does not exist.");
                return result;
            }
            return result;
        }
        public (clsValidationResult Validation, List<Type> Types) LoadDll(string path)
        {
            var validationResult = ValidatePath(path);
            path = path.Trim(' ', '"');
            if (!validationResult.IsValid)
            {
               
                return (validationResult, new List<Type>());
            }

            var assembly = System.Reflection.Assembly.LoadFrom(path);
            var types = assembly.GetTypes().ToList();
            var classes = types.Where(t => t.IsClass && !typeof(Delegate).IsAssignableFrom(t) && !t.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)).ToList();

            return (validationResult, classes);
        }

        private string GetAccessModifier(MethodBase method)
        {
            if (method.IsPublic) return "public";
            if (method.IsPrivate) return "private";
            if (method.IsFamily) return "protected";
            if (method.IsAssembly) return "internal";
            if (method.IsFamilyOrAssembly) return "protected internal";
            return "private";
        }

    }
}
    