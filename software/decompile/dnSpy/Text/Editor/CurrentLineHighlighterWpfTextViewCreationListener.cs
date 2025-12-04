using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CB RID: 203
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("DOCUMENT")]
	[TextViewRole("dnSpy-CanHaveCurrentLineHighlighter")]
	[ContentType("any")]
	internal sealed class CurrentLineHighlighterWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x00021908 File Offset: 0x0001FB08
		[ImportingConstructor]
		private CurrentLineHighlighterWpfTextViewCreationListener(IEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00021918 File Offset: 0x0001FB18
		public void TextViewCreated(IWpfTextView textView)
		{
			textView.Properties.GetOrCreateSingletonProperty<CurrentLineHighlighter>(() => new CurrentLineHighlighter(textView, this.editorFormatMapService.GetEditorFormatMap(textView)));
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00021956 File Offset: 0x0001FB56
		public static void RemoveFromProperties(IWpfTextView textView)
		{
			textView.Properties.RemoveProperty(typeof(CurrentLineHighlighter));
		}

		// Token: 0x04000272 RID: 626
		private readonly IEditorFormatMapService editorFormatMapService;
	}
}
