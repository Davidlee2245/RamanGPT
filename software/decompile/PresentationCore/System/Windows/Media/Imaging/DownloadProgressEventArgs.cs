using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086C RID: 2156
	public class DownloadProgressEventArgs : EventArgs
	{
		// Token: 0x060054DC RID: 21724 RVA: 0x0019DC9A File Offset: 0x0019C29A
		internal DownloadProgressEventArgs(int percentComplete)
		{
			this._percentComplete = percentComplete;
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x060054DD RID: 21725 RVA: 0x0019DCA9 File Offset: 0x0019C2A9
		public int Progress
		{
			get
			{
				return this._percentComplete;
			}
		}

		// Token: 0x04002F71 RID: 12145
		private int _percentComplete;
	}
}
