using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ZXing;
using ZXing.Common;

namespace SnapMark.Services;

/// <summary>Читает QR-код прямо из снимка: пиксели берём у Avalonia, декодирует ZXing.</summary>
public static class QrReader
{
    public static string? Read(byte[] png)
    {
        try
        {
            using var stream = new MemoryStream(png);
            using var source = new Bitmap(stream);
            var size = source.PixelSize;
            if (size.Width < 8 || size.Height < 8) return null;

            // Приводим картинку к предсказуемому BGRA: так формат пикселей не зависит от платформы.
            using var rgba = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Unpremul);
            byte[] pixels;
            int stride = size.Width * 4;

            using (var frame = rgba.Lock())
            {
                source.CopyPixels(frame, AlphaFormat.Unpremul);
                pixels = new byte[stride * size.Height];
                if (frame.RowBytes == stride)
                {
                    Marshal.Copy(frame.Address, pixels, 0, pixels.Length);
                }
                else
                {
                    for (int y = 0; y < size.Height; y++)
                        Marshal.Copy(IntPtr.Add(frame.Address, y * frame.RowBytes), pixels, y * stride, stride);
                }
            }

            var luminance = new RGBLuminanceSource(pixels, size.Width, size.Height, RGBLuminanceSource.BitmapFormat.BGRA32);
            var reader = new BarcodeReaderGeneric
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
                },
            };

            return reader.Decode(luminance)?.Text;
        }
        catch
        {
            return null;
        }
    }
}
