using System;
using System.Collections;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000167 RID: 359
	public struct LocalValueEnumerator : IEnumerator
	{
		// Token: 0x06000DB9 RID: 3513 RVA: 0x0005263A File Offset: 0x00050C3A
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0005264C File Offset: 0x00050C4C
		public override bool Equals(object obj)
		{
			if (obj is LocalValueEnumerator)
			{
				LocalValueEnumerator localValueEnumerator = (LocalValueEnumerator)obj;
				return this._count == localValueEnumerator._count && this._index == localValueEnumerator._index && this._snapshot == localValueEnumerator._snapshot;
			}
			return false;
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00052696 File Offset: 0x00050C96
		public static bool operator ==(LocalValueEnumerator obj1, LocalValueEnumerator obj2)
		{
			return obj1.Equals(obj2);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000526AB File Offset: 0x00050CAB
		public static bool operator !=(LocalValueEnumerator obj1, LocalValueEnumerator obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x000526B8 File Offset: 0x00050CB8
		public LocalValueEntry Current
		{
			get
			{
				if (this._index == -1)
				{
					throw new InvalidOperationException(SR.Get("LocalValueEnumerationReset"));
				}
				if (this._index >= this.Count)
				{
					throw new InvalidOperationException(SR.Get("LocalValueEnumerationOutOfBounds"));
				}
				return this._snapshot[this._index];
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0005270D File Offset: 0x00050D0D
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0005271A File Offset: 0x00050D1A
		public bool MoveNext()
		{
			this._index++;
			return this._index < this.Count;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00052738 File Offset: 0x00050D38
		public void Reset()
		{
			this._index = -1;
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x00052741 File Offset: 0x00050D41
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00052749 File Offset: 0x00050D49
		internal LocalValueEnumerator(LocalValueEntry[] snapshot, int count)
		{
			this._index = -1;
			this._count = count;
			this._snapshot = snapshot;
		}

		// Token: 0x040011F6 RID: 4598
		private int _index;

		// Token: 0x040011F7 RID: 4599
		private LocalValueEntry[] _snapshot;

		// Token: 0x040011F8 RID: 4600
		private int _count;
	}
}
