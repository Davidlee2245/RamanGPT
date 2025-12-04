using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace dnSpy.Images
{
	// Token: 0x02000309 RID: 777
	internal static class ThemedImageCreator
	{
		// Token: 0x06001AE1 RID: 6881 RVA: 0x00069E90 File Offset: 0x00068090
		public static BitmapSource CreateThemedBitmapSource(BitmapSource src, Color bgColor, bool isHighContrast)
		{
			if (src.Format != PixelFormats.Bgra32)
			{
				src = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0.0);
			}
			byte[] pixels = new byte[src.PixelWidth * src.PixelHeight * 4];
			src.CopyPixels(pixels, src.PixelWidth * 4, 0);
			ThemedImageCreator.HslColor bg = ThemedImageCreator.HslColor.FromColor(bgColor);
			int offs = 0;
			while (offs + 4 <= pixels.Length)
			{
				ThemedImageCreator.HslColor hslColor = ThemedImageCreator.HslColor.FromColor(Color.FromRgb(pixels[offs + 2], pixels[offs + 1], pixels[offs]));
				double hue = hslColor.Hue;
				double saturation = hslColor.Saturation;
				double luminosity = hslColor.Luminosity;
				double n = Math.Abs(0.9647058823529412 - luminosity);
				double n2 = Math.Max(0.0, 1.0 - saturation * 4.0) * Math.Max(0.0, 1.0 - n * 4.0);
				double n3 = Math.Max(0.0, 1.0 - saturation * 4.0);
				luminosity = ThemedImageCreator.TransformLuminosity(hue, saturation, luminosity, bg.Luminosity);
				hue = hue * (1.0 - n3) + bg.Hue * n3;
				saturation = saturation * (1.0 - n2) + bg.Saturation * n2;
				if (isHighContrast)
				{
					luminosity = ((luminosity <= 0.3) ? 0.0 : ((luminosity >= 0.7) ? 1.0 : ((luminosity - 0.3) / 0.4))) * (1.0 - saturation) + luminosity * saturation;
				}
				Color color = new ThemedImageCreator.HslColor(hue, saturation, luminosity, 1.0).ToColor();
				pixels[offs + 2] = color.R;
				pixels[offs + 1] = color.G;
				pixels[offs] = color.B;
				offs += 4;
			}
			BitmapSource bitmapSource = BitmapSource.Create(src.PixelWidth, src.PixelHeight, src.DpiX, src.DpiY, PixelFormats.Bgra32, src.Palette, pixels, src.PixelWidth * 4);
			bitmapSource.Freeze();
			return bitmapSource;
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0006A0D4 File Offset: 0x000682D4
		private static double TransformLuminosity(double hue, double sat, double lum, double bgLum)
		{
			if (bgLum < 0.5)
			{
				if (lum >= 0.9647058823529412)
				{
					return bgLum * (lum - 1.0) / -0.03529411764705881;
				}
				double val = (sat < 0.2) ? 1.0 : ((sat > 0.3) ? 0.0 : (1.0 - (sat - 0.2) / 0.09999999999999998));
				double n = Math.Max(Math.Min(1.0, Math.Abs(hue - 37.0) / 20.0), val);
				double n2 = ((bgLum - 1.0) * 0.66 / 0.9647058823529412 + 1.0) * n + 0.66 * (1.0 - n);
				if (lum >= 0.66)
				{
					return (n2 - bgLum) / -0.30470588235294116 * (lum - 0.9647058823529412) + bgLum;
				}
				return (n2 - 1.0) / 0.66 * lum + 1.0;
			}
			else
			{
				if (lum >= 0.9647058823529412)
				{
					return (1.0 - bgLum) * (lum - 1.0) / 0.03529411764705881 + 1.0;
				}
				return lum * bgLum / 0.9647058823529412;
			}
		}

		// Token: 0x02000A10 RID: 2576
		private readonly struct HslColor
		{
			// Token: 0x0600414C RID: 16716 RVA: 0x000F325C File Offset: 0x000F145C
			public HslColor(double hue, double saturation, double luminosity, double alpha)
			{
				this.Hue = ((hue < 0.0) ? 0.0 : ((hue > 360.0) ? 360.0 : hue));
				this.Saturation = ((saturation < 0.0) ? 0.0 : ((saturation > 1.0) ? 1.0 : saturation));
				this.Luminosity = ((luminosity < 0.0) ? 0.0 : ((luminosity > 1.0) ? 1.0 : luminosity));
				this.Alpha = ((alpha < 0.0) ? 0.0 : ((alpha > 1.0) ? 1.0 : alpha));
			}

			// Token: 0x0600414D RID: 16717 RVA: 0x000F3340 File Offset: 0x000F1540
			public static ThemedImageCreator.HslColor FromColor(Color color)
			{
				byte n = Math.Max(color.R, Math.Max(color.G, color.B));
				byte n2 = Math.Min(color.R, Math.Min(color.G, color.B));
				double n3 = (double)(n - n2);
				double n4 = (double)n / 255.0;
				double n5 = (double)n2 / 255.0;
				double hue;
				if (n == n2)
				{
					hue = 0.0;
				}
				else if (n == color.R)
				{
					hue = (double)((int)(60.0 * (double)(color.G - color.B) / n3 + 360.0) % 360);
				}
				else if (n == color.G)
				{
					hue = 60.0 * (double)(color.B - color.R) / n3 + 120.0;
				}
				else
				{
					hue = 60.0 * (double)(color.R - color.G) / n3 + 240.0;
				}
				double alpha = (double)color.A / 255.0;
				double luminosity = 0.5 * (n4 + n5);
				double saturation;
				if (n == n2)
				{
					saturation = 0.0;
				}
				else if (luminosity <= 0.5)
				{
					saturation = (n4 - n5) / (2.0 * luminosity);
				}
				else
				{
					saturation = (n4 - n5) / (2.0 - 2.0 * luminosity);
				}
				return new ThemedImageCreator.HslColor(hue, saturation, luminosity, alpha);
			}

			// Token: 0x0600414E RID: 16718 RVA: 0x000F34DC File Offset: 0x000F16DC
			public Color ToColor()
			{
				double n = (this.Luminosity < 0.5) ? (this.Luminosity * (1.0 + this.Saturation)) : (this.Luminosity + this.Saturation - this.Luminosity * this.Saturation);
				double p = 2.0 * this.Luminosity - n;
				double tC2 = this.Hue / 360.0;
				double tC3 = ThemedImageCreator.HslColor.ModOne(tC2 + 0.3333333333333333);
				double tC4 = ThemedImageCreator.HslColor.ModOne(tC2 - 0.3333333333333333);
				byte r = (byte)(ThemedImageCreator.HslColor.ComputeRGBComponent(p, n, tC3) * 255.0);
				byte g = (byte)(ThemedImageCreator.HslColor.ComputeRGBComponent(p, n, tC2) * 255.0);
				byte b = (byte)(ThemedImageCreator.HslColor.ComputeRGBComponent(p, n, tC4) * 255.0);
				return Color.FromArgb((byte)(this.Alpha * 255.0), r, g, b);
			}

			// Token: 0x0600414F RID: 16719 RVA: 0x000F35CE File Offset: 0x000F17CE
			private static double ModOne(double value)
			{
				if (value < 0.0)
				{
					return value + 1.0;
				}
				if (value > 1.0)
				{
					return value - 1.0;
				}
				return value;
			}

			// Token: 0x06004150 RID: 16720 RVA: 0x000F3604 File Offset: 0x000F1804
			private static double ComputeRGBComponent(double p, double q, double tC)
			{
				if (tC < 0.16666666666666666)
				{
					return p + (q - p) * 6.0 * tC;
				}
				if (tC < 0.5)
				{
					return q;
				}
				if (tC < 0.6666666666666666)
				{
					return p + (q - p) * 6.0 * (0.6666666666666666 - tC);
				}
				return p;
			}

			// Token: 0x04001B7A RID: 7034
			public readonly double Hue;

			// Token: 0x04001B7B RID: 7035
			public readonly double Saturation;

			// Token: 0x04001B7C RID: 7036
			public readonly double Luminosity;

			// Token: 0x04001B7D RID: 7037
			public readonly double Alpha;
		}
	}
}
