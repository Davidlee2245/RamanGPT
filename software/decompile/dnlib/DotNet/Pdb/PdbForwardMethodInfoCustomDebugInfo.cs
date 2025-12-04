using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CE RID: 462
	public sealed class PdbForwardMethodInfoCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x0004D900 File Offset: 0x0004BB00
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.ForwardMethodInfo;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x0004D903 File Offset: 0x0004BB03
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x0004D90A File Offset: 0x0004BB0A
		// (set) Token: 0x0600188F RID: 6287 RVA: 0x0004D912 File Offset: 0x0004BB12
		public IMethodDefOrRef Method
		{
			get
			{
				return this.method;
			}
			set
			{
				this.method = value;
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0004D91B File Offset: 0x0004BB1B
		public PdbForwardMethodInfoCustomDebugInfo()
		{
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0004D923 File Offset: 0x0004BB23
		public PdbForwardMethodInfoCustomDebugInfo(IMethodDefOrRef method)
		{
			this.method = method;
		}

		// Token: 0x040008D4 RID: 2260
		private IMethodDefOrRef method;
	}
}
