using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000F5 RID: 245
	internal class SafeAsciiDecoder : Decoder
	{
		// Token: 0x06000C09 RID: 3081 RVA: 0x0009DD69 File Offset: 0x0009C969
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return count;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0009DD6C File Offset: 0x0009C96C
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			int i = byteIndex;
			int num = charIndex;
			while (i < byteIndex + byteCount)
			{
				chars[num++] = (char)bytes[i++];
			}
			return byteCount;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0009DD98 File Offset: 0x0009C998
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
			if (charCount < byteCount)
			{
				byteCount = charCount;
				completed = false;
			}
			else
			{
				completed = true;
			}
			int i = byteIndex;
			int num = charIndex;
			int num2 = byteIndex + byteCount;
			while (i < num2)
			{
				chars[num++] = (char)bytes[i++];
			}
			charsUsed = byteCount;
			bytesUsed = byteCount;
		}
	}
}
