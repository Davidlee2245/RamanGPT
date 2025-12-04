using System;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C4 RID: 452
	internal sealed class ViewClassifierAggregator : ClassifierAggregatorBase
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x00044074 File Offset: 0x00042274
		public ViewClassifierAggregator(ISynchronousViewTagAggregatorFactoryService synchronousViewTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, ITextView textView) : base(synchronousViewTagAggregatorFactoryService.CreateSynchronousTagAggregator<IClassificationTag>(textView, TagAggregatorOptions.MapByContentType), classificationTypeRegistryService, textView.TextBuffer)
		{
		}
	}
}
