using FileEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordEngine
{
    public class RecordPage : Page
    {
        private const int HEADER_SIZE = 8; // SlotCount + FreeSpaceOffset
        private IFileManager fileManager;
        public int PageId { get; }
        public int PageSize { get; }

        public RecordPage(int pageId, int pageSize, IFileManager filemanager)
            : base(pageId, pageSize)
        {
            PageId = pageId;
            PageSize = pageSize;
            fileManager = filemanager;
        }

        public override byte[] Read() => fileManager.ReadPage(PageId).Read();

        public override void Write(byte[] data) => fileManager.WritePage(this);

        public override void MarkDirty() => IsDirty = true;

        public bool HasSpace(int recordLength)
        {
            var page = Read();
            int slotCount = BitConverter.ToInt32(page, 0);
            int freeOffset = BitConverter.ToInt32(page, 4);
            return freeOffset + recordLength + (slotCount + 1) * 4 <= PageSize;
        }

        // 插入 Row
        public int InsertRow(Row row)
        {
            var page = Read();
            int slotCount = BitConverter.ToInt32(page, 0);
            int freeOffset = BitConverter.ToInt32(page, 4);
            byte[] data = row.Serialize();
            int recordLength = data.Length;

            // 检查空间
            if (freeOffset + recordLength + (slotCount + 1) * 4 > PageSize)
                return -1; // 空间不足

            // 写入数据区
            Array.Copy(data, 0, page, freeOffset, recordLength);

            // 更新 Slot Directory（倒序存放）
            int slotPos = PageSize - (slotCount + 1) * 4;
            BitConverter.GetBytes(freeOffset).CopyTo(page, slotPos);

            // 更新 header
            slotCount++;
            freeOffset += recordLength;
            BitConverter.GetBytes(slotCount).CopyTo(page, 0);
            BitConverter.GetBytes(freeOffset).CopyTo(page, 4);

            Write(page);
            return slotCount - 1; // 返回 slot id
        }

        // 根据 slot id 读取 Row
        public Row GetRow(int slot, RecordSchema schema)
        {
            var page = Read();
            int slotCount = BitConverter.ToInt32(page, 0);
            if (slot < 0 || slot >= slotCount)
                return null;

            int slotPos = PageSize - (slot + 1) * 4;
            int offset = BitConverter.ToInt32(page, slotPos);

            byte[] buf = new byte[schema.Columns.Sum(c=>c.Length)];
            Array.Copy(page, offset, buf, 0, buf.Length);
            return Row.Deserialize(buf, schema);
        }
        public bool Delete(int slot)
        {

        }
        public byte[] GetRowData(int slot, int length)
        {
            var page = Read();
            int slotCount = BitConverter.ToInt32(page, 0);
            if (slot < 0 || slot >= slotCount)
                return null;

            int slotPos = PageSize - (slot + 1) * 4;
            int offset = BitConverter.ToInt32(page, slotPos);

            byte[] data = new byte[length];
            Array.Copy(page, offset, data, 0, length);
            return data;
        }

        // 扫描所有 Row
        public IEnumerable<Row> Scan(RecordSchema schema)
        {
            var page = Read();
            int slotCount = BitConverter.ToInt32(page, 0);
            for (int i = 0; i < slotCount; i++)
                yield return GetRow(i, schema);
        }

        //初始化头文件
        public void InitHeader()
        {
            byte[] page = new byte[PageSize];
            BitConverter.GetBytes(0).CopyTo(page, 0); // slotCount = 0
            BitConverter.GetBytes(HEADER_SIZE).CopyTo(page, 4); // freeOffset = HEADER_SIZE
            Write(page);
        }
    }

}
