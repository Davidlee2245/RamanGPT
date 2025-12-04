using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000C2 RID: 194
	internal class SequentialUshortCollection : ICollection<ushort>, IEnumerable<ushort>, IEnumerable
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x0008F3B9 File Offset: 0x0008D9B9
		public SequentialUshortCollection(ushort count)
		{
			this._count = count;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Add(ushort item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0008F3C8 File Offset: 0x0008D9C8
		public bool Contains(ushort item)
		{
			return item < this._count;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0008F3D4 File Offset: 0x0008D9D4
		public void CopyTo(ushort[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"));
			}
			if (arrayIndex < 0 || arrayIndex >= array.Length || arrayIndex + this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			for (ushort num = 0; num < this._count; num += 1)
			{
				array[arrayIndex + (int)num] = num;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0008F442 File Offset: 0x0008DA42
		public int Count
		{
			get
			{
				return (int)this._count;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00087AF7 File Offset: 0x000860F7
		public bool Remove(ushort item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0008F44A File Offset: 0x0008DA4A
		public IEnumerator<ushort> GetEnumerator()
		{
			ushort num;
			for (ushort i = 0; i < this._count; i = num)
			{
				yield return i;
				num = i + 1;
			}
			yield break;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0008F459 File Offset: 0x0008DA59
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ushort>)this).GetEnumerator();
		}

		// Token: 0x040004B4 RID: 1204
		private ushort _count;
	}
}
