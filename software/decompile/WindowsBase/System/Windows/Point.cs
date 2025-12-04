using System;
using System.ComponentModel;
using System.Windows.Converters;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal;

namespace System.Windows
{
	// Token: 0x0200015D RID: 349
	[ValueSerializer(typeof(PointValueSerializer))]
	[TypeConverter(typeof(PointConverter))]
	[Serializable]
	public struct Point : IFormattable
	{
		// Token: 0x06000D08 RID: 3336 RVA: 0x00050E0A File Offset: 0x0004F40A
		public static bool operator ==(Point point1, Point point2)
		{
			return point1.X == point2.X && point1.Y == point2.Y;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00050E2E File Offset: 0x0004F42E
		public static bool operator !=(Point point1, Point point2)
		{
			return !(point1 == point2);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00050E3C File Offset: 0x0004F43C
		public static bool Equals(Point point1, Point point2)
		{
			return point1.X.Equals(point2.X) && point1.Y.Equals(point2.Y);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00050E7C File Offset: 0x0004F47C
		public override bool Equals(object o)
		{
			if (o == null || !(o is Point))
			{
				return false;
			}
			Point point = (Point)o;
			return Point.Equals(this, point);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00050EA9 File Offset: 0x0004F4A9
		public bool Equals(Point value)
		{
			return Point.Equals(this, value);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00050EB8 File Offset: 0x0004F4B8
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode();
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00050EE4 File Offset: 0x0004F4E4
		public static Point Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string value = tokenizerHelper.NextTokenRequired();
			Point result = new Point(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			tokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x00050F24 File Offset: 0x0004F524
		// (set) Token: 0x06000D10 RID: 3344 RVA: 0x00050F2C File Offset: 0x0004F52C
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00050F35 File Offset: 0x0004F535
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x00050F3D File Offset: 0x0004F53D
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

		// Token: 0x06000D13 RID: 3347 RVA: 0x00050F46 File Offset: 0x0004F546
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00050F50 File Offset: 0x0004F550
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00050F5A File Offset: 0x0004F55A
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00050F64 File Offset: 0x0004F564
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			}), numericListSeparator, this._x, this._y);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00050FC5 File Offset: 0x0004F5C5
		public Point(double x, double y)
		{
			this._x = x;
			this._y = y;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00050FD5 File Offset: 0x0004F5D5
		public void Offset(double offsetX, double offsetY)
		{
			this._x += offsetX;
			this._y += offsetY;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00050FF3 File Offset: 0x0004F5F3
		public static Point operator +(Point point, Vector vector)
		{
			return new Point(point._x + vector._x, point._y + vector._y);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00050FF3 File Offset: 0x0004F5F3
		public static Point Add(Point point, Vector vector)
		{
			return new Point(point._x + vector._x, point._y + vector._y);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00051014 File Offset: 0x0004F614
		public static Point operator -(Point point, Vector vector)
		{
			return new Point(point._x - vector._x, point._y - vector._y);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00051014 File Offset: 0x0004F614
		public static Point Subtract(Point point, Vector vector)
		{
			return new Point(point._x - vector._x, point._y - vector._y);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00051035 File Offset: 0x0004F635
		public static Vector operator -(Point point1, Point point2)
		{
			return new Vector(point1._x - point2._x, point1._y - point2._y);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00051035 File Offset: 0x0004F635
		public static Vector Subtract(Point point1, Point point2)
		{
			return new Vector(point1._x - point2._x, point1._y - point2._y);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00051056 File Offset: 0x0004F656
		public static Point operator *(Point point, Matrix matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00051056 File Offset: 0x0004F656
		public static Point Multiply(Point point, Matrix matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00051060 File Offset: 0x0004F660
		public static explicit operator Size(Point point)
		{
			return new Size(Math.Abs(point._x), Math.Abs(point._y));
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0005107D File Offset: 0x0004F67D
		public static explicit operator Vector(Point point)
		{
			return new Vector(point._x, point._y);
		}

		// Token: 0x040011EA RID: 4586
		internal double _x;

		// Token: 0x040011EB RID: 4587
		internal double _y;
	}
}
