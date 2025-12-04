using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FE RID: 254
	internal interface IGlyphTextViewMarkerService
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000888 RID: 2184
		IWpfTextView TextView { get; }

		// Token: 0x06000889 RID: 2185
		void SetDotNetSpanMap(IDotNetSpanMap map);
	}
}
