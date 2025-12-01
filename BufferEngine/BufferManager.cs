using FileEngine;

namespace BufferEngine
{
    public class BufferManager : IBufferManager
    {
        private readonly IFileManager fileManager;
        private readonly int capacity;
        private readonly Dictionary<int, PageFrame> cache = new();
        public BufferManager(IFileManager _fileMananger,int _capacity = 64)
        {
            fileManager = _fileMananger;
            capacity = _capacity;
        }

        public Page GetPage(int pageId)
        {
            if(cache.TryGetValue(pageId,out var frame))
            {
                frame.LastAccessTime = DateTime.UtcNow;
                return frame.page;
            }
            if (cache.Count >= capacity)
            {
                EvictPage();
            }
            var page = fileManager.ReadPage(pageId);
            var newFrame = new PageFrame
            {
                page = page,
                IsDirty = true,
                LastAccessTime = DateTime.UtcNow
            };
            cache[pageId] = newFrame;
            return page;
        }

        public void MarkDirty(Page page)
        {
            if (cache.TryGetValue(page.PageId, out var frame))
                frame.IsDirty = true;
        }

        public void FlushPage(int pageId)
        {
            if (cache.TryGetValue(pageId, out var frame) && frame.IsDirty)
            {
                fileManager.WritePage(frame.page);
                frame.IsDirty = false;
            }
        }

        public void FlushAll()
        {
            foreach (var (id, frame) in cache)
                if (frame.IsDirty)
                    fileManager.WritePage(frame.page);
        }

        public void FreePage(int pageId)
        {
            FlushPage(pageId);
            cache.Remove(pageId);
            fileManager.FreePage(pageId);
        }

        private void EvictPage()
        {
            // 最简单 LRU
            var lru = cache.OrderBy(kv => kv.Value.LastAccessTime).First();
            FlushPage(lru.Key);
            cache.Remove(lru.Key);
        }
    }
}
