using System;
using System.Xaml;
using MS.Internal.Xaml.Runtime;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000DD RID: 221
	internal class FixupTarget : IAddLineInfo
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0003B094 File Offset: 0x00039E94
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x0003B09C File Offset: 0x00039E9C
		public XamlMember Property { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0003B0A5 File Offset: 0x00039EA5
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0003B0AD File Offset: 0x00039EAD
		public object Instance { get; set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0003B0B6 File Offset: 0x00039EB6
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x0003B0BE File Offset: 0x00039EBE
		public string InstanceName { get; set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0003B0C7 File Offset: 0x00039EC7
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0003B0CF File Offset: 0x00039ECF
		public XamlType InstanceType { get; set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0003B0D8 File Offset: 0x00039ED8
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0003B0E0 File Offset: 0x00039EE0
		public int TemporaryCollectionIndex { get; set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0003B0E9 File Offset: 0x00039EE9
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0003B0F1 File Offset: 0x00039EF1
		public int EndInstanceLineNumber { get; set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0003B0FA File Offset: 0x00039EFA
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0003B102 File Offset: 0x00039F02
		public int EndInstanceLinePosition { get; set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0003B10B File Offset: 0x00039F0B
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0003B113 File Offset: 0x00039F13
		public FixupTargetKeyHolder KeyHolder { get; set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0003B11C File Offset: 0x00039F1C
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0003B124 File Offset: 0x00039F24
		public bool InstanceIsOnTheStack { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0003B12D File Offset: 0x00039F2D
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x0003B135 File Offset: 0x00039F35
		public bool InstanceWasGotten { get; set; }

		// Token: 0x060009CF RID: 2511 RVA: 0x0003B13E File Offset: 0x00039F3E
		XamlException IAddLineInfo.WithLineInfo(XamlException ex)
		{
			if (this.EndInstanceLineNumber > 0)
			{
				ex.SetLineInfo(this.EndInstanceLineNumber, this.EndInstanceLinePosition);
			}
			return ex;
		}
	}
}
