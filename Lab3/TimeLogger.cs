using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class TimeLogger
    {
        private static readonly Lazy<TimeLogger> lazy = new Lazy<TimeLogger>(() => new TimeLogger());

        public static TimeLogger Instance => lazy.Value;

        private readonly string filePath = "D:\\OOAP\\Lab3\\Lab3\\TimeResult.txt";
        private readonly object _lock = new object();

        public TimeLogger()
        {
            if (File.Exists(filePath))
                File.WriteAllText(filePath, string.Empty);
        }

        public void Write(string message) 
        {
            lock (_lock)
            {
                File.AppendAllText(filePath, message + Environment.NewLine);
            }
        }
    }
}
