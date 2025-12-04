using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.Documents;
using dnSpy.UI;

namespace dnSpy.Bookmarks.Navigator
{
	// Token: 0x0200071F RID: 1823
	[Export(typeof(BookmarkNavigator))]
	[Export(typeof(BookmarkNavigator2))]
	internal sealed class BookmarkNavigatorImpl : BookmarkNavigator2
	{
		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06003717 RID: 14103 RVA: 0x000D8081 File Offset: 0x000D6281
		// (set) Token: 0x06003718 RID: 14104 RVA: 0x000D8089 File Offset: 0x000D6289
		public override Bookmark ActiveBookmark
		{
			get
			{
				return this.activeBookmark;
			}
			set
			{
				this.SetActiveBookmark(value, true);
			}
		}

		// Token: 0x140000EA RID: 234
		// (add) Token: 0x06003719 RID: 14105 RVA: 0x000D8094 File Offset: 0x000D6294
		// (remove) Token: 0x0600371A RID: 14106 RVA: 0x000D80CC File Offset: 0x000D62CC
		public override event EventHandler ActiveBookmarkChanged;

		// Token: 0x0600371B RID: 14107 RVA: 0x000D8104 File Offset: 0x000D6304
		[ImportingConstructor]
		private BookmarkNavigatorImpl(UIDispatcher uiDispatcher, ViewBookmarkProvider viewBookmarkProvider, Lazy<ReferenceNavigatorService> referenceNavigatorService, [ImportMany] IEnumerable<Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>> bookmarkDocumentProviders)
		{
			BookmarkNavigatorImpl <>4__this = this;
			this.uiDispatcher = uiDispatcher;
			this.viewBookmarkProvider = viewBookmarkProvider;
			this.referenceNavigatorService = referenceNavigatorService;
			this.bookmarkDocumentProviders = (from a in bookmarkDocumentProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>>();
			this.activeBookmark = viewBookmarkProvider.DefaultBookmark;
			viewBookmarkProvider.BookmarksViewOrderChanged += this.ViewBookmarkProvider_BookmarksViewOrderChanged;
			this.UI(delegate
			{
				viewBookmarkProvider.SetActiveBookmark(<>4__this.activeBookmark);
			});
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000D81B0 File Offset: 0x000D63B0
		private void UI(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000D81BE File Offset: 0x000D63BE
		private void ViewBookmarkProvider_BookmarksViewOrderChanged(object sender, EventArgs e)
		{
			this.UI(delegate
			{
				this.ViewBookmarkProvider_BookmarksViewOrderChanged_UI();
			});
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x000D81D2 File Offset: 0x000D63D2
		private void ViewBookmarkProvider_BookmarksViewOrderChanged_UI()
		{
			this.uiDispatcher.VerifyAccess();
			if (!this.viewBookmarkProvider.BookmarksViewOrder.Contains(this.activeBookmark))
			{
				this.ActiveBookmark = this.viewBookmarkProvider.DefaultBookmark;
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x000D8208 File Offset: 0x000D6408
		public override bool CanSelectPreviousBookmark
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x000D820B File Offset: 0x000D640B
		public override void SelectPreviousBookmark()
		{
			this.SelectAndGoTo(this.GetNextBookmark(-1), false);
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x000D821B File Offset: 0x000D641B
		public override bool CanSelectNextBookmark
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000D821E File Offset: 0x000D641E
		public override void SelectNextBookmark()
		{
			this.SelectAndGoTo(this.GetNextBookmark(1), false);
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06003723 RID: 14115 RVA: 0x000D822E File Offset: 0x000D642E
		public override bool CanSelectPreviousBookmarkInDocument
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000D8231 File Offset: 0x000D6431
		public override void SelectPreviousBookmarkInDocument()
		{
			this.SelectAndGoTo(this.GetNextBookmarkInDocument(-1), false);
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06003725 RID: 14117 RVA: 0x000D8241 File Offset: 0x000D6441
		public override bool CanSelectNextBookmarkInDocument
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000D8244 File Offset: 0x000D6444
		public override void SelectNextBookmarkInDocument()
		{
			this.SelectAndGoTo(this.GetNextBookmarkInDocument(1), false);
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06003727 RID: 14119 RVA: 0x000D8254 File Offset: 0x000D6454
		public override bool CanSelectPreviousBookmarkWithSameLabel
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000D8257 File Offset: 0x000D6457
		public override void SelectPreviousBookmarkWithSameLabel()
		{
			this.SelectAndGoTo(this.GetNextBookmarkWithSameLabel(-1), true);
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06003729 RID: 14121 RVA: 0x000D8267 File Offset: 0x000D6467
		public override bool CanSelectNextBookmarkWithSameLabel
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000D826A File Offset: 0x000D646A
		public override void SelectNextBookmarkWithSameLabel()
		{
			this.SelectAndGoTo(this.GetNextBookmarkWithSameLabel(1), true);
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000D827C File Offset: 0x000D647C
		private Bookmark GetNextBookmark(int increment)
		{
			this.uiDispatcher.VerifyAccess();
			using (IEnumerator<Bookmark> enumerator = this.GetBookmarks(increment).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x000D82D4 File Offset: 0x000D64D4
		private Bookmark GetNextBookmarkInDocument(int increment)
		{
			this.uiDispatcher.VerifyAccess();
			BookmarkDocument currentDocument = this.GetDocument(this.activeBookmark);
			foreach (Bookmark bm in this.GetBookmarks(increment))
			{
				if (currentDocument == null)
				{
					return bm;
				}
				BookmarkDocument doc = this.GetDocument(bm);
				if (currentDocument.Equals(doc))
				{
					return bm;
				}
			}
			return null;
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x000D8358 File Offset: 0x000D6558
		private BookmarkDocument GetDocument(Bookmark bookmark)
		{
			this.uiDispatcher.VerifyAccess();
			if (bookmark == null)
			{
				return null;
			}
			Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>[] array = this.bookmarkDocumentProviders;
			for (int i = 0; i < array.Length; i++)
			{
				BookmarkDocument doc = array[i].Value.GetDocument(bookmark);
				if (doc != null)
				{
					return doc;
				}
			}
			return null;
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000D83A0 File Offset: 0x000D65A0
		private Bookmark GetNextBookmarkWithSameLabel(int increment)
		{
			this.uiDispatcher.VerifyAccess();
			if (this.currentLabels == null)
			{
				Bookmark bookmark = this.activeBookmark;
				this.currentLabels = (((bookmark != null) ? bookmark.Labels : null) ?? BookmarkNavigatorImpl.emptyLabels);
			}
			foreach (Bookmark bm in this.GetBookmarks(increment))
			{
				if (BookmarkNavigatorImpl.SameLabel(this.currentLabels, bm.Labels))
				{
					return bm;
				}
			}
			return null;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000D8438 File Offset: 0x000D6638
		private static bool SameLabel(ReadOnlyCollection<string> validLabels, ReadOnlyCollection<string> labels)
		{
			if (labels == null)
			{
				labels = BookmarkNavigatorImpl.emptyLabels;
			}
			if (validLabels.Count == 0)
			{
				return labels.Count == 0;
			}
			foreach (string label in labels)
			{
				if (validLabels.Contains(label))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000D84A8 File Offset: 0x000D66A8
		private IEnumerable<Bookmark> GetBookmarks(int increment)
		{
			this.uiDispatcher.VerifyAccess();
			IList<Bookmark> bookmarks = this.viewBookmarkProvider.BookmarksViewOrder;
			int currentIndex = bookmarks.IndexOf(this.activeBookmark);
			if (currentIndex < 0)
			{
				yield break;
			}
			currentIndex += increment;
			int i = 0;
			while (i < bookmarks.Count)
			{
				Bookmark bm = bookmarks[(currentIndex + bookmarks.Count) % bookmarks.Count];
				if (bm.IsEnabled)
				{
					yield return bm;
				}
				int num = i;
				i = num + 1;
				currentIndex += increment;
			}
			yield break;
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000D84C0 File Offset: 0x000D66C0
		private void SelectAndGoTo(Bookmark bookmark, bool keepLabels = false)
		{
			this.uiDispatcher.VerifyAccess();
			if (bookmark == null)
			{
				return;
			}
			ReadOnlyCollection<string> currentLabelsTmp = this.currentLabels;
			this.ActiveBookmark = bookmark;
			if (keepLabels)
			{
				this.currentLabels = currentLabelsTmp;
			}
			this.referenceNavigatorService.Value.GoTo(bookmark.Location, null);
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x000D850B File Offset: 0x000D670B
		public override void SetActiveBookmarkNoCheck(Bookmark bookmark)
		{
			this.SetActiveBookmark(bookmark, false);
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x000D8518 File Offset: 0x000D6718
		private void SetActiveBookmark(Bookmark bookmark, bool verifyBookmark)
		{
			this.uiDispatcher.VerifyAccess();
			this.currentLabels = null;
			if (bookmark == null || (verifyBookmark && !this.viewBookmarkProvider.BookmarksViewOrder.Contains(bookmark)))
			{
				bookmark = this.viewBookmarkProvider.DefaultBookmark;
			}
			if (this.activeBookmark == bookmark)
			{
				return;
			}
			this.activeBookmark = bookmark;
			this.viewBookmarkProvider.SetActiveBookmark(this.activeBookmark);
			EventHandler activeBookmarkChanged = this.ActiveBookmarkChanged;
			if (activeBookmarkChanged == null)
			{
				return;
			}
			activeBookmarkChanged(this, EventArgs.Empty);
		}

		// Token: 0x04001528 RID: 5416
		private Bookmark activeBookmark;

		// Token: 0x0400152A RID: 5418
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x0400152B RID: 5419
		private readonly ViewBookmarkProvider viewBookmarkProvider;

		// Token: 0x0400152C RID: 5420
		private readonly Lazy<ReferenceNavigatorService> referenceNavigatorService;

		// Token: 0x0400152D RID: 5421
		private readonly Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>[] bookmarkDocumentProviders;

		// Token: 0x0400152E RID: 5422
		private ReadOnlyCollection<string> currentLabels;

		// Token: 0x0400152F RID: 5423
		private static readonly ReadOnlyCollection<string> emptyLabels = new ReadOnlyCollection<string>(Array.Empty<string>());
	}
}
