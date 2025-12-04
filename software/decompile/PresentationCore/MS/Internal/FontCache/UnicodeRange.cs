using System;

namespace MS.Internal.FontCache
{
	// Token: 0x020002DE RID: 734
	internal struct UnicodeRange
	{
		// Token: 0x06001EF1 RID: 7921 RVA: 0x000E653B File Offset: 0x000E4B3B
		internal UnicodeRange(int first, int last)
		{
			this.firstChar = first;
			this.lastChar = last;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000E654C File Offset: 0x000E4B4C
		internal uint[] GetFullRange()
		{
			int num = Math.Min(this.lastChar, this.firstChar);
			int num2 = Math.Max(this.lastChar, this.firstChar) - num + 1;
			uint[] array = new uint[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = checked((uint)(num + i));
			}
			return array;
		}

		// Token: 0x04001516 RID: 5398
		internal int firstChar;

		// Token: 0x04001517 RID: 5399
		internal int lastChar;
	}
}
