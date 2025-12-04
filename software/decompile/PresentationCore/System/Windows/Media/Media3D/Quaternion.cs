using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000391 RID: 913
	[ValueSerializer(typeof(QuaternionValueSerializer))]
	[TypeConverter(typeof(QuaternionConverter))]
	[Serializable]
	public struct Quaternion : IFormattable
	{
		// Token: 0x060025A6 RID: 9638 RVA: 0x00108459 File Offset: 0x00106A59
		public Quaternion(double x, double y, double z, double w)
		{
			this._x = x;
			this._y = y;
			this._z = z;
			this._w = w;
			this._isNotDistinguishedIdentity = true;
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x00108480 File Offset: 0x00106A80
		public Quaternion(Vector3D axisOfRotation, double angleInDegrees)
		{
			angleInDegrees %= 360.0;
			double num = angleInDegrees * 0.017453292519943295;
			double length = axisOfRotation.Length;
			if (length == 0.0)
			{
				throw new InvalidOperationException(SR.Get("Quaternion_ZeroAxisSpecified"));
			}
			Vector3D vector3D = axisOfRotation / length * Math.Sin(0.5 * num);
			this._x = vector3D.X;
			this._y = vector3D.Y;
			this._z = vector3D.Z;
			this._w = Math.Cos(0.5 * num);
			this._isNotDistinguishedIdentity = true;
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x0010852B File Offset: 0x00106B2B
		public static Quaternion Identity
		{
			get
			{
				return Quaternion.s_identity;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x00108534 File Offset: 0x00106B34
		public Vector3D Axis
		{
			get
			{
				if (this.IsDistinguishedIdentity || (this._x == 0.0 && this._y == 0.0 && this._z == 0.0))
				{
					return new Vector3D(0.0, 1.0, 0.0);
				}
				Vector3D result = new Vector3D(this._x, this._y, this._z);
				result.Normalize();
				return result;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x001085C0 File Offset: 0x00106BC0
		public double Angle
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 0.0;
				}
				double num = Math.Sqrt(this._x * this._x + this._y * this._y + this._z * this._z);
				double x = this._w;
				if (num > 1.7976931348623157E+308)
				{
					double num2 = Math.Max(Math.Abs(this._x), Math.Max(Math.Abs(this._y), Math.Abs(this._z)));
					double num3 = this._x / num2;
					double num4 = this._y / num2;
					double num5 = this._z / num2;
					num = Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5);
					x = this._w / num2;
				}
				return Math.Atan2(num, x) * 114.59155902616465;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x00108694 File Offset: 0x00106C94
		public bool IsNormalized
		{
			get
			{
				return this.IsDistinguishedIdentity || DoubleUtil.IsOne(this._x * this._x + this._y * this._y + this._z * this._z + this._w * this._w);
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x001086E8 File Offset: 0x00106CE8
		public bool IsIdentity
		{
			get
			{
				return this.IsDistinguishedIdentity || (this._x == 0.0 && this._y == 0.0 && this._z == 0.0 && this._w == 1.0);
			}
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x00108745 File Offset: 0x00106D45
		public void Conjugate()
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			this._x = -this._x;
			this._y = -this._y;
			this._z = -this._z;
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x00108778 File Offset: 0x00106D78
		public void Invert()
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			this.Conjugate();
			double num = this._x * this._x + this._y * this._y + this._z * this._z + this._w * this._w;
			this._x /= num;
			this._y /= num;
			this._z /= num;
			this._w /= num;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00108804 File Offset: 0x00106E04
		public void Normalize()
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			double num = this._x * this._x + this._y * this._y + this._z * this._z + this._w * this._w;
			if (num > 1.7976931348623157E+308)
			{
				double num2 = 1.0 / Quaternion.Max(Math.Abs(this._x), Math.Abs(this._y), Math.Abs(this._z), Math.Abs(this._w));
				this._x *= num2;
				this._y *= num2;
				this._z *= num2;
				this._w *= num2;
				num = this._x * this._x + this._y * this._y + this._z * this._z + this._w * this._w;
			}
			double num3 = 1.0 / Math.Sqrt(num);
			this._x *= num3;
			this._y *= num3;
			this._z *= num3;
			this._w *= num3;
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x00108958 File Offset: 0x00106F58
		public static Quaternion operator +(Quaternion left, Quaternion right)
		{
			if (right.IsDistinguishedIdentity)
			{
				if (left.IsDistinguishedIdentity)
				{
					return new Quaternion(0.0, 0.0, 0.0, 2.0);
				}
				left._w += 1.0;
				return left;
			}
			else
			{
				if (left.IsDistinguishedIdentity)
				{
					right._w += 1.0;
					return right;
				}
				return new Quaternion(left._x + right._x, left._y + right._y, left._z + right._z, left._w + right._w);
			}
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x00108A0F File Offset: 0x0010700F
		public static Quaternion Add(Quaternion left, Quaternion right)
		{
			return left + right;
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x00108A18 File Offset: 0x00107018
		public static Quaternion operator -(Quaternion left, Quaternion right)
		{
			if (right.IsDistinguishedIdentity)
			{
				if (left.IsDistinguishedIdentity)
				{
					return new Quaternion(0.0, 0.0, 0.0, 0.0);
				}
				left._w -= 1.0;
				return left;
			}
			else
			{
				if (left.IsDistinguishedIdentity)
				{
					return new Quaternion(-right._x, -right._y, -right._z, 1.0 - right._w);
				}
				return new Quaternion(left._x - right._x, left._y - right._y, left._z - right._z, left._w - right._w);
			}
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00108AE4 File Offset: 0x001070E4
		public static Quaternion Subtract(Quaternion left, Quaternion right)
		{
			return left - right;
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00108AF0 File Offset: 0x001070F0
		public static Quaternion operator *(Quaternion left, Quaternion right)
		{
			if (left.IsDistinguishedIdentity)
			{
				return right;
			}
			if (right.IsDistinguishedIdentity)
			{
				return left;
			}
			double x = left._w * right._x + left._x * right._w + left._y * right._z - left._z * right._y;
			double y = left._w * right._y + left._y * right._w + left._z * right._x - left._x * right._z;
			double z = left._w * right._z + left._z * right._w + left._x * right._y - left._y * right._x;
			double w = left._w * right._w - left._x * right._x - left._y * right._y - left._z * right._z;
			return new Quaternion(x, y, z, w);
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x00107CCD File Offset: 0x001062CD
		public static Quaternion Multiply(Quaternion left, Quaternion right)
		{
			return left * right;
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00108BFC File Offset: 0x001071FC
		private void Scale(double scale)
		{
			if (this.IsDistinguishedIdentity)
			{
				this._w = scale;
				this.IsDistinguishedIdentity = false;
				return;
			}
			this._x *= scale;
			this._y *= scale;
			this._z *= scale;
			this._w *= scale;
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x00108C58 File Offset: 0x00107258
		private double Length()
		{
			if (this.IsDistinguishedIdentity)
			{
				return 1.0;
			}
			double num = this._x * this._x + this._y * this._y + this._z * this._z + this._w * this._w;
			if (num > 1.7976931348623157E+308)
			{
				double num2 = Math.Max(Math.Max(Math.Abs(this._x), Math.Abs(this._y)), Math.Max(Math.Abs(this._z), Math.Abs(this._w)));
				double num3 = this._x / num2;
				double num4 = this._y / num2;
				double num5 = this._z / num2;
				double num6 = this._w / num2;
				return Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5 + num6 * num6) * num2;
			}
			return Math.Sqrt(num);
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x00108D39 File Offset: 0x00107339
		public static Quaternion Slerp(Quaternion from, Quaternion to, double t)
		{
			return Quaternion.Slerp(from, to, t, true);
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00108D44 File Offset: 0x00107344
		public static Quaternion Slerp(Quaternion from, Quaternion to, double t, bool useShortestPath)
		{
			if (from.IsDistinguishedIdentity)
			{
				from._w = 1.0;
			}
			if (to.IsDistinguishedIdentity)
			{
				to._w = 1.0;
			}
			double num = from.Length();
			double num2 = to.Length();
			from.Scale(1.0 / num);
			to.Scale(1.0 / num2);
			double num3 = from._x * to._x + from._y * to._y + from._z * to._z + from._w * to._w;
			if (useShortestPath)
			{
				if (num3 < 0.0)
				{
					num3 = -num3;
					to._x = -to._x;
					to._y = -to._y;
					to._z = -to._z;
					to._w = -to._w;
				}
			}
			else if (num3 < -1.0)
			{
				num3 = -1.0;
			}
			if (num3 > 1.0)
			{
				num3 = 1.0;
			}
			double num4;
			double num5;
			if (num3 > 0.999999)
			{
				num4 = 1.0 - t;
				num5 = t;
			}
			else if (num3 < -0.9999999999)
			{
				to = new Quaternion(-from.Y, from.X, -from.W, from.Z);
				double num6 = t * 3.141592653589793;
				num4 = Math.Cos(num6);
				num5 = Math.Sin(num6);
			}
			else
			{
				double num7 = Math.Acos(num3);
				double num8 = Math.Sqrt(1.0 - num3 * num3);
				num4 = Math.Sin((1.0 - t) * num7) / num8;
				num5 = Math.Sin(t * num7) / num8;
			}
			double num9 = num * Math.Pow(num2 / num, t);
			num4 *= num9;
			num5 *= num9;
			return new Quaternion(num4 * from._x + num5 * to._x, num4 * from._y + num5 * to._y, num4 * from._z + num5 * to._z, num4 * from._w + num5 * to._w);
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x00108F74 File Offset: 0x00107574
		private static double Max(double a, double b, double c, double d)
		{
			if (b > a)
			{
				a = b;
			}
			if (c > a)
			{
				a = c;
			}
			if (d > a)
			{
				a = d;
			}
			return a;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x00108F8C File Offset: 0x0010758C
		// (set) Token: 0x060025BC RID: 9660 RVA: 0x00108F94 File Offset: 0x00107594
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Quaternion.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._x = value;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x00108FB7 File Offset: 0x001075B7
		// (set) Token: 0x060025BE RID: 9662 RVA: 0x00108FBF File Offset: 0x001075BF
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Quaternion.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._y = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x00108FE2 File Offset: 0x001075E2
		// (set) Token: 0x060025C0 RID: 9664 RVA: 0x00108FEA File Offset: 0x001075EA
		public double Z
		{
			get
			{
				return this._z;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Quaternion.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._z = value;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x0010900D File Offset: 0x0010760D
		// (set) Token: 0x060025C2 RID: 9666 RVA: 0x00109027 File Offset: 0x00107627
		public double W
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				return this._w;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Quaternion.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._w = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0010904A File Offset: 0x0010764A
		// (set) Token: 0x060025C4 RID: 9668 RVA: 0x00109055 File Offset: 0x00107655
		private bool IsDistinguishedIdentity
		{
			get
			{
				return !this._isNotDistinguishedIdentity;
			}
			set
			{
				this._isNotDistinguishedIdentity = !value;
			}
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00109064 File Offset: 0x00107664
		private static int GetIdentityHashCode()
		{
			double num = 0.0;
			double num2 = 1.0;
			return num.GetHashCode() ^ num2.GetHashCode();
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x00109094 File Offset: 0x00107694
		private static Quaternion GetIdentity()
		{
			return new Quaternion(0.0, 0.0, 0.0, 1.0)
			{
				IsDistinguishedIdentity = true
			};
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x001090D8 File Offset: 0x001076D8
		public static bool operator ==(Quaternion quaternion1, Quaternion quaternion2)
		{
			if (quaternion1.IsDistinguishedIdentity || quaternion2.IsDistinguishedIdentity)
			{
				return quaternion1.IsIdentity == quaternion2.IsIdentity;
			}
			return quaternion1.X == quaternion2.X && quaternion1.Y == quaternion2.Y && quaternion1.Z == quaternion2.Z && quaternion1.W == quaternion2.W;
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0010914A File Offset: 0x0010774A
		public static bool operator !=(Quaternion quaternion1, Quaternion quaternion2)
		{
			return !(quaternion1 == quaternion2);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00109158 File Offset: 0x00107758
		public static bool Equals(Quaternion quaternion1, Quaternion quaternion2)
		{
			if (quaternion1.IsDistinguishedIdentity || quaternion2.IsDistinguishedIdentity)
			{
				return quaternion1.IsIdentity == quaternion2.IsIdentity;
			}
			return quaternion1.X.Equals(quaternion2.X) && quaternion1.Y.Equals(quaternion2.Y) && quaternion1.Z.Equals(quaternion2.Z) && quaternion1.W.Equals(quaternion2.W);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x001091E8 File Offset: 0x001077E8
		public override bool Equals(object o)
		{
			if (o == null || !(o is Quaternion))
			{
				return false;
			}
			Quaternion quaternion = (Quaternion)o;
			return Quaternion.Equals(this, quaternion);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00109215 File Offset: 0x00107815
		public bool Equals(Quaternion value)
		{
			return Quaternion.Equals(this, value);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00109224 File Offset: 0x00107824
		public override int GetHashCode()
		{
			if (this.IsDistinguishedIdentity)
			{
				return Quaternion.c_identityHashCode;
			}
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode() ^ this.W.GetHashCode();
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0010927C File Offset: 0x0010787C
		public static Quaternion Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Quaternion identity;
			if (text == "Identity")
			{
				identity = Quaternion.Identity;
			}
			else
			{
				identity = new Quaternion(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return identity;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x001092EC File Offset: 0x001078EC
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x001092F6 File Offset: 0x001078F6
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x00109300 File Offset: 0x00107900
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x0010930C File Offset: 0x0010790C
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.IsIdentity)
			{
				return "Identity";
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
				this._z,
				this._w
			});
		}

		// Token: 0x04001BC4 RID: 7108
		internal double _x;

		// Token: 0x04001BC5 RID: 7109
		internal double _y;

		// Token: 0x04001BC6 RID: 7110
		internal double _z;

		// Token: 0x04001BC7 RID: 7111
		internal double _w;

		// Token: 0x04001BC8 RID: 7112
		private bool _isNotDistinguishedIdentity;

		// Token: 0x04001BC9 RID: 7113
		private static int c_identityHashCode = Quaternion.GetIdentityHashCode();

		// Token: 0x04001BCA RID: 7114
		private static Quaternion s_identity = Quaternion.GetIdentity();
	}
}
