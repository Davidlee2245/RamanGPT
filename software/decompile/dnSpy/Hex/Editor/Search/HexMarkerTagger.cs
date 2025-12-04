using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000483 RID: 1155
	internal sealed class HexMarkerTagger : HexTagger<HexMarkerTag>, IHexMarkerListener
	{
		// Token: 0x060026AC RID: 9900 RVA: 0x000A2F83 File Offset: 0x000A1183
		public HexMarkerTagger(HexViewSearchServiceProvider hexViewSearchServiceProvider, WpfHexView wpfHexView)
		{
			if (hexViewSearchServiceProvider == null)
			{
				throw new ArgumentNullException("hexViewSearchServiceProvider");
			}
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.hexViewSearchService = hexViewSearchServiceProvider.Get(wpfHexView);
			this.hexViewSearchService.RegisterHexMarkerListener(this);
		}

		// Token: 0x140000BF RID: 191
		// (add) Token: 0x060026AD RID: 9901 RVA: 0x000A2FC0 File Offset: 0x000A11C0
		// (remove) Token: 0x060026AE RID: 9902 RVA: 0x000A2FF8 File Offset: 0x000A11F8
		public override event EventHandler<HexBufferSpanEventArgs> TagsChanged;

		// Token: 0x060026AF RID: 9903 RVA: 0x000A302D File Offset: 0x000A122D
		void IHexMarkerListener.RaiseTagsChanged(HexBufferSpan span)
		{
			EventHandler<HexBufferSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new HexBufferSpanEventArgs(span));
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000A3046 File Offset: 0x000A1246
		public override IEnumerable<IHexTagSpan<HexMarkerTag>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			foreach (HexBufferSpan span in this.hexViewSearchService.GetSpans(spans))
			{
				yield return new HexTagSpan<HexMarkerTag>(span, HexSpanSelectionFlags.Selection, HexMarkerTagger.searchHexMarkerTag);
			}
			IEnumerator<HexBufferSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000A305D File Offset: 0x000A125D
		public override IEnumerable<IHexTextTagSpan<HexMarkerTag>> GetTags(HexTaggerContext context)
		{
			yield break;
		}

		// Token: 0x04000F0C RID: 3852
		private readonly HexViewSearchService hexViewSearchService;

		// Token: 0x04000F0E RID: 3854
		private static readonly HexMarkerTag searchHexMarkerTag = new HexMarkerTag("HexFindMatchHighlightMarker");
	}
}
