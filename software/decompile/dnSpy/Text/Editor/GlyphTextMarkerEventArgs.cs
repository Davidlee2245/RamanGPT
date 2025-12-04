using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000109 RID: 265
	internal abstract class GlyphTextMarkerEventArgs : EventArgs
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00028E52 File Offset: 0x00027052
		public IGlyphTextMarkerImpl Marker { get; }

		// Token: 0x060008E9 RID: 2281 RVA: 0x00028E5A File Offset: 0x0002705A
		protected GlyphTextMarkerEventArgs(IGlyphTextMarkerImpl marker)
		{
			if (marker == null)
			{
				throw new ArgumentNullException("marker");
			}
			this.Marker = marker;
		}
	}
}
