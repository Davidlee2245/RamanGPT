using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000377 RID: 887
	[Export(typeof(HexQuickInfoSourceProvider))]
	[Name("HexToolTipService")]
	internal sealed class HexToolTipServiceQuickInfoSourceProvider : HexQuickInfoSourceProvider
	{
		// Token: 0x06001E8E RID: 7822 RVA: 0x00077307 File Offset: 0x00075507
		[ImportingConstructor]
		private HexToolTipServiceQuickInfoSourceProvider(HexToolTipServiceFactory hexToolTipServiceFactory)
		{
			this.hexToolTipServiceFactory = hexToolTipServiceFactory;
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x00077316 File Offset: 0x00075516
		public override HexQuickInfoSource TryCreateQuickInfoSource(HexView hexView)
		{
			return new HexToolTipServiceQuickInfoSource(this.hexToolTipServiceFactory.Get(hexView));
		}

		// Token: 0x04000B18 RID: 2840
		private readonly HexToolTipServiceFactory hexToolTipServiceFactory;
	}
}
