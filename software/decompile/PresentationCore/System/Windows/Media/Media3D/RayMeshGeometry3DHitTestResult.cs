using System;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000727 RID: 1831
	public sealed class RayMeshGeometry3DHitTestResult : RayHitTestResult
	{
		// Token: 0x060046F2 RID: 18162 RVA: 0x001749C0 File Offset: 0x00172FC0
		internal RayMeshGeometry3DHitTestResult(Visual3D visualHit, Model3D modelHit, MeshGeometry3D meshHit, Point3D pointHit, double distanceToRayOrigin, int vertexIndex1, int vertexIndex2, int vertexIndex3, Point barycentricCoordinate) : base(visualHit, modelHit)
		{
			this._meshHit = meshHit;
			this._pointHit = pointHit;
			this._distanceToRayOrigin = distanceToRayOrigin;
			this._vertexIndex1 = vertexIndex1;
			this._vertexIndex2 = vertexIndex2;
			this._vertexIndex3 = vertexIndex3;
			this._barycentricCoordinate = barycentricCoordinate;
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060046F3 RID: 18163 RVA: 0x00174A0C File Offset: 0x0017300C
		public override Point3D PointHit
		{
			get
			{
				return this._pointHit;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x060046F4 RID: 18164 RVA: 0x00174A14 File Offset: 0x00173014
		public override double DistanceToRayOrigin
		{
			get
			{
				return this._distanceToRayOrigin;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x060046F5 RID: 18165 RVA: 0x00174A1C File Offset: 0x0017301C
		public int VertexIndex1
		{
			get
			{
				return this._vertexIndex1;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060046F6 RID: 18166 RVA: 0x00174A24 File Offset: 0x00173024
		public int VertexIndex2
		{
			get
			{
				return this._vertexIndex2;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060046F7 RID: 18167 RVA: 0x00174A2C File Offset: 0x0017302C
		public int VertexIndex3
		{
			get
			{
				return this._vertexIndex3;
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060046F8 RID: 18168 RVA: 0x00174A34 File Offset: 0x00173034
		public double VertexWeight1
		{
			get
			{
				return 1.0 - this.VertexWeight2 - this.VertexWeight3;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x060046F9 RID: 18169 RVA: 0x00174A50 File Offset: 0x00173050
		public double VertexWeight2
		{
			get
			{
				return this._barycentricCoordinate.X;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x060046FA RID: 18170 RVA: 0x00174A6C File Offset: 0x0017306C
		public double VertexWeight3
		{
			get
			{
				return this._barycentricCoordinate.Y;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x060046FB RID: 18171 RVA: 0x00174A87 File Offset: 0x00173087
		public MeshGeometry3D MeshHit
		{
			get
			{
				return this._meshHit;
			}
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x00174A8F File Offset: 0x0017308F
		internal override void SetDistanceToRayOrigin(double distance)
		{
			this._distanceToRayOrigin = distance;
		}

		// Token: 0x04002C8B RID: 11403
		private double _distanceToRayOrigin;

		// Token: 0x04002C8C RID: 11404
		private readonly int _vertexIndex1;

		// Token: 0x04002C8D RID: 11405
		private readonly int _vertexIndex2;

		// Token: 0x04002C8E RID: 11406
		private readonly int _vertexIndex3;

		// Token: 0x04002C8F RID: 11407
		private readonly Point _barycentricCoordinate;

		// Token: 0x04002C90 RID: 11408
		private readonly MeshGeometry3D _meshHit;

		// Token: 0x04002C91 RID: 11409
		private readonly Point3D _pointHit;
	}
}
