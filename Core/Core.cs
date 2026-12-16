using Core.Dtos;
using System.Reflection;
using System.Runtime.CompilerServices;
namespace DllExplorer.Core
{
    public class Core
    {
        private const BindingFlags _memberFlags = BindingFlags.Public
                                                | BindingFlags.NonPublic
                                                | BindingFlags.Instance
                                                | BindingFlags.Static
                                                | BindingFlags.DeclaredOnly;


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
            if (!path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                result.AddError("Path does not point to a .dll file.");
                return result;
            }
            if (!File.Exists(path))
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

           var classes= LoadClasses(path);
           


            return (validationResult, classes);
        }

        private List<Type> LoadClasses(string path)
        {
            var assembly = System.Reflection.Assembly.LoadFrom(path);
            var types = assembly.GetTypes();
            var classes = types.Where(t => t.IsClass && !typeof(Delegate).IsAssignableFrom(t) && !t.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)).ToList();
            return classes;
        }

        private enAccessModifier GetMethodAccessModifier(MethodBase method)
        {
            if (method.IsPublic) return enAccessModifier.Public;
            if (method.IsPrivate) return enAccessModifier.Private;
            if (method.IsFamily) return enAccessModifier.Protected;
            if (method.IsAssembly) return enAccessModifier.Internal;
            if (method.IsFamilyOrAssembly) return enAccessModifier.ProtectedInternal;
            if (method.IsFamilyAndAssembly) return enAccessModifier.PrivateProtected;
            return enAccessModifier.Private;
        }

        private enAccessModifier GetFieldAccessModifier(FieldInfo field)
        {
            if (field.IsPublic) return enAccessModifier.Public;
            if (field.IsPrivate) return enAccessModifier.Private;
            if (field.IsFamily) return enAccessModifier.Protected;
            if (field.IsAssembly) return enAccessModifier.Internal;
            if (field.IsFamilyOrAssembly) return enAccessModifier.ProtectedInternal;
            if (field.IsFamilyAndAssembly) return enAccessModifier.PrivateProtected;
            return enAccessModifier.Private;
        }

        private enMemberModifiers GetFieldModifiers(FieldInfo field)
        {
            enMemberModifiers modifiers = enMemberModifiers.None;

            if (field.IsLiteral)
            {
                modifiers |= enMemberModifiers.Const;
                return modifiers; // In .NET, const fields also have IsStatic == true, so return early
            }

            if (field.IsStatic)
                modifiers |= enMemberModifiers.Static;

            if (field.IsInitOnly)
                modifiers |= enMemberModifiers.ReadOnly;

            return modifiers;
        }

        private enMemberModifiers GetMethodModifiers(MethodInfo method)
        {
            enMemberModifiers modifiers = enMemberModifiers.None;
            if (method.IsAbstract)
                modifiers |= enMemberModifiers.Abstract;
            if (method.IsVirtual && !method.IsFinal && !method.IsAbstract)
                modifiers |= enMemberModifiers.Virtual;
            if (method.IsFinal && method.IsVirtual)
                modifiers |= enMemberModifiers.Sealed;
            if (method.IsStatic)
                modifiers |= enMemberModifiers.Static;
            return modifiers;
        }


    }
}
