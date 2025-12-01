using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileEngine
{
    public class StorageManager
    {
        private IFileManager Filemanager;
        public StorageManager(IFileManager filemanager)
        {
            Filemanager = filemanager;
        }
    }
}
