using System;

namespace System.Windows.Documents
{
	// Token: 0x0200056F RID: 1391
	public class PaginationProgressEventArgs : EventArgs
	{
		// Token: 0x06003822 RID: 14370 RVA: 0x00149A89 File Offset: 0x00148089
		public PaginationProgressEventArgs(int start, int count)
		{
			this._start = start;
			this._count = count;
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06003823 RID: 14371 RVA: 0x00149A9F File Offset: 0x0014809F
		public int Start
		{
			get
			{
				return this._start;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06003824 RID: 14372 RVA: 0x00149AA7 File Offset: 0x001480A7
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x04002447 RID: 9287
		private readonly int _start;

		// Token: 0x04002448 RID: 9288
		private readonly int _count;
	}
}
