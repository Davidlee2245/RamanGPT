using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000728 RID: 1832
	[TypeConverter(typeof(Size3DConverter))]
	[ValueSerializer(typeof(Size3DValueSerializer))]
	[Serializable]
	public struct Size3D : IFormattable
	{
		// Token: 0x060046FD RID: 18173 RVA: 0x00174A98 File Offset: 0x00173098
		public Size3D(double x, double y, double z)
		{
			if (x < 0.0 || y < 0.0 || z < 0.0)
			{
				throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
			}
			this._x = x;
			this._y = y;
			this._z = z;
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x00174AEE File Offset: 0x001730EE
		public static Size3D Empty
		{
			get
			{
				return Size3D.s_empty;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x060046FF RID: 18175 RVA: 0x00174AF5 File Offset: 0x001730F5
		public bool IsEmpty
		{
			get
			{
				return this._x < 0.0;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x00174B08 File Offset: 0x00173108
		// (set) Token: 0x06004701 RID: 18177 RVA: 0x00174B10 File Offset: 0x00173110
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Size3D_CannotModifyEmptySize"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._x = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06004702 RID: 18178 RVA: 0x00174B4D File Offset: 0x0017314D
		// (set) Token: 0x06004703 RID: 18179 RVA: 0x00174B55 File Offset: 0x00173155
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Size3D_CannotModifyEmptySize"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._y = value;
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06004704 RID: 18180 RVA: 0x00174B92 File Offset: 0x00173192
		// (set) Token: 0x06004705 RID: 18181 RVA: 0x00174B9A File Offset: 0x0017319A
		public double Z
		{
			get
			{
				return this._z;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Size3D_CannotModifyEmptySize"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._z = value;
			}
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x00174BD7 File Offset: 0x001731D7
		public static explicit operator Vector3D(Size3D size)
		{
			return new Vector3D(size._x, size._y, size._z);
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x00174BF0 File Offset: 0x001731F0
		public static explicit operator Point3D(Size3D size)
		{
			return new Point3D(size._x, size._y, size._z);
		}

		// Token: 0x06004708 RID: 18184 RVA: 0x00174C0C File Offset: 0x0017320C
		private static Size3D CreateEmptySize3D()
		{
			return new Size3D
			{
				_x = double.NegativeInfinity,
				_y = double.NegativeInfinity,
				_z = double.NegativeInfinity
			};
		}

		// Token: 0x06004709 RID: 18185 RVA: 0x00174C52 File Offset: 0x00173252
		public static bool operator ==(Size3D size1, Size3D size2)
		{
			return size1.X == size2.X && size1.Y == size2.Y && size1.Z == size2.Z;
		}

		// Token: 0x0600470A RID: 18186 RVA: 0x00174C86 File Offset: 0x00173286
		public static bool operator !=(Size3D size1, Size3D size2)
		{
			return !(size1 == size2);
		}

		// Token: 0x0600470B RID: 18187 RVA: 0x00174C94 File Offset: 0x00173294
		public static bool Equals(Size3D size1, Size3D size2)
		{
			if (size1.IsEmpty)
			{
				return size2.IsEmpty;
			}
			return size1.X.Equals(size2.X) && size1.Y.Equals(size2.Y) && size1.Z.Equals(size2.Z);
		}

		// Token: 0x0600470C RID: 18188 RVA: 0x00174CFC File Offset: 0x001732FC
		public override bool Equals(object o)
		{
			if (o == null || !(o is Size3D))
			{
				return false;
			}
			Size3D size = (Size3D)o;
			return Size3D.Equals(this, size);
		}

		// Token: 0x0600470D RID: 18189 RVA: 0x00174D29 File Offset: 0x00173329
		public bool Equals(Size3D value)
		{
			return Size3D.Equals(this, value);
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x00174D38 File Offset: 0x00173338
		public override int GetHashCode()
		{
			if (this.IsEmpty)
			{
				return 0;
			}
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode();
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x00174D7C File Offset: 0x0017337C
		public static Size3D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Size3D empty;
			if (text == "Empty")
			{
				empty = Size3D.Empty;
			}
			else
			{
				empty = new Size3D(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return empty;
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x00174DE0 File Offset: 0x001733E0
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x00174DEA File Offset: 0x001733EA
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x00174DF4 File Offset: 0x001733F4
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x00174E00 File Offset: 0x00173400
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
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._z
			});
		}

		// Token: 0x04002C92 RID: 11410
		private static readonly Size3D s_empty = Size3D.CreateEmptySize3D();

		// Token: 0x04002C93 RID: 11411
		internal double _x;

		// Token: 0x04002C94 RID: 11412
		internal double _y;

		// Token: 0x04002C95 RID: 11413
		internal double _z;
	}
}
