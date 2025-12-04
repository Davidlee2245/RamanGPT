using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CB RID: 459
	public abstract class PdbCustomDebugInfo
	{
		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600187F RID: 6271
		public abstract PdbCustomDebugInfoKind Kind { get; }

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001880 RID: 6272
		public abstract Guid Guid { get; }
	}
}
