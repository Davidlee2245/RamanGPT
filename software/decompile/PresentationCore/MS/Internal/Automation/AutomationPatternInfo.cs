using System;
using System.Windows.Automation;

namespace MS.Internal.Automation
{
	// Token: 0x020002E9 RID: 745
	internal class AutomationPatternInfo
	{
		// Token: 0x06001F20 RID: 7968 RVA: 0x000E6CC0 File Offset: 0x000E52C0
		internal AutomationPatternInfo(AutomationPattern id, WrapObject wcpWrapper)
		{
			this._id = id;
			this._wcpWrapper = wcpWrapper;
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x000E6CD6 File Offset: 0x000E52D6
		internal AutomationPattern ID
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x000E6CDE File Offset: 0x000E52DE
		internal WrapObject WcpWrapper
		{
			get
			{
				return this._wcpWrapper;
			}
		}

		// Token: 0x04001526 RID: 5414
		private AutomationPattern _id;

		// Token: 0x04001527 RID: 5415
		private WrapObject _wcpWrapper;
	}
}
