using System;

namespace dnlib.DotNet
{
	// Token: 0x020000A9 RID: 169
	public interface IHasConstant : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000804 RID: 2052
		int HasConstantTag { get; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000805 RID: 2053
		// (set) Token: 0x06000806 RID: 2054
		Constant Constant { get; set; }
	}
}
