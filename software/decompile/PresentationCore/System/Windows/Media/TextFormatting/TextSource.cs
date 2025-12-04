using System;
using MS.Internal.FontCache;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000207 RID: 519
	public abstract class TextSource
	{
		// Token: 0x06001939 RID: 6457
		public abstract TextRun GetTextRun(int textSourceCharacterIndex);

		// Token: 0x0600193A RID: 6458
		public abstract TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit);

		// Token: 0x0600193B RID: 6459
		public abstract int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex);

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x000D0A54 File Offset: 0x000CF054
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x000D0A5C File Offset: 0x000CF05C
		public double PixelsPerDip
		{
			get
			{
				return this._pixelsPerDip;
			}
			set
			{
				this._pixelsPerDip = value;
			}
		}

		// Token: 0x04000F8A RID: 3978
		private double _pixelsPerDip = (double)Util.PixelsPerDip;
	}
}
