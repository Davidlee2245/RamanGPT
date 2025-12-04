using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004EC RID: 1260
	[Export(typeof(HexClassifierAggregatorService))]
	internal sealed class HexClassifierAggregatorServiceImpl : HexClassifierAggregatorService
	{
		// Token: 0x060028C3 RID: 10435 RVA: 0x000A9C17 File Offset: 0x000A7E17
		[ImportingConstructor]
		private HexClassifierAggregatorServiceImpl(HexBufferTagAggregatorFactoryService hexBufferTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.hexBufferTagAggregatorFactoryService = hexBufferTagAggregatorFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000A9C2D File Offset: 0x000A7E2D
		public override HexClassifier GetClassifier(HexBuffer buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return new HexBufferClassifierAggregator(this.hexBufferTagAggregatorFactoryService, this.classificationTypeRegistryService, buffer);
		}

		// Token: 0x04000FC3 RID: 4035
		private readonly HexBufferTagAggregatorFactoryService hexBufferTagAggregatorFactoryService;

		// Token: 0x04000FC4 RID: 4036
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
