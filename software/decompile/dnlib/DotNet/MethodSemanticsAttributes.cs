using System;

namespace dnlib.DotNet
{
	// Token: 0x020000EB RID: 235
	[Flags]
	public enum MethodSemanticsAttributes : ushort
	{
		// Token: 0x0400035D RID: 861
		None = 0,
		// Token: 0x0400035E RID: 862
		Setter = 1,
		// Token: 0x0400035F RID: 863
		Getter = 2,
		// Token: 0x04000360 RID: 864
		Other = 4,
		// Token: 0x04000361 RID: 865
		AddOn = 8,
		// Token: 0x04000362 RID: 866
		RemoveOn = 16,
		// Token: 0x04000363 RID: 867
		Fire = 32
	}
}
