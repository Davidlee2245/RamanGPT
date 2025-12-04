using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000263 RID: 611
	// (Invoke) Token: 0x06001BD7 RID: 7127
	internal unsafe delegate LsErr GetGlyphsRedefined(IntPtr pols, IntPtr* plsplsruns, int* pcchPlsrun, int plsrunCount, char* pwchText, int cchText, LsTFlow textFlow, ushort* puGlyphsBuffer, uint* piGlyphPropsBuffer, int cgiGlyphBuffers, ref int fIsGlyphBuffersUsed, ushort* puClusterMap, ushort* puCharProperties, int* pfCanGlyphAlone, ref int glyphCount);
}
