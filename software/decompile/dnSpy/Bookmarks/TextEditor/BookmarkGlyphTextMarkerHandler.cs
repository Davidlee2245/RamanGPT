using System;
using System.Collections.Generic;
using System.Windows;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x02000707 RID: 1799
	internal abstract class BookmarkGlyphTextMarkerHandler : IGlyphTextMarkerHandler
	{
		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x0600368E RID: 13966
		public abstract IGlyphTextMarkerHandlerMouseProcessor MouseProcessor { get; }

		// Token: 0x0600368F RID: 13967
		public abstract IEnumerable<GuidObject> GetContextMenuObjects(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker, Point marginRelativePoint);

		// Token: 0x06003690 RID: 13968
		public abstract GlyphTextMarkerToolTip GetToolTipContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker);

		// Token: 0x06003691 RID: 13969
		public abstract FrameworkElement GetPopupContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker);
	}
}
