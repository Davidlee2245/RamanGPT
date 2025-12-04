using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001FB RID: 507
	[DebuggerDisplay("({StartLine}, {StartColumn}) - ({EndLine}, {EndColumn}) {Document.Url}")]
	public sealed class SequencePoint
	{
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x0004F2B2 File Offset: 0x0004D4B2
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x0004F2BA File Offset: 0x0004D4BA
		public PdbDocument Document { get; set; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0004F2C3 File Offset: 0x0004D4C3
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x0004F2CB File Offset: 0x0004D4CB
		public int StartLine { get; set; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x0004F2D4 File Offset: 0x0004D4D4
		// (set) Token: 0x060019C2 RID: 6594 RVA: 0x0004F2DC File Offset: 0x0004D4DC
		public int StartColumn { get; set; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0004F2E5 File Offset: 0x0004D4E5
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x0004F2ED File Offset: 0x0004D4ED
		public int EndLine { get; set; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0004F2F6 File Offset: 0x0004D4F6
		// (set) Token: 0x060019C6 RID: 6598 RVA: 0x0004F2FE File Offset: 0x0004D4FE
		public int EndColumn { get; set; }

		// Token: 0x060019C7 RID: 6599 RVA: 0x0004F308 File Offset: 0x0004D508
		public SequencePoint Clone()
		{
			return new SequencePoint
			{
				Document = this.Document,
				StartLine = this.StartLine,
				StartColumn = this.StartColumn,
				EndLine = this.EndLine,
				EndColumn = this.EndColumn
			};
		}
	}
}
