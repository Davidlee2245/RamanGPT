using System;

namespace dnlib.DotNet
{
	// Token: 0x020000AD RID: 173
	public interface IMemberRefParent : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000811 RID: 2065
		int MemberRefParentTag { get; }
	}
}
