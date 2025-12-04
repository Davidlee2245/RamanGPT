using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000264 RID: 612
	// (Invoke) Token: 0x06001BDB RID: 7131
	internal unsafe delegate LsErr GetGlyphPositions(IntPtr pols, IntPtr* plsplsruns, int* pcchPlsrun, int plsrunCount, LsDevice device, char* pwchText, ushort* puClusterMap, ushort* puCharProperties, int cchText, ushort* puGlyphs, uint* piGlyphProperties, int glyphCount, LsTFlow textFlow, int* piGlyphAdvances, GlyphOffset* piiGlyphOffsets);
}
