using System;

namespace System.Windows
{
	// Token: 0x02000438 RID: 1080
	public sealed class DataObjectCopyingEventArgs : DataObjectEventArgs
	{
		// Token: 0x06002E6F RID: 11887 RVA: 0x00127D20 File Offset: 0x00126320
		public DataObjectCopyingEventArgs(IDataObject dataObject, bool isDragDrop) : base(System.Windows.DataObject.CopyingEvent, isDragDrop)
		{
			if (dataObject == null)
			{
				throw new ArgumentNullException("dataObject");
			}
			this._dataObject = dataObject;
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x00127D43 File Offset: 0x00126343
		public IDataObject DataObject
		{
			get
			{
				return this._dataObject;
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x00127D4B File Offset: 0x0012634B
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((DataObjectCopyingEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001EB1 RID: 7857
		private IDataObject _dataObject;
	}
}
