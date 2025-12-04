using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000644 RID: 1604
	public class TextTrailingCharacterEllipsis : TextCollapsingProperties
	{
		// Token: 0x06003FC3 RID: 16323 RVA: 0x001601F9 File Offset: 0x0015E7F9
		public TextTrailingCharacterEllipsis(double width, TextRunProperties textRunProperties)
		{
			this._width = width;
			this._ellipsis = new TextCharacters("…", textRunProperties);
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x00160219 File Offset: 0x0015E819
		public sealed override double Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003FC5 RID: 16325 RVA: 0x00160221 File Offset: 0x0015E821
		public sealed override TextRun Symbol
		{
			get
			{
				return this._ellipsis;
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x000864F4 File Offset: 0x00084AF4
		public sealed override TextCollapsingStyle Style
		{
			get
			{
				return TextCollapsingStyle.TrailingCharacter;
			}
		}

		// Token: 0x040028BC RID: 10428
		private double _width;

		// Token: 0x040028BD RID: 10429
		private TextRun _ellipsis;

		// Token: 0x040028BE RID: 10430
		private const string StringHorizontalEllipsis = "…";
	}
}
