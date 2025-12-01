using FileEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BufferEngine
{
    public interface IBufferManager
    {
        //获取页面
        Page GetPage(int pageId);
        //标记脏页
        void MarkDirty(Page page);
        //写回单页
        void FlushPage(int pageId);
        //刷新所有脏页
        void FlushAll();
    }
}
