using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FD RID: 1277
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DecimalAggregator
	{
		// Token: 0x06003215 RID: 12821 RVA: 0x0016F7AB File Offset: 0x0016E3AB
		public void Create()
		{
			this._cnt = 0;
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x0016F7B4 File Offset: 0x0016E3B4
		public void Sum(decimal value)
		{
			if (this._cnt == 0)
			{
				this._result = value;
				this._cnt = 1;
				return;
			}
			this._result += value;
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x0016F7DF File Offset: 0x0016E3DF
		public void Average(decimal value)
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

		// Token: 0x06003218 RID: 12824 RVA: 0x0016F812 File Offset: 0x0016E412
		public void Minimum(decimal value)
		{
			if (this._cnt == 0 || value < this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x0016F838 File Offset: 0x0016E438
		public void Maximum(decimal value)
		{
			if (this._cnt == 0 || value > this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x0016F85E File Offset: 0x0016E45E
		public decimal SumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x0016F866 File Offset: 0x0016E466
		public decimal AverageResult
		{
			get
			{
				return this._result / this._cnt;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x0600321C RID: 12828 RVA: 0x0016F85E File Offset: 0x0016E45E
		public decimal MinimumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x0016F85E File Offset: 0x0016E45E
		public decimal MaximumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x0016F87E File Offset: 0x0016E47E
		public bool IsEmpty
		{
			get
			{
				return this._cnt == 0;
			}
		}

		// Token: 0x04001C92 RID: 7314
		private decimal _result;

		// Token: 0x04001C93 RID: 7315
		private int _cnt;
	}
}
