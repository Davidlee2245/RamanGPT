using System;

namespace System.Windows
{
	// Token: 0x02000439 RID: 1081
	public abstract class DataObjectEventArgs : RoutedEventArgs
	{
		// Token: 0x06002E72 RID: 11890 RVA: 0x00127D5A File Offset: 0x0012635A
		internal DataObjectEventArgs(RoutedEvent routedEvent, bool isDragDrop)
		{
			if (routedEvent != DataObject.CopyingEvent && routedEvent != DataObject.PastingEvent && routedEvent != DataObject.SettingDataEvent)
			{
				throw new ArgumentOutOfRangeException("routedEvent");
			}
			base.RoutedEvent = routedEvent;
			this._isDragDrop = isDragDrop;
			this._commandCancelled = false;
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x00127D9A File Offset: 0x0012639A
		public bool IsDragDrop
		{
			get
			{
				return this._isDragDrop;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x00127DA2 File Offset: 0x001263A2
		public bool CommandCancelled
		{
			get
			{
				return this._commandCancelled;
			}
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x00127DAA File Offset: 0x001263AA
		public void CancelCommand()
		{
			this._commandCancelled = true;
		}

		// Token: 0x04001EB2 RID: 7858
		private bool _isDragDrop;

		// Token: 0x04001EB3 RID: 7859
		private bool _commandCancelled;
	}
}
