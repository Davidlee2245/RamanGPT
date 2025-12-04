using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045C RID: 1116
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-Left")]
	[Name("hex-LeftSelection")]
	[TextViewRole("hex-Interactive")]
	internal sealed class LeftSelectionMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x0600255F RID: 9567 RVA: 0x0009D9F0 File Offset: 0x0009BBF0
		[ImportingConstructor]
		private LeftSelectionMarginProvider(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x0009DA06 File Offset: 0x0009BC06
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new LeftSelectionMargin(this.wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, this.editorOperationsFactoryService.GetEditorOperations(wpfHexViewHost.HexView));
		}

		// Token: 0x04000E76 RID: 3702
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;

		// Token: 0x04000E77 RID: 3703
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
