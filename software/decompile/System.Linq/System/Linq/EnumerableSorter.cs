using System;

namespace System.Linq
{
	// Token: 0x0200005F RID: 95
	internal abstract class EnumerableSorter<TElement>
	{
		// Token: 0x060003A8 RID: 936
		internal abstract void ComputeKeys(TElement[] elements, int count);

		// Token: 0x060003A9 RID: 937
		internal abstract int CompareAnyKeys(int index1, int index2);

		// Token: 0x060003AA RID: 938 RVA: 0x00016A74 File Offset: 0x00015A74
		private int[] ComputeMap(TElement[] elements, int count)
		{
			this.ComputeKeys(elements, count);
			int[] array = new int[count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = i;
			}
			return array;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00016AA4 File Offset: 0x00015AA4
		internal int[] Sort(TElement[] elements, int count)
		{
			int[] array = this.ComputeMap(elements, count);
			this.QuickSort(array, 0, count - 1);
			return array;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00016AC8 File Offset: 0x00015AC8
		internal int[] Sort(TElement[] elements, int count, int minIdx, int maxIdx)
		{
			int[] array = this.ComputeMap(elements, count);
			this.PartialQuickSort(array, 0, count - 1, minIdx, maxIdx);
			return array;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00016AF0 File Offset: 0x00015AF0
		internal TElement ElementAt(TElement[] elements, int count, int idx)
		{
			int[] map = this.ComputeMap(elements, count);
			if (idx != 0)
			{
				return elements[this.QuickSelect(map, count - 1, idx)];
			}
			return elements[this.Min(map, count)];
		}

		// Token: 0x060003AE RID: 942
		protected abstract void QuickSort(int[] map, int left, int right);

		// Token: 0x060003AF RID: 943
		protected abstract void PartialQuickSort(int[] map, int left, int right, int minIdx, int maxIdx);

		// Token: 0x060003B0 RID: 944
		protected abstract int QuickSelect(int[] map, int right, int idx);

		// Token: 0x060003B1 RID: 945
		protected abstract int Min(int[] map, int count);
	}
}
