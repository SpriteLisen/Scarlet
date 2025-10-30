using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using Scarlet.Drawing;
using Scarlet.IO;

namespace Scarlet.IO.ImageFormats
{
    [MagicNumber("CBG\0", 0x00)]
    public class CBG : ImageFormat
    {
        public string MagicNumber { get; private set; }
        public uint Unknown0x04 { get; private set; }
        public uint ImageDataOffset { get; private set; }
        public uint Unknown0x0C { get; private set; }

        public uint Unknown0x10 { get; private set; }
        public uint Unknown0x14 { get; private set; }
        public uint Unknown0x18 { get; private set; }
        public uint Unknown0x1C { get; private set; }

        public string SubDataMagicNumber { get; private set; }

        XGTL xgtlInstance;
        XTTL xttlInstance;

        protected override void OnOpen(EndianBinaryReader reader)
        {
            MagicNumber = Encoding.ASCII.GetString(reader.ReadBytes(4));
            Unknown0x04 = reader.ReadUInt32();
            ImageDataOffset = reader.ReadUInt32();
            Unknown0x0C = reader.ReadUInt32();

            Unknown0x10 = reader.ReadUInt32();
            Unknown0x14 = reader.ReadUInt32();
            Unknown0x18 = reader.ReadUInt32();
            Unknown0x1C = reader.ReadUInt32();

            // Load sub data magic
            SubDataMagicNumber = Encoding.ASCII.GetString(reader.ReadBytes(4));

            reader.BaseStream.Seek(ImageDataOffset, SeekOrigin.Begin);

            if (SubDataMagicNumber == XGTL.XGTL_MAGIC)
            {
                xgtlInstance = new XGTL();
                xgtlInstance.Open(reader);
            }
            else if (SubDataMagicNumber == XTTL.XTTL_MAGIC)
            {
                xttlInstance = new XTTL();
                xttlInstance.Open(reader);
            }
            else
            {
                throw new Exception($"Unsupport sub data => {SubDataMagicNumber}");
            }
        }

        public override int GetImageCount()
        {
            return 1;
        }

        public override int GetPaletteCount()
        {
            return 0;
        }

        protected override Bitmap OnGetBitmap(int imageIndex, int paletteIndex)
        {
            if (SubDataMagicNumber == XGTL.XGTL_MAGIC)
            {
                return xgtlInstance.GetBitmap();
            }
            else if (SubDataMagicNumber == XTTL.XTTL_MAGIC)
            {
                return xttlInstance.GetBitmap();
            }
            else
            {
                throw new Exception($"Unsupport sub data => {SubDataMagicNumber}");
            }
        }
    }
}
