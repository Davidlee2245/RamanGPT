using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004F0 RID: 1264
	internal sealed class HexViewClassifierAggregator : HexClassifierAggregator
	{
		// Token: 0x0600290F RID: 10511 RVA: 0x000AA00C File Offset: 0x000A820C
		public HexViewClassifierAggregator(HexViewTagAggregatorFactoryService hexViewTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, HexView hexView) : base(hexViewTagAggregatorFactoryService.CreateTagAggregator<HexClassificationTag>(hexView), classificationTypeRegistryService, hexView.Buffer)
		{
		}
	}
}
