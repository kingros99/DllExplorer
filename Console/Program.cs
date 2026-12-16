using Core.Dtos;
using DllExplorer.Core;

namespace DllExplorer.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string coreDllPath = typeof(DllExplorer.Core.Core).Assembly.Location;
            (clsValidationResult result,List<clsClassInfo> classes) classes = Core.Core.LoadDllAndGetClassesInfo(coreDllPath);
            if (!classes.result.IsValid) { 
            Console.WriteLine(string.Join(", ", classes.result.Errors));
                return;
            }
            foreach (clsClassInfo item in classes.classes)
            {
                string classMods = item.Modifiers == enMemberModifiers.None
                    ? ""
                    : $"{item.Modifiers.ToString().ToLower()} ";

                string inheritance = item.BaseClassName != "None" ? $" : {item.BaseClassName}" : "";
                if (item.Interfaces.Count > 0)
                {
                    string separator = string.IsNullOrEmpty(inheritance) ? " : " : ", ";
                    inheritance += separator + string.Join(", ", item.Interfaces);
                }

                Console.WriteLine($"// Namespace: {item.Namespace}");
                Console.WriteLine($"{item.AccessModifier.ToString().ToLower()} {classMods}class {item.Name}{inheritance}");
                Console.WriteLine("{");

                if (item.Fields.Count > 0)
                {
                    Console.WriteLine("    // Fields");
                    foreach (var field in item.Fields)
                    {
                        string mods = field.MemberModifier == enMemberModifiers.None
                            ? ""
                            : $"{field.MemberModifier.ToString().ToLower()} ";

                        Console.WriteLine($"    {field.AccessModifier.ToString().ToLower()} {mods}{field.FieldType} {field.Name};");
                    }
                }

                if (item.Properties.Count > 0)
                {
                    Console.WriteLine("\n    // Properties");
                    foreach (var prop in item.Properties)
                    {
                        string accessors = $"{(prop.canRead ? "get; " : "")}{(prop.canWrite ? "set; " : "")}".Trim();
                        Console.WriteLine($"    {prop.accessModifier.ToString().ToLower()} {prop.Type} {prop.Name} {{ {accessors} }}");
                    }
                }

                if (item.Constructors.Count > 0) {

                    Console.WriteLine("\n    // Constructors");
                    foreach (var method in item.Constructors)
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

                        Console.WriteLine($"{method.accessModifier.ToString().ToLower()} {mods}{method.returnType} {method.Name}({parameters})");
                    }

                }

                if (item.Methods.Count > 0)
                {
                    Console.WriteLine("\n    // Methods");
                    foreach (var method in item.Methods)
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

                        Console.WriteLine($"{method.accessModifier.ToString().ToLower()} {mods}{method.returnType} {method.Name}({parameters})");
                    }
                }

                Console.WriteLine("}");
                Console.WriteLine(new string('-', 60));
            }



        }
    }
}