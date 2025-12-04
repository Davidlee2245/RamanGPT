using System;

namespace System.Windows
{
	// Token: 0x0200014D RID: 333
	internal sealed class DependencySource
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x0004E787 File Offset: 0x0004CD87
		public DependencySource(DependencyObject d, DependencyProperty dp)
		{
			this._d = d;
			this._dp = dp;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0004E79D File Offset: 0x0004CD9D
		public DependencyObject DependencyObject
		{
			get
			{
				return this._d;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0004E7A5 File Offset: 0x0004CDA5
		public DependencyProperty DependencyProperty
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x040011B6 RID: 4534
		private DependencyObject _d;

		// Token: 0x040011B7 RID: 4535
		private DependencyProperty _dp;
	}
}
