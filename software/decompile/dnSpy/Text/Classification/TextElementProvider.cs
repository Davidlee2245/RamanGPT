using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Controls;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BF RID: 447
	[Export(typeof(ITextElementProvider))]
	internal sealed class TextElementProvider : ITextElementProvider
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x00042793 File Offset: 0x00040993
		[ImportingConstructor]
		private TextElementProvider(IContentTypeRegistryService contentTypeRegistryService, ITextClassifierAggregatorService textClassifierAggregatorService)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textClassifierAggregatorService = textClassifierAggregatorService;
			this.tagsList = new List<TextClassificationTag>();
			this.toAggregator = new Dictionary<IContentType, ITextClassifierAggregator>();
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x000427C0 File Offset: 0x000409C0
		public FrameworkElement CreateTextElement(IClassificationFormatMap classificationFormatMap, TextClassifierContext context, string contentType, TextElementFlags flags)
		{
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			IContentType ct = this.contentTypeRegistryService.GetContentType(contentType);
			if (ct == null)
			{
				throw new ArgumentException("Invalid content type: " + contentType);
			}
			ITextClassifierAggregator aggregator;
			if (!this.toAggregator.TryGetValue(ct, out aggregator))
			{
				this.toAggregator.Add(ct, aggregator = this.textClassifierAggregatorService.Create(ct));
			}
			FrameworkElement result;
			try
			{
				this.tagsList.AddRange(aggregator.GetTags(context));
				result = TextElementFactory.Create(classificationFormatMap, context.Text, this.tagsList, flags);
			}
			finally
			{
				this.tagsList.Clear();
			}
			return result;
		}

		// Token: 0x0400053B RID: 1339
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400053C RID: 1340
		private readonly ITextClassifierAggregatorService textClassifierAggregatorService;

		// Token: 0x0400053D RID: 1341
		private readonly List<TextClassificationTag> tagsList;

		// Token: 0x0400053E RID: 1342
		private readonly Dictionary<IContentType, ITextClassifierAggregator> toAggregator;
	}
}
