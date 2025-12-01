using RecordEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TableEngine
{
    public interface ITable
    {
        string Name { get; set; }
        RecordSchema Schema { get; set; }
        int totalRows { get; set; }
        RecordId Insert(Row row);
        Row Get(RecordId recordId);
        bool Delete(RecordId recordId);
        bool Update(RecordId recordId, Row row);
        IEnumerable<Row> Scan();
        
    }
}
