using System;

namespace System.Xml
{
	// Token: 0x02000081 RID: 129
	internal class Base64Decoder : IncrementalReadDecoder
	{
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00085EA6 File Offset: 0x00084AA6
		internal override int DecodedCount
		{
			get
			{
				return this._curIndex - this._startIndex;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00085EB5 File Offset: 0x00084AB5
		internal override bool IsFull
		{
			get
			{
				return this._curIndex == this._endIndex;
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00085EC8 File Offset: 0x00084AC8
		internal unsafe override int Decode(char[] chars, int startPos, int len)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars");
			}
			if (len < 0)
			{
				throw new ArgumentOutOfRangeException("len");
			}
			if (startPos < 0)
			{
				throw new ArgumentOutOfRangeException("startPos");
			}
			if (chars.Length - startPos < len)
			{
				throw new ArgumentOutOfRangeException("len");
			}
			if (len == 0)
			{
				return 0;
			}
			int result;
			int num;
			fixed (char* ptr = &chars[startPos])
			{
				char* ptr2 = ptr;
				fixed (byte* ptr3 = &this._buffer[this._curIndex])
				{
					byte* ptr4 = ptr3;
					this.Decode(ptr2, ptr2 + len, ptr4, ptr4 + (this._endIndex - this._curIndex), out result, out num);
				}
			}
			this._curIndex += num;
			return result;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00085F78 File Offset: 0x00084B78
		internal unsafe override int Decode(string str, int startPos, int len)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (len < 0)
			{
				throw new ArgumentOutOfRangeException("len");
			}
			if (startPos < 0)
			{
				throw new ArgumentOutOfRangeException("startPos");
			}
			if (str.Length - startPos < len)
			{
				throw new ArgumentOutOfRangeException("len");
			}
			if (len == 0)
			{
				return 0;
			}
			char* ptr;
			if (str == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = str.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* ptr3 = ptr;
			int result;
			int num;
			fixed (byte* ptr4 = &this._buffer[this._curIndex])
			{
				byte* ptr5 = ptr4;
				this.Decode(ptr3 + startPos, ptr3 + startPos + len, ptr5, ptr5 + (this._endIndex - this._curIndex), out result, out num);
			}
			char* ptr2 = null;
			this._curIndex += num;
			return result;
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00086038 File Offset: 0x00084C38
		internal override void Reset()
		{
			this._bitsFilled = 0;
			this._bits = 0;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00086048 File Offset: 0x00084C48
		internal override void SetNextOutputBuffer(Array buffer, int index, int count)
		{
			this._buffer = (byte[])buffer;
			this._startIndex = index;
			this._curIndex = index;
			this._endIndex = index + count;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00086070 File Offset: 0x00084C70
		private static byte[] ConstructMapBase64()
		{
			byte[] array = new byte[123];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = byte.MaxValue;
			}
			for (int j = 0; j < "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/".Length; j++)
			{
				array[(int)"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"[j]] = (byte)j;
			}
			return array;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000860C0 File Offset: 0x00084CC0
		private unsafe void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, out int charsDecoded, out int bytesDecoded)
		{
			byte* ptr = pBytes;
			char* ptr2 = pChars;
			int num = this._bits;
			int num2 = this._bitsFilled;
			XmlCharType instance = XmlCharType.Instance;
			while (ptr2 < pCharsEndPos && ptr < pBytesEndPos)
			{
				char c = *ptr2;
				if (c == '=')
				{
					break;
				}
				ptr2++;
				if (!instance.IsWhiteSpace(c))
				{
					int num3;
					if (c > 'z' || (num3 = (int)Base64Decoder.s_mapBase64[(int)c]) == 255)
					{
						throw new XmlException(SR.Xml_InvalidBase64Value, new string(pChars, 0, (int)((long)(pCharsEndPos - pChars))));
					}
					num = (num << 6 | num3);
					num2 += 6;
					if (num2 >= 8)
					{
						*(ptr++) = (byte)(num >> num2 - 8 & 255);
						num2 -= 8;
						if (ptr == pBytesEndPos)
						{
							IL_E5:
							this._bits = num;
							this._bitsFilled = num2;
							bytesDecoded = (int)((long)(ptr - pBytes));
							charsDecoded = (int)((long)(ptr2 - pChars));
							return;
						}
					}
				}
			}
			if (ptr2 >= pCharsEndPos || *ptr2 != '=')
			{
				goto IL_E5;
			}
			num2 = 0;
			do
			{
				ptr2++;
			}
			while (ptr2 < pCharsEndPos && *ptr2 == '=');
			if (ptr2 < pCharsEndPos)
			{
				while (instance.IsWhiteSpace(*(ptr2++)))
				{
					if (ptr2 >= pCharsEndPos)
					{
						goto IL_E5;
					}
				}
				throw new XmlException(SR.Xml_InvalidBase64Value, new string(pChars, 0, (int)((long)(pCharsEndPos - pChars))));
			}
			goto IL_E5;
		}

		// Token: 0x04000244 RID: 580
		private byte[] _buffer;

		// Token: 0x04000245 RID: 581
		private int _startIndex;

		// Token: 0x04000246 RID: 582
		private int _curIndex;

		// Token: 0x04000247 RID: 583
		private int _endIndex;

		// Token: 0x04000248 RID: 584
		private int _bits;

		// Token: 0x04000249 RID: 585
		private int _bitsFilled;

		// Token: 0x0400024A RID: 586
		private static readonly byte[] s_mapBase64 = Base64Decoder.ConstructMapBase64();
	}
}
