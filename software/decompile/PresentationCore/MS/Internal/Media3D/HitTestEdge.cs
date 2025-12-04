using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace MS.Internal.Media3D
{
	// Token: 0x020001B6 RID: 438
	internal class HitTestEdge
	{
		// Token: 0x0600146C RID: 5228 RVA: 0x000BDB1A File Offset: 0x000BC11A
		public HitTestEdge(Point3D p1, Point3D p2, Point uv1, Point uv2)
		{
			this._p1 = p1;
			this._p2 = p2;
			this._uv1 = uv1;
			this._uv2 = uv2;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000BDB40 File Offset: 0x000BC140
		public void Project(GeneralTransform3DTo2D objectToViewportTransform)
		{
			Point point = objectToViewportTransform.Transform(this._p1);
			Point point2 = objectToViewportTransform.Transform(this._p2);
			this._p1Transformed = new Point(point.X, point.Y);
			this._p2Transformed = new Point(point2.X, point2.Y);
		}

		// Token: 0x04000DD0 RID: 3536
		internal Point3D _p1;

		// Token: 0x04000DD1 RID: 3537
		internal Point3D _p2;

		// Token: 0x04000DD2 RID: 3538
		internal Point _uv1;

		// Token: 0x04000DD3 RID: 3539
		internal Point _uv2;

		// Token: 0x04000DD4 RID: 3540
		internal Point _p1Transformed;

		// Token: 0x04000DD5 RID: 3541
		internal Point _p2Transformed;
	}
}
