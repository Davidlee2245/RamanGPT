using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010A RID: 266
	internal sealed class GlyphTextMarkerAddedEventArgs : GlyphTextMarkerEventArgs
	{
		// Token: 0x060008EA RID: 2282 RVA: 0x00028E78 File Offset: 0x00027078
		public GlyphTextMarkerAddedEventArgs(IGlyphTextMarkerImpl marker) : base(marker)
		{
		}
	}
}
