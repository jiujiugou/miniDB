using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileEngine
{
    public class FileHeader
    {
        public int PageSize { get; set; } = 4096;
        public int TotalPages { get; set; } = 1;
        public int FreePageHead { get; set; } = -1;

        public byte[] Serialize()
        {
            var buffer = new byte[PageSize];
            BitConverter.GetBytes(PageSize).CopyTo(buffer, 0);
            BitConverter.GetBytes(TotalPages).CopyTo(buffer, 4);
            BitConverter.GetBytes(FreePageHead).CopyTo(buffer, 8);
            return buffer;
        }

        public static FileHeader Deserialize(byte[] data)
        {
            return new FileHeader
            {
                PageSize = BitConverter.ToInt32(data, 0),
                TotalPages = BitConverter.ToInt32(data, 4),
                FreePageHead = BitConverter.ToInt32(data, 8)
            };
        }
    }
}
