using System;

namespace dnlib.DotNet
{
	// Token: 0x020000AB RID: 171
	public interface IHasFieldMarshal : ICodedToken, IMDTokenProvider, IHasCustomAttribute, IHasConstant, IFullName
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600080A RID: 2058
		int HasFieldMarshalTag { get; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600080B RID: 2059
		// (set) Token: 0x0600080C RID: 2060
		MarshalType MarshalType { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600080D RID: 2061
		bool HasMarshalType { get; }
	}
}
