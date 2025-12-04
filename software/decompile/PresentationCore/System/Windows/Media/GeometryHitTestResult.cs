using System;

namespace System.Windows.Media
{
	// Token: 0x02000409 RID: 1033
	public class GeometryHitTestResult : HitTestResult
	{
		// Token: 0x06002BAD RID: 11181 RVA: 0x0011C246 File Offset: 0x0011A846
		public GeometryHitTestResult(Visual visualHit, IntersectionDetail intersectionDetail) : base(visualHit)
		{
			this._intersectionDetail = intersectionDetail;
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06002BAE RID: 11182 RVA: 0x0011C256 File Offset: 0x0011A856
		public IntersectionDetail IntersectionDetail
		{
			get
			{
				return this._intersectionDetail;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06002BAF RID: 11183 RVA: 0x000CA614 File Offset: 0x000C8C14
		public new Visual VisualHit
		{
			get
			{
				return (Visual)base.VisualHit;
			}
		}

		// Token: 0x04001DEC RID: 7660
		private IntersectionDetail _intersectionDetail;
	}
}
