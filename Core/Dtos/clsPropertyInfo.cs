using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dtos
{
    public class clsPropertyInfo
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public bool canRead { get; set; }

        public bool canWrite { get; set; }

        public enAccessModifier accessModifier;

        public clsPropertyInfo(string name, string type, bool canRead, bool canWrite, enAccessModifier accessModifier)
        {
            Name = name;
            Type = type;
            this.canRead = canRead;
            this.canWrite = canWrite;
            this.accessModifier = accessModifier;
        }
    }
}
