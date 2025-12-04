using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000EF RID: 239
	internal interface IGlyphTextMarkerImpl : IGlyphTextMarker
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000835 RID: 2101
		Func<ITextView, bool> TextViewFilter { get; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000836 RID: 2102
		IGlyphTextMarkerHandler Handler { get; }
	}
}
