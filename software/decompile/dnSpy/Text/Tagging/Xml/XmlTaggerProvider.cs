using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x0200005E RID: 94
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("xml")]
	internal sealed class XmlTaggerProvider : ITaggerProvider
	{
		// Token: 0x0600032F RID: 815 RVA: 0x00011774 File Offset: 0x0000F974
		[ImportingConstructor]
		private XmlTaggerProvider(XmlTaggerClassificationTypes xmlTaggerClassificationTypes)
		{
			this.xmlTaggerClassificationTypes = xmlTaggerClassificationTypes;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00011783 File Offset: 0x0000F983
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			return new XmlTagger(this.xmlTaggerClassificationTypes) as ITagger<T>;
		}

		// Token: 0x0400013B RID: 315
		private readonly XmlTaggerClassificationTypes xmlTaggerClassificationTypes;
	}
}
