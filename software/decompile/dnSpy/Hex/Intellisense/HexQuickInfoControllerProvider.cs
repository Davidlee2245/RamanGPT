using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200036B RID: 875
	[Export(typeof(HexIntellisenseControllerProvider))]
	internal sealed class HexQuickInfoControllerProvider : HexIntellisenseControllerProvider
	{
		// Token: 0x06001E2E RID: 7726 RVA: 0x000762A8 File Offset: 0x000744A8
		[ImportingConstructor]
		private HexQuickInfoControllerProvider(HexQuickInfoBroker quickInfoBroker)
		{
			this.quickInfoBroker = quickInfoBroker;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000762B7 File Offset: 0x000744B7
		public override HexIntellisenseController TryCreateIntellisenseController(HexView hexView)
		{
			return new HexQuickInfoController(this.quickInfoBroker, hexView);
		}

		// Token: 0x04000AF8 RID: 2808
		private readonly HexQuickInfoBroker quickInfoBroker;
	}
}
