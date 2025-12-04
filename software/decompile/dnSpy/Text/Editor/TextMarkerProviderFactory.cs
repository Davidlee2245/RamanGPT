using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015A RID: 346
	[Export(typeof(ITextMarkerProviderFactory))]
	internal sealed class TextMarkerProviderFactory : ITextMarkerProviderFactory
	{
		// Token: 0x06000B7F RID: 2943 RVA: 0x0003539C File Offset: 0x0003359C
		public SimpleTagger<TextMarkerTag> GetTextMarkerTagger(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return textBuffer.Properties.GetOrCreateSingletonProperty<SimpleTagger<TextMarkerTag>>(() => new SimpleTagger<TextMarkerTag>(textBuffer));
		}
	}
}
