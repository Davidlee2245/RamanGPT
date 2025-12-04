using System;

namespace System.Windows.Automation.Peers
{
	// Token: 0x020002F2 RID: 754
	public sealed class HostedWindowWrapper
	{
		// Token: 0x06001FC0 RID: 8128 RVA: 0x000E819D File Offset: 0x000E679D
		public HostedWindowWrapper(IntPtr hwnd)
		{
			this._hwnd = hwnd;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000E81AC File Offset: 0x000E67AC
		private HostedWindowWrapper()
		{
			this._hwnd = IntPtr.Zero;
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000E81BF File Offset: 0x000E67BF
		internal static HostedWindowWrapper CreateInternal(IntPtr hwnd)
		{
			return new HostedWindowWrapper
			{
				_hwnd = hwnd
			};
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x000E81CD File Offset: 0x000E67CD
		internal IntPtr Handle
		{
			get
			{
				return this._hwnd;
			}
		}

		// Token: 0x04001539 RID: 5433
		private IntPtr _hwnd;
	}
}
