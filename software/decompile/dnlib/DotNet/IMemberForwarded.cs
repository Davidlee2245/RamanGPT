using System;

namespace dnlib.DotNet
{
	// Token: 0x020000B0 RID: 176
	public interface IMemberForwarded : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName, IMemberRef, IOwnerModule, IIsTypeOrMethod
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000814 RID: 2068
		int MemberForwardedTag { get; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000815 RID: 2069
		// (set) Token: 0x06000816 RID: 2070
		ImplMap ImplMap { get; set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000817 RID: 2071
		bool HasImplMap { get; }
	}
}
