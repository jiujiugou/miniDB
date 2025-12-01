using FileEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDB.Test
{
    internal class MockMemoryFileManager : IFileManager
    {
        private readonly Dictionary<int, byte[]> pages = new();
        private int nextId = 1;

        public void CreateFile(string filename)
        {
            pages.Clear();
            nextId = 1;
        }

        public void OpenFile(string filename) { }
        public void CloseFile() { }

        public int Allocatepage()
        {
            int id = nextId++;
            pages[id] = new byte[4096];
            return id;
        }

        public Page ReadPage(int pageId)
        {
            if (!pages.ContainsKey(pageId))
                throw new InvalidOperationException("Page not found");

            return new MockPage(pageId, pages[pageId]);
        }

        public void WritePage(Page page)
        {
            pages[page.PageId] = page.Read();
        }

        public void FreePage(int pageId)
        {
            pages.Remove(pageId);
        }
    }
}
