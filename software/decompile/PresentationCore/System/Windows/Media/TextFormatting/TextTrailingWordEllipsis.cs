using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000645 RID: 1605
	public class TextTrailingWordEllipsis : TextCollapsingProperties
	{
		// Token: 0x06003FC7 RID: 16327 RVA: 0x00160229 File Offset: 0x0015E829
		public TextTrailingWordEllipsis(double width, TextRunProperties textRunProperties)
		{
			this._width = width;
			this._ellipsis = new TextCharacters("…", textRunProperties);
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x00160249 File Offset: 0x0015E849
		public sealed override double Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06003FC9 RID: 16329 RVA: 0x00160251 File Offset: 0x0015E851
		public sealed override TextRun Symbol
		{
			get
			{
				return this._ellipsis;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x00087B3A File Offset: 0x0008613A
		public sealed override TextCollapsingStyle Style
		{
			get
			{
				return TextCollapsingStyle.TrailingWord;
			}
		}

		// Token: 0x040028BF RID: 10431
		private double _width;

		// Token: 0x040028C0 RID: 10432
		private TextRun _ellipsis;

		// Token: 0x040028C1 RID: 10433
		private const string StringHorizontalEllipsis = "…";
	}
}
