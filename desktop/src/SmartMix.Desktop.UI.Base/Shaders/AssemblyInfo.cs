﻿using System.Reflection;

namespace BSU.UI.Base.Shaders
{
    public static class AssemblyInfo
    {
        static AssemblyInfo()
        {
            AssemblyName = Assembly.GetExecutingAssembly().GetName().Name;
        }

        public static string AssemblyName { get; set; }
    }
}