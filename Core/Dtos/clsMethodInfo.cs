using System;
using System.Collections.Generic;

namespace Core.Dtos
{
    public class clsMethodInfo
    {
        public string Name { get; set; }

        public string returnType { get; set; }

        public enAccessModifier accessModifier { get; set; }

        public enMemberModifiers memberModifiers { get; set; }

        public bool IsStatic => memberModifiers.HasFlag(enMemberModifiers.Static);
        public bool IsAbstract => memberModifiers.HasFlag(enMemberModifiers.Abstract);
        public bool IsVirtual => memberModifiers.HasFlag(enMemberModifiers.Virtual);
        public bool IsSealed => memberModifiers.HasFlag(enMemberModifiers.Sealed);

        public bool IsConstructor { get; set; }
        public List<clsParameterInfo> Parameters { get; set; } = new List<clsParameterInfo>();

        public clsMethodInfo(string name, string returnType, enAccessModifier accessModifier, enMemberModifiers memberModifiers, bool isConstructor)
        {
            Name = name;
            this.returnType = returnType;
            this.accessModifier = accessModifier;
            this.memberModifiers = memberModifiers;
            this.IsConstructor = isConstructor;
        }
        public void LoadParameters(List<clsParameterInfo> parameters)
        {
            Parameters = parameters;
        }
    }
}