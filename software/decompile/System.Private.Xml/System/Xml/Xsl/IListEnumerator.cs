using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Xsl
{
	// Token: 0x020003EA RID: 1002
	internal struct IListEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		// Token: 0x0600295C RID: 10588 RVA: 0x00141309 File Offset: 0x0013FF09
		public IListEnumerator(IList<T> sequence)
		{
			this._sequence = sequence;
			this._index = 0;
			this._current = default(T);
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x00070D8A File Offset: 0x0006F98A
		public void Dispose()
		{
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x00141325 File Offset: 0x0013FF25
		public T Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x00141330 File Offset: 0x0013FF30
		object IEnumerator.Current
		{
			get
			{
				if (this._index == 0)
				{
					throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
				}
				if (this._index > this._sequence.Count)
				{
					throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
				}
				return this._current;
			}
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x00141390 File Offset: 0x0013FF90
		public bool MoveNext()
		{
			if (this._index < this._sequence.Count)
			{
				this._current = this._sequence[this._index];
				this._index++;
				return true;
			}
			this._current = default(T);
			return false;
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x001413E4 File Offset: 0x0013FFE4
		void IEnumerator.Reset()
		{
			this._index = 0;
			this._current = default(T);
		}

		// Token: 0x0400169B RID: 5787
		private readonly IList<T> _sequence;

		// Token: 0x0400169C RID: 5788
		private int _index;

		// Token: 0x0400169D RID: 5789
		private T _current;
	}
}
