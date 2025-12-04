using System;

namespace System
{
	// Token: 0x0200000A RID: 10
	[Flags]
	public enum GenericUriParserOptions
	{
		// Token: 0x0400000A RID: 10
		Default = 0,
		// Token: 0x0400000B RID: 11
		GenericAuthority = 1,
		// Token: 0x0400000C RID: 12
		AllowEmptyAuthority = 2,
		// Token: 0x0400000D RID: 13
		NoUserInfo = 4,
		// Token: 0x0400000E RID: 14
		NoPort = 8,
		// Token: 0x0400000F RID: 15
		NoQuery = 16,
		// Token: 0x04000010 RID: 16
		NoFragment = 32,
		// Token: 0x04000011 RID: 17
		DontConvertPathBackslashes = 64,
		// Token: 0x04000012 RID: 18
		DontCompressPath = 128,
		// Token: 0x04000013 RID: 19
		DontUnescapePathDotsAndSlashes = 256,
		// Token: 0x04000014 RID: 20
		Idn = 512,
		// Token: 0x04000015 RID: 21
		IriParsing = 1024
	}
}
