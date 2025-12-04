using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;

namespace dnSpy.Text
{
	// Token: 0x0200002E RID: 46
	internal sealed class CachedColorsList
	{
		// Token: 0x0600017C RID: 380 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public OffsetAndCachedColors Find(int docOffset)
		{
			for (int i = 0; i < this.cachedColorsList.Count; i++)
			{
				OffsetAndCachedColors info = this.cachedColorsList[(this.previousReturnedIndex + i) % this.cachedColorsList.Count];
				if ((info.CachedColors.TextLength == 0 && info.Offset == docOffset) || (info.Offset <= docOffset && docOffset < info.Offset + info.CachedColors.TextLength))
				{
					this.previousReturnedIndex = i;
					return info;
				}
			}
			return OffsetAndCachedColors.Default;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000CEF6 File Offset: 0x0000B0F6
		public void Add(int offset, CachedTextColorsCollection cachedTextColorsCollection)
		{
			this.cachedColorsList.Add(new OffsetAndCachedColors(offset, cachedTextColorsCollection));
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000CF0A File Offset: 0x0000B10A
		public void SetAsyncUpdatingAfterChanges(int docOffset)
		{
			this.AddOrUpdate(docOffset, OffsetAndCachedColors.Default.CachedColors);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000CF20 File Offset: 0x0000B120
		public void AddOrUpdate(int docOffset, CachedTextColorsCollection newCachedTextColorsCollection)
		{
			for (int i = 0; i < this.cachedColorsList.Count; i++)
			{
				int mi = (this.previousReturnedIndex + i) % this.cachedColorsList.Count;
				if (this.cachedColorsList[mi].Offset == docOffset)
				{
					this.cachedColorsList[mi] = new OffsetAndCachedColors(docOffset, newCachedTextColorsCollection);
					return;
				}
			}
			this.Add(docOffset, newCachedTextColorsCollection);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000CF8C File Offset: 0x0000B18C
		public CachedTextColorsCollection RemoveLastCachedTextColorsCollection()
		{
			if (this.cachedColorsList.Count == 0)
			{
				return null;
			}
			int index = this.cachedColorsList.Count - 1;
			OffsetAndCachedColors info = this.cachedColorsList[index];
			this.cachedColorsList.RemoveAt(index);
			return info.CachedColors;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000CFD6 File Offset: 0x0000B1D6
		public void Clear()
		{
			this.cachedColorsList.Clear();
		}

		// Token: 0x04000077 RID: 119
		private readonly List<OffsetAndCachedColors> cachedColorsList = new List<OffsetAndCachedColors>();

		// Token: 0x04000078 RID: 120
		private int previousReturnedIndex;
	}
}
