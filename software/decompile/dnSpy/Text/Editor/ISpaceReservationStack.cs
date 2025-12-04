using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000119 RID: 281
	internal interface ISpaceReservationStack
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000924 RID: 2340
		bool IsMouseOver { get; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000925 RID: 2341
		bool HasAggregateFocus { get; }

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06000926 RID: 2342
		// (remove) Token: 0x06000927 RID: 2343
		event EventHandler GotAggregateFocus;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000928 RID: 2344
		// (remove) Token: 0x06000929 RID: 2345
		event EventHandler LostAggregateFocus;

		// Token: 0x0600092A RID: 2346
		void Refresh();

		// Token: 0x0600092B RID: 2347
		ISpaceReservationManager GetSpaceReservationManager(string name);
	}
}
