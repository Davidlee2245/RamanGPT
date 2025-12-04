using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000F4 RID: 244
	internal class UTF16Decoder : Decoder
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x0009DACA File Offset: 0x0009C6CA
		public UTF16Decoder(bool bigEndian)
		{
			this._lastByte = -1;
			this._bigEndian = bigEndian;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0009DAE0 File Offset: 0x0009C6E0
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return this.GetCharCount(bytes, index, count, false);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0009DAEC File Offset: 0x0009C6EC
		public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
		{
			int num = count + ((this._lastByte >= 0) ? 1 : 0);
			if (flush && num % 2 != 0)
			{
				throw new ArgumentException(SR.Format(SR.Enc_InvalidByteInEncoding, -1), null);
			}
			return num / 2;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0009DB2C File Offset: 0x0009C72C
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			int charCount = this.GetCharCount(bytes, byteIndex, byteCount);
			if (this._lastByte >= 0)
			{
				if (byteCount == 0)
				{
					return charCount;
				}
				int num = (int)bytes[byteIndex++];
				byteCount--;
				chars[charIndex++] = (this._bigEndian ? ((char)(this._lastByte << 8 | num)) : ((char)(num << 8 | this._lastByte)));
				this._lastByte = -1;
			}
			if ((byteCount & 1) != 0)
			{
				this._lastByte = (int)bytes[byteIndex + --byteCount];
			}
			if (this._bigEndian == BitConverter.IsLittleEndian)
			{
				int num2 = byteIndex + byteCount;
				if (this._bigEndian)
				{
					while (byteIndex < num2)
					{
						int num3 = (int)bytes[byteIndex++];
						int num4 = (int)bytes[byteIndex++];
						chars[charIndex++] = (char)(num3 << 8 | num4);
					}
				}
				else
				{
					while (byteIndex < num2)
					{
						int num5 = (int)bytes[byteIndex++];
						int num6 = (int)bytes[byteIndex++];
						chars[charIndex++] = (char)(num6 << 8 | num5);
					}
				}
			}
			else
			{
				Buffer.BlockCopy(bytes, byteIndex, chars, charIndex * 2, byteCount);
			}
			return charCount;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0009DC28 File Offset: 0x0009C828
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
			charsUsed = 0;
			bytesUsed = 0;
			if (this._lastByte >= 0)
			{
				if (byteCount == 0)
				{
					completed = true;
					return;
				}
				int num = (int)bytes[byteIndex++];
				byteCount--;
				bytesUsed++;
				chars[charIndex++] = (this._bigEndian ? ((char)(this._lastByte << 8 | num)) : ((char)(num << 8 | this._lastByte)));
				charCount--;
				charsUsed++;
				this._lastByte = -1;
			}
			if (charCount * 2 < byteCount)
			{
				byteCount = charCount * 2;
				completed = false;
			}
			else
			{
				completed = true;
			}
			if (this._bigEndian == BitConverter.IsLittleEndian)
			{
				int i = byteIndex;
				int num2 = i + (byteCount & -2);
				if (this._bigEndian)
				{
					while (i < num2)
					{
						int num3 = (int)bytes[i++];
						int num4 = (int)bytes[i++];
						chars[charIndex++] = (char)(num3 << 8 | num4);
					}
				}
				else
				{
					while (i < num2)
					{
						int num5 = (int)bytes[i++];
						int num6 = (int)bytes[i++];
						chars[charIndex++] = (char)(num6 << 8 | num5);
					}
				}
			}
			else
			{
				Buffer.BlockCopy(bytes, byteIndex, chars, charIndex * 2, byteCount & -2);
			}
			charsUsed += byteCount / 2;
			bytesUsed += byteCount;
			if ((byteCount & 1) != 0)
			{
				this._lastByte = (int)bytes[byteIndex + byteCount - 1];
			}
		}

		// Token: 0x040004D8 RID: 1240
		private readonly bool _bigEndian;

		// Token: 0x040004D9 RID: 1241
		private int _lastByte;
	}
}
