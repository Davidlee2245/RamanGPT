using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Markup;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows.Media
{
	// Token: 0x02000196 RID: 406
	[TypeConverter(typeof(MatrixConverter))]
	[ValueSerializer(typeof(MatrixValueSerializer))]
	[Serializable]
	public struct Matrix : IFormattable
	{
		// Token: 0x06000FE7 RID: 4071 RVA: 0x000584F0 File Offset: 0x00056AF0
		public Matrix(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
		{
			this._m11 = m11;
			this._m12 = m12;
			this._m21 = m21;
			this._m22 = m22;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._type = MatrixTypes.TRANSFORM_IS_UNKNOWN;
			this._padding = 0;
			this.DeriveMatrixType();
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0005853E File Offset: 0x00056B3E
		public static Matrix Identity
		{
			get
			{
				return Matrix.s_identity;
			}
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00058545 File Offset: 0x00056B45
		public void SetIdentity()
		{
			this._type = MatrixTypes.TRANSFORM_IS_IDENTITY;
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00058550 File Offset: 0x00056B50
		public bool IsIdentity
		{
			get
			{
				return this._type == MatrixTypes.TRANSFORM_IS_IDENTITY || (this._m11 == 1.0 && this._m12 == 0.0 && this._m21 == 0.0 && this._m22 == 1.0 && this._offsetX == 0.0 && this._offsetY == 0.0);
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000585CF File Offset: 0x00056BCF
		public static Matrix operator *(Matrix trans1, Matrix trans2)
		{
			MatrixUtil.MultiplyMatrix(ref trans1, ref trans2);
			return trans1;
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000585CF File Offset: 0x00056BCF
		public static Matrix Multiply(Matrix trans1, Matrix trans2)
		{
			MatrixUtil.MultiplyMatrix(ref trans1, ref trans2);
			return trans1;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x000585DB File Offset: 0x00056BDB
		public void Append(Matrix matrix)
		{
			this *= matrix;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x000585EF File Offset: 0x00056BEF
		public void Prepend(Matrix matrix)
		{
			this = matrix * this;
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00058603 File Offset: 0x00056C03
		public void Rotate(double angle)
		{
			angle %= 360.0;
			this *= Matrix.CreateRotationRadians(angle * 0.017453292519943295);
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00058633 File Offset: 0x00056C33
		public void RotatePrepend(double angle)
		{
			angle %= 360.0;
			this = Matrix.CreateRotationRadians(angle * 0.017453292519943295) * this;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00058663 File Offset: 0x00056C63
		public void RotateAt(double angle, double centerX, double centerY)
		{
			angle %= 360.0;
			this *= Matrix.CreateRotationRadians(angle * 0.017453292519943295, centerX, centerY);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00058695 File Offset: 0x00056C95
		public void RotateAtPrepend(double angle, double centerX, double centerY)
		{
			angle %= 360.0;
			this = Matrix.CreateRotationRadians(angle * 0.017453292519943295, centerX, centerY) * this;
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x000586C7 File Offset: 0x00056CC7
		public void Scale(double scaleX, double scaleY)
		{
			this *= Matrix.CreateScaling(scaleX, scaleY);
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x000586E1 File Offset: 0x00056CE1
		public void ScalePrepend(double scaleX, double scaleY)
		{
			this = Matrix.CreateScaling(scaleX, scaleY) * this;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x000586FB File Offset: 0x00056CFB
		public void ScaleAt(double scaleX, double scaleY, double centerX, double centerY)
		{
			this *= Matrix.CreateScaling(scaleX, scaleY, centerX, centerY);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00058718 File Offset: 0x00056D18
		public void ScaleAtPrepend(double scaleX, double scaleY, double centerX, double centerY)
		{
			this = Matrix.CreateScaling(scaleX, scaleY, centerX, centerY) * this;
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00058738 File Offset: 0x00056D38
		public void Skew(double skewX, double skewY)
		{
			skewX %= 360.0;
			skewY %= 360.0;
			this *= Matrix.CreateSkewRadians(skewX * 0.017453292519943295, skewY * 0.017453292519943295);
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0005878C File Offset: 0x00056D8C
		public void SkewPrepend(double skewX, double skewY)
		{
			skewX %= 360.0;
			skewY %= 360.0;
			this = Matrix.CreateSkewRadians(skewX * 0.017453292519943295, skewY * 0.017453292519943295) * this;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x000587E0 File Offset: 0x00056DE0
		public void Translate(double offsetX, double offsetY)
		{
			if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				this.SetMatrix(1.0, 0.0, 0.0, 1.0, offsetX, offsetY, MatrixTypes.TRANSFORM_IS_TRANSLATION);
				return;
			}
			if (this._type == MatrixTypes.TRANSFORM_IS_UNKNOWN)
			{
				this._offsetX += offsetX;
				this._offsetY += offsetY;
				return;
			}
			this._offsetX += offsetX;
			this._offsetY += offsetY;
			this._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00058873 File Offset: 0x00056E73
		public void TranslatePrepend(double offsetX, double offsetY)
		{
			this = Matrix.CreateTranslation(offsetX, offsetY) * this;
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00058890 File Offset: 0x00056E90
		public Point Transform(Point point)
		{
			Point result = point;
			this.MultiplyPoint(ref result._x, ref result._y);
			return result;
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x000588B4 File Offset: 0x00056EB4
		public void Transform(Point[] points)
		{
			if (points != null)
			{
				for (int i = 0; i < points.Length; i++)
				{
					this.MultiplyPoint(ref points[i]._x, ref points[i]._y);
				}
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x000588F0 File Offset: 0x00056EF0
		public Vector Transform(Vector vector)
		{
			Vector result = vector;
			this.MultiplyVector(ref result._x, ref result._y);
			return result;
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00058914 File Offset: 0x00056F14
		public void Transform(Vector[] vectors)
		{
			if (vectors != null)
			{
				for (int i = 0; i < vectors.Length; i++)
				{
					this.MultiplyVector(ref vectors[i]._x, ref vectors[i]._y);
				}
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00058950 File Offset: 0x00056F50
		public double Determinant
		{
			get
			{
				MatrixTypes type = this._type;
				if (type <= MatrixTypes.TRANSFORM_IS_TRANSLATION)
				{
					return 1.0;
				}
				if (type - MatrixTypes.TRANSFORM_IS_SCALING > 1)
				{
					return this._m11 * this._m22 - this._m12 * this._m21;
				}
				return this._m11 * this._m22;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x000589A3 File Offset: 0x00056FA3
		public bool HasInverse
		{
			get
			{
				return !DoubleUtil.IsZero(this.Determinant);
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x000589B4 File Offset: 0x00056FB4
		public void Invert()
		{
			double determinant = this.Determinant;
			if (DoubleUtil.IsZero(determinant))
			{
				throw new InvalidOperationException(SR.Get("Transform_NotInvertible"));
			}
			switch (this._type)
			{
			case MatrixTypes.TRANSFORM_IS_IDENTITY:
				break;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION:
				this._offsetX = -this._offsetX;
				this._offsetY = -this._offsetY;
				return;
			case MatrixTypes.TRANSFORM_IS_SCALING:
				this._m11 = 1.0 / this._m11;
				this._m22 = 1.0 / this._m22;
				return;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING:
				this._m11 = 1.0 / this._m11;
				this._m22 = 1.0 / this._m22;
				this._offsetX = -this._offsetX * this._m11;
				this._offsetY = -this._offsetY * this._m22;
				return;
			default:
			{
				double num = 1.0 / determinant;
				this.SetMatrix(this._m22 * num, -this._m12 * num, -this._m21 * num, this._m11 * num, (this._m21 * this._offsetY - this._offsetX * this._m22) * num, (this._offsetX * this._m12 - this._m11 * this._offsetY) * num, MatrixTypes.TRANSFORM_IS_UNKNOWN);
				break;
			}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00058B0E File Offset: 0x0005710E
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x00058B28 File Offset: 0x00057128
		public double M11
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 1.0;
				}
				return this._m11;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(value, 0.0, 0.0, 1.0, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_SCALING);
					return;
				}
				this._m11 = value;
				if (this._type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
				{
					this._type |= MatrixTypes.TRANSFORM_IS_SCALING;
				}
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00058B91 File Offset: 0x00057191
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x00058BAC File Offset: 0x000571AC
		public double M12
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 0.0;
				}
				return this._m12;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(1.0, value, 0.0, 1.0, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_UNKNOWN);
					return;
				}
				this._m12 = value;
				this._type = MatrixTypes.TRANSFORM_IS_UNKNOWN;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00058C05 File Offset: 0x00057205
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x00058C20 File Offset: 0x00057220
		public double M21
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 0.0;
				}
				return this._m21;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(1.0, 0.0, value, 1.0, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_UNKNOWN);
					return;
				}
				this._m21 = value;
				this._type = MatrixTypes.TRANSFORM_IS_UNKNOWN;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00058C79 File Offset: 0x00057279
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x00058C94 File Offset: 0x00057294
		public double M22
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 1.0;
				}
				return this._m22;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(1.0, 0.0, 0.0, value, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_SCALING);
					return;
				}
				this._m22 = value;
				if (this._type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
				{
					this._type |= MatrixTypes.TRANSFORM_IS_SCALING;
				}
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x00058CFD File Offset: 0x000572FD
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x00058D18 File Offset: 0x00057318
		public double OffsetX
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 0.0;
				}
				return this._offsetX;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(1.0, 0.0, 0.0, 1.0, value, 0.0, MatrixTypes.TRANSFORM_IS_TRANSLATION);
					return;
				}
				this._offsetX = value;
				if (this._type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
				{
					this._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
				}
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00058D81 File Offset: 0x00057381
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x00058D9C File Offset: 0x0005739C
		public double OffsetY
		{
			get
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					return 0.0;
				}
				return this._offsetY;
			}
			set
			{
				if (this._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
				{
					this.SetMatrix(1.0, 0.0, 0.0, 1.0, 0.0, value, MatrixTypes.TRANSFORM_IS_TRANSLATION);
					return;
				}
				this._offsetY = value;
				if (this._type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
				{
					this._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
				}
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00058E08 File Offset: 0x00057408
		internal void MultiplyVector(ref double x, ref double y)
		{
			MatrixTypes type = this._type;
			if (type <= MatrixTypes.TRANSFORM_IS_TRANSLATION)
			{
				return;
			}
			if (type - MatrixTypes.TRANSFORM_IS_SCALING > 1)
			{
				double num = y * this._m21;
				double num2 = x * this._m12;
				x *= this._m11;
				x += num;
				y *= this._m22;
				y += num2;
				return;
			}
			x *= this._m11;
			y *= this._m22;
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00058E78 File Offset: 0x00057478
		internal void MultiplyPoint(ref double x, ref double y)
		{
			switch (this._type)
			{
			case MatrixTypes.TRANSFORM_IS_IDENTITY:
				return;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION:
				x += this._offsetX;
				y += this._offsetY;
				return;
			case MatrixTypes.TRANSFORM_IS_SCALING:
				x *= this._m11;
				y *= this._m22;
				return;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING:
				x *= this._m11;
				x += this._offsetX;
				y *= this._m22;
				y += this._offsetY;
				return;
			default:
			{
				double num = y * this._m21 + this._offsetX;
				double num2 = x * this._m12 + this._offsetY;
				x *= this._m11;
				x += num;
				y *= this._m22;
				y += num2;
				return;
			}
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00058F44 File Offset: 0x00057544
		internal static Matrix CreateRotationRadians(double angle)
		{
			return Matrix.CreateRotationRadians(angle, 0.0, 0.0);
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00058F60 File Offset: 0x00057560
		internal static Matrix CreateRotationRadians(double angle, double centerX, double centerY)
		{
			Matrix result = default(Matrix);
			double num = Math.Sin(angle);
			double num2 = Math.Cos(angle);
			double offsetX = centerX * (1.0 - num2) + centerY * num;
			double offsetY = centerY * (1.0 - num2) - centerX * num;
			result.SetMatrix(num2, num, -num, num2, offsetX, offsetY, MatrixTypes.TRANSFORM_IS_UNKNOWN);
			return result;
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00058FBC File Offset: 0x000575BC
		internal static Matrix CreateScaling(double scaleX, double scaleY, double centerX, double centerY)
		{
			Matrix result = default(Matrix);
			result.SetMatrix(scaleX, 0.0, 0.0, scaleY, centerX - scaleX * centerX, centerY - scaleY * centerY, MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING);
			return result;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00058FF8 File Offset: 0x000575F8
		internal static Matrix CreateScaling(double scaleX, double scaleY)
		{
			Matrix result = default(Matrix);
			result.SetMatrix(scaleX, 0.0, 0.0, scaleY, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_SCALING);
			return result;
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0005903C File Offset: 0x0005763C
		internal static Matrix CreateSkewRadians(double skewX, double skewY)
		{
			Matrix result = default(Matrix);
			result.SetMatrix(1.0, Math.Tan(skewY), Math.Tan(skewX), 1.0, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_UNKNOWN);
			return result;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0005908C File Offset: 0x0005768C
		internal static Matrix CreateTranslation(double offsetX, double offsetY)
		{
			Matrix result = default(Matrix);
			result.SetMatrix(1.0, 0.0, 0.0, 1.0, offsetX, offsetY, MatrixTypes.TRANSFORM_IS_TRANSLATION);
			return result;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x000590D0 File Offset: 0x000576D0
		private static Matrix CreateIdentity()
		{
			Matrix result = default(Matrix);
			result.SetMatrix(1.0, 0.0, 0.0, 1.0, 0.0, 0.0, MatrixTypes.TRANSFORM_IS_IDENTITY);
			return result;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00059124 File Offset: 0x00057724
		private void SetMatrix(double m11, double m12, double m21, double m22, double offsetX, double offsetY, MatrixTypes type)
		{
			this._m11 = m11;
			this._m12 = m12;
			this._m21 = m21;
			this._m22 = m22;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._type = type;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0005915C File Offset: 0x0005775C
		private void DeriveMatrixType()
		{
			this._type = MatrixTypes.TRANSFORM_IS_IDENTITY;
			if (this._m21 != 0.0 || this._m12 != 0.0)
			{
				this._type = MatrixTypes.TRANSFORM_IS_UNKNOWN;
				return;
			}
			if (this._m11 != 1.0 || this._m22 != 1.0)
			{
				this._type = MatrixTypes.TRANSFORM_IS_SCALING;
			}
			if (this._offsetX != 0.0 || this._offsetY != 0.0)
			{
				this._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
			}
			if ((this._type & (MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING)) == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				this._type = MatrixTypes.TRANSFORM_IS_IDENTITY;
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00059204 File Offset: 0x00057804
		[Conditional("DEBUG")]
		private void Debug_CheckType()
		{
			switch (this._type)
			{
			case MatrixTypes.TRANSFORM_IS_IDENTITY:
				return;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION:
				return;
			case MatrixTypes.TRANSFORM_IS_SCALING:
				return;
			case MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING:
				return;
			case MatrixTypes.TRANSFORM_IS_UNKNOWN:
				return;
			default:
				return;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00059237 File Offset: 0x00057837
		private bool IsDistinguishedIdentity
		{
			get
			{
				return this._type == MatrixTypes.TRANSFORM_IS_IDENTITY;
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00059244 File Offset: 0x00057844
		public static bool operator ==(Matrix matrix1, Matrix matrix2)
		{
			if (matrix1.IsDistinguishedIdentity || matrix2.IsDistinguishedIdentity)
			{
				return matrix1.IsIdentity == matrix2.IsIdentity;
			}
			return matrix1.M11 == matrix2.M11 && matrix1.M12 == matrix2.M12 && matrix1.M21 == matrix2.M21 && matrix1.M22 == matrix2.M22 && matrix1.OffsetX == matrix2.OffsetX && matrix1.OffsetY == matrix2.OffsetY;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x000592D6 File Offset: 0x000578D6
		public static bool operator !=(Matrix matrix1, Matrix matrix2)
		{
			return !(matrix1 == matrix2);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x000592E4 File Offset: 0x000578E4
		public static bool Equals(Matrix matrix1, Matrix matrix2)
		{
			if (matrix1.IsDistinguishedIdentity || matrix2.IsDistinguishedIdentity)
			{
				return matrix1.IsIdentity == matrix2.IsIdentity;
			}
			return matrix1.M11.Equals(matrix2.M11) && matrix1.M12.Equals(matrix2.M12) && matrix1.M21.Equals(matrix2.M21) && matrix1.M22.Equals(matrix2.M22) && matrix1.OffsetX.Equals(matrix2.OffsetX) && matrix1.OffsetY.Equals(matrix2.OffsetY);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x000593A4 File Offset: 0x000579A4
		public override bool Equals(object o)
		{
			if (o == null || !(o is Matrix))
			{
				return false;
			}
			Matrix matrix = (Matrix)o;
			return Matrix.Equals(this, matrix);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x000593D1 File Offset: 0x000579D1
		public bool Equals(Matrix value)
		{
			return Matrix.Equals(this, value);
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x000593E0 File Offset: 0x000579E0
		public override int GetHashCode()
		{
			if (this.IsDistinguishedIdentity)
			{
				return 0;
			}
			return this.M11.GetHashCode() ^ this.M12.GetHashCode() ^ this.M21.GetHashCode() ^ this.M22.GetHashCode() ^ this.OffsetX.GetHashCode() ^ this.OffsetY.GetHashCode();
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00059450 File Offset: 0x00057A50
		public static Matrix Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Matrix identity;
			if (text == "Identity")
			{
				identity = Matrix.Identity;
			}
			else
			{
				identity = new Matrix(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return identity;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000594D8 File Offset: 0x00057AD8
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000594E2 File Offset: 0x00057AE2
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x000594EC File Offset: 0x00057AEC
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x000594F8 File Offset: 0x00057AF8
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
				"}{0}{5:",
				format,
				"}{0}{6:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._m11,
				this._m12,
				this._m21,
				this._m22,
				this._offsetX,
				this._offsetY
			});
		}

		// Token: 0x040012C1 RID: 4801
		private static Matrix s_identity = Matrix.CreateIdentity();

		// Token: 0x040012C2 RID: 4802
		private const int c_identityHashCode = 0;

		// Token: 0x040012C3 RID: 4803
		internal double _m11;

		// Token: 0x040012C4 RID: 4804
		internal double _m12;

		// Token: 0x040012C5 RID: 4805
		internal double _m21;

		// Token: 0x040012C6 RID: 4806
		internal double _m22;

		// Token: 0x040012C7 RID: 4807
		internal double _offsetX;

		// Token: 0x040012C8 RID: 4808
		internal double _offsetY;

		// Token: 0x040012C9 RID: 4809
		internal MatrixTypes _type;

		// Token: 0x040012CA RID: 4810
		internal int _padding;
	}
}
