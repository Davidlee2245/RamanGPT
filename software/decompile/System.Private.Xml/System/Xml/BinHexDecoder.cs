using System;

namespace System.Xml
{
	// Token: 0x02000087 RID: 135
	internal class BinHexDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x000868C8 File Offset: 0x000854C8
		internal override int DecodedCount
		{
			get
			{
				return this._curIndex - this._startIndex;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x000868D7 File Offset: 0x000854D7
		internal override bool IsFull
		{
			get
			{
				return this._curIndex == this._endIndex;
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000868E8 File Offset: 0x000854E8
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
					BinHexDecoder.Decode(ptr2, ptr2 + len, ptr4, ptr4 + (this._endIndex - this._curIndex), ref this._hasHalfByteCached, ref this._cachedHalfByte, out result, out num);
				}
			}
			this._curIndex += num;
			return result;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000869A0 File Offset: 0x000855A0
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
				BinHexDecoder.Decode(ptr3 + startPos, ptr3 + startPos + len, ptr5, ptr5 + (this._endIndex - this._curIndex), ref this._hasHalfByteCached, ref this._cachedHalfByte, out result, out num);
			}
			char* ptr2 = null;
			this._curIndex += num;
			return result;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00086A6B File Offset: 0x0008566B
		internal override void Reset()
		{
			this._hasHalfByteCached = false;
			this._cachedHalfByte = 0;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00086A7B File Offset: 0x0008567B
		internal override void SetNextOutputBuffer(Array buffer, int index, int count)
		{
			this._buffer = (byte[])buffer;
			this._startIndex = index;
			this._curIndex = index;
			this._endIndex = index + count;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00086AA0 File Offset: 0x000856A0
		public unsafe static byte[] Decode(char[] chars, bool allowOddChars)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars");
			}
			int num = chars.Length;
			if (num == 0)
			{
				return Array.Empty<byte>();
			}
			byte[] array = new byte[(num + 1) / 2];
			bool flag = false;
			byte b = 0;
			int num3;
			fixed (char* ptr = &chars[0])
			{
				char* ptr2 = ptr;
				fixed (byte* ptr3 = &array[0])
				{
					byte* ptr4 = ptr3;
					int num2;
					BinHexDecoder.Decode(ptr2, ptr2 + num, ptr4, ptr4 + array.Length, ref flag, ref b, out num2, out num3);
				}
			}
			if (flag && !allowOddChars)
			{
				throw new XmlException(SR.Xml_InvalidBinHexValueOddCount, new string(chars));
			}
			if (num3 < array.Length)
			{
				byte[] array2 = new byte[num3];
				Buffer.BlockCopy(array, 0, array2, 0, num3);
				array = array2;
			}
			return array;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00086B50 File Offset: 0x00085750
		private unsafe static void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, ref bool hasHalfByteCached, ref byte cachedHalfByte, out int charsDecoded, out int bytesDecoded)
		{
			char* ptr = pChars;
			byte* ptr2 = pBytes;
			XmlCharType instance = XmlCharType.Instance;
			while (ptr < pCharsEndPos && ptr2 < pBytesEndPos)
			{
				char c = *(ptr++);
				int num = HexConverter.FromChar((int)c);
				if (num != 255)
				{
					byte b = (byte)num;
					if (hasHalfByteCached)
					{
						*(ptr2++) = (byte)(((int)cachedHalfByte << 4) + (int)b);
						hasHalfByteCached = false;
					}
					else
					{
						cachedHalfByte = b;
						hasHalfByteCached = true;
					}
				}
				else if (!instance.IsWhiteSpace(c))
				{
					throw new XmlException(SR.Xml_InvalidBinHexValue, new string(pChars, 0, (int)((long)(pCharsEndPos - pChars))));
				}
			}
			bytesDecoded = (int)((long)(ptr2 - pBytes));
			charsDecoded = (int)((long)(ptr - pChars));
		}

		// Token: 0x0400025D RID: 605
		private byte[] _buffer;

		// Token: 0x0400025E RID: 606
		private int _startIndex;

		// Token: 0x0400025F RID: 607
		private int _curIndex;

		// Token: 0x04000260 RID: 608
		private int _endIndex;

		// Token: 0x04000261 RID: 609
		private bool _hasHalfByteCached;

		// Token: 0x04000262 RID: 610
		private byte _cachedHalfByte;
	}
}
