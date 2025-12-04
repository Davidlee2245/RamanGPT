using System;

namespace System.Windows.Media
{
	// Token: 0x02000400 RID: 1024
	public class PointHitTestParameters : HitTestParameters
	{
		// Token: 0x06002B7D RID: 11133 RVA: 0x0011B9AD File Offset: 0x00119FAD
		public PointHitTestParameters(Point point)
		{
			this._hitPoint = point;
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x0011B9BC File Offset: 0x00119FBC
		public Point HitPoint
		{
			get
			{
				return this._hitPoint;
			}
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x0011B9C4 File Offset: 0x00119FC4
		internal void SetHitPoint(Point hitPoint)
		{
			this._hitPoint = hitPoint;
		}

		// Token: 0x04001DCB RID: 7627
		private Point _hitPoint;
	}
}
