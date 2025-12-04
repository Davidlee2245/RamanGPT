using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000373 RID: 883
	[Export(typeof(HexToolTipServiceFactory))]
	internal sealed class HexToolTipServiceFactoryImpl : HexToolTipServiceFactory
	{
		// Token: 0x06001E7A RID: 7802 RVA: 0x00077065 File Offset: 0x00075265
		[ImportingConstructor]
		private HexToolTipServiceFactoryImpl(HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x00077074 File Offset: 0x00075274
		public override HexToolTipService Get(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexToolTipServiceImpl>(typeof(HexToolTipServiceImpl), () => new HexToolTipServiceImpl(this.viewTagAggregatorFactoryService, hexView));
		}

		// Token: 0x04000B11 RID: 2833
		private readonly HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
