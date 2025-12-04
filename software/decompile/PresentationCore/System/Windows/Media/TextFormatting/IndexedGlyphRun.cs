using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000235 RID: 565
	public sealed class IndexedGlyphRun
	{
		// Token: 0x06001B0E RID: 6926 RVA: 0x000D85D5 File Offset: 0x000D6BD5
		internal IndexedGlyphRun(int textSourceCharacterIndex, int textSourceCharacterLength, GlyphRun glyphRun)
		{
			this._textSourceCharacterIndex = textSourceCharacterIndex;
			this._length = textSourceCharacterLength;
			this._glyphRun = glyphRun;
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000D85F2 File Offset: 0x000D6BF2
		public int TextSourceCharacterIndex
		{
			get
			{
				return this._textSourceCharacterIndex;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000D85FA File Offset: 0x000D6BFA
		public int TextSourceLength
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000D8602 File Offset: 0x000D6C02
		public GlyphRun GlyphRun
		{
			get
			{
				return this._glyphRun;
			}
		}

		// Token: 0x040010E1 RID: 4321
		private GlyphRun _glyphRun;

		// Token: 0x040010E2 RID: 4322
		private int _textSourceCharacterIndex;

		// Token: 0x040010E3 RID: 4323
		private int _length;
	}
}
