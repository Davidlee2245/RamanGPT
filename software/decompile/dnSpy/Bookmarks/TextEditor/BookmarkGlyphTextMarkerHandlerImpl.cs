using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x02000708 RID: 1800
	[Export(typeof(BookmarkGlyphTextMarkerHandler))]
	internal sealed class BookmarkGlyphTextMarkerHandlerImpl : BookmarkGlyphTextMarkerHandler
	{
		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x000D6C6C File Offset: 0x000D4E6C
		public override IGlyphTextMarkerHandlerMouseProcessor MouseProcessor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x000D6C6F File Offset: 0x000D4E6F
		public override FrameworkElement GetPopupContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker)
		{
			return null;
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x000D6C72 File Offset: 0x000D4E72
		public override GlyphTextMarkerToolTip GetToolTipContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker)
		{
			return null;
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x000D6C75 File Offset: 0x000D4E75
		public override IEnumerable<GuidObject> GetContextMenuObjects(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker, Point marginRelativePoint)
		{
			Bookmark bm = (Bookmark)marker.Tag;
			yield return new GuidObject(MenuConstants.GUIDOBJ_BOOKMARK_GUID, bm);
			yield break;
		}
	}
}
