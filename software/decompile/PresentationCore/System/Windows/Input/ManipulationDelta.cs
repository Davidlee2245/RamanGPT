using System;

namespace System.Windows.Input
{
	// Token: 0x020004C1 RID: 1217
	public class ManipulationDelta
	{
		// Token: 0x060031ED RID: 12781 RVA: 0x00131F85 File Offset: 0x00130585
		public ManipulationDelta(Vector translation, double rotation, Vector scale, Vector expansion)
		{
			this.Translation = translation;
			this.Rotation = rotation;
			this.Scale = scale;
			this.Expansion = expansion;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x00131FAA File Offset: 0x001305AA
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x00131FB2 File Offset: 0x001305B2
		public Vector Translation { get; private set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x00131FBB File Offset: 0x001305BB
		// (set) Token: 0x060031F1 RID: 12785 RVA: 0x00131FC3 File Offset: 0x001305C3
		public double Rotation { get; private set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x00131FCC File Offset: 0x001305CC
		// (set) Token: 0x060031F3 RID: 12787 RVA: 0x00131FD4 File Offset: 0x001305D4
		public Vector Scale { get; private set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x00131FDD File Offset: 0x001305DD
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x00131FE5 File Offset: 0x001305E5
		public Vector Expansion { get; private set; }
	}
}
