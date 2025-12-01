using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileEngine
{
    public class FilePage : Page
    {
        private readonly FileStream Stream;

        public FilePage(int pageId,int pageSize,FileStream stream):base(pageId,pageSize)
        {
            Stream = stream;
        }
        public override void MarkDirty()
        {
            IsDirty = true;
        }

        public override byte[] Read()
        {
            var buffer = new byte[PageSize];
            lock (Stream)
            {
                Stream.Seek(PageId * PageSize, SeekOrigin.Begin);
                Stream.Read(buffer, 0, PageSize);
            }
            return buffer;
        }

        public override void Write(byte[] data)
        {
            if (data.Length != PageSize) throw new ArgumentException("Invalid page size");
            lock (Stream)
            {
                Stream.Seek(PageId * PageSize, SeekOrigin.Begin);
                Stream.Write(data, 0, PageSize);
            }
            MarkDirty();
        }
    }
}
