using System;

namespace System.Windows
{
	// Token: 0x020003A6 RID: 934
	public class EventPrivateKey
	{
		// Token: 0x060026B7 RID: 9911 RVA: 0x0010C089 File Offset: 0x0010A689
		public EventPrivateKey()
		{
			this._globalIndex = GlobalEventManager.GetNextAvailableGlobalIndex(this);
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x0010C09D File Offset: 0x0010A69D
		internal int GlobalIndex
		{
			get
			{
				return this._globalIndex;
			}
		}

		// Token: 0x04001C18 RID: 7192
		private int _globalIndex;
	}
}
