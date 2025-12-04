using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F0 RID: 1520
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TagType(typeof(IBracePairTag))]
	internal sealed class BracePairViewTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06002EF2 RID: 12018 RVA: 0x000BDF4E File Offset: 0x000BC14E
		[ImportingConstructor]
		private BracePairViewTaggerProvider(IBracePairServiceProvider bracePairServiceProvider)
		{
			this.bracePairServiceProvider = bracePairServiceProvider;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000BDF60 File Offset: 0x000BC160
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			return textView.Properties.GetOrCreateSingletonProperty<BracePairViewTagger>(typeof(BracePairViewTagger), () => new BracePairViewTagger(textView, this.bracePairServiceProvider.GetBracePairService(textView))) as ITagger<T>;
		}

		// Token: 0x040011F8 RID: 4600
		private readonly IBracePairServiceProvider bracePairServiceProvider;
	}
}
