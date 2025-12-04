using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000430 RID: 1072
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-Left")]
	[Name("hex-Glyph")]
	[TextViewRole("hex-Interactive")]
	[TextViewRole("hex-CanHaveGlyphMargin")]
	[Order(Before = "hex-LeftSelection")]
	internal sealed class GlyphMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002406 RID: 9222 RVA: 0x00095D1C File Offset: 0x00093F1C
		[ImportingConstructor]
		private GlyphMarginProvider(IMenuService menuService, HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService, HexEditorFormatMapService editorFormatMapService, [ImportMany] IEnumerable<Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>> glyphMouseProcessorProviders, [ImportMany] IEnumerable<Lazy<HexGlyphFactoryProvider, IGlyphMetadata>> glyphFactoryProviders, HexMarginContextMenuService marginContextMenuHandlerProviderService)
		{
			this.menuService = menuService;
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
			this.glyphMouseProcessorProviders = Orderer.Order<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>(glyphMouseProcessorProviders).ToArray<Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>>();
			this.glyphFactoryProviders = Orderer.Order<HexGlyphFactoryProvider, IGlyphMetadata>(glyphFactoryProviders).ToArray<Lazy<HexGlyphFactoryProvider, IGlyphMetadata>>();
			this.marginContextMenuHandlerProviderService = marginContextMenuHandlerProviderService;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x00095D70 File Offset: 0x00093F70
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new HexGlyphMargin(this.menuService, wpfHexViewHost, this.viewTagAggregatorFactoryService, this.editorFormatMapService, this.glyphMouseProcessorProviders, this.glyphFactoryProviders, this.marginContextMenuHandlerProviderService);
		}

		// Token: 0x04000DFC RID: 3580
		private readonly IMenuService menuService;

		// Token: 0x04000DFD RID: 3581
		private readonly HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000DFE RID: 3582
		private readonly HexEditorFormatMapService editorFormatMapService;

		// Token: 0x04000DFF RID: 3583
		private readonly Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] glyphMouseProcessorProviders;

		// Token: 0x04000E00 RID: 3584
		private readonly Lazy<HexGlyphFactoryProvider, IGlyphMetadata>[] glyphFactoryProviders;

		// Token: 0x04000E01 RID: 3585
		private readonly HexMarginContextMenuService marginContextMenuHandlerProviderService;
	}
}
