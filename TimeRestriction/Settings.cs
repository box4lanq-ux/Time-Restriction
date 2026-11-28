using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TimeRestriction
{
    class Settings
    {
        static public string IniFileName = "TR.ini";
        public static string Path = System.IO.Directory.GetDirectoryRoot(System.Environment.SystemDirectory);
        static public string IniFullPath = string.Format("{0}\\{1}",Path,IniFileName);
        public static int SleepMin = 3;
        
    }
}
