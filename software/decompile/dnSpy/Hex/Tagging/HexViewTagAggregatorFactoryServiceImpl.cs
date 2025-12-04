using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000346 RID: 838
	[Export(typeof(HexViewTagAggregatorFactoryService))]
	internal sealed class HexViewTagAggregatorFactoryServiceImpl : HexViewTagAggregatorFactoryService
	{
		// Token: 0x06001CB2 RID: 7346 RVA: 0x000705A4 File Offset: 0x0006E7A4
		[ImportingConstructor]
		private HexViewTagAggregatorFactoryServiceImpl(HexTaggerFactory hexTaggerFactory)
		{
			this.hexTaggerFactory = hexTaggerFactory;
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000705B3 File Offset: 0x0006E7B3
		public override HexTagAggregator<T> CreateTagAggregator<T>(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return new HexViewTagAggregator<T>(this.hexTaggerFactory, hexView).HexTagAggregator;
		}

		// Token: 0x04000AAB RID: 2731
		private readonly HexTaggerFactory hexTaggerFactory;
	}
}
