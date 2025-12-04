using System;

namespace dnlib.DotNet
{
	// Token: 0x020000AE RID: 174
	public interface IHasSemantic : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName, IMemberRef, IOwnerModule, IIsTypeOrMethod
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000812 RID: 2066
		int HasSemanticTag { get; }
	}
}
