using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000267 RID: 615
	// (Invoke) Token: 0x06001BE3 RID: 7139
	internal unsafe delegate LsErr EnumText(IntPtr pols, Plsrun plsrun, int cpFirst, int dcp, char* pwchText, int cchText, LsTFlow lstFlow, int fReverseOrder, int fGeometryProvided, ref LSPOINT pptStart, ref LsHeights pheights, int dupRun, int glyphBaseRun, int* charWidths, ushort* pClusterMap, ushort* characterProperties, ushort* puglyphs, int* pGlyphAdvances, GlyphOffset* pGlyphOffsets, uint* pGlyphProperties, int glyphCount);
}
