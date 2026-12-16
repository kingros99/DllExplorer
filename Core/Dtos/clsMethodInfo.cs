using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dtos
{
    public class clsMethodInfo
    {
        public string Name { get; set; }

        public string returnType { get; set; }

        public enAccessModifier accessModifier { get; set; }

        public enMemberModifiers memberModifiers { get; set; }

        public List<clsParameterInfo> Parameters { get; set; } = new List<clsParameterInfo>();

        public clsMethodInfo(string name, string returnType, enAccessModifier accessModifier, enMemberModifiers memberModifiers)
        {
            Name = name;
            this.returnType = returnType;
            this.accessModifier = accessModifier;
            this.memberModifiers = memberModifiers;
        }
    }
}
