using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MS.Internal
{
	// Token: 0x020000AA RID: 170
	internal abstract class CharacterBuffer : IList<char>, ICollection<char>, IEnumerable<char>, IEnumerable
	{
		// Token: 0x060001D4 RID: 468
		public unsafe abstract char* GetCharacterPointer();

		// Token: 0x060001D5 RID: 469
		public abstract IntPtr PinAndGetCharacterPointer(int offset, out GCHandle gcHandle);

		// Token: 0x060001D6 RID: 470
		public abstract void UnpinCharacterPointer(GCHandle gcHandle);

		// Token: 0x060001D7 RID: 471
		public abstract void AppendToStringBuilder(StringBuilder stringBuilder, int characterOffset, int length);

		// Token: 0x060001D8 RID: 472 RVA: 0x00087ACC File Offset: 0x000860CC
		public int IndexOf(char item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (item == this[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Insert(int index, char item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000026 RID: 38
		public abstract char this[int index]
		{
			get;
			set;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Add(char item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00087AFE File Offset: 0x000860FE
		public bool Contains(char item)
		{
			return this.IndexOf(item) != -1;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00087B10 File Offset: 0x00086110
		public void CopyTo(char[] array, int arrayIndex)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array[arrayIndex + i] = this[i];
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001E1 RID: 481
		public abstract int Count { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00087AF7 File Offset: 0x000860F7
		public bool Remove(char item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00087B3D File Offset: 0x0008613D
		IEnumerator<char> IEnumerable<char>.GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Count; i = num)
			{
				yield return this[i];
				num = i + 1;
			}
			yield break;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00087B4C File Offset: 0x0008614C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<char>)this).GetEnumerator();
		}
	}
}
