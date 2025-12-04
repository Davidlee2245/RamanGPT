using System;

namespace System.Xml
{
	// Token: 0x0200011C RID: 284
	internal abstract class IncrementalReadDecoder
	{
		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000CF8 RID: 3320
		internal abstract int DecodedCount { get; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000CF9 RID: 3321
		internal abstract bool IsFull { get; }

		// Token: 0x06000CFA RID: 3322
		internal abstract void SetNextOutputBuffer(Array array, int offset, int len);

		// Token: 0x06000CFB RID: 3323
		internal abstract int Decode(char[] chars, int startPos, int len);

		// Token: 0x06000CFC RID: 3324
		internal abstract int Decode(string str, int startPos, int len);

		// Token: 0x06000CFD RID: 3325
		internal abstract void Reset();
	}
}
