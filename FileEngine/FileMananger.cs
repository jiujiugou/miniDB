using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileEngine
{
    public class FileManager : IFileManager
    {
        private FileStream _stream;
        private FileHeader _header;
        private const int PAGE_SIZE = 4096;
        private readonly object _lock = new object();
        private string _fileName;

        public void CreateFile(string filename)
        {
            _fileName = filename;
            _stream = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
            _header = new FileHeader();
            SaveHeader();
        }

        public void OpenFile(string filename)
        {
            _fileName = filename;
            _stream = new FileStream(filename, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            var buffer = new byte[PAGE_SIZE];
            _stream.Seek(0, SeekOrigin.Begin);
            _stream.Read(buffer, 0, PAGE_SIZE);
            _header = FileHeader.Deserialize(buffer);
        }

        public void CloseFile()
        {
            SaveHeader();
            _stream?.Close();
            _stream = null;
        }

        public Page ReadPage(int pageId)
        {
            return new FilePage(pageId, PAGE_SIZE, _stream);
        }

        public void WritePage(Page page)
        {
            page.Write(page.Read());
        }

        public int Allocatepage()
        {
            lock (_lock)
            {
                int pageId;
                if (_header.FreePageHead != -1)
                {
                    // 从 free list 取
                    pageId = _header.FreePageHead;
                    var page = ReadPage(pageId);
                    var buffer = page.Read();
                    _header.FreePageHead = BitConverter.ToInt32(buffer, 0);
                }
                else
                {
                    // 扩容
                    pageId = _header.TotalPages;
                    _header.TotalPages++;
                    WritePage(new FilePage(pageId, PAGE_SIZE, _stream)); // 写空页
                }
                SaveHeader();
                return pageId;
            }
        }

        public void FreePage(int pageId)
        {
            lock (_lock)
            {
                var page = ReadPage(pageId);
                var buffer = new byte[PAGE_SIZE];
                BitConverter.GetBytes(_header.FreePageHead).CopyTo(buffer, 0);
                page.Write(buffer);
                _header.FreePageHead = pageId;
                SaveHeader();
            }
        }

        private void SaveHeader()
        {
            lock (_lock)
            {
                _stream.Seek(0, SeekOrigin.Begin);
                _stream.Write(_header.Serialize(), 0, PAGE_SIZE);
                _stream.Flush();
            }
        }
    }
}
