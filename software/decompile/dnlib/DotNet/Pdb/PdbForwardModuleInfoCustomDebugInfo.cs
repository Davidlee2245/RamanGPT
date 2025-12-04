using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CF RID: 463
	public sealed class PdbForwardModuleInfoCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x0004D932 File Offset: 0x0004BB32
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.ForwardModuleInfo;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x0004D935 File Offset: 0x0004BB35
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x0004D93C File Offset: 0x0004BB3C
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x0004D944 File Offset: 0x0004BB44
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

		// Token: 0x06001896 RID: 6294 RVA: 0x0004D94D File Offset: 0x0004BB4D
		public PdbForwardModuleInfoCustomDebugInfo()
		{
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x0004D955 File Offset: 0x0004BB55
		public PdbForwardModuleInfoCustomDebugInfo(IMethodDefOrRef method)
		{
			this.method = method;
		}

		// Token: 0x040008D5 RID: 2261
		private IMethodDefOrRef method;
	}
}
