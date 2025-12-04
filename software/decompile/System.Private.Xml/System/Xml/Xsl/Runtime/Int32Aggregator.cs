using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FB RID: 1275
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct Int32Aggregator
	{
		// Token: 0x06003201 RID: 12801 RVA: 0x0016F624 File Offset: 0x0016E224
		public void Create()
		{
			this._cnt = 0;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x0016F62D File Offset: 0x0016E22D
		public void Sum(int value)
		{
			if (this._cnt == 0)
			{
				this._result = value;
				this._cnt = 1;
				return;
			}
			this._result += value;
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x0016F654 File Offset: 0x0016E254
		public void Average(int value)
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

		// Token: 0x06003204 RID: 12804 RVA: 0x0016F683 File Offset: 0x0016E283
		public void Minimum(int value)
		{
			if (this._cnt == 0 || value < this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x0016F6A4 File Offset: 0x0016E2A4
		public void Maximum(int value)
		{
			if (this._cnt == 0 || value > this._result)
			{
				this._result = value;
			}
			this._cnt = 1;
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x0016F6C5 File Offset: 0x0016E2C5
		public int SumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003207 RID: 12807 RVA: 0x0016F6CD File Offset: 0x0016E2CD
		public int AverageResult
		{
			get
			{
				return this._result / this._cnt;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003208 RID: 12808 RVA: 0x0016F6C5 File Offset: 0x0016E2C5
		public int MinimumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x0016F6C5 File Offset: 0x0016E2C5
		public int MaximumResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x0600320A RID: 12810 RVA: 0x0016F6DC File Offset: 0x0016E2DC
		public bool IsEmpty
		{
			get
			{
				return this._cnt == 0;
			}
		}

		// Token: 0x04001C8E RID: 7310
		private int _result;

		// Token: 0x04001C8F RID: 7311
		private int _cnt;
	}
}
