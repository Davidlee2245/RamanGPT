using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Text.Editor;
using dnSpy.UI;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x0200070D RID: 1805
	[Export(typeof(IBookmarksServiceListener))]
	internal sealed class BookmarkMarker : IBookmarksServiceListener
	{
		// Token: 0x060036A5 RID: 13989 RVA: 0x000D6D8D File Offset: 0x000D4F8D
		[ImportingConstructor]
		private BookmarkMarker(UIDispatcher uiDispatcher, Lazy<IGlyphTextMarkerService> glyphTextMarkerService, BookmarkGlyphTextMarkerLocationProviderService bookmarkGlyphTextMarkerLocationProviderService, BookmarkGlyphTextMarkerHandler bookmarkGlyphTextMarkerHandler)
		{
			this.uiDispatcher = uiDispatcher;
			this.glyphTextMarkerService = glyphTextMarkerService;
			this.bookmarkGlyphTextMarkerLocationProviderService = bookmarkGlyphTextMarkerLocationProviderService;
			this.bookmarkGlyphTextMarkerHandler = bookmarkGlyphTextMarkerHandler;
			this.UI(delegate
			{
				this.Initialize_UI();
			});
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x000D6DC4 File Offset: 0x000D4FC4
		private void UI(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000D6DD4 File Offset: 0x000D4FD4
		private void Initialize_UI()
		{
			this.uiDispatcher.VerifyAccess();
			this.bookmarkInfos = new BookmarkInfo[]
			{
				new BookmarkInfo(BookmarkKind.BookmarkDisabled, null, null, null, 990),
				new BookmarkInfo(BookmarkKind.BookmarkEnabled, null, null, null, 1000)
			};
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x000D6E1A File Offset: 0x000D501A
		void IBookmarksServiceListener.Initialize(BookmarksService bookmarksService)
		{
			bookmarksService.BookmarksChanged += this.BookmarksService_BookmarksChanged;
			bookmarksService.BookmarksModified += this.BookmarksService_BookmarksModified;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x000D6E40 File Offset: 0x000D5040
		private void BookmarksService_BookmarksChanged(object sender, CollectionChangedEventArgs<Bookmark> e)
		{
			BookmarkMarker.<>c__DisplayClass10_0 CS$<>8__locals1 = new BookmarkMarker.<>c__DisplayClass10_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.e = e;
			if (CS$<>8__locals1.e.Added)
			{
				this.UI(delegate
				{
					CS$<>8__locals1.<>4__this.OnBookmarksAdded_UI(CS$<>8__locals1.e);
				});
				return;
			}
			List<ValueTuple<Bookmark, BookmarkMarker.BookmarkData>> list = new List<ValueTuple<Bookmark, BookmarkMarker.BookmarkData>>(CS$<>8__locals1.e.Objects.Count);
			foreach (Bookmark bm in CS$<>8__locals1.e.Objects)
			{
				BookmarkMarker.BookmarkData data;
				if (bm.TryGetData<BookmarkMarker.BookmarkData>(out data))
				{
					list.Add(new ValueTuple<Bookmark, BookmarkMarker.BookmarkData>(bm, data));
				}
			}
			if (list.Count > 0)
			{
				this.UI(delegate
				{
					CS$<>8__locals1.<>4__this.OnBookmarksRemoved_UI(list);
				});
			}
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x000D6F30 File Offset: 0x000D5130
		private void OnBookmarksAdded_UI(CollectionChangedEventArgs<Bookmark> e)
		{
			this.uiDispatcher.VerifyAccess();
			if (!e.Added)
			{
				throw new InvalidOperationException();
			}
			foreach (Bookmark bm in e.Objects)
			{
				GlyphTextMarkerLocationInfo location = this.bookmarkGlyphTextMarkerLocationProviderService.GetLocation(bm);
				if (location != null)
				{
					bm.GetOrCreateData<BookmarkMarker.BookmarkData>(() => new BookmarkMarker.BookmarkData(location));
					this.UpdateMarker(bm);
				}
			}
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x000D6FCC File Offset: 0x000D51CC
		private void OnBookmarksRemoved_UI([TupleElementNames(new string[]
		{
			"bookmark",
			"data"
		})] List<ValueTuple<Bookmark, BookmarkMarker.BookmarkData>> list)
		{
			this.uiDispatcher.VerifyAccess();
			this.glyphTextMarkerService.Value.Remove((from a in list
			select a.Item2.Marker).OfType<IGlyphTextMarker>());
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x000D7020 File Offset: 0x000D5220
		private void BookmarksService_BookmarksModified(object sender, BookmarksModifiedEventArgs e)
		{
			this.UI(delegate
			{
				this.OnBookmarksModified_UI((from a in e.Bookmarks
				select a.Bookmark).ToArray<Bookmark>());
			});
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x000D7054 File Offset: 0x000D5254
		private void OnBookmarksModified_UI(IList<Bookmark> bookmarks)
		{
			this.uiDispatcher.VerifyAccess();
			List<Bookmark> bms = new List<Bookmark>(bookmarks.Count);
			List<IGlyphTextMarker> removedMarkers = new List<IGlyphTextMarker>(bookmarks.Count);
			for (int i = 0; i < bookmarks.Count; i++)
			{
				Bookmark bm = bookmarks[i];
				BookmarkMarker.BookmarkData data;
				if (bm.TryGetData<BookmarkMarker.BookmarkData>(out data))
				{
					bms.Add(bm);
					if (data.Marker != null && data.Info != this.bookmarkInfos[(int)BookmarkImageUtilities.GetBookmarkKind(bm)])
					{
						removedMarkers.Add(data.Marker);
						data.Marker = null;
					}
				}
			}
			this.glyphTextMarkerService.Value.Remove(removedMarkers);
			foreach (Bookmark bm2 in bms)
			{
				this.UpdateMarker(bm2);
			}
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000D7138 File Offset: 0x000D5338
		private void UpdateMarker(Bookmark bm)
		{
			BookmarkMarker.BookmarkData data;
			if (!bm.TryGetData<BookmarkMarker.BookmarkData>(out data))
			{
				return;
			}
			BookmarkInfo info = this.bookmarkInfos[(int)BookmarkImageUtilities.GetBookmarkKind(bm)];
			if (data.Info == info && data.Marker != null)
			{
				return;
			}
			data.Info = info;
			if (data.Marker != null)
			{
				this.glyphTextMarkerService.Value.Remove(data.Marker);
			}
			data.Marker = this.glyphTextMarkerService.Value.AddMarker(data.Location, info.ImageReference, info.MarkerTypeName, info.SelectedMarkerTypeName, info.ClassificationType, info.ZIndex, bm, this.bookmarkGlyphTextMarkerHandler, null);
		}

		// Token: 0x040014FE RID: 5374
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x040014FF RID: 5375
		private readonly Lazy<IGlyphTextMarkerService> glyphTextMarkerService;

		// Token: 0x04001500 RID: 5376
		private readonly BookmarkGlyphTextMarkerLocationProviderService bookmarkGlyphTextMarkerLocationProviderService;

		// Token: 0x04001501 RID: 5377
		private readonly BookmarkGlyphTextMarkerHandler bookmarkGlyphTextMarkerHandler;

		// Token: 0x04001502 RID: 5378
		private BookmarkInfo[] bookmarkInfos;

		// Token: 0x02000C2D RID: 3117
		private sealed class BookmarkData
		{
			// Token: 0x17001316 RID: 4886
			// (get) Token: 0x06004BAB RID: 19371 RVA: 0x00112828 File Offset: 0x00110A28
			public GlyphTextMarkerLocationInfo Location { get; }

			// Token: 0x17001317 RID: 4887
			// (get) Token: 0x06004BAC RID: 19372 RVA: 0x00112830 File Offset: 0x00110A30
			// (set) Token: 0x06004BAD RID: 19373 RVA: 0x00112838 File Offset: 0x00110A38
			public IGlyphTextMarker Marker { get; set; }

			// Token: 0x17001318 RID: 4888
			// (get) Token: 0x06004BAE RID: 19374 RVA: 0x00112841 File Offset: 0x00110A41
			// (set) Token: 0x06004BAF RID: 19375 RVA: 0x00112849 File Offset: 0x00110A49
			public BookmarkInfo Info { get; set; }

			// Token: 0x06004BB0 RID: 19376 RVA: 0x00112852 File Offset: 0x00110A52
			public BookmarkData(GlyphTextMarkerLocationInfo location)
			{
				if (location == null)
				{
					throw new ArgumentNullException("location");
				}
				this.Location = location;
			}
		}
	}
}
