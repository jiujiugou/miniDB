namespace RecordEngine
{
    public class RecordSchema
    {
        public string Name;
        public List<Column> Columns = new List<Column>();
    }

    public class Column
    {
        public string Name;
        public Type DataType;
        public int Length;
    }
}
