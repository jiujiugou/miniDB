using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordEngine
{
    public class Row
    {
        public RecordSchema Schema;
        private object[] Values;
        public bool IsDeleted { get; set; } = false;
        public Row(RecordSchema schema)
        {
            Schema = schema;
            Values = new object[schema.Columns.Count];
        }
        public void Set(string column,object value)
        {
            int idx = Schema.Columns.FindIndex(c => c.Name == column);
            Values[idx] = value;
        }
        public object Get(string column)
        {
            int idx = Schema.Columns.FindIndex(c => c.Name == column);
            return Values[idx];
        }
        public byte[] Serialize()
        {

            byte[] buffer = new byte[1+Schema.Columns.Sum(c=>c.Length)];
            buffer[0] = IsDeleted ? (byte)1 : (byte)0;
            int offset = 1;

            for (int i = 0; i < Schema.Columns.Count; i++)
            {
                var col = Schema.Columns[i];
                var val = Values[i];

                if (col.DataType == typeof(int))
                {
                    int v = val != null ? (int)val : 0;
                    BitConverter.GetBytes(v).CopyTo(buffer, offset);
                }
                else if (col.DataType == typeof(long))
                {
                    long v = val != null ? (long)val : 0L;
                    BitConverter.GetBytes(v).CopyTo(buffer, offset);
                }
                else if (col.DataType == typeof(float))
                {
                    float v = val != null ? (float)val : 0f;
                    BitConverter.GetBytes(v).CopyTo(buffer, offset);
                }
                else if (col.DataType == typeof(double))
                {
                    double v = val != null ? (double)val : 0.0;
                    BitConverter.GetBytes(v).CopyTo(buffer, offset);
                }
                else if (col.DataType == typeof(string))
                {
                    byte[] strBytes = val != null
                        ? Encoding.UTF8.GetBytes((string)val)
                        : new byte[0];
                    int len = Math.Min(col.Length, strBytes.Length);
                    Array.Copy(strBytes, 0, buffer, offset, len);
                    // 剩余字节填充 0
                    for (int j = len; j < col.Length; j++)
                        buffer[offset + j] = 0;
                }
                else
                {
                    throw new NotSupportedException($"Unsupported column type: {col.DataType}");
                }

                offset += col.Length;
            }

            return buffer;
        }
        public static Row Deserialize(byte[] data, RecordSchema schema)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (schema == null) throw new ArgumentNullException(nameof(schema));

            Row row = new Row(schema);
            int offset = 0;

            for (int i = 0; i < schema.Columns.Count; i++)
            {
                var col = schema.Columns[i];

                if (col.DataType == typeof(int))
                {
                    row.Values[i] = BitConverter.ToInt32(data, offset);
                }
                else if (col.DataType == typeof(long))
                {
                    row.Values[i] = BitConverter.ToInt64(data, offset);
                }
                else if (col.DataType == typeof(float))
                {
                    row.Values[i] = BitConverter.ToSingle(data, offset);
                }
                else if (col.DataType == typeof(double))
                {
                    row.Values[i] = BitConverter.ToDouble(data, offset);
                }
                else if (col.DataType == typeof(string))
                {
                    string s = Encoding.UTF8.GetString(data, offset, col.Length).TrimEnd('\0');
                    row.Values[i] = s;
                }
                else
                {
                    throw new NotSupportedException($"Unsupported column type: {col.DataType}");
                }

                offset += col.Length; // 移动到下一个字段
            }

            return row;
        }

    }
}
