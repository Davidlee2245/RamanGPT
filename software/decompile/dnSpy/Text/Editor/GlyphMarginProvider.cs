using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000ED RID: 237
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("Left")]
	[Name("Glyph")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	[Order(Before = "LeftSelection")]
	internal sealed class GlyphMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000819 RID: 2073 RVA: 0x0002466C File Offset: 0x0002286C
		[ImportingConstructor]
		private GlyphMarginProvider(IMenuService menuService, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService, [ImportMany] IEnumerable<Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>> glyphMouseProcessorProviders, [ImportMany] IEnumerable<Lazy<IGlyphFactoryProvider, IGlyphMetadata>> glyphFactoryProviders, IMarginContextMenuService marginContextMenuHandlerProviderService)
		{
			this.menuService = menuService;
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
			this.glyphMouseProcessorProviders = Orderer.Order<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>(glyphMouseProcessorProviders).ToArray<Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>>();
			this.glyphFactoryProviders = Orderer.Order<IGlyphFactoryProvider, IGlyphMetadata>(glyphFactoryProviders).ToArray<Lazy<IGlyphFactoryProvider, IGlyphMetadata>>();
			this.marginContextMenuHandlerProviderService = marginContextMenuHandlerProviderService;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000246C0 File Offset: 0x000228C0
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new GlyphMargin(this.menuService, wpfTextViewHost, this.viewTagAggregatorFactoryService, this.editorFormatMapService, this.glyphMouseProcessorProviders, this.glyphFactoryProviders, this.marginContextMenuHandlerProviderService);
		}

		// Token: 0x0400029E RID: 670
		private readonly IMenuService menuService;

		// Token: 0x0400029F RID: 671
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x040002A0 RID: 672
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x040002A1 RID: 673
		private readonly Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] glyphMouseProcessorProviders;

		// Token: 0x040002A2 RID: 674
		private readonly Lazy<IGlyphFactoryProvider, IGlyphMetadata>[] glyphFactoryProviders;

		// Token: 0x040002A3 RID: 675
		private readonly IMarginContextMenuService marginContextMenuHandlerProviderService;
	}
}
