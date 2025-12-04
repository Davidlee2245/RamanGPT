using System;

namespace MS.Internal
{
	// Token: 0x020000F1 RID: 241
	internal struct SpanRider
	{
		// Token: 0x060009B9 RID: 2489 RVA: 0x0009C4C0 File Offset: 0x0009AAC0
		public SpanRider(SpanVector spans)
		{
			this = new SpanRider(spans, default(SpanPosition), 0);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0009C4DE File Offset: 0x0009AADE
		public SpanRider(SpanVector spans, SpanPosition latestPosition)
		{
			this = new SpanRider(spans, latestPosition, latestPosition.CP);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0009C4EF File Offset: 0x0009AAEF
		public SpanRider(SpanVector spans, SpanPosition latestPosition, int cp)
		{
			this._spans = spans;
			this._spanPosition = default(SpanPosition);
			this._cp = 0;
			this._cch = 0;
			this.At(latestPosition, cp);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0009C51B File Offset: 0x0009AB1B
		public bool At(int cp)
		{
			return this.At(this._spanPosition, cp);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0009C52C File Offset: 0x0009AB2C
		public bool At(SpanPosition latestPosition, int cp)
		{
			bool flag = this._spans.FindSpan(cp, latestPosition, out this._spanPosition);
			if (flag)
			{
				this._cch = this._spans[this._spanPosition.Index].length - (cp - this._spanPosition.CP);
				this._cp = cp;
				return flag;
			}
			this._cch = int.MaxValue;
			this._cp = this._spanPosition.CP;
			return flag;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0009C5A2 File Offset: 0x0009ABA2
		public int CurrentSpanStart
		{
			get
			{
				return this._spanPosition.CP;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0009C5AF File Offset: 0x0009ABAF
		public int Length
		{
			get
			{
				return this._cch;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0009C5B7 File Offset: 0x0009ABB7
		public int CurrentPosition
		{
			get
			{
				return this._cp;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0009C5C0 File Offset: 0x0009ABC0
		public object CurrentElement
		{
			get
			{
				if (this._spanPosition.Index < this._spans.Count)
				{
					return this._spans[this._spanPosition.Index].element;
				}
				return this._spans.Default;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0009C60C File Offset: 0x0009AC0C
		public int CurrentSpanIndex
		{
			get
			{
				return this._spanPosition.Index;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0009C619 File Offset: 0x0009AC19
		public SpanPosition SpanPosition
		{
			get
			{
				return this._spanPosition;
			}
		}

		// Token: 0x040006A4 RID: 1700
		private SpanVector _spans;

		// Token: 0x040006A5 RID: 1701
		private SpanPosition _spanPosition;

		// Token: 0x040006A6 RID: 1702
		private int _cp;

		// Token: 0x040006A7 RID: 1703
		private int _cch;
	}
}
