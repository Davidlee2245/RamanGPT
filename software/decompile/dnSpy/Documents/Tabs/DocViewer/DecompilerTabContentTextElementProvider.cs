using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000609 RID: 1545
	[Export(typeof(DecompilerTabContentTextElementProvider))]
	internal sealed class DecompilerTabContentTextElementProvider
	{
		// Token: 0x06002F61 RID: 12129 RVA: 0x000BF5A6 File Offset: 0x000BD7A6
		[ImportingConstructor]
		private DecompilerTabContentTextElementProvider(ITextElementProvider textElementProvider, IClassificationFormatMapService classificationFormatMapService)
		{
			this.textElementProvider = textElementProvider;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000BF5C6 File Offset: 0x000BD7C6
		public FrameworkElement CreateTextElement(DecompilerTabContentClassifierContext context, string contentType, TextElementFlags flags)
		{
			return this.textElementProvider.CreateTextElement(this.classificationFormatMap, context, contentType, flags);
		}

		// Token: 0x04001226 RID: 4646
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04001227 RID: 4647
		private readonly IClassificationFormatMap classificationFormatMap;
	}
}
