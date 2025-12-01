using FileEngine;
using RecordEngine;
using System;
using System.Collections.Generic;
using Xunit;

namespace MiniDB.Test
{
    public class RecordPageTests
    {
        private readonly MockMemoryFileManager fm;
        private readonly int pageId;

        public RecordPageTests()
        {
            fm = new MockMemoryFileManager();
            pageId = fm.Allocatepage();
        }

        [Fact]
        public void InsertRow_ShouldturnValidSlot_WhenPageNotFull()
        {
            var page = new RecordPage(pageId, pageSize: 4096, fm);

            page.InitHeader();

            var schema = new RecordSchema
            {
                Name = "row1",
                Columns = new List<Column>
                {
                    new Column { Name = "Id", DataType = typeof(int), Length = 4 },
                    new Column { Name = "Age", DataType = typeof(int), Length = 4 }
                }
            };

            // 创建行
            var row = new Row(schema);

            // 插入行
            int slotId = page.InsertRow(row);

            // slotId 必须 >= 0
            Assert.True(slotId >= 0);

            // 再次取出，验证写入正确
            var readBack = page.GetRow(slotId, schema);
            Assert.Equal(row.Schema.Name, readBack.Schema.Name);
        }
    }
}
