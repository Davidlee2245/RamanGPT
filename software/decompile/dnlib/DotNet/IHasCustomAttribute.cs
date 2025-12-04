using System;

namespace dnlib.DotNet
{
	// Token: 0x020000AA RID: 170
	public interface IHasCustomAttribute : ICodedToken, IMDTokenProvider
	{
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000807 RID: 2055
		int HasCustomAttributeTag { get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000808 RID: 2056
		CustomAttributeCollection CustomAttributes { get; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000809 RID: 2057
		bool HasCustomAttributes { get; }
	}
}
