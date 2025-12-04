using System;
using System.Collections.Generic;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001CD RID: 461
	public sealed class RayHitTestParameters : HitTestParameters3D
	{
		// Token: 0x060016C3 RID: 5827 RVA: 0x000C7DB3 File Offset: 0x000C63B3
		public RayHitTestParameters(Point3D origin, Vector3D direction)
		{
			this._origin = origin;
			this._direction = direction;
			this._isRay = true;
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x000C7DDB File Offset: 0x000C63DB
		public Point3D Origin
		{
			get
			{
				return this._origin;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x000C7DE3 File Offset: 0x000C63E3
		public Vector3D Direction
		{
			get
			{
				return this._direction;
			}
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x000C7DEC File Offset: 0x000C63EC
		internal void ReportResult(MeshGeometry3D meshHit, Point3D pointHit, double distanceToRayOrigin, int vertexIndex1, int vertexIndex2, int vertexIndex3, Point barycentric)
		{
			this.results.Add(new RayMeshGeometry3DHitTestResult(this.CurrentVisual, this.CurrentModel, meshHit, pointHit, distanceToRayOrigin, vertexIndex1, vertexIndex2, vertexIndex3, barycentric));
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x000C7E20 File Offset: 0x000C6420
		internal HitTestResultBehavior RaiseCallback(HitTestResultCallback resultCallback, HitTestFilterCallback filterCallback, HitTestResultBehavior lastResult)
		{
			return this.RaiseCallback(resultCallback, filterCallback, lastResult, 0.0);
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x000C7E34 File Offset: 0x000C6434
		internal HitTestResultBehavior RaiseCallback(HitTestResultCallback resultCallback, HitTestFilterCallback filterCallback, HitTestResultBehavior lastResult, double distanceAdjustment)
		{
			this.results.Sort(new Comparison<RayHitTestResult>(RayHitTestResult.CompareByDistanceToRayOrigin));
			int i = 0;
			int count = this.results.Count;
			while (i < count)
			{
				RayHitTestResult rayHitTestResult = this.results[i];
				rayHitTestResult.SetDistanceToRayOrigin(rayHitTestResult.DistanceToRayOrigin + distanceAdjustment);
				Viewport2DVisual3D viewport2DVisual3D = rayHitTestResult.VisualHit as Viewport2DVisual3D;
				if (viewport2DVisual3D != null)
				{
					Visual visual = viewport2DVisual3D.Visual;
					Point uv;
					if (visual != null && Viewport2DVisual3D.GetIntersectionInfo(rayHitTestResult, out uv))
					{
						Point inPoint = Viewport2DVisual3D.TextureCoordsToVisualCoords(uv, visual);
						GeneralTransform inverse = visual.TransformToOuterSpace().Inverse;
						Point point;
						if (inverse != null && inverse.TryTransform(inPoint, out point) && visual.HitTestPoint(filterCallback, resultCallback, new PointHitTestParameters(point)) == HitTestResultBehavior.Stop)
						{
							return HitTestResultBehavior.Stop;
						}
					}
				}
				if (resultCallback(this.results[i]) == HitTestResultBehavior.Stop)
				{
					return HitTestResultBehavior.Stop;
				}
				i++;
			}
			return lastResult;
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x000C7F0C File Offset: 0x000C650C
		internal void GetLocalLine(out Point3D origin, out Vector3D direction)
		{
			origin = this._origin;
			direction = this._direction;
			bool flag = true;
			if (base.HasWorldTransformMatrix)
			{
				LineUtil.Transform(base.WorldTransformMatrix, ref origin, ref direction, out flag);
			}
			this._isRay = (this._isRay && flag);
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x000C7F58 File Offset: 0x000C6558
		internal void ClearResults()
		{
			if (this.results != null)
			{
				this.results.Clear();
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x000C7F6D File Offset: 0x000C656D
		internal bool IsRay
		{
			get
			{
				return this._isRay;
			}
		}

		// Token: 0x04000E41 RID: 3649
		private readonly Point3D _origin;

		// Token: 0x04000E42 RID: 3650
		private readonly Vector3D _direction;

		// Token: 0x04000E43 RID: 3651
		private readonly List<RayHitTestResult> results = new List<RayHitTestResult>();

		// Token: 0x04000E44 RID: 3652
		private bool _isRay;
	}
}
