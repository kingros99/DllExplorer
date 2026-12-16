using Core.Dtos;

namespace DllExplorer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string coreDllPath = typeof(DllExplorer.Core.Core).Assembly.Location;
            var (result, classList) = Core.Core.LoadDllAndGetClassesInfo(coreDllPath);

            if (!result.IsValid)
            {
                Console.WriteLine(string.Join(", ", result.Errors));
                return;
            }


            foreach (clsClassInfo classInfo in classList)
            {


                PrintTitle(classInfo);

                if (classInfo.Fields.Count > 0) PrintFields(classInfo);


                if (classInfo.Properties.Count > 0) PrintProperties(classInfo);


                if (classInfo.Constructors.Count > 0) PrintConstructors(classInfo);


                if (classInfo.Methods.Count > 0) PrintMethods(classInfo);


                Console.WriteLine("}");
                Console.WriteLine(new string('-', 60));
            }



        }


        public static void PrintTitle(clsClassInfo classInfo)
        {
            string classMods = FormatModifiers(classInfo.Modifiers);
            string inheritance = classInfo.BaseClassName != "None" ? $" : {classInfo.BaseClassName}" : "";

            if (classInfo.Interfaces.Count > 0)
            {
                string separator = string.IsNullOrEmpty(inheritance) ? " : " : ", ";
                inheritance += separator + string.Join(", ", classInfo.Interfaces);
            }

            Console.WriteLine(@$"// Namespace: {classInfo.Namespace}
{classInfo.AccessModifier.ToString().ToLower()} {classMods}class {classInfo.Name}{inheritance}
{{");
        }

        public static void PrintFields(clsClassInfo classInfo)
        {
            Console.WriteLine("    // Fields");
            foreach (var field in classInfo.Fields)
            {
                string mods = FormatModifiers(field.MemberModifier);
                Console.WriteLine($"    {field.AccessModifier.ToString().ToLower()} {mods}{field.FieldType} {field.Name};");
            }
        }

        public static void PrintProperties(clsClassInfo classInfo)
        {
            Console.WriteLine("\n    // Properties");
            foreach (var property in classInfo.Properties)
            {
                string accessors = $"{(property.canRead ? "get; " : "")}{(property.canWrite ? "set; " : "")}".Trim();
                Console.WriteLine($"    {property.accessModifier.ToString().ToLower()} {property.Type} {property.Name} {{ {accessors} }}");
            }
        }

        public static void PrintConstructors(clsClassInfo classInfo)
        {
            Console.WriteLine("\n    // Constructors");
            foreach (var ctor in classInfo.Constructors)
            {
                string mods = FormatModifiers(ctor.memberModifiers);
                string parameters = FormatParameters(ctor.Parameters);
                Console.WriteLine($"    {ctor.accessModifier.ToString().ToLower()} {mods}{ctor.Name}({parameters})");
            }
        }

        public static void PrintMethods(clsClassInfo classInfo)
        {
            Console.WriteLine("\n    // Methods");
            foreach (var method in classInfo.Methods)
            {
                string mods = FormatModifiers(method.memberModifiers);
                string parameters = FormatParameters(method.Parameters);
                Console.WriteLine($"    {method.accessModifier.ToString().ToLower()} {mods}{method.returnType} {method.Name}({parameters})");
            }
        }

        private static string FormatParameters(List<clsParameterInfo> parameters)
        {
            return string.Join(", ", parameters.Select(p =>
            {
                string direction = p.isOut ? "out " : (p.isByref ? "ref " : "");
                string defaultValue = p.HasdefaultValue ? $" = {p.DefaultValue ?? "null"}" : "";
                return $"{direction}{p.Type} {p.Name}{defaultValue}";
            }));
        }

        private static string FormatModifiers(enMemberModifiers modifiers)
        {
            return modifiers == enMemberModifiers.None
                ? ""
                : $"{modifiers.ToString().ToLower().Replace(",", "")} ";
        }

    }
}