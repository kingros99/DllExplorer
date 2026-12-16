using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dtos
{
    public class clsParameterInfo
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public bool isOut { get; set; }

        public bool isByref { get; set; }

        public bool HasdefaultValue { get; set; }

       public object DefaultValue { get; set; }
        public clsParameterInfo(string name, string type, bool isOut, bool isByref, bool hasdefaultValue, object defaultValue)
        {
            Name = name;
            Type = type;
            this.isOut = isOut;
            this.isByref = isByref;
            HasdefaultValue = hasdefaultValue;
            DefaultValue = defaultValue;
        }
    }
}
