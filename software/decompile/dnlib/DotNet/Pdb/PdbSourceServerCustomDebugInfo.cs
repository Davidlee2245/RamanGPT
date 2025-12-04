using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DF RID: 479
	public sealed class PdbSourceServerCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x0004DD55 File Offset: 0x0004BF55
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.SourceServer;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x0004DD5C File Offset: 0x0004BF5C
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x0004DD63 File Offset: 0x0004BF63
		// (set) Token: 0x060018F3 RID: 6387 RVA: 0x0004DD6B File Offset: 0x0004BF6B
		public byte[] FileBlob { get; set; }

		// Token: 0x060018F4 RID: 6388 RVA: 0x0004DD74 File Offset: 0x0004BF74
		public PdbSourceServerCustomDebugInfo()
		{
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x0004DD7C File Offset: 0x0004BF7C
		public PdbSourceServerCustomDebugInfo(byte[] fileBlob)
		{
			this.FileBlob = fileBlob;
		}
	}
}
