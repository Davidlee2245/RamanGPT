using System;

namespace MS.Internal
{
	// Token: 0x02000107 RID: 263
	internal enum CharacterAttributeFlags : ushort
	{
		// Token: 0x040007C1 RID: 1985
		CharacterComplex = 1,
		// Token: 0x040007C2 RID: 1986
		CharacterRTL,
		// Token: 0x040007C3 RID: 1987
		CharacterLineBreak = 4,
		// Token: 0x040007C4 RID: 1988
		CharacterFormatAnchor = 8,
		// Token: 0x040007C5 RID: 1989
		CharacterFastText = 16,
		// Token: 0x040007C6 RID: 1990
		CharacterIdeo = 32,
		// Token: 0x040007C7 RID: 1991
		CharacterExtended = 64,
		// Token: 0x040007C8 RID: 1992
		CharacterSpace = 128,
		// Token: 0x040007C9 RID: 1993
		CharacterDigit = 256,
		// Token: 0x040007CA RID: 1994
		CharacterParaBreak = 512,
		// Token: 0x040007CB RID: 1995
		CharacterCRLF = 1024,
		// Token: 0x040007CC RID: 1996
		CharacterLetter = 2048
	}
}
