using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001DB RID: 475
	[ValueSerializer(typeof(Point4DValueSerializer))]
	[TypeConverter(typeof(Point4DConverter))]
	[Serializable]
	public struct Point4D : IFormattable
	{
		// Token: 0x0600177A RID: 6010 RVA: 0x000C9A6E File Offset: 0x000C806E
		public Point4D(double x, double y, double z, double w)
		{
			this._x = x;
			this._y = y;
			this._z = z;
			this._w = w;
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x000C9A8D File Offset: 0x000C808D
		public void Offset(double deltaX, double deltaY, double deltaZ, double deltaW)
		{
			this._x += deltaX;
			this._y += deltaY;
			this._z += deltaZ;
			this._w += deltaW;
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x000C9AC8 File Offset: 0x000C80C8
		public static Point4D operator +(Point4D point1, Point4D point2)
		{
			return new Point4D(point1._x + point2._x, point1._y + point2._y, point1._z + point2._z, point1._w + point2._w);
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x000C9AC8 File Offset: 0x000C80C8
		public static Point4D Add(Point4D point1, Point4D point2)
		{
			return new Point4D(point1._x + point2._x, point1._y + point2._y, point1._z + point2._z, point1._w + point2._w);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x000C9B03 File Offset: 0x000C8103
		public static Point4D operator -(Point4D point1, Point4D point2)
		{
			return new Point4D(point1._x - point2._x, point1._y - point2._y, point1._z - point2._z, point1._w - point2._w);
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x000C9B03 File Offset: 0x000C8103
		public static Point4D Subtract(Point4D point1, Point4D point2)
		{
			return new Point4D(point1._x - point2._x, point1._y - point2._y, point1._z - point2._z, point1._w - point2._w);
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x000C9B3E File Offset: 0x000C813E
		public static Point4D operator *(Point4D point, Matrix3D matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x000C9B3E File Offset: 0x000C813E
		public static Point4D Multiply(Point4D point, Matrix3D matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x000C9B48 File Offset: 0x000C8148
		public static bool operator ==(Point4D point1, Point4D point2)
		{
			return point1.X == point2.X && point1.Y == point2.Y && point1.Z == point2.Z && point1.W == point2.W;
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x000C9B97 File Offset: 0x000C8197
		public static bool operator !=(Point4D point1, Point4D point2)
		{
			return !(point1 == point2);
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x000C9BA4 File Offset: 0x000C81A4
		public static bool Equals(Point4D point1, Point4D point2)
		{
			return point1.X.Equals(point2.X) && point1.Y.Equals(point2.Y) && point1.Z.Equals(point2.Z) && point1.W.Equals(point2.W);
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000C9C14 File Offset: 0x000C8214
		public override bool Equals(object o)
		{
			if (o == null || !(o is Point4D))
			{
				return false;
			}
			Point4D point = (Point4D)o;
			return Point4D.Equals(this, point);
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000C9C41 File Offset: 0x000C8241
		public bool Equals(Point4D value)
		{
			return Point4D.Equals(this, value);
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000C9C50 File Offset: 0x000C8250
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x000C9C98 File Offset: 0x000C8298
		public static Point4D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string value = tokenizerHelper.NextTokenRequired();
			Point4D result = new Point4D(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			tokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x000C9CF0 File Offset: 0x000C82F0
		// (set) Token: 0x0600178A RID: 6026 RVA: 0x000C9CF8 File Offset: 0x000C82F8
		public double X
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

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x000C9D01 File Offset: 0x000C8301
		// (set) Token: 0x0600178C RID: 6028 RVA: 0x000C9D09 File Offset: 0x000C8309
		public double Y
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x000C9D12 File Offset: 0x000C8312
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x000C9D1A File Offset: 0x000C831A
		public double Z
		{
			get
			{
				return this._z;
			}
			set
			{
				this._z = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x000C9D23 File Offset: 0x000C8323
		// (set) Token: 0x06001790 RID: 6032 RVA: 0x000C9D2B File Offset: 0x000C832B
		public double W
		{
			get
			{
				return this._w;
			}
			set
			{
				this._w = value;
			}
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000C9D34 File Offset: 0x000C8334
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000C9D3E File Offset: 0x000C833E
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x000C9D48 File Offset: 0x000C8348
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000C9D54 File Offset: 0x000C8354
		internal string ConvertToString(string format, IFormatProvider provider)
		{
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
				this._z,
				this._w
			});
		}

		// Token: 0x04000E64 RID: 3684
		internal double _x;

		// Token: 0x04000E65 RID: 3685
		internal double _y;

		// Token: 0x04000E66 RID: 3686
		internal double _z;

		// Token: 0x04000E67 RID: 3687
		internal double _w;
	}
}
