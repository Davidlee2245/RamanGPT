using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FC RID: 1276
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct Int64Aggregator
	{
		// Token: 0x0600320B RID: 12811 RVA: 0x0016F6E7 File Offset: 0x0016E2E7
		public void Create()
		{
			this._cnt = 0;
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x0016F6F0 File Offset: 0x0016E2F0
		public void Sum(long value)
		{
			if (this._cnt == 0)
			{
				this._result = value;
				this._cnt = 1;
				return;
			}
			this._result += value;
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x0016F717 File Offset: 0x0016E317
		public void Average(long value)
		{
			if (this._cnt == 0)
			{
				this._result = value;
			}
			else
			{
				this._result += value;
			}
			this._cnt++;
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x0016F746 File Offset: 0x0016E346
		public void Minimum(long value)
		{
			if (this._cnt == 0 || value < this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x0016F767 File Offset: 0x0016E367
		public void Maximum(long value)
		{
			if (this._cnt == 0 || value > this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x0016F788 File Offset: 0x0016E388
		public long SumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x0016F790 File Offset: 0x0016E390
		public long AverageResult
		{
			get
			{
				return this._result / (long)this._cnt;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x0016F788 File Offset: 0x0016E388
		public long MinimumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003213 RID: 12819 RVA: 0x0016F788 File Offset: 0x0016E388
		public long MaximumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x0016F7A0 File Offset: 0x0016E3A0
		public bool IsEmpty
		{
			get
			{
				return this._cnt == 0;
			}
		}

		// Token: 0x04001C90 RID: 7312
		private long _result;

		// Token: 0x04001C91 RID: 7313
		private int _cnt;
	}
}
