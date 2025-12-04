using System;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x0200043A RID: 1082
	public sealed class DataObjectPastingEventArgs : DataObjectEventArgs
	{
		// Token: 0x06002E76 RID: 11894 RVA: 0x00127DB4 File Offset: 0x001263B4
		public DataObjectPastingEventArgs(IDataObject dataObject, bool isDragDrop, string formatToApply) : base(System.Windows.DataObject.PastingEvent, isDragDrop)
		{
			if (dataObject == null)
			{
				throw new ArgumentNullException("dataObject");
			}
			if (formatToApply == null)
			{
				throw new ArgumentNullException("formatToApply");
			}
			if (formatToApply == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			if (!dataObject.GetDataPresent(formatToApply))
			{
				throw new ArgumentException(SR.Get("DataObject_DataFormatNotPresentOnDataObject", new object[]
				{
					formatToApply
				}));
			}
			this._originalDataObject = dataObject;
			this._dataObject = dataObject;
			this._formatToApply = formatToApply;
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x00127E3E File Offset: 0x0012643E
		public IDataObject SourceDataObject
		{
			get
			{
				return this._originalDataObject;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00127E46 File Offset: 0x00126446
		// (set) Token: 0x06002E79 RID: 11897 RVA: 0x00127E50 File Offset: 0x00126450
		public IDataObject DataObject
		{
			get
			{
				return this._dataObject;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				string[] formats = value.GetFormats(false);
				if (formats == null || formats.Length == 0)
				{
					throw new ArgumentException(SR.Get("DataObject_DataObjectMustHaveAtLeastOneFormat"));
				}
				this._dataObject = value;
				this._formatToApply = formats[0];
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x00127E9A File Offset: 0x0012649A
		// (set) Token: 0x06002E7B RID: 11899 RVA: 0x00127EA2 File Offset: 0x001264A2
		public string FormatToApply
		{
			get
			{
				return this._formatToApply;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this._dataObject.GetDataPresent(value))
				{
					throw new ArgumentException(SR.Get("DataObject_DataFormatNotPresentOnDataObject", new object[]
					{
						value
					}));
				}
				this._formatToApply = value;
			}
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x00127EE1 File Offset: 0x001264E1
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((DataObjectPastingEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001EB4 RID: 7860
		private IDataObject _originalDataObject;

		// Token: 0x04001EB5 RID: 7861
		private IDataObject _dataObject;

		// Token: 0x04001EB6 RID: 7862
		private string _formatToApply;
	}
}
