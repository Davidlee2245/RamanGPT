using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000632 RID: 1586
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TextViewRole("DOCUMENT")]
	[TextViewRole("dnSpy-CanHaveLineSeparator")]
	[TagType(typeof(ILineSeparatorTag))]
	internal sealed class LineSeparatorViewTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06003065 RID: 12389 RVA: 0x000C375C File Offset: 0x000C195C
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			return LineSeparatorViewTagger.GetInstance(textView) as ITagger<T>;
		}
	}
}
