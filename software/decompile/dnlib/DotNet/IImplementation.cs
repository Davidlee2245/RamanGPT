using System;

namespace dnlib.DotNet
{
	// Token: 0x020000B1 RID: 177
	public interface IImplementation : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000818 RID: 2072
		int ImplementationTag { get; }
	}
}
