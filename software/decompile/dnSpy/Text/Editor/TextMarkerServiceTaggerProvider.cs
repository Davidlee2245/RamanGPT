using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015B RID: 347
	[Export(typeof(ITaggerProvider))]
	[ContentType("text")]
	[TextViewRole("ANALYZABLE")]
	[TextViewRole("INTERACTIVE")]
	[TagType(typeof(TextMarkerTag))]
	internal sealed class TextMarkerServiceTaggerProvider : ITaggerProvider
	{
		// Token: 0x06000B81 RID: 2945 RVA: 0x000353ED File Offset: 0x000335ED
		[ImportingConstructor]
		private TextMarkerServiceTaggerProvider(ITextMarkerProviderFactory textMarkerProviderFactory)
		{
			this.textMarkerProviderFactory = textMarkerProviderFactory;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000353FC File Offset: 0x000335FC
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return this.textMarkerProviderFactory.GetTextMarkerTagger(buffer) as ITagger<T>;
		}

		// Token: 0x040003F9 RID: 1017
		private readonly ITextMarkerProviderFactory textMarkerProviderFactory;
	}
}
