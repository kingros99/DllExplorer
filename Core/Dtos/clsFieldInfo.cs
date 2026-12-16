using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dtos
{
    public class clsFieldInfo
    {
        public string Name { get; set; }

        public string FieldType { get; set; }

        public enAccessModifier AccessModifier { get; set; }

        public enMemberModifiers MemberModifier { get; set; } // static, readonly, const

        public clsFieldInfo(string name, string fieldType, enAccessModifier accessModifier, enMemberModifiers memberModifier)
        {
            Name = name;
            FieldType = fieldType;
            AccessModifier = accessModifier;
            MemberModifier = memberModifier;
        }


    }
}
