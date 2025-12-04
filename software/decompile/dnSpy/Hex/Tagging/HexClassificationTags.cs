using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Tagging;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x0200033F RID: 831
	[Export(typeof(HexClassificationTags))]
	internal sealed class HexClassificationTags
	{
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x00070298 File Offset: 0x0006E498
		public HexClassificationTag HexOffsetTag { get; }

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x000702A0 File Offset: 0x0006E4A0
		public HexClassificationTag HexValue0Tag { get; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x000702A8 File Offset: 0x0006E4A8
		public HexClassificationTag HexValue1Tag { get; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x000702B0 File Offset: 0x0006E4B0
		public HexClassificationTag HexAsciiTag { get; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000702B8 File Offset: 0x0006E4B8
		public HexClassificationTag HexErrorTag { get; }

		// Token: 0x06001C9C RID: 7324 RVA: 0x000702C0 File Offset: 0x0006E4C0
		[ImportingConstructor]
		private HexClassificationTags(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.HexOffsetTag = new HexClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.HexOffset));
			this.HexValue0Tag = new HexClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.HexByte0));
			this.HexValue1Tag = new HexClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.HexByte1));
			this.HexAsciiTag = new HexClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.HexAscii));
			this.HexErrorTag = new HexClassificationTag(themeClassificationTypeService.GetClassificationType(TextColor.HexByteError));
		}
	}
}
