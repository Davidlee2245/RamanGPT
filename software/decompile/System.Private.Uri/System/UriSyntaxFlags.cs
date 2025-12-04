using System;

namespace System
{
	// Token: 0x0200002C RID: 44
	[Flags]
	internal enum UriSyntaxFlags
	{
		// Token: 0x040000E5 RID: 229
		None = 0,
		// Token: 0x040000E6 RID: 230
		MustHaveAuthority = 1,
		// Token: 0x040000E7 RID: 231
		OptionalAuthority = 2,
		// Token: 0x040000E8 RID: 232
		MayHaveUserInfo = 4,
		// Token: 0x040000E9 RID: 233
		MayHavePort = 8,
		// Token: 0x040000EA RID: 234
		MayHavePath = 16,
		// Token: 0x040000EB RID: 235
		MayHaveQuery = 32,
		// Token: 0x040000EC RID: 236
		MayHaveFragment = 64,
		// Token: 0x040000ED RID: 237
		AllowEmptyHost = 128,
		// Token: 0x040000EE RID: 238
		AllowUncHost = 256,
		// Token: 0x040000EF RID: 239
		AllowDnsHost = 512,
		// Token: 0x040000F0 RID: 240
		AllowIPv4Host = 1024,
		// Token: 0x040000F1 RID: 241
		AllowIPv6Host = 2048,
		// Token: 0x040000F2 RID: 242
		AllowAnInternetHost = 3584,
		// Token: 0x040000F3 RID: 243
		AllowAnyOtherHost = 4096,
		// Token: 0x040000F4 RID: 244
		FileLikeUri = 8192,
		// Token: 0x040000F5 RID: 245
		MailToLikeUri = 16384,
		// Token: 0x040000F6 RID: 246
		V1_UnknownUri = 65536,
		// Token: 0x040000F7 RID: 247
		SimpleUserSyntax = 131072,
		// Token: 0x040000F8 RID: 248
		BuiltInSyntax = 262144,
		// Token: 0x040000F9 RID: 249
		ParserSchemeOnly = 524288,
		// Token: 0x040000FA RID: 250
		AllowDOSPath = 1048576,
		// Token: 0x040000FB RID: 251
		PathIsRooted = 2097152,
		// Token: 0x040000FC RID: 252
		ConvertPathSlashes = 4194304,
		// Token: 0x040000FD RID: 253
		CompressPath = 8388608,
		// Token: 0x040000FE RID: 254
		CanonicalizeAsFilePath = 16777216,
		// Token: 0x040000FF RID: 255
		UnEscapeDotsAndSlashes = 33554432,
		// Token: 0x04000100 RID: 256
		AllowIdn = 67108864,
		// Token: 0x04000101 RID: 257
		AllowIriParsing = 268435456
	}
}
