using System;

namespace System.Windows
{
	// Token: 0x020003ED RID: 1005
	internal class ReadOnlyPropertyMetadata : PropertyMetadata
	{
		// Token: 0x060029EA RID: 10730 RVA: 0x001170FD File Offset: 0x001156FD
		public ReadOnlyPropertyMetadata(object defaultValue, GetReadOnlyValueCallback getValueCallback, PropertyChangedCallback propertyChangedCallback) : base(defaultValue, propertyChangedCallback)
		{
			this._getValueCallback = getValueCallback;
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x0011710E File Offset: 0x0011570E
		internal override GetReadOnlyValueCallback GetReadOnlyValueCallback
		{
			get
			{
				return this._getValueCallback;
			}
		}

		// Token: 0x04001D40 RID: 7488
		private GetReadOnlyValueCallback _getValueCallback;
	}
}
