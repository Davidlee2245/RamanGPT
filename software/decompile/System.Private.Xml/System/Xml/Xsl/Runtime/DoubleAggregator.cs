using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FE RID: 1278
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DoubleAggregator
	{
		// Token: 0x0600321F RID: 12831 RVA: 0x0016F889 File Offset: 0x0016E489
		public void Create()
		{
			this._cnt = 0;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x0016F892 File Offset: 0x0016E492
		public void Sum(double value)
		{
			if (this._cnt == 0)
			{
				this._result = value;
				this._cnt = 1;
				return;
			}
			this._result += value;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x0016F8B9 File Offset: 0x0016E4B9
		public void Average(double value)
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

		// Token: 0x06003222 RID: 12834 RVA: 0x0016F8E8 File Offset: 0x0016E4E8
		public void Minimum(double value)
		{
			if (this._cnt == 0 || value < this._result || double.IsNaN(value))
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x0016F911 File Offset: 0x0016E511
		public void Maximum(double value)
		{
			if (this._cnt == 0 || value > this._result || double.IsNaN(value))
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x0016F93A File Offset: 0x0016E53A
		public double SumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x0016F942 File Offset: 0x0016E542
		public double AverageResult
		{
			get
			{
				return this._result / (double)this._cnt;
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x0016F93A File Offset: 0x0016E53A
		public double MinimumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x0016F93A File Offset: 0x0016E53A
		public double MaximumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x0016F952 File Offset: 0x0016E552
		public bool IsEmpty
		{
			get
			{
				return this._cnt == 0;
			}
		}

		// Token: 0x04001C94 RID: 7316
		private double _result;

		// Token: 0x04001C95 RID: 7317
		private int _cnt;
	}
}
