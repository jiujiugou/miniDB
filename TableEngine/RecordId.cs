using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TableEngine
{
    public struct RecordId
    {
        public int PageId { get; }
        public int SlotId { get; set; }

        public RecordId(int pageId,int slotId)
        {
            PageId = pageId;
            SlotId = slotId;
        }
    }
    
}
