using System;
using System.Collections.Generic;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010C RID: 268
	internal sealed class GlyphTextMarkersRemovedEventArgs : EventArgs
	{
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00028E8A File Offset: 0x0002708A
		public HashSet<IGlyphTextMarkerImpl> Markers { get; }

		// Token: 0x060008ED RID: 2285 RVA: 0x00028E92 File Offset: 0x00027092
		public GlyphTextMarkersRemovedEventArgs(HashSet<IGlyphTextMarkerImpl> markers)
		{
			if (markers == null)
			{
				throw new ArgumentNullException("markers");
			}
			this.Markers = markers;
		}
	}
}
