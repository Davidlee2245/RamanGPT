using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200011E RID: 286
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("Left")]
	[Name("LeftSelection")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class LeftSelectionMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x0600093F RID: 2367 RVA: 0x0002A090 File Offset: 0x00028290
		[ImportingConstructor]
		private LeftSelectionMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002A0A6 File Offset: 0x000282A6
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new LeftSelectionMargin(this.wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, this.editorOperationsFactoryService.GetEditorOperations(wpfTextViewHost.TextView));
		}

		// Token: 0x04000308 RID: 776
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;

		// Token: 0x04000309 RID: 777
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
