using FileEngine;

namespace MiniDB.Test
{
    internal class MockPage : Page
    {
        private byte[] bytes;

        public MockPage(int pageId, byte[] bytes) : base(pageId, bytes.Length)
        {
            PageId = pageId;
            this.bytes = bytes;
        }

        public override void MarkDirty()
        {
            throw new NotImplementedException();
        }

        public override byte[] Read()
        {
            return bytes;
        }

        public override void Write(byte[] data)
        {
            bytes = data;
        }
    }
}