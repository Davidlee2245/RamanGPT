using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041E RID: 1054
	internal sealed class CurrentValueHighlighterTagger : HexTagger<HexMarkerTag>
	{
		// Token: 0x1400009E RID: 158
		// (add) Token: 0x060022EF RID: 8943 RVA: 0x00090258 File Offset: 0x0008E458
		// (remove) Token: 0x060022F0 RID: 8944 RVA: 0x00090290 File Offset: 0x0008E490
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged;

		// Token: 0x060022F1 RID: 8945 RVA: 0x000902C5 File Offset: 0x0008E4C5
		public CurrentValueHighlighterTagger(CurrentValueHighlighter currentValueHighlighter)
		{
			if (currentValueHighlighter == null)
			{
				throw new ArgumentNullException("currentValueHighlighter");
			}
			this.currentValueHighlighter = currentValueHighlighter;
			currentValueHighlighter.Register(this);
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000902EA File Offset: 0x0008E4EA
		public override IEnumerable<IHexTextTagSpan<HexMarkerTag>> GetTags(HexTaggerContext context)
		{
			return this.currentValueHighlighter.GetTags(context);
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000902F8 File Offset: 0x0008E4F8
		public override IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			return this.currentValueHighlighter.GetTags(spans);
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x00090306 File Offset: 0x0008E506
		internal void RaiseTagsChanged(HexBufferSpan hexBufferSpan)
		{
			EventHandler<HexBufferSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new HexBufferSpanEventArgs(hexBufferSpan));
		}

		// Token: 0x04000D9C RID: 3484
		private readonly CurrentValueHighlighter currentValueHighlighter;
	}
}
