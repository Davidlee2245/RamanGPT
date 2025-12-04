using System;
using System.ComponentModel;
using System.Windows.Converters;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200015B RID: 347
	[TypeConverter(typeof(Int32RectConverter))]
	[ValueSerializer(typeof(Int32RectValueSerializer))]
	[Serializable]
	public struct Int32Rect : IFormattable
	{
		// Token: 0x06000CEA RID: 3306 RVA: 0x0005092C File Offset: 0x0004EF2C
		public static bool operator ==(Int32Rect int32Rect1, Int32Rect int32Rect2)
		{
			return int32Rect1.X == int32Rect2.X && int32Rect1.Y == int32Rect2.Y && int32Rect1.Width == int32Rect2.Width && int32Rect1.Height == int32Rect2.Height;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0005097B File Offset: 0x0004EF7B
		public static bool operator !=(Int32Rect int32Rect1, Int32Rect int32Rect2)
		{
			return !(int32Rect1 == int32Rect2);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00050988 File Offset: 0x0004EF88
		public static bool Equals(Int32Rect int32Rect1, Int32Rect int32Rect2)
		{
			if (int32Rect1.IsEmpty)
			{
				return int32Rect2.IsEmpty;
			}
			return int32Rect1.X.Equals(int32Rect2.X) && int32Rect1.Y.Equals(int32Rect2.Y) && int32Rect1.Width.Equals(int32Rect2.Width) && int32Rect1.Height.Equals(int32Rect2.Height);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00050A08 File Offset: 0x0004F008
		public override bool Equals(object o)
		{
			if (o == null || !(o is Int32Rect))
			{
				return false;
			}
			Int32Rect int32Rect = (Int32Rect)o;
			return Int32Rect.Equals(this, int32Rect);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00050A35 File Offset: 0x0004F035
		public bool Equals(Int32Rect value)
		{
			return Int32Rect.Equals(this, value);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00050A44 File Offset: 0x0004F044
		public override int GetHashCode()
		{
			if (this.IsEmpty)
			{
				return 0;
			}
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Width.GetHashCode() ^ this.Height.GetHashCode();
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00050A98 File Offset: 0x0004F098
		public static Int32Rect Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Int32Rect empty;
			if (text == "Empty")
			{
				empty = Int32Rect.Empty;
			}
			else
			{
				empty = new Int32Rect(Convert.ToInt32(text, invariantEnglishUS), Convert.ToInt32(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToInt32(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToInt32(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return empty;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x00050B08 File Offset: 0x0004F108
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x00050B10 File Offset: 0x0004F110
		public int X
		{
			get
			{
				return this._x;
			}
			set
			{
				this._x = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00050B19 File Offset: 0x0004F119
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x00050B21 File Offset: 0x0004F121
		public int Y
		{
			get
			{
				return this._y;
			}
			set
			{
				this._y = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00050B2A File Offset: 0x0004F12A
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x00050B32 File Offset: 0x0004F132
		public int Width
		{
			get
			{
				return this._width;
			}
			set
			{
				this._width = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00050B3B File Offset: 0x0004F13B
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x00050B43 File Offset: 0x0004F143
		public int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00050B4C File Offset: 0x0004F14C
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00050B56 File Offset: 0x0004F156
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00050B60 File Offset: 0x0004F160
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00050B6C File Offset: 0x0004F16C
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
				"}{0}{3:",
				format,
				"}{0}{4:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._width,
				this._height
			});
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00050C1F File Offset: 0x0004F21F
		public Int32Rect(int x, int y, int width, int height)
		{
			this._x = x;
			this._y = y;
			this._width = width;
			this._height = height;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00050C3E File Offset: 0x0004F23E
		public static Int32Rect Empty
		{
			get
			{
				return Int32Rect.s_empty;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00050C45 File Offset: 0x0004F245
		public bool IsEmpty
		{
			get
			{
				return this._x == 0 && this._y == 0 && this._width == 0 && this._height == 0;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00050C6A File Offset: 0x0004F26A
		public bool HasArea
		{
			get
			{
				return this._width > 0 && this._height > 0;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00050C80 File Offset: 0x0004F280
		internal void ValidateForDirtyRect(string paramName, int width, int height)
		{
			if (this._x < 0)
			{
				throw new ArgumentOutOfRangeException(paramName, SR.Get("ParameterCannotBeNegative"));
			}
			if (this._y < 0)
			{
				throw new ArgumentOutOfRangeException(paramName, SR.Get("ParameterCannotBeNegative"));
			}
			if (this._width < 0 || this._width > width)
			{
				throw new ArgumentOutOfRangeException(paramName, SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					width
				}));
			}
			if (this._height < 0 || this._height > height)
			{
				throw new ArgumentOutOfRangeException(paramName, SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					height
				}));
			}
		}

		// Token: 0x040011E5 RID: 4581
		internal int _x;

		// Token: 0x040011E6 RID: 4582
		internal int _y;

		// Token: 0x040011E7 RID: 4583
		internal int _width;

		// Token: 0x040011E8 RID: 4584
		internal int _height;

		// Token: 0x040011E9 RID: 4585
		private static readonly Int32Rect s_empty = new Int32Rect(0, 0, 0, 0);
	}
}
