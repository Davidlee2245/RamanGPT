using System;
using System.Windows;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000EA RID: 234
	[FriendAccessAllowed]
	internal class LoadedOrUnloadedOperation
	{
		// Token: 0x06000982 RID: 2434 RVA: 0x0009BBF6 File Offset: 0x0009A1F6
		internal LoadedOrUnloadedOperation(DispatcherOperationCallback callback, DependencyObject target)
		{
			this._callback = callback;
			this._target = target;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0009BC0C File Offset: 0x0009A20C
		internal void DoWork()
		{
			if (!this._cancelled)
			{
				this._callback(this._target);
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0009BC28 File Offset: 0x0009A228
		internal void Cancel()
		{
			this._cancelled = true;
		}

		// Token: 0x04000692 RID: 1682
		private DispatcherOperationCallback _callback;

		// Token: 0x04000693 RID: 1683
		private DependencyObject _target;

		// Token: 0x04000694 RID: 1684
		private bool _cancelled;
	}
}
