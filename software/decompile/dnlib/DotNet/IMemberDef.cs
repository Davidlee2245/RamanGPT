using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A1 RID: 161
	public interface IMemberDef : IDnlibDef, ICodedToken, IMDTokenProvider, IFullName, IHasCustomAttribute, IMemberRef, IOwnerModule, IIsTypeOrMethod
	{
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060007FD RID: 2045
		TypeDef DeclaringType { get; }
	}
}
