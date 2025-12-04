using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000193 RID: 403
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("any")]
	[TextViewRole("INTERACTIVE")]
	[TagType(typeof(ITextMarkerTag))]
	internal sealed class TextMarkerTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06000DF2 RID: 3570 RVA: 0x0003F76A File Offset: 0x0003D96A
		[ImportingConstructor]
		private TextMarkerTaggerProvider(ISearchServiceProvider searchServiceProvider)
		{
			this.searchServiceProvider = searchServiceProvider;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0003F77C File Offset: 0x0003D97C
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				return null;
			}
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<TextMarkerTagger>(typeof(TextMarkerTagger), () => new TextMarkerTagger(this.searchServiceProvider, wpfTextView)) as ITagger<T>;
		}

		// Token: 0x040004D0 RID: 1232
		private readonly ISearchServiceProvider searchServiceProvider;
	}
}
