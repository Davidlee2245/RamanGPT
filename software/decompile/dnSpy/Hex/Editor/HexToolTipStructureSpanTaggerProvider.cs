using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000451 RID: 1105
	[Export(typeof(HexViewTaggerProvider))]
	[HexTagType(typeof(HexToolTipStructureSpanTag))]
	internal sealed class HexToolTipStructureSpanTaggerProvider : HexViewTaggerProvider
	{
		// Token: 0x0600252D RID: 9517 RVA: 0x0009C800 File Offset: 0x0009AA00
		[ImportingConstructor]
		private HexToolTipStructureSpanTaggerProvider(HexStructureInfoAggregatorFactory hexStructureInfoAggregatorFactory)
		{
			this.hexStructureInfoAggregatorFactory = hexStructureInfoAggregatorFactory;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x0009C80F File Offset: 0x0009AA0F
		public override IHexTagger<T> CreateTagger<T>(HexView hexView, HexBuffer buffer)
		{
			return new HexToolTipStructureSpanTagger(this.hexStructureInfoAggregatorFactory.Create(hexView)) as IHexTagger<T>;
		}

		// Token: 0x04000E68 RID: 3688
		private readonly HexStructureInfoAggregatorFactory hexStructureInfoAggregatorFactory;
	}
}
