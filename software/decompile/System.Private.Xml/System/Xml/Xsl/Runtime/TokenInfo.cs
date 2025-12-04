using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000527 RID: 1319
	internal class TokenInfo
	{
		// Token: 0x06003405 RID: 13317 RVA: 0x000700C8 File Offset: 0x0006ECC8
		private TokenInfo()
		{
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x00174D80 File Offset: 0x00173980
		public static TokenInfo CreateSeparator(string formatString, int startIdx, int tokLen)
		{
			return new TokenInfo
			{
				startIdx = startIdx,
				formatString = formatString,
				length = tokLen
			};
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x00174DAC File Offset: 0x001739AC
		public static TokenInfo CreateFormat(string formatString, int startIdx, int tokLen)
		{
			TokenInfo tokenInfo = new TokenInfo();
			tokenInfo.formatString = null;
			tokenInfo.length = 1;
			bool flag = false;
			char c = formatString[startIdx];
			if (c <= 'A')
			{
				if (c == '1' || c == 'A')
				{
					goto IL_89;
				}
			}
			else if (c == 'I' || c == 'a' || c == 'i')
			{
				goto IL_89;
			}
			if (!CharUtil.IsDecimalDigitOne(c))
			{
				if (CharUtil.IsDecimalDigitOne(c + '\u0001'))
				{
					int num = startIdx;
					do
					{
						tokenInfo.length++;
					}
					while (--tokLen > 0 && c == formatString[++num]);
					if (formatString[num] == (c += '\u0001'))
					{
						goto IL_89;
					}
				}
				flag = true;
			}
			IL_89:
			if (tokLen != 1)
			{
				flag = true;
			}
			if (flag)
			{
				tokenInfo.startChar = '1';
				tokenInfo.length = 1;
			}
			else
			{
				tokenInfo.startChar = c;
			}
			return tokenInfo;
		}

		// Token: 0x04001D18 RID: 7448
		public char startChar;

		// Token: 0x04001D19 RID: 7449
		public int startIdx;

		// Token: 0x04001D1A RID: 7450
		public string formatString;

		// Token: 0x04001D1B RID: 7451
		public int length;
	}
}
