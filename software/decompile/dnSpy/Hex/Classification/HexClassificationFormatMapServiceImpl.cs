using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004EA RID: 1258
	[Export(typeof(HexClassificationFormatMapService))]
	internal sealed class HexClassificationFormatMapServiceImpl : HexClassificationFormatMapService
	{
		// Token: 0x060028B6 RID: 10422 RVA: 0x000A96D8 File Offset: 0x000A78D8
		[ImportingConstructor]
		private HexClassificationFormatMapServiceImpl(IClassificationFormatMapService classificationFormatMapService)
		{
			this.classificationFormatMapService = classificationFormatMapService;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000A96E7 File Offset: 0x000A78E7
		public override IClassificationFormatMap GetClassificationFormatMap(string category)
		{
			return this.classificationFormatMapService.GetClassificationFormatMap(category);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000A96F5 File Offset: 0x000A78F5
		public override IClassificationFormatMap GetClassificationFormatMap(HexView hexView)
		{
			return this.classificationFormatMapService.GetClassificationFormatMap(HexTextView.GetOrCreate(hexView));
		}

		// Token: 0x04000FBE RID: 4030
		private readonly IClassificationFormatMapService classificationFormatMapService;
	}
}
