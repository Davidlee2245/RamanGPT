using System;

namespace dnlib.DotNet
{
	// Token: 0x020000B3 RID: 179
	public interface IResolutionScope : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600081A RID: 2074
		int ResolutionScopeTag { get; }
	}
}
