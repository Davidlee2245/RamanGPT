using System;
using System.Windows;
using System.Windows.Automation;

namespace MS.Internal.Automation
{
	// Token: 0x020002EA RID: 746
	internal class AutomationPropertyInfo
	{
		// Token: 0x06001F23 RID: 7971 RVA: 0x000E6CE6 File Offset: 0x000E52E6
		internal AutomationPropertyInfo(AutomationProperty id, DependencyProperty dependencyProperty, DependencyProperty overrideDP)
		{
			this._id = id;
			this._dependencyProperty = dependencyProperty;
			this._overrideDP = overrideDP;
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x000E6D03 File Offset: 0x000E5303
		internal AutomationProperty ID
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x000E6D0B File Offset: 0x000E530B
		internal DependencyProperty DependencyProperty
		{
			get
			{
				return this._dependencyProperty;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x000E6D13 File Offset: 0x000E5313
		internal DependencyProperty OverrideDP
		{
			get
			{
				return this._overrideDP;
			}
		}

		// Token: 0x04001528 RID: 5416
		private AutomationProperty _id;

		// Token: 0x04001529 RID: 5417
		private DependencyProperty _dependencyProperty;

		// Token: 0x0400152A RID: 5418
		private DependencyProperty _overrideDP;
	}
}
