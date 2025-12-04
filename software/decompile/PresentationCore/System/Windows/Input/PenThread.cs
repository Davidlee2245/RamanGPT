using System;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x0200051D RID: 1309
	internal sealed class PenThread
	{
		// Token: 0x0600355B RID: 13659 RVA: 0x0013F508 File Offset: 0x0013DB08
		internal PenThread()
		{
			this._penThreadWorker = new PenThreadWorker();
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x0013F51B File Offset: 0x0013DB1B
		internal void Dispose()
		{
			this.DisposeHelper();
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x0013F524 File Offset: 0x0013DB24
		~PenThread()
		{
			this.DisposeHelper();
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x0013F550 File Offset: 0x0013DB50
		private void DisposeHelper()
		{
			if (this._penThreadWorker != null)
			{
				this._penThreadWorker.Dispose();
			}
			GC.KeepAlive(this);
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x0013F56B File Offset: 0x0013DB6B
		internal bool AddPenContext(PenContext penContext)
		{
			return this._penThreadWorker.WorkerAddPenContext(penContext);
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x0013F579 File Offset: 0x0013DB79
		internal bool RemovePenContext(PenContext penContext)
		{
			return this._penThreadWorker.WorkerRemovePenContext(penContext);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x0013F587 File Offset: 0x0013DB87
		internal TabletDeviceInfo[] WorkerGetTabletsInfo()
		{
			return this._penThreadWorker.WorkerGetTabletsInfo();
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x0013F594 File Offset: 0x0013DB94
		internal PenContextInfo WorkerCreateContext(IntPtr hwnd, IPimcTablet3 pimcTablet)
		{
			return this._penThreadWorker.WorkerCreateContext(hwnd, pimcTablet);
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x0013F5A3 File Offset: 0x0013DBA3
		internal bool WorkerAcquireTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
		{
			return this._penThreadWorker.WorkerAcquireTabletLocks(tablet, wispTabletKey);
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x0013F5B2 File Offset: 0x0013DBB2
		internal bool WorkerReleaseTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
		{
			return this._penThreadWorker.WorkerReleaseTabletLocks(tablet, wispTabletKey);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x0013F5C1 File Offset: 0x0013DBC1
		internal StylusDeviceInfo[] WorkerRefreshCursorInfo(IPimcTablet3 pimcTablet)
		{
			return this._penThreadWorker.WorkerRefreshCursorInfo(pimcTablet);
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x0013F5CF File Offset: 0x0013DBCF
		internal TabletDeviceInfo WorkerGetTabletInfo(uint index)
		{
			return this._penThreadWorker.WorkerGetTabletInfo(index);
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x0013F5DD File Offset: 0x0013DBDD
		internal TabletDeviceSizeInfo WorkerGetUpdatedSizes(IPimcTablet3 pimcTablet)
		{
			return this._penThreadWorker.WorkerGetUpdatedSizes(pimcTablet);
		}

		// Token: 0x040022F1 RID: 8945
		private PenThreadWorker _penThreadWorker;
	}
}
