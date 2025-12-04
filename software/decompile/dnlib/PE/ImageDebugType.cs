using System;

namespace dnlib.PE
{
	// Token: 0x02000022 RID: 34
	public enum ImageDebugType : uint
	{
		// Token: 0x04000061 RID: 97
		Unknown,
		// Token: 0x04000062 RID: 98
		Coff,
		// Token: 0x04000063 RID: 99
		CodeView,
		// Token: 0x04000064 RID: 100
		FPO,
		// Token: 0x04000065 RID: 101
		Misc,
		// Token: 0x04000066 RID: 102
		Exception,
		// Token: 0x04000067 RID: 103
		Fixup,
		// Token: 0x04000068 RID: 104
		OmapToSrc,
		// Token: 0x04000069 RID: 105
		OmapFromSrc,
		// Token: 0x0400006A RID: 106
		Borland,
		// Token: 0x0400006B RID: 107
		Reserved10,
		// Token: 0x0400006C RID: 108
		CLSID,
		// Token: 0x0400006D RID: 109
		VcFeature,
		// Token: 0x0400006E RID: 110
		POGO,
		// Token: 0x0400006F RID: 111
		ILTCG,
		// Token: 0x04000070 RID: 112
		MPX,
		// Token: 0x04000071 RID: 113
		Reproducible,
		// Token: 0x04000072 RID: 114
		EmbeddedPortablePdb,
		// Token: 0x04000073 RID: 115
		PdbChecksum = 19U
	}
}
