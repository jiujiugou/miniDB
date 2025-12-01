using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileEngine
{
    public abstract class Page
    {
        // 唯一标识页面的ID  
        public int PageId { get; protected set; }

        // 指示页面是否已被修改的标志  
        public bool IsDirty { get; protected set; }

        //页面大小
        public int PageSize { get; protected set; }

        protected Page(int pageId,int pageSize)
        {
            PageId = pageId;
            PageSize = pageSize;
        }

        // 抽象方法：读取页面数据  
        public abstract byte[] Read();

        // 抽象方法：写入页面数据  
        public abstract void Write(byte[] data);

        // 抽象方法：标记页面为已修改  
        public abstract void MarkDirty();
    }
}
