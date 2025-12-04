using System;

namespace System.Windows
{
	// Token: 0x0200043B RID: 1083
	public sealed class DataObjectSettingDataEventArgs : DataObjectEventArgs
	{
		// Token: 0x06002E7D RID: 11901 RVA: 0x00127EF0 File Offset: 0x001264F0
		public DataObjectSettingDataEventArgs(IDataObject dataObject, string format) : base(System.Windows.DataObject.SettingDataEvent, false)
		{
			if (dataObject == null)
			{
				throw new ArgumentNullException("dataObject");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			this._dataObject = dataObject;
			this._format = format;
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x00127F28 File Offset: 0x00126528
		public IDataObject DataObject
		{
			get
			{
				return this._dataObject;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x00127F30 File Offset: 0x00126530
		public string Format
		{
			get
			{
				return this._format;
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x00127F38 File Offset: 0x00126538
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((DataObjectSettingDataEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001EB7 RID: 7863
		private IDataObject _dataObject;

		// Token: 0x04001EB8 RID: 7864
		private string _format;
	}
}
