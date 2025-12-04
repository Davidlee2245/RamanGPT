using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E2 RID: 482
	public sealed class PdbIteratorMethodCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x0004DE01 File Offset: 0x0004C001
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.IteratorMethod;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x0004DE08 File Offset: 0x0004C008
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0004DE0F File Offset: 0x0004C00F
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x0004DE17 File Offset: 0x0004C017
		public MethodDef KickoffMethod { get; set; }

		// Token: 0x06001904 RID: 6404 RVA: 0x0004DE20 File Offset: 0x0004C020
		public PdbIteratorMethodCustomDebugInfo()
		{
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x0004DE28 File Offset: 0x0004C028
		public PdbIteratorMethodCustomDebugInfo(MethodDef kickoffMethod)
		{
			this.KickoffMethod = kickoffMethod;
		}
	}
}
