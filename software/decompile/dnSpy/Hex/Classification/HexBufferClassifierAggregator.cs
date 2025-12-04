using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004E9 RID: 1257
	internal sealed class HexBufferClassifierAggregator : HexClassifierAggregator
	{
		// Token: 0x060028B5 RID: 10421 RVA: 0x000A96C7 File Offset: 0x000A78C7
		public HexBufferClassifierAggregator(HexBufferTagAggregatorFactoryService hexBufferTagAggregatorFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, HexBuffer buffer) : base(hexBufferTagAggregatorFactoryService.CreateTagAggregator<HexClassificationTag>(buffer), classificationTypeRegistryService, buffer)
		{
		}
	}
}
