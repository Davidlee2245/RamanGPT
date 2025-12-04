using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041D RID: 1053
	[Export(typeof(HexViewTaggerProvider))]
	[HexTagType(typeof(HexMarkerTag))]
	internal sealed class CurrentValueHighlighterHexViewTaggerProvider : HexViewTaggerProvider
	{
		// Token: 0x060022ED RID: 8941 RVA: 0x000901EB File Offset: 0x0008E3EB
		[ImportingConstructor]
		private CurrentValueHighlighterHexViewTaggerProvider(CurrentValueHighlighterProvider currentValueHighlighterProvider)
		{
			this.currentValueHighlighterProvider = currentValueHighlighterProvider;
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000901FC File Offset: 0x0008E3FC
		public override IHexTagger<T> CreateTagger<T>(HexView hexView, HexBuffer buffer)
		{
			WpfHexView wpfHexView = hexView as WpfHexView;
			if (wpfHexView != null)
			{
				return wpfHexView.Properties.GetOrCreateSingletonProperty<CurrentValueHighlighterTagger>(typeof(CurrentValueHighlighterTagger), () => new CurrentValueHighlighterTagger(this.currentValueHighlighterProvider.Get(wpfHexView))) as IHexTagger<T>;
			}
			return null;
		}

		// Token: 0x04000D9A RID: 3482
		private readonly CurrentValueHighlighterProvider currentValueHighlighterProvider;
	}
}
