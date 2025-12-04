using System;

namespace System.Xml
{
	// Token: 0x0200011E RID: 286
	internal class IncrementalReadCharsDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0009F90D File Offset: 0x0009E50D
		internal override int DecodedCount
		{
			get
			{
				return this._curIndex - this._startIndex;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0009F91C File Offset: 0x0009E51C
		internal override bool IsFull
		{
			get
			{
				return this._curIndex == this._endIndex;
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0009F92C File Offset: 0x0009E52C
		internal override int Decode(char[] chars, int startPos, int len)
		{
			int num = this._endIndex - this._curIndex;
			if (num > len)
			{
				num = len;
			}
			Buffer.BlockCopy(chars, startPos * 2, this._buffer, this._curIndex * 2, num * 2);
			this._curIndex += num;
			return num;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0009F978 File Offset: 0x0009E578
		internal override int Decode(string str, int startPos, int len)
		{
			int num = this._endIndex - this._curIndex;
			if (num > len)
			{
				num = len;
			}
			str.CopyTo(startPos, this._buffer, this._curIndex, num);
			this._curIndex += num;
			return num;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void Reset()
		{
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0009F9BC File Offset: 0x0009E5BC
		internal override void SetNextOutputBuffer(Array buffer, int index, int count)
		{
			this._buffer = (char[])buffer;
			this._startIndex = index;
			this._curIndex = index;
			this._endIndex = index + count;
		}

		// Token: 0x0400052F RID: 1327
		private char[] _buffer;

		// Token: 0x04000530 RID: 1328
		private int _startIndex;

		// Token: 0x04000531 RID: 1329
		private int _curIndex;

		// Token: 0x04000532 RID: 1330
		private int _endIndex;
	}
}
