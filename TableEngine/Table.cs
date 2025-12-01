using BufferEngine;
using FileEngine;
using RecordEngine;

namespace TableEngine
{
    public class Table:ITable
    {
        public string Name { get; set; }
        public RecordSchema Schema { get; set; }
        public int totalRows { get; set; }

        private IFileManager fileManager;
        private IBufferManager bufferManager;
        private List<int> pageIds;

        public Table(string name, RecordSchema schema,IFileManager filemanager,IBufferManager buffermanager)
        {
            Name = name;
            Schema = schema;
            fileManager = filemanager;
            bufferManager = buffermanager;
            pageIds = new List<int>();
            totalRows = 0;
        }

        public RecordId Insert(Row row)
        {
            byte[] data = row.Serialize();
            int recordsize = data.Length;
            RecordPage targetPage = null;
            int targetPageId = -1;
            foreach(var pid in pageIds)
            {
                var page = (RecordPage)bufferManager.GetPage(pid);
                if (page.HasSpace(recordsize))
                {
                    targetPage = page;
                    targetPageId = pid;
                    break;
                }
            }
            if (targetPage == null)
            {
                targetPageId = fileManager.Allocatepage();
                targetPage = new RecordPage(targetPageId, 4096, fileManager);
                targetPage.InitHeader();

                pageIds.Add(targetPageId);
                fileManager.WritePage(targetPage);
            }

            // --- 3) 插入 Row ---
            int slotId = targetPage.InsertRow(row);

            // --- 4) 标记页面已修改（BufferManager 刷盘策略用） ---
            bufferManager.MarkDirty(targetPage);

            // --- 5) 更新表的元数据 ---
            totalRows++;
            return new RecordId(targetPageId, slotId);
        }


        public Row Get(RecordId recordId)
        {
            // 1) 获取目标页
            var page = (RecordPage)bufferManager.GetPage(recordId.PageId);

            // 2) 计算记录长度
            int recordLength = Schema.Columns.Sum(c => c.Length);

            // 3) 读取原始字节
            byte[] rowData = page.GetRowData(recordId.SlotId, recordLength);
            if (rowData == null) return null;

            // 4) 反序列化为 Row
            Row resultRow = Row.Deserialize(rowData, Schema);

            return resultRow;
        }

        public bool Delete(RecordId recordId)
        {
            var page = (RecordPage)bufferManager.GetPage(recordId.PageId);
            page.
        }

        public bool Update(RecordId recordId, Row row)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Row> Scan()
        {
            throw new NotImplementedException();
        }
    }
}
