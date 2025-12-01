using FileEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BufferEngine
{
    /// <summary>
    /// 缓存帧
    /// </summary>
    public class PageFrame
    {
        public Page page { get; set; }
        public bool IsDirty { get; set; }
        public DateTime LastAccessTime { get; set; }
    }
}
