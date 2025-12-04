using System;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000522 RID: 1314
	internal class RawStylusInputCustomData
	{
		// Token: 0x06003590 RID: 13712 RVA: 0x001405CF File Offset: 0x0013EBCF
		public RawStylusInputCustomData(StylusPlugIn owner, object data)
		{
			this._data = data;
			this._owner = owner;
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06003591 RID: 13713 RVA: 0x001405E5 File Offset: 0x0013EBE5
		public object Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06003592 RID: 13714 RVA: 0x001405ED File Offset: 0x0013EBED
		public StylusPlugIn Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x04002304 RID: 8964
		private StylusPlugIn _owner;

		// Token: 0x04002305 RID: 8965
		private object _data;
	}
}
