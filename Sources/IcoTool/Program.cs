using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IcoTool
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            string srcPng = args.Length > 0 ? args[0] : @"E:\STORM GAME SYSTEM\Files\app_icon.png";
            string outIco = args.Length > 1 ? args[1] : @"E:\STORM GAME SYSTEM\Files\AppIcon.ico";

            var srcUri = new Uri(Path.GetFullPath(srcPng));
            var srcBmp = new BitmapImage(srcUri);

            int[] sizes = new int[] { 256, 128, 64, 48, 32, 16 };
            byte[][] pngBuffers = new byte[sizes.Length][];

            for (int i = 0; i < sizes.Length; i++)
            {
                int sz = sizes[i];
                var group = new DrawingGroup();
                RenderOptions.SetBitmapScalingMode(group, BitmapScalingMode.HighQuality);
                group.Children.Add(new ImageDrawing(srcBmp, new Rect(0, 0, sz, sz)));

                var dv = new DrawingVisual();
                using (var dc = dv.RenderOpen())
                {
                    dc.DrawDrawing(group);
                }

                var rtb = new RenderTargetBitmap(sz, sz, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(dv);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));

                using var ms = new MemoryStream();
                encoder.Save(ms);
                pngBuffers[i] = ms.ToArray();
            }

            using (var fs = new FileStream(outIco, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write((ushort)0); // idReserved
                bw.Write((ushort)1); // idType = 1 (icon)
                bw.Write((ushort)sizes.Length); // idCount

                int offset = 6 + (16 * sizes.Length);

                for (int i = 0; i < sizes.Length; i++)
                {
                    int sz = sizes[i];
                    bw.Write((byte)(sz == 256 ? 0 : sz)); // bWidth
                    bw.Write((byte)(sz == 256 ? 0 : sz)); // bHeight
                    bw.Write((byte)0); // bColorCount
                    bw.Write((byte)0); // bReserved
                    bw.Write((ushort)1); // wPlanes
                    bw.Write((ushort)32); // wBitCount
                    bw.Write((uint)pngBuffers[i].Length); // dwBytesInRes
                    bw.Write((uint)offset); // dwImageOffset

                    offset += pngBuffers[i].Length;
                }

                for (int i = 0; i < sizes.Length; i++)
                {
                    bw.Write(pngBuffers[i]);
                }
            }

            Console.WriteLine("Standard Multi-layer ICO generated: " + new FileInfo(outIco).Length + " bytes");
        }
    }
}
