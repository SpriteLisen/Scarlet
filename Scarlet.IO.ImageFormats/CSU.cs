using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;

using Scarlet.Drawing;
using Scarlet.IO;

namespace Scarlet.IO.ImageFormats
{

    [MagicNumber("CSU\0", 0x00)]
    public class CSU : ImageFormat
    {
        private const long ImageDataOffset = 0x30;

        public string MagicNumber { get; private set; }
        public string SubDataMagicNumber { get; private set; }

        XGTL xgtlInstance;
        XTTL xttlInstance;

        protected override void OnOpen(EndianBinaryReader reader)
        {
            MagicNumber = Encoding.ASCII.GetString(reader.ReadBytes(4));

            reader.BaseStream.Seek(ImageDataOffset, SeekOrigin.Begin);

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