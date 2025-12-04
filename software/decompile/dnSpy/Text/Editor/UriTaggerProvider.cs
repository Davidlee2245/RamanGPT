using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000170 RID: 368
	[Export(typeof(IViewTaggerProvider))]
	[TagType(typeof(IUrlTag))]
	[ContentType("text")]
	internal sealed class UriTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06000C10 RID: 3088 RVA: 0x00037BD8 File Offset: 0x00035DD8
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			return textView.Properties.GetOrCreateSingletonProperty<UriTagger>(typeof(UriTagger), () => new UriTagger(textView)) as ITagger<T>;
		}
	}
}
