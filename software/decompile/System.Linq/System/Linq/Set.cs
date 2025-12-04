using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000061 RID: 97
	internal sealed class Set<TElement>
	{
		// Token: 0x060003BB RID: 955 RVA: 0x00016DCB File Offset: 0x00015DCB
		public Set(IEqualityComparer<TElement> comparer)
		{
			this._comparer = (comparer ?? EqualityComparer<TElement>.Default);
			this._buckets = new int[7];
			this._slots = new Set<TElement>.Slot[7];
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00016DFC File Offset: 0x00015DFC
		public bool Add(TElement value)
		{
			int num = this.InternalGetHashCode(value);
			for (int i = this._buckets[num % this._buckets.Length] - 1; i >= 0; i = this._slots[i]._next)
			{
				if (this._slots[i]._hashCode == num && this._comparer.Equals(this._slots[i]._value, value))
				{
					return false;
				}
			}
			if (this._count == this._slots.Length)
			{
				this.Resize();
			}
			int count = this._count;
			this._count++;
			int num2 = num % this._buckets.Length;
			this._slots[count]._hashCode = num;
			this._slots[count]._value = value;
			this._slots[count]._next = this._buckets[num2] - 1;
			this._buckets[num2] = count + 1;
			return true;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00016EF4 File Offset: 0x00015EF4
		public bool Remove(TElement value)
		{
			int num = this.InternalGetHashCode(value);
			int num2 = num % this._buckets.Length;
			int num3 = -1;
			for (int i = this._buckets[num2] - 1; i >= 0; i = this._slots[i]._next)
			{
				if (this._slots[i]._hashCode == num && this._comparer.Equals(this._slots[i]._value, value))
				{
					if (num3 < 0)
					{
						this._buckets[num2] = this._slots[i]._next + 1;
					}
					else
					{
						this._slots[num3]._next = this._slots[i]._next;
					}
					this._slots[i]._hashCode = -1;
					this._slots[i]._value = default(TElement);
					this._slots[i]._next = -1;
					return true;
				}
				num3 = i;
			}
			return false;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00016FFC File Offset: 0x00015FFC
		private void Resize()
		{
			int num = checked(this._count * 2 + 1);
			int[] array = new int[num];
			Set<TElement>.Slot[] array2 = new Set<TElement>.Slot[num];
			Array.Copy(this._slots, array2, this._count);
			for (int i = 0; i < this._count; i++)
			{
				int num2 = array2[i]._hashCode % num;
				array2[i]._next = array[num2] - 1;
				array[num2] = i + 1;
			}
			this._buckets = array;
			this._slots = array2;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001707C File Offset: 0x0001607C
		public TElement[] ToArray()
		{
			TElement[] array = new TElement[this._count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = this._slots[num]._value;
			}
			return array;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000170BC File Offset: 0x000160BC
		public List<TElement> ToList()
		{
			int count = this._count;
			List<TElement> list = new List<TElement>(count);
			for (int num = 0; num != count; num++)
			{
				list.Add(this._slots[num]._value);
			}
			return list;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000170FB File Offset: 0x000160FB
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00017104 File Offset: 0x00016104
		public void UnionWith(IEnumerable<TElement> other)
		{
			foreach (TElement value in other)
			{
				this.Add(value);
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00017150 File Offset: 0x00016150
		private int InternalGetHashCode(TElement value)
		{
			if (value != null)
			{
				return this._comparer.GetHashCode(value) & int.MaxValue;
			}
			return 0;
		}

		// Token: 0x04000185 RID: 389
		private readonly IEqualityComparer<TElement> _comparer;

		// Token: 0x04000186 RID: 390
		private int[] _buckets;

		// Token: 0x04000187 RID: 391
		private Set<TElement>.Slot[] _slots;

		// Token: 0x04000188 RID: 392
		private int _count;

		// Token: 0x02000062 RID: 98
		private struct Slot
		{
			// Token: 0x04000189 RID: 393
			internal int _hashCode;

			// Token: 0x0400018A RID: 394
			internal int _next;

			// Token: 0x0400018B RID: 395
			internal TElement _value;
		}
	}
}
