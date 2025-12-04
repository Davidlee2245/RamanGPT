using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200011A RID: 282
	internal interface ISpaceReservationStackProvider
	{
		// Token: 0x0600092C RID: 2348
		ISpaceReservationStack Create(IWpfTextView wpfTextView);
	}
}
