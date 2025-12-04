using System;
using dnSpy.Text.Settings;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025A RID: 602
	internal interface IOutputWindowOptions : ICommonEditorOptions
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001635 RID: 5685
		// (set) Token: 0x06001636 RID: 5686
		bool ShowTimestamps { get; set; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001637 RID: 5687
		// (set) Token: 0x06001638 RID: 5688
		string TimestampDateTimeFormat { get; set; }
	}
}
