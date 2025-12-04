using System;
using System.Windows;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FB RID: 251
	internal sealed class GlyphTextViewMarkerGlyphFactory : IGlyphFactory
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x00026EFC File Offset: 0x000250FC
		public GlyphTextViewMarkerGlyphFactory(GlyphTextViewMarkerService service)
		{
			this.service = service;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00026F0C File Offset: 0x0002510C
		public UIElement GenerateGlyph(IWpfTextViewLine line, IGlyphTag tag)
		{
			GlyphTextMarkerGlyphTag glyphTag = tag as GlyphTextMarkerGlyphTag;
			if (glyphTag == null)
			{
				return null;
			}
			return this.service.GenerateGlyph(line, glyphTag);
		}

		// Token: 0x040002D1 RID: 721
		private readonly GlyphTextViewMarkerService service;
	}
}
