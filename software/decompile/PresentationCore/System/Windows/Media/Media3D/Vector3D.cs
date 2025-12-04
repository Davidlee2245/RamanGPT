using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001D5 RID: 469
	[TypeConverter(typeof(Vector3DConverter))]
	[ValueSerializer(typeof(Vector3DValueSerializer))]
	[Serializable]
	public struct Vector3D : IFormattable
	{
		// Token: 0x0600171D RID: 5917 RVA: 0x000C85BD File Offset: 0x000C6BBD
		public Vector3D(double x, double y, double z)
		{
			this._x = x;
			this._y = y;
			this._z = z;
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x000C85D4 File Offset: 0x000C6BD4
		public double Length
		{
			get
			{
				return Math.Sqrt(this._x * this._x + this._y * this._y + this._z * this._z);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x000C8604 File Offset: 0x000C6C04
		public double LengthSquared
		{
			get
			{
				return this._x * this._x + this._y * this._y + this._z * this._z;
			}
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000C8630 File Offset: 0x000C6C30
		public void Normalize()
		{
			double num = Math.Abs(this._x);
			double num2 = Math.Abs(this._y);
			double num3 = Math.Abs(this._z);
			if (num2 > num)
			{
				num = num2;
			}
			if (num3 > num)
			{
				num = num3;
			}
			this._x /= num;
			this._y /= num;
			this._z /= num;
			double scalar = Math.Sqrt(this._x * this._x + this._y * this._y + this._z * this._z);
			this /= scalar;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x000C86D8 File Offset: 0x000C6CD8
		public static double AngleBetween(Vector3D vector1, Vector3D vector2)
		{
			vector1.Normalize();
			vector2.Normalize();
			double radians;
			if (Vector3D.DotProduct(vector1, vector2) < 0.0)
			{
				radians = 3.141592653589793 - 2.0 * Math.Asin((-vector1 - vector2).Length / 2.0);
			}
			else
			{
				radians = 2.0 * Math.Asin((vector1 - vector2).Length / 2.0);
			}
			return M3DUtil.RadiansToDegrees(radians);
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x000C876E File Offset: 0x000C6D6E
		public static Vector3D operator -(Vector3D vector)
		{
			return new Vector3D(-vector._x, -vector._y, -vector._z);
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x000C878A File Offset: 0x000C6D8A
		public void Negate()
		{
			this._x = -this._x;
			this._y = -this._y;
			this._z = -this._z;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x000C87B3 File Offset: 0x000C6DB3
		public static Vector3D operator +(Vector3D vector1, Vector3D vector2)
		{
			return new Vector3D(vector1._x + vector2._x, vector1._y + vector2._y, vector1._z + vector2._z);
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x000C87B3 File Offset: 0x000C6DB3
		public static Vector3D Add(Vector3D vector1, Vector3D vector2)
		{
			return new Vector3D(vector1._x + vector2._x, vector1._y + vector2._y, vector1._z + vector2._z);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x000C87E1 File Offset: 0x000C6DE1
		public static Vector3D operator -(Vector3D vector1, Vector3D vector2)
		{
			return new Vector3D(vector1._x - vector2._x, vector1._y - vector2._y, vector1._z - vector2._z);
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000C87E1 File Offset: 0x000C6DE1
		public static Vector3D Subtract(Vector3D vector1, Vector3D vector2)
		{
			return new Vector3D(vector1._x - vector2._x, vector1._y - vector2._y, vector1._z - vector2._z);
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x000C880F File Offset: 0x000C6E0F
		public static Point3D operator +(Vector3D vector, Point3D point)
		{
			return new Point3D(vector._x + point._x, vector._y + point._y, vector._z + point._z);
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x000C880F File Offset: 0x000C6E0F
		public static Point3D Add(Vector3D vector, Point3D point)
		{
			return new Point3D(vector._x + point._x, vector._y + point._y, vector._z + point._z);
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x000C883D File Offset: 0x000C6E3D
		public static Point3D operator -(Vector3D vector, Point3D point)
		{
			return new Point3D(vector._x - point._x, vector._y - point._y, vector._z - point._z);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x000C883D File Offset: 0x000C6E3D
		public static Point3D Subtract(Vector3D vector, Point3D point)
		{
			return new Point3D(vector._x - point._x, vector._y - point._y, vector._z - point._z);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000C886B File Offset: 0x000C6E6B
		public static Vector3D operator *(Vector3D vector, double scalar)
		{
			return new Vector3D(vector._x * scalar, vector._y * scalar, vector._z * scalar);
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x000C886B File Offset: 0x000C6E6B
		public static Vector3D Multiply(Vector3D vector, double scalar)
		{
			return new Vector3D(vector._x * scalar, vector._y * scalar, vector._z * scalar);
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000C888A File Offset: 0x000C6E8A
		public static Vector3D operator *(double scalar, Vector3D vector)
		{
			return new Vector3D(vector._x * scalar, vector._y * scalar, vector._z * scalar);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x000C888A File Offset: 0x000C6E8A
		public static Vector3D Multiply(double scalar, Vector3D vector)
		{
			return new Vector3D(vector._x * scalar, vector._y * scalar, vector._z * scalar);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000C88A9 File Offset: 0x000C6EA9
		public static Vector3D operator /(Vector3D vector, double scalar)
		{
			return vector * (1.0 / scalar);
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x000C88A9 File Offset: 0x000C6EA9
		public static Vector3D Divide(Vector3D vector, double scalar)
		{
			return vector * (1.0 / scalar);
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x000C88BC File Offset: 0x000C6EBC
		public static Vector3D operator *(Vector3D vector, Matrix3D matrix)
		{
			return matrix.Transform(vector);
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x000C88BC File Offset: 0x000C6EBC
		public static Vector3D Multiply(Vector3D vector, Matrix3D matrix)
		{
			return matrix.Transform(vector);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000C88C6 File Offset: 0x000C6EC6
		public static double DotProduct(Vector3D vector1, Vector3D vector2)
		{
			return Vector3D.DotProduct(ref vector1, ref vector2);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000C88D1 File Offset: 0x000C6ED1
		internal static double DotProduct(ref Vector3D vector1, ref Vector3D vector2)
		{
			return vector1._x * vector2._x + vector1._y * vector2._y + vector1._z * vector2._z;
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000C88FC File Offset: 0x000C6EFC
		public static Vector3D CrossProduct(Vector3D vector1, Vector3D vector2)
		{
			Vector3D result;
			Vector3D.CrossProduct(ref vector1, ref vector2, out result);
			return result;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x000C8918 File Offset: 0x000C6F18
		internal static void CrossProduct(ref Vector3D vector1, ref Vector3D vector2, out Vector3D result)
		{
			result._x = vector1._y * vector2._z - vector1._z * vector2._y;
			result._y = vector1._z * vector2._x - vector1._x * vector2._z;
			result._z = vector1._x * vector2._y - vector1._y * vector2._x;
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x000C8988 File Offset: 0x000C6F88
		public static explicit operator Point3D(Vector3D vector)
		{
			return new Point3D(vector._x, vector._y, vector._z);
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x000C89A1 File Offset: 0x000C6FA1
		public static explicit operator Size3D(Vector3D vector)
		{
			return new Size3D(Math.Abs(vector._x), Math.Abs(vector._y), Math.Abs(vector._z));
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x000C89C9 File Offset: 0x000C6FC9
		public static bool operator ==(Vector3D vector1, Vector3D vector2)
		{
			return vector1.X == vector2.X && vector1.Y == vector2.Y && vector1.Z == vector2.Z;
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x000C89FD File Offset: 0x000C6FFD
		public static bool operator !=(Vector3D vector1, Vector3D vector2)
		{
			return !(vector1 == vector2);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x000C8A0C File Offset: 0x000C700C
		public static bool Equals(Vector3D vector1, Vector3D vector2)
		{
			return vector1.X.Equals(vector2.X) && vector1.Y.Equals(vector2.Y) && vector1.Z.Equals(vector2.Z);
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x000C8A64 File Offset: 0x000C7064
		public override bool Equals(object o)
		{
			if (o == null || !(o is Vector3D))
			{
				return false;
			}
			Vector3D vector = (Vector3D)o;
			return Vector3D.Equals(this, vector);
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x000C8A91 File Offset: 0x000C7091
		public bool Equals(Vector3D value)
		{
			return Vector3D.Equals(this, value);
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x000C8AA0 File Offset: 0x000C70A0
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode();
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x000C8ADC File Offset: 0x000C70DC
		public static Vector3D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string value = tokenizerHelper.NextTokenRequired();
			Vector3D result = new Vector3D(Convert.ToDouble(value, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			tokenizerHelper.LastTokenRequired();
			return result;
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x000C8B28 File Offset: 0x000C7128
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x000C8B30 File Offset: 0x000C7130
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001743 RID: 5955 RVA: 0x000C8B39 File Offset: 0x000C7139
		// (set) Token: 0x06001744 RID: 5956 RVA: 0x000C8B41 File Offset: 0x000C7141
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x000C8B4A File Offset: 0x000C714A
		// (set) Token: 0x06001746 RID: 5958 RVA: 0x000C8B52 File Offset: 0x000C7152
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

		// Token: 0x06001747 RID: 5959 RVA: 0x000C8B5B File Offset: 0x000C715B
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x000C8B65 File Offset: 0x000C7165
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x000C8B6F File Offset: 0x000C716F
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x000C8B7C File Offset: 0x000C717C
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

		// Token: 0x04000E53 RID: 3667
		internal double _x;

		// Token: 0x04000E54 RID: 3668
		internal double _y;

		// Token: 0x04000E55 RID: 3669
		internal double _z;
	}
}
