using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010B RID: 267
	internal sealed class GlyphTextMarkerRemovedEventArgs : GlyphTextMarkerEventArgs
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x00028E81 File Offset: 0x00027081
		public GlyphTextMarkerRemovedEventArgs(IGlyphTextMarkerImpl marker) : base(marker)
		{
		}
	}
}
