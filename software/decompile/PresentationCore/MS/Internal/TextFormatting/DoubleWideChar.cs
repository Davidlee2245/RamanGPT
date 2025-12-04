using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020001FD RID: 509
	internal static class DoubleWideChar
	{
		// Token: 0x0600185C RID: 6236 RVA: 0x000CD19C File Offset: 0x000CB79C
		internal static int GetChar(CharacterBuffer charBuffer, int ichText, int cchText, int charNumber, out int wordCount)
		{
			if (charNumber < cchText - 1 && (charBuffer[ichText + charNumber] & 'ﰀ') == '\ud800' && (charBuffer[ichText + charNumber + 1] & 'ﰀ') == '\udc00')
			{
				wordCount = 2;
				return (int)((int)(charBuffer[ichText + charNumber] & 'Ͽ') << 10 | (charBuffer[ichText + charNumber + 1] & 'Ͽ')) + 65536;
			}
			wordCount = 1;
			return (int)charBuffer[ichText + charNumber];
		}
	}
}
