using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000168 RID: 360
	[Export(typeof(IViewTaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("text")]
	internal sealed class UriClassificationTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06000BEE RID: 3054 RVA: 0x0003731B File Offset: 0x0003551B
		[ImportingConstructor]
		private UriClassificationTaggerProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.classificationTag = new ClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.Url));
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00037340 File Offset: 0x00035540
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			return new UriClassificationTagger(this.classificationTag, buffer, this.viewTagAggregatorFactoryService.CreateTagAggregator<IUrlTag>(textView)) as ITagger<T>;
		}

		// Token: 0x04000420 RID: 1056
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000421 RID: 1057
		private readonly IClassificationTag classificationTag;
	}
}
