using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dtos
{
    public class ClassInfo
    {
        public string Name { get; set; }
        public string Namespace { get; set; }
        public string AssemblyName { get; set; }
        public string FullName { get; set; }


        public List<clsMethodInfo> Methods { get; set; } = new List<clsMethodInfo>();
        public List<clsPropertyInfo> Properties { get; set; } = new List<clsPropertyInfo>();
        public List<clsFieldInfo> Fields { get; set; } = new List<clsFieldInfo>();

        public bool isPublic { get; set; }

        public bool isAbstract { get; set; }

        public bool isSealed { get; set; }

        public bool isStatic => isSealed && isAbstract;

        public bool isInterface { get; set; }

        public ClassInfo BaseClass { get; set; } = null;



        public ClassInfo(string name, string @namespace, string assemblyName, string fullName, bool isPublic, bool isAbstract, bool isSealed, bool isInterface,Type baseClass,bool Loadfull=false)
        {
            Name = name;
            Namespace = @namespace;
            AssemblyName = assemblyName;
            FullName = fullName;
            this.isPublic = isPublic;
            this.isAbstract = isAbstract;
            this.isSealed = isSealed;
            this.isInterface = isInterface;
            if(baseClass != null)
            {
                BaseClass = new ClassInfo(baseClass.Name, baseClass.Namespace, baseClass.Assembly.GetName().Name, baseClass.FullName, baseClass.IsPublic, baseClass.IsAbstract, baseClass.IsSealed, baseClass.IsInterface, baseClass.BaseType);
                //if (Loadfull)
                //{
                //    AddMethods(baseClass.GetMethods().ToList());
                //    AddProperties(baseClass.GetProperties().ToList());
                //    AddFields(baseClass.GetFields().ToList());

                //}
            }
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

    }
}
