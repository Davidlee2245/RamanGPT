using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000185 RID: 389
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("BottomControl")]
	[Name("ZoomControl")]
	[ContentType("text")]
	[TextViewRole("ZOOMABLE")]
	[Order(Before = "HorizontalScrollBarContainer")]
	internal sealed class ZoomControlMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000D26 RID: 3366 RVA: 0x0003C9F8 File Offset: 0x0003ABF8
		[ImportingConstructor]
		private ZoomControlMarginProvider(IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0003CA07 File Offset: 0x0003AC07
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new ZoomControlMargin(wpfTextViewHost, this.editorOperationsFactoryService.GetEditorOperations(wpfTextViewHost.TextView));
		}

		// Token: 0x0400049C RID: 1180
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
