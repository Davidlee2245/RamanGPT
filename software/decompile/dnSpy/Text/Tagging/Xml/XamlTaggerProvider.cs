using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000058 RID: 88
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("XAML")]
	internal sealed class XamlTaggerProvider : ITaggerProvider
	{
		// Token: 0x06000314 RID: 788 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		[ImportingConstructor]
		private XamlTaggerProvider(XamlTaggerClassificationTypes xamlTaggerClassificationTypes)
		{
			this.xamlTaggerClassificationTypes = xamlTaggerClassificationTypes;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00010CFF File Offset: 0x0000EEFF
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			return new XamlTagger(this.xamlTaggerClassificationTypes) as ITagger<T>;
		}

		// Token: 0x0400011D RID: 285
		private readonly XamlTaggerClassificationTypes xamlTaggerClassificationTypes;
	}
}
