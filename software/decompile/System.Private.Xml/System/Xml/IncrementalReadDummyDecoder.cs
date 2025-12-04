using System;

namespace System.Xml
{
	// Token: 0x0200011D RID: 285
	internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
	{
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x0009F90A File Offset: 0x0009E50A
		internal override int DecodedCount
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override bool IsFull
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void SetNextOutputBuffer(Array array, int offset, int len)
		{
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0009DD69 File Offset: 0x0009C969
		internal override int Decode(char[] chars, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0009DD69 File Offset: 0x0009C969
		internal override int Decode(string str, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void Reset()
		{
		}
	}
}
