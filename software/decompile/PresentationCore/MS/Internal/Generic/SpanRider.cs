using System;

namespace MS.Internal.Generic
{
	// Token: 0x020001AA RID: 426
	internal struct SpanRider<T>
	{
		// Token: 0x060013FD RID: 5117 RVA: 0x000BC408 File Offset: 0x000BAA08
		internal SpanRider(SpanVector<T> vector)
		{
			this._defaultSpan = new Span<T>(vector.DefaultValue, int.MaxValue);
			this._vector = vector;
			this._current = 0;
			this._cp = 0;
			this._dcp = 0;
			this._cch = 0;
			this.At(0);
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x000BC458 File Offset: 0x000BAA58
		internal bool At(int cp)
		{
			if (cp < this._dcp)
			{
				this._cp = (this._dcp = (this._current = (this._cch = 0)));
			}
			Span<T> span = default(Span<T>);
			while (this._current < this._vector.Count && this._dcp + (span = this._vector[this._current]).Length <= cp)
			{
				this._dcp += span.Length;
				this._current++;
			}
			if (this._current < this._vector.Count)
			{
				this._cch = this._vector[this._current].Length - cp + this._dcp;
				this._cp = cp;
				return true;
			}
			this._cch = this._defaultSpan.Length;
			this._cp = Math.Min(cp, this._dcp);
			return false;
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x000BC555 File Offset: 0x000BAB55
		internal int CurrentSpanStart
		{
			get
			{
				return this._dcp;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x000BC55D File Offset: 0x000BAB5D
		internal int Length
		{
			get
			{
				return this._cch;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x000BC565 File Offset: 0x000BAB65
		internal int CurrentPosition
		{
			get
			{
				return this._cp;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x000BC56D File Offset: 0x000BAB6D
		internal T CurrentValue
		{
			get
			{
				if (this._current < this._vector.Count)
				{
					return this._vector[this._current].Value;
				}
				return this._defaultSpan.Value;
			}
		}

		// Token: 0x04000DAE RID: 3502
		private const int MaxCch = 2147483647;

		// Token: 0x04000DAF RID: 3503
		private SpanVector<T> _vector;

		// Token: 0x04000DB0 RID: 3504
		private Span<T> _defaultSpan;

		// Token: 0x04000DB1 RID: 3505
		private int _current;

		// Token: 0x04000DB2 RID: 3506
		private int _cp;

		// Token: 0x04000DB3 RID: 3507
		private int _dcp;

		// Token: 0x04000DB4 RID: 3508
		private int _cch;
	}
}
