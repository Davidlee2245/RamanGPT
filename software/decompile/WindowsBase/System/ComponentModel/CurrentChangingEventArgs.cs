using System;
using MS.Internal.WindowsBase;

namespace System.ComponentModel
{
	// Token: 0x02000125 RID: 293
	public class CurrentChangingEventArgs : EventArgs
	{
		// Token: 0x06000A10 RID: 2576 RVA: 0x00048971 File Offset: 0x00046F71
		public CurrentChangingEventArgs()
		{
			this.Initialize(true);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00048980 File Offset: 0x00046F80
		public CurrentChangingEventArgs(bool isCancelable)
		{
			this.Initialize(isCancelable);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0004898F File Offset: 0x00046F8F
		private void Initialize(bool isCancelable)
		{
			this._isCancelable = isCancelable;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00048998 File Offset: 0x00046F98
		public bool IsCancelable
		{
			get
			{
				return this._isCancelable;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x000489A0 File Offset: 0x00046FA0
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x000489A8 File Offset: 0x00046FA8
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				if (this.IsCancelable)
				{
					this._cancel = value;
					return;
				}
				if (value)
				{
					throw new InvalidOperationException(SR.Get("CurrentChangingCannotBeCanceled"));
				}
			}
		}

		// Token: 0x04001138 RID: 4408
		private bool _cancel;

		// Token: 0x04001139 RID: 4409
		private bool _isCancelable;
	}
}
