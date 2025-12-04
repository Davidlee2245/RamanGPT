using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000151 RID: 337
	internal interface IOpenTypeFont
	{
		// Token: 0x06001182 RID: 4482
		FontTable GetFontTable(OpenTypeTags TableTag);

		// Token: 0x06001183 RID: 4483
		LayoutOffset GetGlyphPointCoord(ushort Glyph, ushort PointIndex);

		// Token: 0x06001184 RID: 4484
		byte[] GetTableCache(OpenTypeTags tableTag);

		// Token: 0x06001185 RID: 4485
		byte[] AllocateTableCache(OpenTypeTags tableTag, int size);
	}
}
