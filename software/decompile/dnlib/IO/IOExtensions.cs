using System;

namespace dnlib.IO
{
	// Token: 0x02000042 RID: 66
	public static class IOExtensions
	{
		// Token: 0x06000215 RID: 533 RVA: 0x00006168 File Offset: 0x00004368
		public static FileOffset AlignUp(this FileOffset offset, uint alignment)
		{
			return (FileOffset)(offset + alignment - (FileOffset)1U & ~(FileOffset)(alignment - 1U));
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00006174 File Offset: 0x00004374
		public static FileOffset AlignUp(this FileOffset offset, int alignment)
		{
			return (FileOffset)((ulong)offset + (ulong)((long)alignment) - 1UL & (ulong)((long)(~(long)(alignment - 1))));
		}
	}
}
