using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004F1 RID: 1265
	[Export(typeof(HexViewClassifierAggregatorService))]
	internal sealed class HexViewClassifierAggregatorServiceImpl : HexViewClassifierAggregatorService
	{
		// Token: 0x06002910 RID: 10512 RVA: 0x000AA022 File Offset: 0x000A8222
		[ImportingConstructor]
		private HexViewClassifierAggregatorServiceImpl(HexViewTagAggregatorFactoryService hexViewTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.hexViewTagAggregatorFactoryService = hexViewTagAggregatorFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000AA038 File Offset: 0x000A8238
		public override HexClassifier GetClassifier(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return new HexViewClassifierAggregator(this.hexViewTagAggregatorFactoryService, this.classificationTypeRegistryService, hexView);
		}

		// Token: 0x04000FC9 RID: 4041
		private readonly HexViewTagAggregatorFactoryService hexViewTagAggregatorFactoryService;

		// Token: 0x04000FCA RID: 4042
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
