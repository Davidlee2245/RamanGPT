using System;
using System.Collections.Generic;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000772 RID: 1906
	internal struct WeakRefEnumerator<T>
	{
		// Token: 0x06004991 RID: 18833 RVA: 0x0017C6FB File Offset: 0x0017ACFB
		internal WeakRefEnumerator(List<WeakReference> list)
		{
			this._list = list;
			this._readIndex = 0;
			this._writeIndex = 0;
			this._current = default(T);
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06004992 RID: 18834 RVA: 0x0017C71E File Offset: 0x0017AD1E
		internal T Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06004993 RID: 18835 RVA: 0x0017C726 File Offset: 0x0017AD26
		internal int CurrentIndex
		{
			get
			{
				return this._writeIndex - 1;
			}
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x0017C730 File Offset: 0x0017AD30
		internal void Dispose()
		{
			if (this._readIndex != this._writeIndex)
			{
				this._list.RemoveRange(this._writeIndex, this._readIndex - this._writeIndex);
				this._readIndex = (this._writeIndex = this._list.Count);
			}
			this._current = default(T);
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x0017C790 File Offset: 0x0017AD90
		internal bool MoveNext()
		{
			while (this._readIndex < this._list.Count)
			{
				WeakReference weakReference = this._list[this._readIndex];
				this._current = (T)((object)weakReference.Target);
				if (this._current != null)
				{
					if (this._writeIndex != this._readIndex)
					{
						this._list[this._writeIndex] = weakReference;
					}
					this._readIndex++;
					this._writeIndex++;
					return true;
				}
				this._readIndex++;
			}
			this.Dispose();
			return false;
		}

		// Token: 0x04002D8F RID: 11663
		private List<WeakReference> _list;

		// Token: 0x04002D90 RID: 11664
		private T _current;

		// Token: 0x04002D91 RID: 11665
		private int _readIndex;

		// Token: 0x04002D92 RID: 11666
		private int _writeIndex;
	}
}
