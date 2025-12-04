using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification.DnSpy;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification.DnSpy
{
	// Token: 0x020004F5 RID: 1269
	[Export(typeof(HexTextElementCreatorProvider))]
	internal sealed class HexTextElementCreatorProviderImpl : HexTextElementCreatorProvider
	{
		// Token: 0x06002919 RID: 10521 RVA: 0x000AA19C File Offset: 0x000A839C
		[ImportingConstructor]
		private HexTextElementCreatorProviderImpl(ITextElementProvider textElementProvider, IClassificationFormatMapService classificationFormatMapService)
		{
			this.textElementProvider = textElementProvider;
			this.classificationFormatMapService = classificationFormatMapService;
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000AA1B2 File Offset: 0x000A83B2
		public override HexTextElementCreator Create()
		{
			return this.Create("DefaultHexToolTip");
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000AA1C0 File Offset: 0x000A83C0
		public override HexTextElementCreator Create(string contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			IClassificationFormatMap classificationFormatMap = this.classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			return new HexTextElementCreatorImpl(this.textElementProvider, classificationFormatMap, contentType);
		}

		// Token: 0x04000FD2 RID: 4050
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04000FD3 RID: 4051
		private readonly IClassificationFormatMapService classificationFormatMapService;
	}
}
