namespace FileEngine
{
    public interface IFileManager
    {
        // 创建一个新文件
        void CreateFile(string filename);

        // 打开一个已存在的文件
        void OpenFile(string filename);

        // 关闭一个已打开的文件
        void CloseFile();

        // 读取指定页面ID的页面数据
        Page ReadPage(int pageId);

        // 将页面数据写入到存储中
        void WritePage(Page page);

        // 分配一个新的页面并返回其页面ID
        int Allocatepage();

        // 释放指定页面ID的页面
        void FreePage(int pageId);
    }
}
