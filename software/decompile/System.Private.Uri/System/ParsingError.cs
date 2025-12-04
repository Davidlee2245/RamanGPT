using System;

namespace System
{
	// Token: 0x0200001B RID: 27
	internal enum ParsingError
	{
		// Token: 0x040000A9 RID: 169
		None,
		// Token: 0x040000AA RID: 170
		BadFormat,
		// Token: 0x040000AB RID: 171
		BadScheme,
		// Token: 0x040000AC RID: 172
		BadAuthority,
		// Token: 0x040000AD RID: 173
		EmptyUriString,
		// Token: 0x040000AE RID: 174
		LastRelativeUriOkErrIndex = 4,
		// Token: 0x040000AF RID: 175
		SchemeLimit,
		// Token: 0x040000B0 RID: 176
		SizeLimit,
		// Token: 0x040000B1 RID: 177
		MustRootedPath,
		// Token: 0x040000B2 RID: 178
		BadHostName,
		// Token: 0x040000B3 RID: 179
		NonEmptyHost,
		// Token: 0x040000B4 RID: 180
		BadPort,
		// Token: 0x040000B5 RID: 181
		BadAuthorityTerminator,
		// Token: 0x040000B6 RID: 182
		CannotCreateRelative
	}
}
