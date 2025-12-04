using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000393 RID: 915
	[Export(typeof(HexAndAdornmentSequencerFactoryService))]
	internal sealed class HexAndAdornmentSequencerFactoryServiceImpl : HexAndAdornmentSequencerFactoryService
	{
		// Token: 0x06001F0A RID: 7946 RVA: 0x00078BDE File Offset: 0x00076DDE
		[ImportingConstructor]
		private HexAndAdornmentSequencerFactoryServiceImpl(HexViewTagAggregatorFactoryService hexViewTagAggregatorFactoryService)
		{
			this.hexViewTagAggregatorFactoryService = hexViewTagAggregatorFactoryService;
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00078BF0 File Offset: 0x00076DF0
		public override HexAndAdornmentSequencer Create(HexView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			return view.Properties.GetOrCreateSingletonProperty<HexAndAdornmentSequencerImpl>(typeof(HexAndAdornmentSequencer), () => new HexAndAdornmentSequencerImpl(view, this.hexViewTagAggregatorFactoryService.CreateTagAggregator<HexSpaceNegotiatingAdornmentTag>(view)));
		}

		// Token: 0x04000B5A RID: 2906
		private readonly HexViewTagAggregatorFactoryService hexViewTagAggregatorFactoryService;
	}
}
