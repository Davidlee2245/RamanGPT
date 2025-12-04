using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015C RID: 348
	[Export(typeof(IWpfTextViewCreationListener))]
	[ContentType("text")]
	[TextViewRole("ANALYZABLE")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class TextMarkerServiceWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x06000B83 RID: 2947 RVA: 0x0003541D File Offset: 0x0003361D
		[ImportingConstructor]
		private TextMarkerServiceWpfTextViewCreationListener(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00035433 File Offset: 0x00033633
		public void TextViewCreated(IWpfTextView textView)
		{
			new TextMarkerService(textView, this.viewTagAggregatorFactoryService.CreateTagAggregator<ITextMarkerTag>(textView), this.editorFormatMapService.GetEditorFormatMap(textView));
		}

		// Token: 0x040003FA RID: 1018
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x040003FB RID: 1019
		private readonly IEditorFormatMapService editorFormatMapService;
	}
}
