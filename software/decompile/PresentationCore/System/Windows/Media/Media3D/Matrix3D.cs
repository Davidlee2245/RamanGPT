using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C5 RID: 453
	[TypeConverter(typeof(Matrix3DConverter))]
	[ValueSerializer(typeof(Matrix3DValueSerializer))]
	[Serializable]
	public struct Matrix3D : IFormattable
	{
		// Token: 0x0600155A RID: 5466 RVA: 0x000C1FF4 File Offset: 0x000C05F4
		public Matrix3D(double m11, double m12, double m13, double m14, double m21, double m22, double m23, double m24, double m31, double m32, double m33, double m34, double offsetX, double offsetY, double offsetZ, double m44)
		{
			this._m11 = m11;
			this._m12 = m12;
			this._m13 = m13;
			this._m14 = m14;
			this._m21 = m21;
			this._m22 = m22;
			this._m23 = m23;
			this._m24 = m24;
			this._m31 = m31;
			this._m32 = m32;
			this._m33 = m33;
			this._m34 = m34;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._offsetZ = offsetZ;
			this._m44 = m44;
			this._isNotKnownToBeIdentity = true;
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x000C2085 File Offset: 0x000C0685
		public static Matrix3D Identity
		{
			get
			{
				return Matrix3D.s_identity;
			}
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x000C208C File Offset: 0x000C068C
		public void SetIdentity()
		{
			this = Matrix3D.s_identity;
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x000C209C File Offset: 0x000C069C
		public bool IsIdentity
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return true;
				}
				if (this._m11 == 1.0 && this._m12 == 0.0 && this._m13 == 0.0 && this._m14 == 0.0 && this._m21 == 0.0 && this._m22 == 1.0 && this._m23 == 0.0 && this._m24 == 0.0 && this._m31 == 0.0 && this._m32 == 0.0 && this._m33 == 1.0 && this._m34 == 0.0 && this._offsetX == 0.0 && this._offsetY == 0.0 && this._offsetZ == 0.0 && this._m44 == 1.0)
				{
					this.IsDistinguishedIdentity = true;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000C21E8 File Offset: 0x000C07E8
		public void Prepend(Matrix3D matrix)
		{
			this = matrix * this;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000C21FC File Offset: 0x000C07FC
		public void Append(Matrix3D matrix)
		{
			this *= matrix;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000C2210 File Offset: 0x000C0810
		public void Rotate(Quaternion quaternion)
		{
			Point3D point3D = default(Point3D);
			this *= Matrix3D.CreateRotationMatrix(ref quaternion, ref point3D);
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000C2240 File Offset: 0x000C0840
		public void RotatePrepend(Quaternion quaternion)
		{
			Point3D point3D = default(Point3D);
			this = Matrix3D.CreateRotationMatrix(ref quaternion, ref point3D) * this;
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000C226F File Offset: 0x000C086F
		public void RotateAt(Quaternion quaternion, Point3D center)
		{
			this *= Matrix3D.CreateRotationMatrix(ref quaternion, ref center);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000C228B File Offset: 0x000C088B
		public void RotateAtPrepend(Quaternion quaternion, Point3D center)
		{
			this = Matrix3D.CreateRotationMatrix(ref quaternion, ref center) * this;
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x000C22A8 File Offset: 0x000C08A8
		public void Scale(Vector3D scale)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetScaleMatrix(ref scale);
				return;
			}
			this._m11 *= scale.X;
			this._m12 *= scale.Y;
			this._m13 *= scale.Z;
			this._m21 *= scale.X;
			this._m22 *= scale.Y;
			this._m23 *= scale.Z;
			this._m31 *= scale.X;
			this._m32 *= scale.Y;
			this._m33 *= scale.Z;
			this._offsetX *= scale.X;
			this._offsetY *= scale.Y;
			this._offsetZ *= scale.Z;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000C23B8 File Offset: 0x000C09B8
		public void ScalePrepend(Vector3D scale)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetScaleMatrix(ref scale);
				return;
			}
			this._m11 *= scale.X;
			this._m12 *= scale.X;
			this._m13 *= scale.X;
			this._m14 *= scale.X;
			this._m21 *= scale.Y;
			this._m22 *= scale.Y;
			this._m23 *= scale.Y;
			this._m24 *= scale.Y;
			this._m31 *= scale.Z;
			this._m32 *= scale.Z;
			this._m33 *= scale.Z;
			this._m34 *= scale.Z;
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x000C24C8 File Offset: 0x000C0AC8
		public void ScaleAt(Vector3D scale, Point3D center)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetScaleMatrix(ref scale, ref center);
				return;
			}
			double num = this._m14 * center.X;
			this._m11 = num + scale.X * (this._m11 - num);
			num = this._m14 * center.Y;
			this._m12 = num + scale.Y * (this._m12 - num);
			num = this._m14 * center.Z;
			this._m13 = num + scale.Z * (this._m13 - num);
			num = this._m24 * center.X;
			this._m21 = num + scale.X * (this._m21 - num);
			num = this._m24 * center.Y;
			this._m22 = num + scale.Y * (this._m22 - num);
			num = this._m24 * center.Z;
			this._m23 = num + scale.Z * (this._m23 - num);
			num = this._m34 * center.X;
			this._m31 = num + scale.X * (this._m31 - num);
			num = this._m34 * center.Y;
			this._m32 = num + scale.Y * (this._m32 - num);
			num = this._m34 * center.Z;
			this._m33 = num + scale.Z * (this._m33 - num);
			num = this._m44 * center.X;
			this._offsetX = num + scale.X * (this._offsetX - num);
			num = this._m44 * center.Y;
			this._offsetY = num + scale.Y * (this._offsetY - num);
			num = this._m44 * center.Z;
			this._offsetZ = num + scale.Z * (this._offsetZ - num);
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000C26BC File Offset: 0x000C0CBC
		public void ScaleAtPrepend(Vector3D scale, Point3D center)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetScaleMatrix(ref scale, ref center);
				return;
			}
			double num = center.X - center.X * scale.X;
			double num2 = center.Y - center.Y * scale.Y;
			double num3 = center.Z - center.Z * scale.Z;
			this._offsetX += this._m11 * num + this._m21 * num2 + this._m31 * num3;
			this._offsetY += this._m12 * num + this._m22 * num2 + this._m32 * num3;
			this._offsetZ += this._m13 * num + this._m23 * num2 + this._m33 * num3;
			this._m44 += this._m14 * num + this._m24 * num2 + this._m34 * num3;
			this._m11 *= scale.X;
			this._m12 *= scale.X;
			this._m13 *= scale.X;
			this._m14 *= scale.X;
			this._m21 *= scale.Y;
			this._m22 *= scale.Y;
			this._m23 *= scale.Y;
			this._m24 *= scale.Y;
			this._m31 *= scale.Z;
			this._m32 *= scale.Z;
			this._m33 *= scale.Z;
			this._m34 *= scale.Z;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000C28B0 File Offset: 0x000C0EB0
		public void Translate(Vector3D offset)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetTranslationMatrix(ref offset);
				return;
			}
			this._m11 += this._m14 * offset.X;
			this._m12 += this._m14 * offset.Y;
			this._m13 += this._m14 * offset.Z;
			this._m21 += this._m24 * offset.X;
			this._m22 += this._m24 * offset.Y;
			this._m23 += this._m24 * offset.Z;
			this._m31 += this._m34 * offset.X;
			this._m32 += this._m34 * offset.Y;
			this._m33 += this._m34 * offset.Z;
			this._offsetX += this._m44 * offset.X;
			this._offsetY += this._m44 * offset.Y;
			this._offsetZ += this._m44 * offset.Z;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000C2A14 File Offset: 0x000C1014
		public void TranslatePrepend(Vector3D offset)
		{
			if (this.IsDistinguishedIdentity)
			{
				this.SetTranslationMatrix(ref offset);
				return;
			}
			this._offsetX += this._m11 * offset.X + this._m21 * offset.Y + this._m31 * offset.Z;
			this._offsetY += this._m12 * offset.X + this._m22 * offset.Y + this._m32 * offset.Z;
			this._offsetZ += this._m13 * offset.X + this._m23 * offset.Y + this._m33 * offset.Z;
			this._m44 += this._m14 * offset.X + this._m24 * offset.Y + this._m34 * offset.Z;
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000C2B18 File Offset: 0x000C1118
		public static Matrix3D operator *(Matrix3D matrix1, Matrix3D matrix2)
		{
			if (matrix1.IsDistinguishedIdentity)
			{
				return matrix2;
			}
			if (matrix2.IsDistinguishedIdentity)
			{
				return matrix1;
			}
			return new Matrix3D(matrix1._m11 * matrix2._m11 + matrix1._m12 * matrix2._m21 + matrix1._m13 * matrix2._m31 + matrix1._m14 * matrix2._offsetX, matrix1._m11 * matrix2._m12 + matrix1._m12 * matrix2._m22 + matrix1._m13 * matrix2._m32 + matrix1._m14 * matrix2._offsetY, matrix1._m11 * matrix2._m13 + matrix1._m12 * matrix2._m23 + matrix1._m13 * matrix2._m33 + matrix1._m14 * matrix2._offsetZ, matrix1._m11 * matrix2._m14 + matrix1._m12 * matrix2._m24 + matrix1._m13 * matrix2._m34 + matrix1._m14 * matrix2._m44, matrix1._m21 * matrix2._m11 + matrix1._m22 * matrix2._m21 + matrix1._m23 * matrix2._m31 + matrix1._m24 * matrix2._offsetX, matrix1._m21 * matrix2._m12 + matrix1._m22 * matrix2._m22 + matrix1._m23 * matrix2._m32 + matrix1._m24 * matrix2._offsetY, matrix1._m21 * matrix2._m13 + matrix1._m22 * matrix2._m23 + matrix1._m23 * matrix2._m33 + matrix1._m24 * matrix2._offsetZ, matrix1._m21 * matrix2._m14 + matrix1._m22 * matrix2._m24 + matrix1._m23 * matrix2._m34 + matrix1._m24 * matrix2._m44, matrix1._m31 * matrix2._m11 + matrix1._m32 * matrix2._m21 + matrix1._m33 * matrix2._m31 + matrix1._m34 * matrix2._offsetX, matrix1._m31 * matrix2._m12 + matrix1._m32 * matrix2._m22 + matrix1._m33 * matrix2._m32 + matrix1._m34 * matrix2._offsetY, matrix1._m31 * matrix2._m13 + matrix1._m32 * matrix2._m23 + matrix1._m33 * matrix2._m33 + matrix1._m34 * matrix2._offsetZ, matrix1._m31 * matrix2._m14 + matrix1._m32 * matrix2._m24 + matrix1._m33 * matrix2._m34 + matrix1._m34 * matrix2._m44, matrix1._offsetX * matrix2._m11 + matrix1._offsetY * matrix2._m21 + matrix1._offsetZ * matrix2._m31 + matrix1._m44 * matrix2._offsetX, matrix1._offsetX * matrix2._m12 + matrix1._offsetY * matrix2._m22 + matrix1._offsetZ * matrix2._m32 + matrix1._m44 * matrix2._offsetY, matrix1._offsetX * matrix2._m13 + matrix1._offsetY * matrix2._m23 + matrix1._offsetZ * matrix2._m33 + matrix1._m44 * matrix2._offsetZ, matrix1._offsetX * matrix2._m14 + matrix1._offsetY * matrix2._m24 + matrix1._offsetZ * matrix2._m34 + matrix1._m44 * matrix2._m44);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000C2EB0 File Offset: 0x000C14B0
		public static Matrix3D Multiply(Matrix3D matrix1, Matrix3D matrix2)
		{
			return matrix1 * matrix2;
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000C2EB9 File Offset: 0x000C14B9
		public Point3D Transform(Point3D point)
		{
			this.MultiplyPoint(ref point);
			return point;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000C2EC4 File Offset: 0x000C14C4
		public void Transform(Point3D[] points)
		{
			if (points != null)
			{
				for (int i = 0; i < points.Length; i++)
				{
					this.MultiplyPoint(ref points[i]);
				}
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000C2EEF File Offset: 0x000C14EF
		public Point4D Transform(Point4D point)
		{
			this.MultiplyPoint(ref point);
			return point;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000C2EFC File Offset: 0x000C14FC
		public void Transform(Point4D[] points)
		{
			if (points != null)
			{
				for (int i = 0; i < points.Length; i++)
				{
					this.MultiplyPoint(ref points[i]);
				}
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x000C2F27 File Offset: 0x000C1527
		public Vector3D Transform(Vector3D vector)
		{
			this.MultiplyVector(ref vector);
			return vector;
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x000C2F34 File Offset: 0x000C1534
		public void Transform(Vector3D[] vectors)
		{
			if (vectors != null)
			{
				for (int i = 0; i < vectors.Length; i++)
				{
					this.MultiplyVector(ref vectors[i]);
				}
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x000C2F60 File Offset: 0x000C1560
		public bool IsAffine
		{
			get
			{
				return this.IsDistinguishedIdentity || (this._m14 == 0.0 && this._m24 == 0.0 && this._m34 == 0.0 && this._m44 == 1.0);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x000C2FC0 File Offset: 0x000C15C0
		public double Determinant
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				if (this.IsAffine)
				{
					return this.GetNormalizedAffineDeterminant();
				}
				double num = this._m13 * this._m24 - this._m23 * this._m14;
				double num2 = this._m13 * this._m34 - this._m33 * this._m14;
				double num3 = this._m13 * this._m44 - this._offsetZ * this._m14;
				double num4 = this._m23 * this._m34 - this._m33 * this._m24;
				double num5 = this._m23 * this._m44 - this._offsetZ * this._m24;
				double num6 = this._m33 * this._m44 - this._offsetZ * this._m34;
				double num7 = this._m22 * num2 - this._m32 * num - this._m12 * num4;
				double num8 = this._m12 * num5 - this._m22 * num3 + this._offsetY * num;
				double num9 = this._m32 * num3 - this._offsetY * num2 - this._m12 * num6;
				double num10 = this._m22 * num6 - this._m32 * num5 + this._offsetY * num4;
				return this._offsetX * num7 + this._m31 * num8 + this._m21 * num9 + this._m11 * num10;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x000C3133 File Offset: 0x000C1733
		public bool HasInverse
		{
			get
			{
				return !DoubleUtil.IsZero(this.Determinant);
			}
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000C3143 File Offset: 0x000C1743
		public void Invert()
		{
			if (!this.InvertCore())
			{
				throw new InvalidOperationException(SR.Get("Matrix3D_NotInvertible", null));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x000C315E File Offset: 0x000C175E
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x000C3178 File Offset: 0x000C1778
		public double M11
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				return this._m11;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m11 = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x000C319B File Offset: 0x000C179B
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x000C31A3 File Offset: 0x000C17A3
		public double M12
		{
			get
			{
				return this._m12;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m12 = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x000C31C6 File Offset: 0x000C17C6
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x000C31CE File Offset: 0x000C17CE
		public double M13
		{
			get
			{
				return this._m13;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m13 = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x000C31F1 File Offset: 0x000C17F1
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x000C31F9 File Offset: 0x000C17F9
		public double M14
		{
			get
			{
				return this._m14;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m14 = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x000C321C File Offset: 0x000C181C
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x000C3224 File Offset: 0x000C1824
		public double M21
		{
			get
			{
				return this._m21;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m21 = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x000C3247 File Offset: 0x000C1847
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x000C3261 File Offset: 0x000C1861
		public double M22
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				return this._m22;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m22 = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000C3284 File Offset: 0x000C1884
		// (set) Token: 0x06001583 RID: 5507 RVA: 0x000C328C File Offset: 0x000C188C
		public double M23
		{
			get
			{
				return this._m23;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m23 = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x000C32AF File Offset: 0x000C18AF
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x000C32B7 File Offset: 0x000C18B7
		public double M24
		{
			get
			{
				return this._m24;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m24 = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x000C32DA File Offset: 0x000C18DA
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x000C32E2 File Offset: 0x000C18E2
		public double M31
		{
			get
			{
				return this._m31;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m31 = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x000C3305 File Offset: 0x000C1905
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x000C330D File Offset: 0x000C190D
		public double M32
		{
			get
			{
				return this._m32;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m32 = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x000C3330 File Offset: 0x000C1930
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x000C334A File Offset: 0x000C194A
		public double M33
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				return this._m33;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m33 = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x000C336D File Offset: 0x000C196D
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x000C3375 File Offset: 0x000C1975
		public double M34
		{
			get
			{
				return this._m34;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m34 = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x000C3398 File Offset: 0x000C1998
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x000C33A0 File Offset: 0x000C19A0
		public double OffsetX
		{
			get
			{
				return this._offsetX;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._offsetX = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x000C33C3 File Offset: 0x000C19C3
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x000C33CB File Offset: 0x000C19CB
		public double OffsetY
		{
			get
			{
				return this._offsetY;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._offsetY = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x000C33EE File Offset: 0x000C19EE
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x000C33F6 File Offset: 0x000C19F6
		public double OffsetZ
		{
			get
			{
				return this._offsetZ;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._offsetZ = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x000C3419 File Offset: 0x000C1A19
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x000C3433 File Offset: 0x000C1A33
		public double M44
		{
			get
			{
				if (this.IsDistinguishedIdentity)
				{
					return 1.0;
				}
				return this._m44;
			}
			set
			{
				if (this.IsDistinguishedIdentity)
				{
					this = Matrix3D.s_identity;
					this.IsDistinguishedIdentity = false;
				}
				this._m44 = value;
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x000C3456 File Offset: 0x000C1A56
		internal void SetScaleMatrix(ref Vector3D scale)
		{
			this._m11 = scale.X;
			this._m22 = scale.Y;
			this._m33 = scale.Z;
			this._m44 = 1.0;
			this.IsDistinguishedIdentity = false;
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x000C3494 File Offset: 0x000C1A94
		internal void SetScaleMatrix(ref Vector3D scale, ref Point3D center)
		{
			this._m11 = scale.X;
			this._m22 = scale.Y;
			this._m33 = scale.Z;
			this._m44 = 1.0;
			this._offsetX = center.X - center.X * scale.X;
			this._offsetY = center.Y - center.Y * scale.Y;
			this._offsetZ = center.Z - center.Z * scale.Z;
			this.IsDistinguishedIdentity = false;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x000C352C File Offset: 0x000C1B2C
		internal void SetTranslationMatrix(ref Vector3D offset)
		{
			this._m11 = (this._m22 = (this._m33 = (this._m44 = 1.0)));
			this._offsetX = offset.X;
			this._offsetY = offset.Y;
			this._offsetZ = offset.Z;
			this.IsDistinguishedIdentity = false;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x000C3590 File Offset: 0x000C1B90
		internal static Matrix3D CreateRotationMatrix(ref Quaternion quaternion, ref Point3D center)
		{
			Matrix3D matrix3D = Matrix3D.s_identity;
			matrix3D.IsDistinguishedIdentity = false;
			double num = quaternion.X + quaternion.X;
			double num2 = quaternion.Y + quaternion.Y;
			double num3 = quaternion.Z + quaternion.Z;
			double num4 = quaternion.X * num;
			double num5 = quaternion.X * num2;
			double num6 = quaternion.X * num3;
			double num7 = quaternion.Y * num2;
			double num8 = quaternion.Y * num3;
			double num9 = quaternion.Z * num3;
			double num10 = quaternion.W * num;
			double num11 = quaternion.W * num2;
			double num12 = quaternion.W * num3;
			matrix3D._m11 = 1.0 - (num7 + num9);
			matrix3D._m12 = num5 + num12;
			matrix3D._m13 = num6 - num11;
			matrix3D._m21 = num5 - num12;
			matrix3D._m22 = 1.0 - (num4 + num9);
			matrix3D._m23 = num8 + num10;
			matrix3D._m31 = num6 + num11;
			matrix3D._m32 = num8 - num10;
			matrix3D._m33 = 1.0 - (num4 + num7);
			if (center.X != 0.0 || center.Y != 0.0 || center.Z != 0.0)
			{
				matrix3D._offsetX = -center.X * matrix3D._m11 - center.Y * matrix3D._m21 - center.Z * matrix3D._m31 + center.X;
				matrix3D._offsetY = -center.X * matrix3D._m12 - center.Y * matrix3D._m22 - center.Z * matrix3D._m32 + center.Y;
				matrix3D._offsetZ = -center.X * matrix3D._m13 - center.Y * matrix3D._m23 - center.Z * matrix3D._m33 + center.Z;
			}
			return matrix3D;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x000C379C File Offset: 0x000C1D9C
		internal void MultiplyPoint(ref Point3D point)
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			double x = point.X;
			double y = point.Y;
			double z = point.Z;
			point.X = x * this._m11 + y * this._m21 + z * this._m31 + this._offsetX;
			point.Y = x * this._m12 + y * this._m22 + z * this._m32 + this._offsetY;
			point.Z = x * this._m13 + y * this._m23 + z * this._m33 + this._offsetZ;
			if (!this.IsAffine)
			{
				double num = x * this._m14 + y * this._m24 + z * this._m34 + this._m44;
				point.X /= num;
				point.Y /= num;
				point.Z /= num;
			}
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x000C3890 File Offset: 0x000C1E90
		internal void MultiplyPoint(ref Point4D point)
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			double x = point.X;
			double y = point.Y;
			double z = point.Z;
			double w = point.W;
			point.X = x * this._m11 + y * this._m21 + z * this._m31 + w * this._offsetX;
			point.Y = x * this._m12 + y * this._m22 + z * this._m32 + w * this._offsetY;
			point.Z = x * this._m13 + y * this._m23 + z * this._m33 + w * this._offsetZ;
			point.W = x * this._m14 + y * this._m24 + z * this._m34 + w * this._m44;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x000C3968 File Offset: 0x000C1F68
		internal void MultiplyVector(ref Vector3D vector)
		{
			if (this.IsDistinguishedIdentity)
			{
				return;
			}
			double x = vector.X;
			double y = vector.Y;
			double z = vector.Z;
			vector.X = x * this._m11 + y * this._m21 + z * this._m31;
			vector.Y = x * this._m12 + y * this._m22 + z * this._m32;
			vector.Z = x * this._m13 + y * this._m23 + z * this._m33;
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x000C39F4 File Offset: 0x000C1FF4
		internal double GetNormalizedAffineDeterminant()
		{
			double num = this._m12 * this._m23 - this._m22 * this._m13;
			double num2 = this._m32 * this._m13 - this._m12 * this._m33;
			double num3 = this._m22 * this._m33 - this._m32 * this._m23;
			return this._m31 * num + this._m21 * num2 + this._m11 * num3;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x000C3A70 File Offset: 0x000C2070
		internal bool NormalizedAffineInvert()
		{
			double num = this._m12 * this._m23 - this._m22 * this._m13;
			double num2 = this._m32 * this._m13 - this._m12 * this._m33;
			double num3 = this._m22 * this._m33 - this._m32 * this._m23;
			double num4 = this._m31 * num + this._m21 * num2 + this._m11 * num3;
			if (DoubleUtil.IsZero(num4))
			{
				return false;
			}
			double num5 = this._m21 * this._m13 - this._m11 * this._m23;
			double num6 = this._m11 * this._m33 - this._m31 * this._m13;
			double num7 = this._m31 * this._m23 - this._m21 * this._m33;
			double num8 = this._m11 * this._m22 - this._m21 * this._m12;
			double num9 = this._m11 * this._m32 - this._m31 * this._m12;
			double num10 = this._m11 * this._offsetY - this._offsetX * this._m12;
			double num11 = this._m21 * this._m32 - this._m31 * this._m22;
			double num12 = this._m21 * this._offsetY - this._offsetX * this._m22;
			double num13 = this._m31 * this._offsetY - this._offsetX * this._m32;
			double num14 = this._m23 * num10 - this._offsetZ * num8 - this._m13 * num12;
			double num15 = this._m13 * num13 - this._m33 * num10 + this._offsetZ * num9;
			double num16 = this._m33 * num12 - this._offsetZ * num11 - this._m23 * num13;
			double num17 = num8;
			double num18 = -num9;
			double num19 = num11;
			double num20 = 1.0 / num4;
			this._m11 = num3 * num20;
			this._m12 = num2 * num20;
			this._m13 = num * num20;
			this._m21 = num7 * num20;
			this._m22 = num6 * num20;
			this._m23 = num5 * num20;
			this._m31 = num19 * num20;
			this._m32 = num18 * num20;
			this._m33 = num17 * num20;
			this._offsetX = num16 * num20;
			this._offsetY = num15 * num20;
			this._offsetZ = num14 * num20;
			return true;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x000C3CF4 File Offset: 0x000C22F4
		internal bool InvertCore()
		{
			if (this.IsDistinguishedIdentity)
			{
				return true;
			}
			if (this.IsAffine)
			{
				return this.NormalizedAffineInvert();
			}
			double num = this._m13 * this._m24 - this._m23 * this._m14;
			double num2 = this._m13 * this._m34 - this._m33 * this._m14;
			double num3 = this._m13 * this._m44 - this._offsetZ * this._m14;
			double num4 = this._m23 * this._m34 - this._m33 * this._m24;
			double num5 = this._m23 * this._m44 - this._offsetZ * this._m24;
			double num6 = this._m33 * this._m44 - this._offsetZ * this._m34;
			double num7 = this._m22 * num2 - this._m32 * num - this._m12 * num4;
			double num8 = this._m12 * num5 - this._m22 * num3 + this._offsetY * num;
			double num9 = this._m32 * num3 - this._offsetY * num2 - this._m12 * num6;
			double num10 = this._m22 * num6 - this._m32 * num5 + this._offsetY * num4;
			double num11 = this._offsetX * num7 + this._m31 * num8 + this._m21 * num9 + this._m11 * num10;
			if (DoubleUtil.IsZero(num11))
			{
				return false;
			}
			double num12 = this._m11 * num4 - this._m21 * num2 + this._m31 * num;
			double num13 = this._m21 * num3 - this._offsetX * num - this._m11 * num5;
			double num14 = this._m11 * num6 - this._m31 * num3 + this._offsetX * num2;
			double num15 = this._m31 * num5 - this._offsetX * num4 - this._m21 * num6;
			num = this._m11 * this._m22 - this._m21 * this._m12;
			num2 = this._m11 * this._m32 - this._m31 * this._m12;
			num3 = this._m11 * this._offsetY - this._offsetX * this._m12;
			num4 = this._m21 * this._m32 - this._m31 * this._m22;
			num5 = this._m21 * this._offsetY - this._offsetX * this._m22;
			num6 = this._m31 * this._offsetY - this._offsetX * this._m32;
			double num16 = this._m13 * num4 - this._m23 * num2 + this._m33 * num;
			double num17 = this._m23 * num3 - this._offsetZ * num - this._m13 * num5;
			double num18 = this._m13 * num6 - this._m33 * num3 + this._offsetZ * num2;
			double num19 = this._m33 * num5 - this._offsetZ * num4 - this._m23 * num6;
			double num20 = this._m24 * num2 - this._m34 * num - this._m14 * num4;
			double num21 = this._m14 * num5 - this._m24 * num3 + this._m44 * num;
			double num22 = this._m34 * num3 - this._m44 * num2 - this._m14 * num6;
			double num23 = this._m24 * num6 - this._m34 * num5 + this._m44 * num4;
			double num24 = 1.0 / num11;
			this._m11 = num10 * num24;
			this._m12 = num9 * num24;
			this._m13 = num8 * num24;
			this._m14 = num7 * num24;
			this._m21 = num15 * num24;
			this._m22 = num14 * num24;
			this._m23 = num13 * num24;
			this._m24 = num12 * num24;
			this._m31 = num23 * num24;
			this._m32 = num22 * num24;
			this._m33 = num21 * num24;
			this._m34 = num20 * num24;
			this._offsetX = num19 * num24;
			this._offsetY = num18 * num24;
			this._offsetZ = num17 * num24;
			this._m44 = num16 * num24;
			return true;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x000C4134 File Offset: 0x000C2734
		private static Matrix3D CreateIdentity()
		{
			return new Matrix3D(1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0)
			{
				IsDistinguishedIdentity = true
			};
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x000C41E1 File Offset: 0x000C27E1
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x000C41EC File Offset: 0x000C27EC
		private bool IsDistinguishedIdentity
		{
			get
			{
				return !this._isNotKnownToBeIdentity;
			}
			set
			{
				this._isNotKnownToBeIdentity = !value;
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x000C41F8 File Offset: 0x000C27F8
		public static bool operator ==(Matrix3D matrix1, Matrix3D matrix2)
		{
			if (matrix1.IsDistinguishedIdentity || matrix2.IsDistinguishedIdentity)
			{
				return matrix1.IsIdentity == matrix2.IsIdentity;
			}
			return matrix1.M11 == matrix2.M11 && matrix1.M12 == matrix2.M12 && matrix1.M13 == matrix2.M13 && matrix1.M14 == matrix2.M14 && matrix1.M21 == matrix2.M21 && matrix1.M22 == matrix2.M22 && matrix1.M23 == matrix2.M23 && matrix1.M24 == matrix2.M24 && matrix1.M31 == matrix2.M31 && matrix1.M32 == matrix2.M32 && matrix1.M33 == matrix2.M33 && matrix1.M34 == matrix2.M34 && matrix1.OffsetX == matrix2.OffsetX && matrix1.OffsetY == matrix2.OffsetY && matrix1.OffsetZ == matrix2.OffsetZ && matrix1.M44 == matrix2.M44;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x000C4342 File Offset: 0x000C2942
		public static bool operator !=(Matrix3D matrix1, Matrix3D matrix2)
		{
			return !(matrix1 == matrix2);
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x000C4350 File Offset: 0x000C2950
		public static bool Equals(Matrix3D matrix1, Matrix3D matrix2)
		{
			if (matrix1.IsDistinguishedIdentity || matrix2.IsDistinguishedIdentity)
			{
				return matrix1.IsIdentity == matrix2.IsIdentity;
			}
			return matrix1.M11.Equals(matrix2.M11) && matrix1.M12.Equals(matrix2.M12) && matrix1.M13.Equals(matrix2.M13) && matrix1.M14.Equals(matrix2.M14) && matrix1.M21.Equals(matrix2.M21) && matrix1.M22.Equals(matrix2.M22) && matrix1.M23.Equals(matrix2.M23) && matrix1.M24.Equals(matrix2.M24) && matrix1.M31.Equals(matrix2.M31) && matrix1.M32.Equals(matrix2.M32) && matrix1.M33.Equals(matrix2.M33) && matrix1.M34.Equals(matrix2.M34) && matrix1.OffsetX.Equals(matrix2.OffsetX) && matrix1.OffsetY.Equals(matrix2.OffsetY) && matrix1.OffsetZ.Equals(matrix2.OffsetZ) && matrix1.M44.Equals(matrix2.M44);
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x000C4520 File Offset: 0x000C2B20
		public override bool Equals(object o)
		{
			if (o == null || !(o is Matrix3D))
			{
				return false;
			}
			Matrix3D matrix = (Matrix3D)o;
			return Matrix3D.Equals(this, matrix);
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x000C454D File Offset: 0x000C2B4D
		public bool Equals(Matrix3D value)
		{
			return Matrix3D.Equals(this, value);
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x000C455C File Offset: 0x000C2B5C
		public override int GetHashCode()
		{
			if (this.IsDistinguishedIdentity)
			{
				return 0;
			}
			return this.M11.GetHashCode() ^ this.M12.GetHashCode() ^ this.M13.GetHashCode() ^ this.M14.GetHashCode() ^ this.M21.GetHashCode() ^ this.M22.GetHashCode() ^ this.M23.GetHashCode() ^ this.M24.GetHashCode() ^ this.M31.GetHashCode() ^ this.M32.GetHashCode() ^ this.M33.GetHashCode() ^ this.M34.GetHashCode() ^ this.OffsetX.GetHashCode() ^ this.OffsetY.GetHashCode() ^ this.OffsetZ.GetHashCode() ^ this.M44.GetHashCode();
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x000C4664 File Offset: 0x000C2C64
		public static Matrix3D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Matrix3D identity;
			if (text == "Identity")
			{
				identity = Matrix3D.Identity;
			}
			else
			{
				identity = new Matrix3D(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return identity;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x000C4767 File Offset: 0x000C2D67
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x000C4771 File Offset: 0x000C2D71
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x000C477B File Offset: 0x000C2D7B
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x000C4788 File Offset: 0x000C2D88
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
				"}{0}{7:",
				format,
				"}{0}{8:",
				format,
				"}{0}{9:",
				format,
				"}{0}{10:",
				format,
				"}{0}{11:",
				format,
				"}{0}{12:",
				format,
				"}{0}{13:",
				format,
				"}{0}{14:",
				format,
				"}{0}{15:",
				format,
				"}{0}{16:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._m11,
				this._m12,
				this._m13,
				this._m14,
				this._m21,
				this._m22,
				this._m23,
				this._m24,
				this._m31,
				this._m32,
				this._m33,
				this._m34,
				this._offsetX,
				this._offsetY,
				this._offsetZ,
				this._m44
			});
		}

		// Token: 0x04000E1A RID: 3610
		private double _m11;

		// Token: 0x04000E1B RID: 3611
		private double _m12;

		// Token: 0x04000E1C RID: 3612
		private double _m13;

		// Token: 0x04000E1D RID: 3613
		private double _m14;

		// Token: 0x04000E1E RID: 3614
		private double _m21;

		// Token: 0x04000E1F RID: 3615
		private double _m22;

		// Token: 0x04000E20 RID: 3616
		private double _m23;

		// Token: 0x04000E21 RID: 3617
		private double _m24;

		// Token: 0x04000E22 RID: 3618
		private double _m31;

		// Token: 0x04000E23 RID: 3619
		private double _m32;

		// Token: 0x04000E24 RID: 3620
		private double _m33;

		// Token: 0x04000E25 RID: 3621
		private double _m34;

		// Token: 0x04000E26 RID: 3622
		private double _offsetX;

		// Token: 0x04000E27 RID: 3623
		private double _offsetY;

		// Token: 0x04000E28 RID: 3624
		private double _offsetZ;

		// Token: 0x04000E29 RID: 3625
		private double _m44;

		// Token: 0x04000E2A RID: 3626
		private bool _isNotKnownToBeIdentity;

		// Token: 0x04000E2B RID: 3627
		private static readonly Matrix3D s_identity = Matrix3D.CreateIdentity();

		// Token: 0x04000E2C RID: 3628
		private const int c_identityHashCode = 0;
	}
}
