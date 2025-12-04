using System;
using System.Collections.Generic;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000B5 RID: 181
	public interface IHasCustomDebugInformation
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600081E RID: 2078
		int HasCustomDebugInformationTag { get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600081F RID: 2079
		IList<PdbCustomDebugInfo> CustomDebugInfos { get; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000820 RID: 2080
		bool HasCustomDebugInfos { get; }
	}
}
