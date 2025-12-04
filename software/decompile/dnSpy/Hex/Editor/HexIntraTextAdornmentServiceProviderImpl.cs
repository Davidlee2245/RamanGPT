using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000438 RID: 1080
	[Export(typeof(HexIntraTextAdornmentServiceProvider))]
	internal sealed class HexIntraTextAdornmentServiceProviderImpl : HexIntraTextAdornmentServiceProvider
	{
		// Token: 0x06002431 RID: 9265 RVA: 0x00096E8E File Offset: 0x0009508E
		[ImportingConstructor]
		private HexIntraTextAdornmentServiceProviderImpl(HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x00096EA0 File Offset: 0x000950A0
		public override HexIntraTextAdornmentService Get(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<HexIntraTextAdornmentServiceImpl>(typeof(HexIntraTextAdornmentServiceImpl), () => new HexIntraTextAdornmentServiceImpl(wpfHexView, this.viewTagAggregatorFactoryService));
		}

		// Token: 0x04000E14 RID: 3604
		private readonly HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
