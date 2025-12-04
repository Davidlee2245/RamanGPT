using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FA RID: 250
	[Export(typeof(IGlyphFactoryProvider))]
	[Name("dnSpyGlyphTextViewMarker")]
	[TagType(typeof(GlyphTextMarkerGlyphTag))]
	[ContentType("text")]
	internal sealed class GlyphTextViewMarkerGlyphFactoryProvider : IGlyphFactoryProvider
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x00026EA9 File Offset: 0x000250A9
		[ImportingConstructor]
		private GlyphTextViewMarkerGlyphFactoryProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00026EB8 File Offset: 0x000250B8
		public IGlyphFactory GetGlyphFactory(IWpfTextView view, IWpfTextViewMargin margin)
		{
			if (!view.Roles.ContainsAny(GlyphTextViewMarkerGlyphFactoryProvider.textViewRoles))
			{
				return null;
			}
			return new GlyphTextViewMarkerGlyphFactory(GlyphTextViewMarkerService.GetOrCreate(this.glyphTextMarkerServiceImpl, view));
		}

		// Token: 0x040002CF RID: 719
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;

		// Token: 0x040002D0 RID: 720
		private static readonly string[] textViewRoles = new string[]
		{
			"INTERACTIVE",
			"dnSpy-CanHaveGlyphTextMarkerService"
		};
	}
}
