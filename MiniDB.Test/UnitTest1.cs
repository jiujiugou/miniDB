using FileEngine;
using BufferEngine;

namespace MiniDB.Test
{
    public class FileEngineTest
    {
        [Fact]
        public void FileandBufferTest1()
        {
            // 1. 创建 FileManager
            IFileManager fm = new FileManager();
            fm.CreateFile("test.db");

            // 2. 创建 BufferManager（缓存 5 页）
            IBufferManager bm = new BufferManager(fm,5);

            // 3. 分配页（用 FileManager）
            int page1 = fm.Allocatepage();
            int page2 = fm.Allocatepage();

            // 4. 通过 BufferManager 获取页面
            var p1 = bm.GetPage(page1);

            // 写入数据
            var data = new byte[4096];
            for (int i = 0; i < data.Length; i++) data[i] = (byte)(i % 256);
            p1.Write(data);
            p1.MarkDirty();

            // 5. 再次读取同一页
            var readBack = bm.GetPage(page1).Read();
            Console.WriteLine(readBack[100]); // 输出: 100

            // 6. 回收页
            fm.FreePage(page1);

            // 再次 Allocate，会复用 page1
            int page3 = fm.Allocatepage();
            Console.WriteLine(page3);

            // 7. 退出前刷新所有缓存页
            bm.FlushAll();
            fm.CloseFile();
        }
    }
}
