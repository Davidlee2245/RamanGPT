using System;
using MS.Internal.Shaping;

namespace MS.Internal.FontCache
{
	// Token: 0x020002DF RID: 735
	internal sealed class GsubGposTables : IOpenTypeFont
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x000E659C File Offset: 0x000E4B9C
		internal GsubGposTables(FontFaceLayoutInfo layout)
		{
			this._layout = layout;
			this._gsubTable = new FontTable(this._layout.Gsub());
			this._gposTable = new FontTable(this._layout.Gpos());
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000E65D7 File Offset: 0x000E4BD7
		public FontTable GetFontTable(OpenTypeTags TableTag)
		{
			if (TableTag == OpenTypeTags.GPOS)
			{
				return this._gposTable;
			}
			if (TableTag == OpenTypeTags.GSUB)
			{
				return this._gsubTable;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x00087AF7 File Offset: 0x000860F7
		public LayoutOffset GetGlyphPointCoord(ushort Glyph, ushort PointIndex)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000E65FC File Offset: 0x000E4BFC
		public byte[] GetTableCache(OpenTypeTags tableTag)
		{
			return this._layout.GetTableCache(tableTag);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000E660A File Offset: 0x000E4C0A
		public byte[] AllocateTableCache(OpenTypeTags tableTag, int size)
		{
			return this._layout.AllocateTableCache(tableTag, size);
		}

		// Token: 0x04001518 RID: 5400
		private FontTable _gsubTable;

		// Token: 0x04001519 RID: 5401
		private FontTable _gposTable;

		// Token: 0x0400151A RID: 5402
		private FontFaceLayoutInfo _layout;
	}
}
