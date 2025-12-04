using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000345 RID: 837
	internal sealed class HexViewTagAggregator<T> : TagAggregator<T> where T : HexTag
	{
		// Token: 0x06001CAD RID: 7341 RVA: 0x00070520 File Offset: 0x0006E720
		public HexViewTagAggregator(HexTaggerFactory hexTaggerFactory, HexView hexView) : base(hexView.Buffer)
		{
			this.hexTaggerFactory = hexTaggerFactory;
			this.hexView = hexView;
			hexView.Closed += this.HexView_Closed;
			base.Initialize();
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00070554 File Offset: 0x0006E754
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x0007055C File Offset: 0x0006E75C
		public override void Dispose()
		{
			base.Dispose();
			this.hexView.Closed -= this.HexView_Closed;
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x0007057B File Offset: 0x0006E77B
		protected override bool CanRaiseBatchedTagsChanged
		{
			get
			{
				return !this.hexView.InLayout;
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x0007058B File Offset: 0x0006E78B
		protected override IEnumerable<IHexTagger<T>> CreateTaggers()
		{
			return this.hexTaggerFactory.Create<T>(this.hexView, base.Buffer);
		}

		// Token: 0x04000AA9 RID: 2729
		private readonly HexTaggerFactory hexTaggerFactory;

		// Token: 0x04000AAA RID: 2730
		private readonly HexView hexView;
	}
}
