using System;

namespace dnlib.DotNet
{
	// Token: 0x020000FD RID: 253
	[Flags]
	public enum ParamAttributes : ushort
	{
		// Token: 0x0400040C RID: 1036
		In = 1,
		// Token: 0x0400040D RID: 1037
		Out = 2,
		// Token: 0x0400040E RID: 1038
		Lcid = 4,
		// Token: 0x0400040F RID: 1039
		Retval = 8,
		// Token: 0x04000410 RID: 1040
		Optional = 16,
		// Token: 0x04000411 RID: 1041
		HasDefault = 4096,
		// Token: 0x04000412 RID: 1042
		HasFieldMarshal = 8192
	}
}
