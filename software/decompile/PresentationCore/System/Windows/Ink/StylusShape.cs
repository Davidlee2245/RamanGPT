using System;
using System.Windows.Media;
using MS.Internal;

namespace System.Windows.Ink
{
	// Token: 0x02000334 RID: 820
	public abstract class StylusShape
	{
		// Token: 0x06002297 RID: 8855 RVA: 0x000F64DB File Offset: 0x000F4ADB
		internal StylusShape()
		{
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000F64F0 File Offset: 0x000F4AF0
		internal StylusShape(StylusTip tip, double width, double height, double rotation)
		{
			if (double.IsNaN(width) || double.IsInfinity(width) || width < DrawingAttributes.MinWidth || width > DrawingAttributes.MaxWidth)
			{
				throw new ArgumentOutOfRangeException("width");
			}
			if (double.IsNaN(height) || double.IsInfinity(height) || height < DrawingAttributes.MinHeight || height > DrawingAttributes.MaxHeight)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			if (double.IsNaN(rotation) || double.IsInfinity(rotation))
			{
				throw new ArgumentOutOfRangeException("rotation");
			}
			if (!StylusTipHelper.IsDefined(tip))
			{
				throw new ArgumentOutOfRangeException("tip");
			}
			this.m_width = width;
			this.m_height = height;
			this.m_rotation = ((rotation == 0.0) ? 0.0 : (rotation % 360.0));
			this.m_tip = tip;
			if (tip == StylusTip.Rectangle)
			{
				this.ComputeRectangleVertices();
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x000F65DC File Offset: 0x000F4BDC
		public double Width
		{
			get
			{
				return this.m_width;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000F65E4 File Offset: 0x000F4BE4
		public double Height
		{
			get
			{
				return this.m_height;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600229B RID: 8859 RVA: 0x000F65EC File Offset: 0x000F4BEC
		public double Rotation
		{
			get
			{
				return this.m_rotation;
			}
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x000F65F4 File Offset: 0x000F4BF4
		internal Vector[] GetVerticesAsVectors()
		{
			Vector[] array;
			if (this.m_vertices != null)
			{
				array = new Vector[this.m_vertices.Length];
				if (this._transform.IsIdentity)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = (Vector)this.m_vertices[i];
					}
				}
				else
				{
					for (int j = 0; j < array.Length; j++)
					{
						array[j] = this._transform.Transform((Vector)this.m_vertices[j]);
					}
					this.FixCounterClockwiseVertices(array);
				}
			}
			else
			{
				Point[] bezierControlPoints = this.GetBezierControlPoints();
				array = new Vector[bezierControlPoints.Length];
				for (int k = 0; k < array.Length; k++)
				{
					array[k] = (Vector)bezierControlPoints[k];
				}
			}
			return array;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600229D RID: 8861 RVA: 0x000F66BE File Offset: 0x000F4CBE
		// (set) Token: 0x0600229E RID: 8862 RVA: 0x000F66C6 File Offset: 0x000F4CC6
		internal Matrix Transform
		{
			get
			{
				return this._transform;
			}
			set
			{
				this._transform = value;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x000F66CF File Offset: 0x000F4CCF
		internal bool IsEllipse
		{
			get
			{
				return this.m_vertices == null;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x000F66DA File Offset: 0x000F4CDA
		internal bool IsPolygon
		{
			get
			{
				return this.m_vertices != null;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060022A1 RID: 8865 RVA: 0x000F66E8 File Offset: 0x000F4CE8
		internal Rect BoundingBox
		{
			get
			{
				Rect empty;
				if (this.IsPolygon)
				{
					empty = Rect.Empty;
					foreach (Point point in this.m_vertices)
					{
						empty.Union(point);
					}
				}
				else
				{
					empty = new Rect(-(this.m_width * 0.5), -(this.m_height * 0.5), this.m_width, this.m_height);
				}
				return empty;
			}
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000F6760 File Offset: 0x000F4D60
		private void ComputeRectangleVertices()
		{
			Point point = new Point(-(this.m_width * 0.5), -(this.m_height * 0.5));
			this.m_vertices = new Point[]
			{
				point,
				point + new Vector(this.m_width, 0.0),
				point + new Vector(this.m_width, this.m_height),
				point + new Vector(0.0, this.m_height)
			};
			if (!DoubleUtil.IsZero(this.m_rotation))
			{
				Matrix identity = Matrix.Identity;
				identity.Rotate(this.m_rotation);
				identity.Transform(this.m_vertices);
			}
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000F6838 File Offset: 0x000F4E38
		private void FixCounterClockwiseVertices(Vector[] vertices)
		{
			Point point = (Point)vertices[vertices.Length - 1];
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < vertices.Length; i++)
			{
				Point point2 = (Point)vertices[i];
				double num3 = Vector.Determinant(point2 - point, (Point)vertices[(i + 1) % vertices.Length] - point2);
				if (0.0 > num3)
				{
					num++;
				}
				else if (0.0 < num3)
				{
					num2++;
				}
				point = point2;
			}
			if (num == vertices.Length)
			{
				int num4 = vertices.Length - 1;
				for (int j = 0; j < vertices.Length / 2; j++)
				{
					Vector vector = vertices[j];
					vertices[j] = vertices[num4 - j];
					vertices[num4 - j] = vector;
				}
			}
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000F6910 File Offset: 0x000F4F10
		private Point[] GetBezierControlPoints()
		{
			double num = this.m_width / 2.0;
			double num2 = this.m_height / 2.0;
			double num3 = num * 0.5522847498307935;
			double num4 = num2 * 0.5522847498307935;
			Point[] array = new Point[]
			{
				new Point(-num, -num4),
				new Point(-num3, -num2),
				new Point(0.0, -num2),
				new Point(num3, -num2),
				new Point(num, -num4),
				new Point(num, 0.0),
				new Point(num, num4),
				new Point(num3, num2),
				new Point(0.0, num2),
				new Point(-num3, num2),
				new Point(-num, num4),
				new Point(-num, 0.0)
			};
			Matrix trans = Matrix.Identity;
			if (this.m_rotation != 0.0)
			{
				trans.Rotate(this.m_rotation);
			}
			if (!this._transform.IsIdentity)
			{
				trans *= this._transform;
			}
			if (!trans.IsIdentity)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = trans.Transform(array[i]);
				}
			}
			return array;
		}

		// Token: 0x04001651 RID: 5713
		private double m_width;

		// Token: 0x04001652 RID: 5714
		private double m_height;

		// Token: 0x04001653 RID: 5715
		private double m_rotation;

		// Token: 0x04001654 RID: 5716
		private Point[] m_vertices;

		// Token: 0x04001655 RID: 5717
		private StylusTip m_tip;

		// Token: 0x04001656 RID: 5718
		private Matrix _transform = Matrix.Identity;
	}
}
