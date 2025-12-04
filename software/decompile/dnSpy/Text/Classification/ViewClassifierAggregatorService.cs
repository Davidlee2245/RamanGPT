using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C5 RID: 453
	[Export(typeof(ISynchronousViewClassifierAggregatorService))]
	[Export(typeof(IViewClassifierAggregatorService))]
	internal sealed class ViewClassifierAggregatorService : ISynchronousViewClassifierAggregatorService, IViewClassifierAggregatorService
	{
		// Token: 0x06000EE5 RID: 3813 RVA: 0x0004408B File Offset: 0x0004228B
		[ImportingConstructor]
		private ViewClassifierAggregatorService(ISynchronousViewTagAggregatorFactoryService synchronousViewTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.synchronousViewTagAggregatorFactoryService = synchronousViewTagAggregatorFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000440A1 File Offset: 0x000422A1
		public IClassifier GetClassifier(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ViewClassifierAggregator(this.synchronousViewTagAggregatorFactoryService, this.classificationTypeRegistryService, textView);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000440C3 File Offset: 0x000422C3
		public ISynchronousClassifier GetSynchronousClassifier(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ViewClassifierAggregator(this.synchronousViewTagAggregatorFactoryService, this.classificationTypeRegistryService, textView);
		}

		// Token: 0x04000688 RID: 1672
		private readonly ISynchronousViewTagAggregatorFactoryService synchronousViewTagAggregatorFactoryService;

		// Token: 0x04000689 RID: 1673
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
