using System;

namespace System.Windows.Input
{
	// Token: 0x020004C2 RID: 1218
	public class ManipulationVelocities
	{
		// Token: 0x060031F6 RID: 12790 RVA: 0x00131FEE File Offset: 0x001305EE
		public ManipulationVelocities(Vector linearVelocity, double angularVelocity, Vector expansionVelocity)
		{
			this.LinearVelocity = linearVelocity;
			this.AngularVelocity = angularVelocity;
			this.ExpansionVelocity = expansionVelocity;
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060031F7 RID: 12791 RVA: 0x0013200B File Offset: 0x0013060B
		// (set) Token: 0x060031F8 RID: 12792 RVA: 0x00132013 File Offset: 0x00130613
		public Vector LinearVelocity { get; private set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060031F9 RID: 12793 RVA: 0x0013201C File Offset: 0x0013061C
		// (set) Token: 0x060031FA RID: 12794 RVA: 0x00132024 File Offset: 0x00130624
		public double AngularVelocity { get; private set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x0013202D File Offset: 0x0013062D
		// (set) Token: 0x060031FC RID: 12796 RVA: 0x00132035 File Offset: 0x00130635
		public Vector ExpansionVelocity { get; private set; }
	}
}
