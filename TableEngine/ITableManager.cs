using RecordEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TableEngine
{
    public interface ITableManager
    {
        ITable CreateTable(string name, RecordSchema schema);
        ITable OpenTable(string name);
        bool DropTable(string name);
        IEnumerable<string> ListTables();
        bool Exists(string name);
    }
}
