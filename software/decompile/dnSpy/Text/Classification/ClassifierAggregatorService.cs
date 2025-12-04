using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B2 RID: 434
	[Export(typeof(ISynchronousClassifierAggregatorService))]
	[Export(typeof(IClassifierAggregatorService))]
	internal sealed class ClassifierAggregatorService : ISynchronousClassifierAggregatorService, IClassifierAggregatorService
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x00041D56 File Offset: 0x0003FF56
		[ImportingConstructor]
		private ClassifierAggregatorService(ISynchronousBufferTagAggregatorFactoryService synchronousBufferTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.synchronousBufferTagAggregatorFactoryService = synchronousBufferTagAggregatorFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00041D6C File Offset: 0x0003FF6C
		public IClassifier GetClassifier(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return new ClassifierAggregator(this.synchronousBufferTagAggregatorFactoryService, this.classificationTypeRegistryService, textBuffer);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00041D8E File Offset: 0x0003FF8E
		public ISynchronousClassifier GetSynchronousClassifier(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return new ClassifierAggregator(this.synchronousBufferTagAggregatorFactoryService, this.classificationTypeRegistryService, textBuffer);
		}

		// Token: 0x04000523 RID: 1315
		private readonly ISynchronousBufferTagAggregatorFactoryService synchronousBufferTagAggregatorFactoryService;

		// Token: 0x04000524 RID: 1316
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
