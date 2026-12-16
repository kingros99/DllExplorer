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

            var classes = LoadClasses(path);



            return (validationResult, classes);
        }



        public clsClassInfo GetClassInfo(Type type)
        {
            var classInfo = new clsClassInfo(
                name: type.Name,
                @namespace: type.Namespace ?? "Global",
                assemblyName: type.Assembly.GetName().Name ?? "Unknown",
                fullName: type.FullName ?? type.Name,
                accessModifier: GetClassAccessModifier(type),
                modifiers: GetClassModifiers(type),
                baseClassName: type.BaseType?.Name ?? "None",
                isInterface: type.IsInterface
            );

            classInfo.AddInterfaces(type.GetInterfaces().Select(i => i.Name).ToList());
            classInfo.AddFields(GetClassFields(type));
            classInfo.AddProperties(GetClassProperties(type));
            classInfo.AddMethods(GetClassMethods(type));

            return classInfo;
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

        private enAccessModifier GetClassAccessModifier(Type type)
        {
            if (type.IsPublic || type.IsNestedPublic) return enAccessModifier.Public;
            if (type.IsNotPublic || type.IsNestedAssembly) return enAccessModifier.Internal;
            if (type.IsNestedPrivate) return enAccessModifier.Private;
            if (type.IsNestedFamily) return enAccessModifier.Protected;
            if (type.IsNestedFamORAssem) return enAccessModifier.ProtectedInternal;
            if (type.IsNestedFamANDAssem) return enAccessModifier.PrivateProtected;
            return enAccessModifier.Private; // Default to private if none match
        }

        private enMemberModifiers GetClassModifiers(Type type)
        {
            enMemberModifiers modifiers = enMemberModifiers.None;
            if (type.IsAbstract && type.IsSealed)
                modifiers |= enMemberModifiers.Static; // Static class
            else if (type.IsAbstract)
                modifiers |= enMemberModifiers.Abstract;
            else if (type.IsSealed)
                modifiers |= enMemberModifiers.Sealed;
            return modifiers;
        }

        private List<clsFieldInfo> GetClassFields(Type type)
        {
            var fields = type.GetFields(_memberFlags);
            var fieldInfos = new List<clsFieldInfo>();
            foreach (var field in fields)
            {
                if (field.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)) continue; // to skip backing fields for properties and other compiler-generated fields to not load twice
                var fieldInfo = new clsFieldInfo(
                    name: field.Name,
                    fieldType: field.FieldType.Name,
                    accessModifier: GetFieldAccessModifier(field),
                    memberModifier: GetFieldModifiers(field)
                );
                fieldInfos.Add(fieldInfo);
            }
            return fieldInfos;
        }

        private List<clsPropertyInfo> GetClassProperties(Type type)
        {
            var properties = type.GetProperties(_memberFlags);
            var propertyInfos = new List<clsPropertyInfo>();
            foreach (var property in properties)
            {
                var propertyInfo = new clsPropertyInfo(
                    name: property.Name,
                    type: property.PropertyType.Name,
                    property.CanRead,
                    property.CanWrite,
                    accessModifier: GetPropertyAccessModifier(property)

                );
                propertyInfos.Add(propertyInfo);
            }
            return propertyInfos;
        }

        private enAccessModifier GetPropertyAccessModifier(PropertyInfo property)
        {
            var getMethod = property.GetGetMethod(true);
            var setMethod = property.GetSetMethod(true);
            if (getMethod != null && setMethod != null)
            {
                // If both accessors exist, return the more restrictive access modifier
                var getAccess = GetMethodAccessModifier(getMethod);
                var setAccess = GetMethodAccessModifier(setMethod);
                return (enAccessModifier)Math.Min((int)getAccess, (int)setAccess);
            }
            else if (getMethod != null)
            {
                return GetMethodAccessModifier(getMethod);
            }
            else if (setMethod != null)
            {
                return GetMethodAccessModifier(setMethod);
            }
            return enAccessModifier.Private; // Default to private if no accessors exist
        }

        private enMemberModifiers GetPropertyModifiers(PropertyInfo property)
        {
            var getMethod = property.GetGetMethod(true);
            var setMethod = property.GetSetMethod(true);
            enMemberModifiers modifiers = enMemberModifiers.None;
            if (getMethod != null)
                modifiers |= GetMethodModifiers(getMethod);
            if (setMethod != null)
                modifiers |= GetMethodModifiers(setMethod);
            return modifiers;
        }

        private List<clsMethodInfo> GetClassMethods(Type type)
        {
            var methods = type.GetMethods(_memberFlags);
            var methodInfos = new List<clsMethodInfo>();
            foreach (var method in methods)
            {
                if (method.IsSpecialName) continue; // Skip property accessors and other special methods
                var methodInfo = new clsMethodInfo(
                    name: method.Name,
                    returnType: method.ReturnType.Name,
                    accessModifier: GetMethodAccessModifier(method),
                    memberModifiers: GetMethodModifiers(method),
                    isConstructor: method.IsConstructor   
                );
                methodInfo.LoadParameters(method.GetParameters().Select(p => new clsParameterInfo(p.Name, p.ParameterType.Name, p.IsOut, p.ParameterType.IsByRef && !p.IsOut && !p.IsIn, p.HasDefaultValue, p.DefaultValue)).ToList());
                methodInfos.Add(methodInfo);
            }
            return methodInfos;
        }

    }
}
