using System;

namespace System.Windows.Media
{
	// Token: 0x020001E7 RID: 487
	public class PointHitTestResult : HitTestResult
	{
		// Token: 0x060017C5 RID: 6085 RVA: 0x000CA5FC File Offset: 0x000C8BFC
		public PointHitTestResult(Visual visualHit, Point pointHit) : base(visualHit)
		{
			this._pointHit = pointHit;
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x000CA60C File Offset: 0x000C8C0C
		public Point PointHit
		{
			get
			{
				return this._pointHit;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x000CA614 File Offset: 0x000C8C14
		public new Visual VisualHit
		{
			get
			{
				return (Visual)base.VisualHit;
			}
		}

		// Token: 0x04000EB6 RID: 3766
		private Point _pointHit;
	}
}
