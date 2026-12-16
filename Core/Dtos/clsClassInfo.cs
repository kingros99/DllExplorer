using System;
using System.Collections.Generic;

namespace Core.Dtos
{
    public class clsClassInfo
    {
        public string Name { get; set; }
        public string Namespace { get; set; }
        public string AssemblyName { get; set; }
        public string FullName { get; set; }
        public string BaseClassName { get; set; }

        public enAccessModifier AccessModifier { get; set; }
        public enMemberModifiers Modifiers { get; set; }
        public bool IsInterface { get; set; }

        public bool IsStatic => Modifiers.HasFlag(enMemberModifiers.Static);
        public bool IsAbstract => Modifiers.HasFlag(enMemberModifiers.Abstract);
        public bool IsSealed => Modifiers.HasFlag(enMemberModifiers.Sealed);

        public List<string> Interfaces { get; set; } = new List<string>();
        public List<clsMethodInfo> Methods { get; set; } = new List<clsMethodInfo>();

        public List<clsMethodInfo> Constructors { get; set; } = new List<clsMethodInfo>(); 
        public List<clsPropertyInfo> Properties { get; set; } = new List<clsPropertyInfo>();
        public List<clsFieldInfo> Fields { get; set; } = new List<clsFieldInfo>();

        public clsClassInfo(
            string name,
            string @namespace,
            string assemblyName,
            string fullName,
            enAccessModifier accessModifier,
            enMemberModifiers modifiers,
            string baseClassName = "None",
            bool isInterface = false)
        {
            Name = name;
            Namespace = string.IsNullOrWhiteSpace(@namespace) ? "Global" : @namespace;
            AssemblyName = assemblyName;
            FullName = fullName;
            AccessModifier = accessModifier;
            Modifiers = modifiers;
            BaseClassName = string.IsNullOrWhiteSpace(baseClassName) ? "None" : baseClassName;
            IsInterface = isInterface;

        }

        public void AddInterfaces(List<string> interfaces)
        {
            Interfaces.AddRange(interfaces);
        }

        public void AddMethods(List<clsMethodInfo> methods)
        {
            Methods.AddRange(methods);
        }

        public void AddProperties(List<clsPropertyInfo> properties)
        {
            Properties.AddRange(properties);
        }

        public void AddFields(List<clsFieldInfo> fields)
        {
            Fields.AddRange(fields);
        }
   
        public void AddConstructors(List<clsMethodInfo> constructors)
        {
            Constructors.AddRange(constructors);
        }
    }
}