using System;
using System.ComponentModel;
using System.Windows.Converters;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal;

namespace System.Windows
{
	// Token: 0x02000163 RID: 355
	[ValueSerializer(typeof(VectorValueSerializer))]
	[TypeConverter(typeof(VectorConverter))]
	[Serializable]
	public struct Vector : IFormattable
	{
		// Token: 0x06000D86 RID: 3462 RVA: 0x000521BA File Offset: 0x000507BA
		public static bool operator ==(Vector vector1, Vector vector2)
		{
			return vector1.X == vector2.X && vector1.Y == vector2.Y;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000521DE File Offset: 0x000507DE
		public static bool operator !=(Vector vector1, Vector vector2)
		{
			return !(vector1 == vector2);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000521EC File Offset: 0x000507EC
		public static bool Equals(Vector vector1, Vector vector2)
		{
			return vector1.X.Equals(vector2.X) && vector1.Y.Equals(vector2.Y);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0005222C File Offset: 0x0005082C
		public override bool Equals(object o)
		{
			if (o == null || !(o is Vector))
			{
				return false;
			}
			Vector vector = (Vector)o;
			return Vector.Equals(this, vector);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00052259 File Offset: 0x00050859
		public bool Equals(Vector value)
		{
			return Vector.Equals(this, value);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00052268 File Offset: 0x00050868
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode();
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00052294 File Offset: 0x00050894
		public static Vector Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string value = tokenizerHelper.NextTokenRequired();
			Vector result = new Vector(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			tokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000522D4 File Offset: 0x000508D4
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x000522DC File Offset: 0x000508DC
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x000522E5 File Offset: 0x000508E5
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x000522ED File Offset: 0x000508ED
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

		// Token: 0x06000D91 RID: 3473 RVA: 0x000522F6 File Offset: 0x000508F6
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00052300 File Offset: 0x00050900
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0005230A File Offset: 0x0005090A
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x00052314 File Offset: 0x00050914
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

		// Token: 0x06000D95 RID: 3477 RVA: 0x00052375 File Offset: 0x00050975
		public Vector(double x, double y)
		{
			this._x = x;
			this._y = y;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00052385 File Offset: 0x00050985
		public double Length
		{
			get
			{
				return Math.Sqrt(this._x * this._x + this._y * this._y);
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000523A7 File Offset: 0x000509A7
		public double LengthSquared
		{
			get
			{
				return this._x * this._x + this._y * this._y;
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x000523C4 File Offset: 0x000509C4
		public void Normalize()
		{
			this /= Math.Max(Math.Abs(this._x), Math.Abs(this._y));
			this /= this.Length;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00052414 File Offset: 0x00050A14
		public static double CrossProduct(Vector vector1, Vector vector2)
		{
			return vector1._x * vector2._y - vector1._y * vector2._x;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00052434 File Offset: 0x00050A34
		public static double AngleBetween(Vector vector1, Vector vector2)
		{
			double y = vector1._x * vector2._y - vector2._x * vector1._y;
			double x = vector1._x * vector2._x + vector1._y * vector2._y;
			return Math.Atan2(y, x) * 57.29577951308232;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00052488 File Offset: 0x00050A88
		public static Vector operator -(Vector vector)
		{
			return new Vector(-vector._x, -vector._y);
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0005249D File Offset: 0x00050A9D
		public void Negate()
		{
			this._x = -this._x;
			this._y = -this._y;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x000524B9 File Offset: 0x00050AB9
		public static Vector operator +(Vector vector1, Vector vector2)
		{
			return new Vector(vector1._x + vector2._x, vector1._y + vector2._y);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x000524B9 File Offset: 0x00050AB9
		public static Vector Add(Vector vector1, Vector vector2)
		{
			return new Vector(vector1._x + vector2._x, vector1._y + vector2._y);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x000524DA File Offset: 0x00050ADA
		public static Vector operator -(Vector vector1, Vector vector2)
		{
			return new Vector(vector1._x - vector2._x, vector1._y - vector2._y);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x000524DA File Offset: 0x00050ADA
		public static Vector Subtract(Vector vector1, Vector vector2)
		{
			return new Vector(vector1._x - vector2._x, vector1._y - vector2._y);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x000524FB File Offset: 0x00050AFB
		public static Point operator +(Vector vector, Point point)
		{
			return new Point(point._x + vector._x, point._y + vector._y);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000524FB File Offset: 0x00050AFB
		public static Point Add(Vector vector, Point point)
		{
			return new Point(point._x + vector._x, point._y + vector._y);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0005251C File Offset: 0x00050B1C
		public static Vector operator *(Vector vector, double scalar)
		{
			return new Vector(vector._x * scalar, vector._y * scalar);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0005251C File Offset: 0x00050B1C
		public static Vector Multiply(Vector vector, double scalar)
		{
			return new Vector(vector._x * scalar, vector._y * scalar);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00052533 File Offset: 0x00050B33
		public static Vector operator *(double scalar, Vector vector)
		{
			return new Vector(vector._x * scalar, vector._y * scalar);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00052533 File Offset: 0x00050B33
		public static Vector Multiply(double scalar, Vector vector)
		{
			return new Vector(vector._x * scalar, vector._y * scalar);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0005254A File Offset: 0x00050B4A
		public static Vector operator /(Vector vector, double scalar)
		{
			return vector * (1.0 / scalar);
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0005254A File Offset: 0x00050B4A
		public static Vector Divide(Vector vector, double scalar)
		{
			return vector * (1.0 / scalar);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0005255D File Offset: 0x00050B5D
		public static Vector operator *(Vector vector, Matrix matrix)
		{
			return matrix.Transform(vector);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0005255D File Offset: 0x00050B5D
		public static Vector Multiply(Vector vector, Matrix matrix)
		{
			return matrix.Transform(vector);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00052567 File Offset: 0x00050B67
		public static double operator *(Vector vector1, Vector vector2)
		{
			return vector1._x * vector2._x + vector1._y * vector2._y;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00052567 File Offset: 0x00050B67
		public static double Multiply(Vector vector1, Vector vector2)
		{
			return vector1._x * vector2._x + vector1._y * vector2._y;
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00052414 File Offset: 0x00050A14
		public static double Determinant(Vector vector1, Vector vector2)
		{
			return vector1._x * vector2._y - vector1._y * vector2._x;
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00052584 File Offset: 0x00050B84
		public static explicit operator Size(Vector vector)
		{
			return new Size(Math.Abs(vector._x), Math.Abs(vector._y));
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000525A1 File Offset: 0x00050BA1
		public static explicit operator Point(Vector vector)
		{
			return new Point(vector._x, vector._y);
		}

		// Token: 0x040011F4 RID: 4596
		internal double _x;

		// Token: 0x040011F5 RID: 4597
		internal double _y;
	}
}
