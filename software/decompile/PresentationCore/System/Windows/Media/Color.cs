using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000117 RID: 279
	[TypeConverter(typeof(ColorConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public struct Color : IFormattable, IEquatable<Color>
	{
		// Token: 0x06000DE9 RID: 3561 RVA: 0x000A5E3C File Offset: 0x000A443C
		private static Color FromProfile(Uri profileUri)
		{
			Color color = default(Color);
			color.context = new ColorContext(profileUri);
			color.scRgbColor.a = 1f;
			color.scRgbColor.r = 0f;
			color.scRgbColor.g = 0f;
			color.scRgbColor.b = 0f;
			color.sRgbColor.a = byte.MaxValue;
			color.sRgbColor.r = 0;
			color.sRgbColor.g = 0;
			color.sRgbColor.b = 0;
			if (color.context != null)
			{
				color.nativeColorValue = new float[color.context.NumChannels];
				for (int i = 0; i < color.nativeColorValue.GetLength(0); i++)
				{
					color.nativeColorValue[i] = 0f;
				}
			}
			color.isFromScRgb = false;
			return color;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000A5F2C File Offset: 0x000A452C
		public static Color FromAValues(float a, float[] values, Uri profileUri)
		{
			Color color = Color.FromProfile(profileUri);
			if (values == null)
			{
				throw new ArgumentException(SR.Get("Color_DimensionMismatch", null));
			}
			if (values.GetLength(0) != color.nativeColorValue.GetLength(0))
			{
				throw new ArgumentException(SR.Get("Color_DimensionMismatch", null));
			}
			for (int i = 0; i < values.GetLength(0); i++)
			{
				color.nativeColorValue[i] = values[i];
			}
			color.ComputeScRgbValues();
			color.scRgbColor.a = a;
			if (a < 0f)
			{
				a = 0f;
			}
			else if (a > 1f)
			{
				a = 1f;
			}
			color.sRgbColor.a = (byte)(a * 255f + 0.5f);
			color.sRgbColor.r = Color.ScRgbTosRgb(color.scRgbColor.r);
			color.sRgbColor.g = Color.ScRgbTosRgb(color.scRgbColor.g);
			color.sRgbColor.b = Color.ScRgbTosRgb(color.scRgbColor.b);
			return color;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x000A603A File Offset: 0x000A463A
		public static Color FromValues(float[] values, Uri profileUri)
		{
			return Color.FromAValues(1f, values, profileUri);
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x000A6048 File Offset: 0x000A4648
		internal static Color FromUInt32(uint argb)
		{
			Color color = default(Color);
			color.sRgbColor.a = (byte)((argb & 4278190080U) >> 24);
			color.sRgbColor.r = (byte)((argb & 16711680U) >> 16);
			color.sRgbColor.g = (byte)((argb & 65280U) >> 8);
			color.sRgbColor.b = (byte)(argb & 255U);
			color.scRgbColor.a = (float)color.sRgbColor.a / 255f;
			color.scRgbColor.r = Color.sRgbToScRgb(color.sRgbColor.r);
			color.scRgbColor.g = Color.sRgbToScRgb(color.sRgbColor.g);
			color.scRgbColor.b = Color.sRgbToScRgb(color.sRgbColor.b);
			color.context = null;
			color.isFromScRgb = false;
			return color;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x000A6138 File Offset: 0x000A4738
		public static Color FromScRgb(float a, float r, float g, float b)
		{
			Color color = default(Color);
			color.scRgbColor.r = r;
			color.scRgbColor.g = g;
			color.scRgbColor.b = b;
			color.scRgbColor.a = a;
			if (a < 0f)
			{
				a = 0f;
			}
			else if (a > 1f)
			{
				a = 1f;
			}
			color.sRgbColor.a = (byte)(a * 255f + 0.5f);
			color.sRgbColor.r = Color.ScRgbTosRgb(color.scRgbColor.r);
			color.sRgbColor.g = Color.ScRgbTosRgb(color.scRgbColor.g);
			color.sRgbColor.b = Color.ScRgbTosRgb(color.scRgbColor.b);
			color.context = null;
			color.isFromScRgb = true;
			return color;
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x000A6220 File Offset: 0x000A4820
		public static Color FromArgb(byte a, byte r, byte g, byte b)
		{
			Color color = default(Color);
			color.scRgbColor.a = (float)a / 255f;
			color.scRgbColor.r = Color.sRgbToScRgb(r);
			color.scRgbColor.g = Color.sRgbToScRgb(g);
			color.scRgbColor.b = Color.sRgbToScRgb(b);
			color.context = null;
			color.sRgbColor.a = a;
			color.sRgbColor.r = Color.ScRgbTosRgb(color.scRgbColor.r);
			color.sRgbColor.g = Color.ScRgbTosRgb(color.scRgbColor.g);
			color.sRgbColor.b = Color.ScRgbTosRgb(color.scRgbColor.b);
			color.isFromScRgb = false;
			return color;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x000A62F1 File Offset: 0x000A48F1
		public static Color FromRgb(byte r, byte g, byte b)
		{
			return Color.FromArgb(byte.MaxValue, r, g, b);
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000A6300 File Offset: 0x000A4900
		public override int GetHashCode()
		{
			return this.scRgbColor.GetHashCode();
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x000A6314 File Offset: 0x000A4914
		public override string ToString()
		{
			string format = this.isFromScRgb ? "R" : null;
			return this.ConvertToString(format, null);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000A633C File Offset: 0x000A493C
		public string ToString(IFormatProvider provider)
		{
			string format = this.isFromScRgb ? "R" : null;
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x000A6362 File Offset: 0x000A4962
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x000A636C File Offset: 0x000A496C
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.context == null)
			{
				if (format == null)
				{
					stringBuilder.AppendFormat(provider, "#{0:X2}", this.sRgbColor.a);
					stringBuilder.AppendFormat(provider, "{0:X2}", this.sRgbColor.r);
					stringBuilder.AppendFormat(provider, "{0:X2}", this.sRgbColor.g);
					stringBuilder.AppendFormat(provider, "{0:X2}", this.sRgbColor.b);
				}
				else
				{
					char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
					stringBuilder.AppendFormat(provider, string.Concat(new string[]
					{
						"sc#{1:",
						format,
						"}{0} {2:",
						format,
						"}{0} {3:",
						format,
						"}{0} {4:",
						format,
						"}"
					}), new object[]
					{
						numericListSeparator,
						this.scRgbColor.a,
						this.scRgbColor.r,
						this.scRgbColor.g,
						this.scRgbColor.b
					});
				}
			}
			else
			{
				char numericListSeparator2 = TokenizerHelper.GetNumericListSeparator(provider);
				format = "R";
				string components = new Uri(this.context.ProfileUri.GetComponents(UriComponents.SerializationInfoString, UriFormat.SafeUnescaped), this.context.ProfileUri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative).GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
				stringBuilder.AppendFormat(provider, "{0}{1} ", "ContextColor ", components);
				stringBuilder.AppendFormat(provider, "{1:" + format + "}{0}", numericListSeparator2, this.scRgbColor.a);
				for (int i = 0; i < this.nativeColorValue.GetLength(0); i++)
				{
					stringBuilder.AppendFormat(provider, "{0:" + format + "}", this.nativeColorValue[i]);
					if (i < this.nativeColorValue.GetLength(0) - 1)
					{
						stringBuilder.AppendFormat(provider, "{0}", numericListSeparator2);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x000A65B7 File Offset: 0x000A4BB7
		public static bool AreClose(Color color1, Color color2)
		{
			return color1.IsClose(color2);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x000A65C4 File Offset: 0x000A4BC4
		private bool IsClose(Color color)
		{
			bool flag = true;
			if (this.context == null || color.nativeColorValue == null)
			{
				flag = (flag && FloatUtil.AreClose(this.scRgbColor.r, color.scRgbColor.r));
				flag = (flag && FloatUtil.AreClose(this.scRgbColor.g, color.scRgbColor.g));
				flag = (flag && FloatUtil.AreClose(this.scRgbColor.b, color.scRgbColor.b));
			}
			else
			{
				for (int i = 0; i < color.nativeColorValue.GetLength(0); i++)
				{
					flag = (flag && FloatUtil.AreClose(this.nativeColorValue[i], color.nativeColorValue[i]));
				}
			}
			return flag && FloatUtil.AreClose(this.scRgbColor.a, color.scRgbColor.a);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x000A66A4 File Offset: 0x000A4CA4
		public void Clamp()
		{
			this.scRgbColor.r = ((this.scRgbColor.r < 0f) ? 0f : ((this.scRgbColor.r > 1f) ? 1f : this.scRgbColor.r));
			this.scRgbColor.g = ((this.scRgbColor.g < 0f) ? 0f : ((this.scRgbColor.g > 1f) ? 1f : this.scRgbColor.g));
			this.scRgbColor.b = ((this.scRgbColor.b < 0f) ? 0f : ((this.scRgbColor.b > 1f) ? 1f : this.scRgbColor.b));
			this.scRgbColor.a = ((this.scRgbColor.a < 0f) ? 0f : ((this.scRgbColor.a > 1f) ? 1f : this.scRgbColor.a));
			this.sRgbColor.a = (byte)(this.scRgbColor.a * 255f);
			this.sRgbColor.r = Color.ScRgbTosRgb(this.scRgbColor.r);
			this.sRgbColor.g = Color.ScRgbTosRgb(this.scRgbColor.g);
			this.sRgbColor.b = Color.ScRgbTosRgb(this.scRgbColor.b);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000A683F File Offset: 0x000A4E3F
		public float[] GetNativeColorValues()
		{
			if (this.context != null)
			{
				return (float[])this.nativeColorValue.Clone();
			}
			throw new InvalidOperationException(SR.Get("Color_NullColorContext", null));
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x000A6870 File Offset: 0x000A4E70
		public static Color operator +(Color color1, Color color2)
		{
			if (color1.context == null && color2.context == null)
			{
				return Color.FromScRgb(color1.scRgbColor.a + color2.scRgbColor.a, color1.scRgbColor.r + color2.scRgbColor.r, color1.scRgbColor.g + color2.scRgbColor.g, color1.scRgbColor.b + color2.scRgbColor.b);
			}
			if (color1.context == color2.context)
			{
				Color color3 = default(Color);
				color3.context = color1.context;
				color3.nativeColorValue = new float[color3.context.NumChannels];
				for (int i = 0; i < color3.nativeColorValue.GetLength(0); i++)
				{
					color3.nativeColorValue[i] = color1.nativeColorValue[i] + color2.nativeColorValue[i];
				}
				Color color4 = Color.FromRgb(0, 0, 0);
				color4.context = new ColorContext(PixelFormats.Bgra32);
				ColorTransform colorTransform = new ColorTransform(color3.context, color4.context);
				float[] array = new float[3];
				colorTransform.Translate(color3.nativeColorValue, array);
				if (array[0] < 0f)
				{
					color3.sRgbColor.r = 0;
				}
				else if (array[0] > 1f)
				{
					color3.sRgbColor.r = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.r = (byte)(array[0] * 255f + 0.5f);
				}
				if (array[1] < 0f)
				{
					color3.sRgbColor.g = 0;
				}
				else if (array[1] > 1f)
				{
					color3.sRgbColor.g = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.g = (byte)(array[1] * 255f + 0.5f);
				}
				if (array[2] < 0f)
				{
					color3.sRgbColor.b = 0;
				}
				else if (array[2] > 1f)
				{
					color3.sRgbColor.b = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.b = (byte)(array[2] * 255f + 0.5f);
				}
				color3.scRgbColor.r = Color.sRgbToScRgb(color3.sRgbColor.r);
				color3.scRgbColor.g = Color.sRgbToScRgb(color3.sRgbColor.g);
				color3.scRgbColor.b = Color.sRgbToScRgb(color3.sRgbColor.b);
				color3.scRgbColor.a = color1.scRgbColor.a + color2.scRgbColor.a;
				if (color3.scRgbColor.a < 0f)
				{
					color3.scRgbColor.a = 0f;
					color3.sRgbColor.a = 0;
				}
				else if (color3.scRgbColor.a > 1f)
				{
					color3.scRgbColor.a = 1f;
					color3.sRgbColor.a = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.a = (byte)(color3.scRgbColor.a * 255f + 0.5f);
				}
				return color3;
			}
			throw new ArgumentException(SR.Get("Color_ColorContextTypeMismatch", null));
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x000A6BB6 File Offset: 0x000A51B6
		public static Color Add(Color color1, Color color2)
		{
			return color1 + color2;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x000A6BC0 File Offset: 0x000A51C0
		public static Color operator -(Color color1, Color color2)
		{
			if (color1.context == null && color2.context == null)
			{
				return Color.FromScRgb(color1.scRgbColor.a - color2.scRgbColor.a, color1.scRgbColor.r - color2.scRgbColor.r, color1.scRgbColor.g - color2.scRgbColor.g, color1.scRgbColor.b - color2.scRgbColor.b);
			}
			if (color1.context == null || color2.context == null)
			{
				throw new ArgumentException(SR.Get("Color_ColorContextTypeMismatch", null));
			}
			if (color1.context == color2.context)
			{
				Color color3 = default(Color);
				color3.context = color1.context;
				color3.nativeColorValue = new float[color3.context.NumChannels];
				for (int i = 0; i < color3.nativeColorValue.GetLength(0); i++)
				{
					color3.nativeColorValue[i] = color1.nativeColorValue[i] - color2.nativeColorValue[i];
				}
				Color color4 = Color.FromRgb(0, 0, 0);
				color4.context = new ColorContext(PixelFormats.Bgra32);
				ColorTransform colorTransform = new ColorTransform(color3.context, color4.context);
				float[] array = new float[3];
				colorTransform.Translate(color3.nativeColorValue, array);
				if (array[0] < 0f)
				{
					color3.sRgbColor.r = 0;
				}
				else if (array[0] > 1f)
				{
					color3.sRgbColor.r = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.r = (byte)(array[0] * 255f + 0.5f);
				}
				if (array[1] < 0f)
				{
					color3.sRgbColor.g = 0;
				}
				else if (array[1] > 1f)
				{
					color3.sRgbColor.g = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.g = (byte)(array[1] * 255f + 0.5f);
				}
				if (array[2] < 0f)
				{
					color3.sRgbColor.b = 0;
				}
				else if (array[2] > 1f)
				{
					color3.sRgbColor.b = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.b = (byte)(array[2] * 255f + 0.5f);
				}
				color3.scRgbColor.r = Color.sRgbToScRgb(color3.sRgbColor.r);
				color3.scRgbColor.g = Color.sRgbToScRgb(color3.sRgbColor.g);
				color3.scRgbColor.b = Color.sRgbToScRgb(color3.sRgbColor.b);
				color3.scRgbColor.a = color1.scRgbColor.a - color2.scRgbColor.a;
				if (color3.scRgbColor.a < 0f)
				{
					color3.scRgbColor.a = 0f;
					color3.sRgbColor.a = 0;
				}
				else if (color3.scRgbColor.a > 1f)
				{
					color3.scRgbColor.a = 1f;
					color3.sRgbColor.a = byte.MaxValue;
				}
				else
				{
					color3.sRgbColor.a = (byte)(color3.scRgbColor.a * 255f + 0.5f);
				}
				return color3;
			}
			throw new ArgumentException(SR.Get("Color_ColorContextTypeMismatch", null));
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x000A6F33 File Offset: 0x000A5533
		public static Color Subtract(Color color1, Color color2)
		{
			return color1 - color2;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x000A6F3C File Offset: 0x000A553C
		public static Color operator *(Color color, float coefficient)
		{
			Color color2 = Color.FromScRgb(color.scRgbColor.a * coefficient, color.scRgbColor.r * coefficient, color.scRgbColor.g * coefficient, color.scRgbColor.b * coefficient);
			if (color.context == null)
			{
				return color2;
			}
			color2.context = color.context;
			color2.ComputeNativeValues(color2.context.NumChannels);
			return color2;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x000A6FB3 File Offset: 0x000A55B3
		public static Color Multiply(Color color, float coefficient)
		{
			return color * coefficient;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x000A6FBC File Offset: 0x000A55BC
		public static bool Equals(Color color1, Color color2)
		{
			return color1 == color2;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x000A6FC5 File Offset: 0x000A55C5
		public bool Equals(Color color)
		{
			return this == color;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x000A6FD4 File Offset: 0x000A55D4
		public override bool Equals(object o)
		{
			if (o is Color)
			{
				Color color = (Color)o;
				return this == color;
			}
			return false;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x000A7000 File Offset: 0x000A5600
		public static bool operator ==(Color color1, Color color2)
		{
			if (color1.context == null && color2.context == null)
			{
				return color1.scRgbColor.r == color2.scRgbColor.r && color1.scRgbColor.g == color2.scRgbColor.g && color1.scRgbColor.b == color2.scRgbColor.b && color1.scRgbColor.a == color2.scRgbColor.a;
			}
			if (color1.context == null || color2.context == null)
			{
				return false;
			}
			if (color1.context.ColorSpaceFamily != color2.context.ColorSpaceFamily)
			{
				return false;
			}
			if (color1.nativeColorValue == null && color2.nativeColorValue == null)
			{
				return true;
			}
			if (color1.nativeColorValue == null || color2.nativeColorValue == null)
			{
				return false;
			}
			if (color1.nativeColorValue.GetLength(0) != color2.nativeColorValue.GetLength(0))
			{
				return false;
			}
			for (int i = 0; i < color1.nativeColorValue.GetLength(0); i++)
			{
				if (color1.nativeColorValue[i] != color2.nativeColorValue[i])
				{
					return false;
				}
			}
			return color1.scRgbColor.a == color2.scRgbColor.a;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x000A7154 File Offset: 0x000A5754
		public static bool operator !=(Color color1, Color color2)
		{
			return !(color1 == color2);
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x000A7160 File Offset: 0x000A5760
		public ColorContext ColorContext
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x000A7168 File Offset: 0x000A5768
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x000A7175 File Offset: 0x000A5775
		public byte A
		{
			get
			{
				return this.sRgbColor.a;
			}
			set
			{
				this.scRgbColor.a = (float)value / 255f;
				this.sRgbColor.a = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x000A7196 File Offset: 0x000A5796
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x000A71A4 File Offset: 0x000A57A4
		public byte R
		{
			get
			{
				return this.sRgbColor.r;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.r = Color.sRgbToScRgb(value);
					this.sRgbColor.r = value;
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x000A7209 File Offset: 0x000A5809
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000A7218 File Offset: 0x000A5818
		public byte G
		{
			get
			{
				return this.sRgbColor.g;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.g = Color.sRgbToScRgb(value);
					this.sRgbColor.g = value;
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000A727D File Offset: 0x000A587D
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x000A728C File Offset: 0x000A588C
		public byte B
		{
			get
			{
				return this.sRgbColor.b;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.b = Color.sRgbToScRgb(value);
					this.sRgbColor.b = value;
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x000A72F1 File Offset: 0x000A58F1
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x000A7300 File Offset: 0x000A5900
		public float ScA
		{
			get
			{
				return this.scRgbColor.a;
			}
			set
			{
				this.scRgbColor.a = value;
				if (value < 0f)
				{
					this.sRgbColor.a = 0;
					return;
				}
				if (value > 1f)
				{
					this.sRgbColor.a = byte.MaxValue;
					return;
				}
				this.sRgbColor.a = (byte)(value * 255f);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x000A735A File Offset: 0x000A595A
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x000A7368 File Offset: 0x000A5968
		public float ScR
		{
			get
			{
				return this.scRgbColor.r;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.r = value;
					this.sRgbColor.r = Color.ScRgbTosRgb(value);
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x000A73CD File Offset: 0x000A59CD
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x000A73DC File Offset: 0x000A59DC
		public float ScG
		{
			get
			{
				return this.scRgbColor.g;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.g = value;
					this.sRgbColor.g = Color.ScRgbTosRgb(value);
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000A7441 File Offset: 0x000A5A41
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x000A7450 File Offset: 0x000A5A50
		public float ScB
		{
			get
			{
				return this.scRgbColor.b;
			}
			set
			{
				if (this.context == null || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.Srgb || this.context.ColorSpaceFamily == ColorContext.StandardColorSpace.ScRgb)
				{
					this.scRgbColor.b = value;
					this.sRgbColor.b = Color.ScRgbTosRgb(value);
					return;
				}
				throw new InvalidOperationException(SR.Get("Color_ColorContextNotsRGB_or_scRGB", null));
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x000A74B8 File Offset: 0x000A5AB8
		private static float sRgbToScRgb(byte bval)
		{
			float num = (float)bval / 255f;
			if ((double)num <= 0.0)
			{
				return 0f;
			}
			if ((double)num <= 0.04045)
			{
				return num / 12.92f;
			}
			if (num < 1f)
			{
				return (float)Math.Pow(((double)num + 0.055) / 1.055, 2.4);
			}
			return 1f;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x000A752C File Offset: 0x000A5B2C
		private static byte ScRgbTosRgb(float val)
		{
			if ((double)val <= 0.0)
			{
				return 0;
			}
			if ((double)val <= 0.0031308)
			{
				return (byte)(255f * val * 12.92f + 0.5f);
			}
			if ((double)val < 1.0)
			{
				return (byte)(255f * (1.055f * (float)Math.Pow((double)val, 0.4166666666666667) - 0.055f) + 0.5f);
			}
			return byte.MaxValue;
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x000A75A8 File Offset: 0x000A5BA8
		private void ComputeScRgbValues()
		{
			if (this.context != null)
			{
				Color color = Color.FromRgb(0, 0, 0);
				color.context = new ColorContext(PixelFormats.Bgra32);
				ColorTransform colorTransform = new ColorTransform(this.context, color.context);
				float[] array = new float[3];
				colorTransform.Translate(this.nativeColorValue, array);
				this.scRgbColor.r = Color.sRgbToScRgb((byte)(255f * array[0] + 0.5f));
				this.scRgbColor.g = Color.sRgbToScRgb((byte)(255f * array[1] + 0.5f));
				this.scRgbColor.b = Color.sRgbToScRgb((byte)(255f * array[2] + 0.5f));
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x000A7664 File Offset: 0x000A5C64
		private void ComputeNativeValues(int numChannels)
		{
			this.nativeColorValue = new float[numChannels];
			if (this.nativeColorValue.GetLength(0) > 0)
			{
				float[] srcValue = new float[]
				{
					(float)this.sRgbColor.r / 255f,
					(float)this.sRgbColor.g / 255f,
					(float)this.sRgbColor.b / 255f
				};
				new ColorTransform(this.context, new ColorContext(PixelFormats.Bgra32)).Translate(srcValue, this.nativeColorValue);
			}
		}

		// Token: 0x04000A4F RID: 2639
		[MarshalAs(UnmanagedType.Interface)]
		private ColorContext context;

		// Token: 0x04000A50 RID: 2640
		private Color.MILColorF scRgbColor;

		// Token: 0x04000A51 RID: 2641
		private Color.MILColor sRgbColor;

		// Token: 0x04000A52 RID: 2642
		private float[] nativeColorValue;

		// Token: 0x04000A53 RID: 2643
		private bool isFromScRgb;

		// Token: 0x04000A54 RID: 2644
		private const string c_scRgbFormat = "R";

		// Token: 0x02000607 RID: 1543
		private struct MILColorF
		{
			// Token: 0x06003D3F RID: 15679 RVA: 0x00158753 File Offset: 0x00156D53
			public override int GetHashCode()
			{
				return this.a.GetHashCode() ^ this.r.GetHashCode() ^ this.g.GetHashCode() ^ this.b.GetHashCode();
			}

			// Token: 0x06003D40 RID: 15680 RVA: 0x00158784 File Offset: 0x00156D84
			public override bool Equals(object obj)
			{
				return base.Equals(obj);
			}

			// Token: 0x040027CC RID: 10188
			public float a;

			// Token: 0x040027CD RID: 10189
			public float r;

			// Token: 0x040027CE RID: 10190
			public float g;

			// Token: 0x040027CF RID: 10191
			public float b;
		}

		// Token: 0x02000608 RID: 1544
		private struct MILColor
		{
			// Token: 0x040027D0 RID: 10192
			public byte a;

			// Token: 0x040027D1 RID: 10193
			public byte r;

			// Token: 0x040027D2 RID: 10194
			public byte g;

			// Token: 0x040027D3 RID: 10195
			public byte b;
		}
	}
}
