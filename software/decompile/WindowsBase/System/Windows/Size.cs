using System;
using System.ComponentModel;
using System.Windows.Converters;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000161 RID: 353
	[TypeConverter(typeof(SizeConverter))]
	[ValueSerializer(typeof(SizeValueSerializer))]
	[Serializable]
	public struct Size : IFormattable
	{
		// Token: 0x06000D6B RID: 3435 RVA: 0x00051E12 File Offset: 0x00050412
		public static bool operator ==(Size size1, Size size2)
		{
			return size1.Width == size2.Width && size1.Height == size2.Height;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00051E36 File Offset: 0x00050436
		public static bool operator !=(Size size1, Size size2)
		{
			return !(size1 == size2);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00051E44 File Offset: 0x00050444
		public static bool Equals(Size size1, Size size2)
		{
			if (size1.IsEmpty)
			{
				return size2.IsEmpty;
			}
			return size1.Width.Equals(size2.Width) && size1.Height.Equals(size2.Height);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00051E94 File Offset: 0x00050494
		public override bool Equals(object o)
		{
			if (o == null || !(o is Size))
			{
				return false;
			}
			Size size = (Size)o;
			return Size.Equals(this, size);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00051EC1 File Offset: 0x000504C1
		public bool Equals(Size value)
		{
			return Size.Equals(this, value);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00051ED0 File Offset: 0x000504D0
		public override int GetHashCode()
		{
			if (this.IsEmpty)
			{
				return 0;
			}
			return this.Width.GetHashCode() ^ this.Height.GetHashCode();
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00051F04 File Offset: 0x00050504
		public static Size Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Size empty;
			if (text == "Empty")
			{
				empty = Size.Empty;
			}
			else
			{
				empty = new Size(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return empty;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00051F5C File Offset: 0x0005055C
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00051F66 File Offset: 0x00050566
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00051F70 File Offset: 0x00050570
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00051F7C File Offset: 0x0005057C
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.IsEmpty)
			{
				return "Empty";
			}
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			}), numericListSeparator, this._width, this._height);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00051FEB File Offset: 0x000505EB
		public Size(double width, double height)
		{
			if (width < 0.0 || height < 0.0)
			{
				throw new ArgumentException(SR.Get("Size_WidthAndHeightCannotBeNegative"));
			}
			this._width = width;
			this._height = height;
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00052023 File Offset: 0x00050623
		public static Size Empty
		{
			get
			{
				return Size.s_empty;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0005202A File Offset: 0x0005062A
		public bool IsEmpty
		{
			get
			{
				return this._width < 0.0;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0005203D File Offset: 0x0005063D
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x00052045 File Offset: 0x00050645
		public double Width
		{
			get
			{
				return this._width;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Size_CannotModifyEmptySize"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size_WidthCannotBeNegative"));
				}
				this._width = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00052082 File Offset: 0x00050682
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0005208A File Offset: 0x0005068A
		public double Height
		{
			get
			{
				return this._height;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Size_CannotModifyEmptySize"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size_HeightCannotBeNegative"));
				}
				this._height = value;
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x000520C7 File Offset: 0x000506C7
		public static explicit operator Vector(Size size)
		{
			return new Vector(size._width, size._height);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x000520DA File Offset: 0x000506DA
		public static explicit operator Point(Size size)
		{
			return new Point(size._width, size._height);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x000520F0 File Offset: 0x000506F0
		private static Size CreateEmptySize()
		{
			return new Size
			{
				_width = double.NegativeInfinity,
				_height = double.NegativeInfinity
			};
		}

		// Token: 0x040011F1 RID: 4593
		internal double _width;

		// Token: 0x040011F2 RID: 4594
		internal double _height;

		// Token: 0x040011F3 RID: 4595
		private static readonly Size s_empty = Size.CreateEmptySize();
	}
}
