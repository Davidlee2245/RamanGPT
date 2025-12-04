using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000379 RID: 889
	[Export(typeof(HexViewTaggerProvider))]
	[HexTagType(typeof(HexMarkerTag))]
	internal sealed class HexToolTipServiceViewTaggerProvider : HexViewTaggerProvider
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x00077455 File Offset: 0x00075655
		[ImportingConstructor]
		private HexToolTipServiceViewTaggerProvider(HexToolTipServiceFactory hexToolTipServiceFactory)
		{
			this.hexToolTipServiceFactory = hexToolTipServiceFactory;
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x00077464 File Offset: 0x00075664
		public override IHexTagger<T> CreateTagger<T>(HexView hexView, HexBuffer buffer)
		{
			return new HexToolTipServiceTagger(this.hexToolTipServiceFactory.Get(hexView)) as IHexTagger<T>;
		}

		// Token: 0x04000B1B RID: 2843
		private readonly HexToolTipServiceFactory hexToolTipServiceFactory;
	}
}
