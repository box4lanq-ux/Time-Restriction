using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Utilities;
using System.ComponentModel;
using System.Diagnostics;



namespace TimeRestriction
{
    class ProcessDo
    {
        private IniFile _iniFile;

        public void ProcessStart()
        {
            // create ini file
            if (!File.Exists(Settings.IniFullPath))
            {
                IniCreate();
            }
            else
            {
                _iniFile = new IniFile(Settings.IniFullPath);
            }

            //Read an Int16 value from an INI file.
            int value = _iniFile.GetInt16(
                string.Format("{0}{1}", System.Environment.UserName, (int) DateTime.Today.DayOfWeek),
                DateTime.Now.Hour.ToString(), 1);

            if (value == 1) return;
            
            
            // start logoff
            Thread.Sleep(1000*60*Settings.SleepMin);
            
            Process s = new Process();
            s.StartInfo.UseShellExecute = false;
            s.StartInfo.FileName = string.Format(
                "shutdown -l -f -t60 -c \"TimeRestrict {0} {1}\"",
                DateTime.Now,
                System.Environment.UserName);
            s.StartInfo.CreateNoWindow = true;
            s.Start();

        }

        private void IniCreate()
        {
            _iniFile = new IniFile(Settings.IniFullPath);
            for (int day = 1; day < 8; day++)
            {
                for (int h = 0; h < 25; h++)
                {
                    _iniFile.WriteValue(string.Format("{0}{1}", System.Environment.UserName, day),
                                        h.ToString(), "1");
                }
            }
        }
    }
}
