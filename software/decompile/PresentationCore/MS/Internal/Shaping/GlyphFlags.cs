using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200016F RID: 367
	[Flags]
	internal enum GlyphFlags : ushort
	{
		// Token: 0x04000C96 RID: 3222
		Unassigned = 0,
		// Token: 0x04000C97 RID: 3223
		Base = 1,
		// Token: 0x04000C98 RID: 3224
		Ligature = 2,
		// Token: 0x04000C99 RID: 3225
		Mark = 3,
		// Token: 0x04000C9A RID: 3226
		Component = 4,
		// Token: 0x04000C9B RID: 3227
		Unresolved = 7,
		// Token: 0x04000C9C RID: 3228
		GlyphTypeMask = 7,
		// Token: 0x04000C9D RID: 3229
		Substituted = 16,
		// Token: 0x04000C9E RID: 3230
		Positioned = 32,
		// Token: 0x04000C9F RID: 3231
		NotChanged = 0,
		// Token: 0x04000CA0 RID: 3232
		CursiveConnected = 64,
		// Token: 0x04000CA1 RID: 3233
		ClusterStart = 256,
		// Token: 0x04000CA2 RID: 3234
		Diacritic = 512,
		// Token: 0x04000CA3 RID: 3235
		ZeroWidth = 1024,
		// Token: 0x04000CA4 RID: 3236
		Missing = 2048,
		// Token: 0x04000CA5 RID: 3237
		InvalidBase = 4096
	}
}
