using System;
using System.Collections.Generic;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FF RID: 255
	internal interface IGlyphTextMarkerListener
	{
		// Token: 0x0600088A RID: 2186
		void OnAdded(IEnumerable<IGlyphTextMarkerImpl> markers);

		// Token: 0x0600088B RID: 2187
		void OnRemoved(IEnumerable<IGlyphTextMarkerImpl> markers);
	}
}
