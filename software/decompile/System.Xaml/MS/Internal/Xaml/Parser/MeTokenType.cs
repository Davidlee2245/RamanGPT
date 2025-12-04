using System;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C6 RID: 198
	internal enum MeTokenType
	{
		// Token: 0x04000416 RID: 1046
		None,
		// Token: 0x04000417 RID: 1047
		Open = 123,
		// Token: 0x04000418 RID: 1048
		Close = 125,
		// Token: 0x04000419 RID: 1049
		EqualSign = 61,
		// Token: 0x0400041A RID: 1050
		Comma = 44,
		// Token: 0x0400041B RID: 1051
		TypeName,
		// Token: 0x0400041C RID: 1052
		PropertyName,
		// Token: 0x0400041D RID: 1053
		String,
		// Token: 0x0400041E RID: 1054
		QuotedMarkupExtension
	}
}
