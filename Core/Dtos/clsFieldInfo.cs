using System;
using System.Collections.Generic;

namespace Core.Dtos
{
    public class clsFieldInfo
    {
        public string Name { get; set; }

        public string FieldType { get; set; }

        public enAccessModifier AccessModifier { get; set; }

        public enMemberModifiers MemberModifier { get; set; } // static, readonly, const

        // Computed convenience properties derived from your [Flags] enum
        public bool IsStatic => MemberModifier.HasFlag(enMemberModifiers.Static);
        public bool IsReadOnly => MemberModifier.HasFlag(enMemberModifiers.ReadOnly);
        public bool IsConst => MemberModifier.HasFlag(enMemberModifiers.Const);

        public clsFieldInfo(string name, string fieldType, enAccessModifier accessModifier, enMemberModifiers memberModifier)
        {
            Name = name;
            FieldType = fieldType;
            AccessModifier = accessModifier;
            MemberModifier = memberModifier;
        }
    }
}