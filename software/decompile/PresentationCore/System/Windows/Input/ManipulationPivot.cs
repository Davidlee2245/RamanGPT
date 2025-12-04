using System;

namespace System.Windows.Input
{
	// Token: 0x020004C0 RID: 1216
	public class ManipulationPivot
	{
		// Token: 0x060031E7 RID: 12775 RVA: 0x00084533 File Offset: 0x00082B33
		public ManipulationPivot()
		{
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x00131F4D File Offset: 0x0013054D
		public ManipulationPivot(Point center, double radius)
		{
			this.Center = center;
			this.Radius = radius;
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x00131F63 File Offset: 0x00130563
		// (set) Token: 0x060031EA RID: 12778 RVA: 0x00131F6B File Offset: 0x0013056B
		public Point Center { get; set; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x00131F74 File Offset: 0x00130574
		// (set) Token: 0x060031EC RID: 12780 RVA: 0x00131F7C File Offset: 0x0013057C
		public double Radius { get; set; }
	}
}
