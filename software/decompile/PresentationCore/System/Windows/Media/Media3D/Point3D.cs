using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001B7 RID: 439
	[TypeConverter(typeof(Point3DConverter))]
	[ValueSerializer(typeof(Point3DValueSerializer))]
	[Serializable]
	public struct Point3D : IFormattable
	{
		// Token: 0x0600146E RID: 5230 RVA: 0x000BDB99 File Offset: 0x000BC199
		public Point3D(double x, double y, double z)
		{
			this._x = x;
			this._y = y;
			this._z = z;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000BDBB0 File Offset: 0x000BC1B0
		public void Offset(double offsetX, double offsetY, double offsetZ)
		{
			this._x += offsetX;
			this._y += offsetY;
			this._z += offsetZ;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x000BDBDC File Offset: 0x000BC1DC
		public static Point3D operator +(Point3D point, Vector3D vector)
		{
			return new Point3D(point._x + vector._x, point._y + vector._y, point._z + vector._z);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000BDBDC File Offset: 0x000BC1DC
		public static Point3D Add(Point3D point, Vector3D vector)
		{
			return new Point3D(point._x + vector._x, point._y + vector._y, point._z + vector._z);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000BDC0A File Offset: 0x000BC20A
		public static Point3D operator -(Point3D point, Vector3D vector)
		{
			return new Point3D(point._x - vector._x, point._y - vector._y, point._z - vector._z);
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000BDC0A File Offset: 0x000BC20A
		public static Point3D Subtract(Point3D point, Vector3D vector)
		{
			return new Point3D(point._x - vector._x, point._y - vector._y, point._z - vector._z);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000BDC38 File Offset: 0x000BC238
		public static Vector3D operator -(Point3D point1, Point3D point2)
		{
			return new Vector3D(point1._x - point2._x, point1._y - point2._y, point1._z - point2._z);
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x000BDC68 File Offset: 0x000BC268
		public static Vector3D Subtract(Point3D point1, Point3D point2)
		{
			Vector3D result = default(Vector3D);
			Point3D.Subtract(ref point1, ref point2, out result);
			return result;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x000BDC89 File Offset: 0x000BC289
		internal static void Subtract(ref Point3D p1, ref Point3D p2, out Vector3D result)
		{
			result._x = p1._x - p2._x;
			result._y = p1._y - p2._y;
			result._z = p1._z - p2._z;
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x000BDCC4 File Offset: 0x000BC2C4
		public static Point3D operator *(Point3D point, Matrix3D matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x000BDCC4 File Offset: 0x000BC2C4
		public static Point3D Multiply(Point3D point, Matrix3D matrix)
		{
			return matrix.Transform(point);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x000BDCCE File Offset: 0x000BC2CE
		public static explicit operator Vector3D(Point3D point)
		{
			return new Vector3D(point._x, point._y, point._z);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000BDCE7 File Offset: 0x000BC2E7
		public static explicit operator Point4D(Point3D point)
		{
			return new Point4D(point._x, point._y, point._z, 1.0);
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x000BDD09 File Offset: 0x000BC309
		public static bool operator ==(Point3D point1, Point3D point2)
		{
			return point1.X == point2.X && point1.Y == point2.Y && point1.Z == point2.Z;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000BDD3D File Offset: 0x000BC33D
		public static bool operator !=(Point3D point1, Point3D point2)
		{
			return !(point1 == point2);
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000BDD4C File Offset: 0x000BC34C
		public static bool Equals(Point3D point1, Point3D point2)
		{
			return point1.X.Equals(point2.X) && point1.Y.Equals(point2.Y) && point1.Z.Equals(point2.Z);
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x000BDDA4 File Offset: 0x000BC3A4
		public override bool Equals(object o)
		{
			if (o == null || !(o is Point3D))
			{
				return false;
			}
			Point3D point = (Point3D)o;
			return Point3D.Equals(this, point);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x000BDDD1 File Offset: 0x000BC3D1
		public bool Equals(Point3D value)
		{
			return Point3D.Equals(this, value);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x000BDDE0 File Offset: 0x000BC3E0
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode();
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x000BDE1C File Offset: 0x000BC41C
		public static Point3D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string value = tokenizerHelper.NextTokenRequired();
			Point3D result = new Point3D(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			tokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x000BDE68 File Offset: 0x000BC468
		// (set) Token: 0x06001483 RID: 5251 RVA: 0x000BDE70 File Offset: 0x000BC470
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

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x000BDE79 File Offset: 0x000BC479
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x000BDE81 File Offset: 0x000BC481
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

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x000BDE8A File Offset: 0x000BC48A
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x000BDE92 File Offset: 0x000BC492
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

		// Token: 0x06001488 RID: 5256 RVA: 0x000BDE9B File Offset: 0x000BC49B
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000BDEA5 File Offset: 0x000BC4A5
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000BDEAF File Offset: 0x000BC4AF
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x000BDEBC File Offset: 0x000BC4BC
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
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._z
			});
		}

		// Token: 0x04000DD6 RID: 3542
		internal double _x;

		// Token: 0x04000DD7 RID: 3543
		internal double _y;

		// Token: 0x04000DD8 RID: 3544
		internal double _z;
	}
}
