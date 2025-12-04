using System;

namespace System.Windows.Documents
{
	// Token: 0x0200056A RID: 1386
	public class PagesChangedEventArgs : EventArgs
	{
		// Token: 0x06003803 RID: 14339 RVA: 0x00149835 File Offset: 0x00147E35
		public PagesChangedEventArgs(int start, int count)
		{
			this._start = start;
			this._count = count;
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x0014984B File Offset: 0x00147E4B
		public int Start
		{
			get
			{
				return this._start;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06003805 RID: 14341 RVA: 0x00149853 File Offset: 0x00147E53
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x04002440 RID: 9280
		private readonly int _start;

		// Token: 0x04002441 RID: 9281
		private readonly int _count;
	}
}
