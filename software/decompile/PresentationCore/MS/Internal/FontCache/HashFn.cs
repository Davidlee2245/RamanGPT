using System;
using MS.Internal.PresentationCore;

namespace MS.Internal.FontCache
{
	// Token: 0x0200019E RID: 414
	[FriendAccessAllowed]
	internal static class HashFn
	{
		// Token: 0x060013CD RID: 5069 RVA: 0x000BBB2B File Offset: 0x000BA12B
		internal static int HashMultiply(int hash)
		{
			return hash * 101;
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x000BBB31 File Offset: 0x000BA131
		internal static int HashScramble(int hash)
		{
			return 314159269 * hash % 1000000007;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x000BBB40 File Offset: 0x000BA140
		internal unsafe static int HashMemory(void* pv, int numBytes, int hash)
		{
			byte* ptr = (byte*)pv;
			while (numBytes-- > 0)
			{
				hash = HashFn.HashMultiply(hash) + (int)(*ptr);
				ptr++;
			}
			return hash;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x000BBB6C File Offset: 0x000BA16C
		internal static int HashString(string s, int hash)
		{
			foreach (char c in s)
			{
				hash = HashFn.HashMultiply(hash) + (int)c;
			}
			return hash;
		}

		// Token: 0x04000D87 RID: 3463
		private const int HASH_MULTIPLIER = 101;
	}
}
