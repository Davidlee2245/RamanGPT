using System;
using System.Collections;

namespace MS.Internal
{
	// Token: 0x020000EF RID: 239
	internal sealed class SpanEnumerator : IEnumerator
	{
		// Token: 0x060009B2 RID: 2482 RVA: 0x0009C447 File Offset: 0x0009AA47
		internal SpanEnumerator(SpanVector spans)
		{
			this._spans = spans;
			this._current = -1;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0009C45D File Offset: 0x0009AA5D
		public object Current
		{
			get
			{
				return this._spans[this._current];
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0009C470 File Offset: 0x0009AA70
		public bool MoveNext()
		{
			this._current++;
			return this._current < this._spans.Count;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0009C496 File Offset: 0x0009AA96
		public void Reset()
		{
			this._current = -1;
		}

		// Token: 0x040006A0 RID: 1696
		private SpanVector _spans;

		// Token: 0x040006A1 RID: 1697
		private int _current;
	}
}
