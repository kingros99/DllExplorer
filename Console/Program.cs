using Core.Dtos;
using DllExplorer.Core;

namespace DllExplorer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string coreDllPath = typeof(DllExplorer.Core.Core).Assembly.Location;
            (clsValidationResult result, List<clsClassInfo> classes) classes = Core.Core.LoadDllAndGetClassesInfo(coreDllPath);
            if (!classes.result.IsValid)
            {
                Console.WriteLine(string.Join(", ", classes.result.Errors));
                return;
            }

            foreach (clsClassInfo classInfo in classes.classes)
            {
                string classMods = classInfo.Modifiers == enMemberModifiers.None ? "" : $"{classInfo.Modifiers.ToString().ToLower()} ";

                PrintTitle(classInfo,classMods);

                if (classInfo.Fields.Count > 0) PrintFields(classInfo);


                if (classInfo.Properties.Count > 0) PrintProperties(classInfo);


                if (classInfo.Constructors.Count > 0) PrintConstructors(classInfo);


                if (classInfo.Methods.Count > 0) PrintMethods(classInfo);


                Console.WriteLine("}");
                Console.WriteLine(new string('-', 60));
            }



        }


        public static void PrintFields(clsClassInfo classInfo)
        {
            Console.WriteLine("    // Fields");
            foreach (var field in classInfo.Fields)
            {
                string mods = field.MemberModifier == enMemberModifiers.None
                    ? ""
                    : $"{field.MemberModifier.ToString().ToLower()} ";

                Console.WriteLine($"    {field.AccessModifier.ToString().ToLower()} {mods}{field.FieldType} {field.Name};");
            }
        }

        public static void PrintTitle(clsClassInfo classInfo,string classMods)

        {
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
            foreach (var method in classInfo.Constructors)
            {
                string mods = method.memberModifiers == enMemberModifiers.None
                    ? ""
                    : $"{method.memberModifiers.ToString().ToLower()} ";

                string parameters = string.Join(", ", method.Parameters.Select(p =>
                {
                    string direction = p.isOut ? "out " : (p.isByref ? "ref " : "");

                    string defaultValue = p.HasdefaultValue ? $" = {p.DefaultValue ?? "null"}" : "";
                    return $"{direction}{p.Type} {p.Name}{defaultValue}";
                }));

                Console.WriteLine($"    {method.accessModifier.ToString().ToLower()} {mods}{method.returnType} {method.Name}({parameters})");
            }



        }

        public static void PrintMethods(clsClassInfo classInfo)
        {


            Console.WriteLine("\n    // Methods");
            foreach (var method in classInfo.Methods)
            {
                string mods = method.memberModifiers == enMemberModifiers.None
                    ? ""
                    : $"{method.memberModifiers.ToString().ToLower()} ";

                string parameters = string.Join(", ", method.Parameters.Select(p =>
                {
                    string direction = p.isOut ? "out " : (p.isByref ? "ref " : "");

                    string defaultVal = p.HasdefaultValue ? $" = {p.DefaultValue ?? "null"}" : "";
                    return $"{direction}{p.Type} {p.Name}{defaultVal}";
                }));

                Console.WriteLine($"    {method.accessModifier.ToString().ToLower()} {mods}{method.returnType} {method.Name}({parameters})");
            }

        }

    }
}