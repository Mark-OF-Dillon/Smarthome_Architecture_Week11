using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        // Private Fields //
        private string filepath;

        // Public Properties //
        public string Filepath
        {
            get { return filepath; }
            private set { filepath = value; }
        }

        // Paramaterised Constructor //
        public DeviceStorage(string csv_filepath)
        {
            this.Filepath = csv_filepath;
        }

        // Methods //
        public bool FileExists()
        {
            return File.Exists(filepath);
        }
    }
}
