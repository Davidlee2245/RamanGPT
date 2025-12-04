using System;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C0 RID: 448
	public abstract class RayHitTestResult : HitTestResult
	{
		// Token: 0x060014B7 RID: 5303 RVA: 0x000BF8A5 File Offset: 0x000BDEA5
		internal RayHitTestResult(Visual3D visualHit, Model3D modelHit) : base(visualHit)
		{
			this._modelHit = modelHit;
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x000BF8B5 File Offset: 0x000BDEB5
		public new Visual3D VisualHit
		{
			get
			{
				return (Visual3D)base.VisualHit;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x000BF8C2 File Offset: 0x000BDEC2
		public Model3D ModelHit
		{
			get
			{
				return this._modelHit;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060014BA RID: 5306
		public abstract Point3D PointHit { get; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060014BB RID: 5307
		public abstract double DistanceToRayOrigin { get; }

		// Token: 0x060014BC RID: 5308
		internal abstract void SetDistanceToRayOrigin(double distance);

		// Token: 0x060014BD RID: 5309 RVA: 0x000BF8CA File Offset: 0x000BDECA
		internal static int CompareByDistanceToRayOrigin(RayHitTestResult x, RayHitTestResult y)
		{
			return Math.Sign(x.DistanceToRayOrigin - y.DistanceToRayOrigin);
		}

		// Token: 0x04000DF8 RID: 3576
		private readonly Model3D _modelHit;
	}
}
