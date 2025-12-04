using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000479 RID: 1145
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-BottomControl")]
	[Name("hex-ZoomControl")]
	[TextViewRole("hex-Zoomable")]
	[Order(Before = "hex-HorizontalScrollBarContainer")]
	internal sealed class ZoomControlMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002674 RID: 9844 RVA: 0x000A246B File Offset: 0x000A066B
		[ImportingConstructor]
		private ZoomControlMarginProvider(HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000A247A File Offset: 0x000A067A
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new ZoomControlMargin(wpfHexViewHost, this.editorOperationsFactoryService.GetEditorOperations(wpfHexViewHost.HexView));
		}

		// Token: 0x04000EF4 RID: 3828
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
