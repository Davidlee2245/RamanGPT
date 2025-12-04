using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using dnSpy.Bookmarks.Navigator;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.Bookmarks.TextEditor;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Tabs;
using dnSpy.UI;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x02000712 RID: 1810
	[Export(typeof(TextViewBookmarkService))]
	internal sealed class TextViewBookmarkServiceImpl : TextViewBookmarkService
	{
		// Token: 0x060036C0 RID: 14016 RVA: 0x000D71E8 File Offset: 0x000D53E8
		[ImportingConstructor]
		private TextViewBookmarkServiceImpl(UIDispatcher uiDispatcher, Lazy<IDocumentTabService> documentTabService, Lazy<BookmarksService> bookmarksService, Lazy<BookmarkNavigator2> bookmarkNavigator, [ImportMany] IEnumerable<Lazy<TextViewBookmarkLocationProvider>> textViewBookmarkLocationProviders, [ImportMany] IEnumerable<Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>> bookmarkDocumentProviders)
		{
			this.uiDispatcher = uiDispatcher;
			this.documentTabService = documentTabService;
			this.bookmarksService = bookmarksService;
			this.bookmarkNavigator = bookmarkNavigator;
			this.textViewBookmarkLocationProviders = textViewBookmarkLocationProviders.ToArray<Lazy<TextViewBookmarkLocationProvider>>();
			this.bookmarkDocumentProviders = (from a in bookmarkDocumentProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>>();
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000D7256 File Offset: 0x000D5456
		private ITextView GetTextView(IDocumentTab tab)
		{
			IDocumentViewer documentViewer = ((tab != null) ? tab.UIContext : null) as IDocumentViewer;
			if (documentViewer == null)
			{
				return null;
			}
			return documentViewer.TextView;
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000D7274 File Offset: 0x000D5474
		private TextViewBookmarkServiceImpl.LocationsResult GetLocation(IDocumentTab tab, VirtualSnapshotPoint? position)
		{
			List<BookmarkLocation> allLocations = new List<BookmarkLocation>();
			ITextView textView = this.GetTextView(tab);
			if (textView == null)
			{
				return new TextViewBookmarkServiceImpl.LocationsResult(this.bookmarksService, null, allLocations);
			}
			VirtualSnapshotPoint pos = position ?? textView.Caret.Position.VirtualBufferPosition;
			if (pos.Position.Snapshot != textView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			TextViewBookmarkLocationResult? res = null;
			Lazy<TextViewBookmarkLocationProvider>[] array = this.textViewBookmarkLocationProviders;
			for (int i = 0; i < array.Length; i++)
			{
				TextViewBookmarkLocationResult? result = array[i].Value.CreateLocation(tab, textView, pos);
				if (((result != null) ? result.GetValueOrDefault().Location : null) != null)
				{
					allLocations.Add(result.Value.Location);
					if (result.Value.Span.Snapshot == textView.TextSnapshot && (res == null || result.Value.Span.Start < res.Value.Span.Start))
					{
						res = result;
					}
				}
			}
			return new TextViewBookmarkServiceImpl.LocationsResult(this.bookmarksService, res, allLocations);
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x000D73D8 File Offset: 0x000D55D8
		private Bookmark[] GetBookmarks(TextViewBookmarkLocationResult locations)
		{
			List<Bookmark> list = new List<Bookmark>();
			foreach (Bookmark bm in this.bookmarksService.Value.Bookmarks)
			{
				BookmarkLocation loc = locations.Location;
				if (bm.Location.Equals(loc))
				{
					list.Add(bm);
					break;
				}
			}
			return list.ToArray();
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x000D7438 File Offset: 0x000D5638
		private Bookmark[] GetBookmarks(IDocumentTab tab, VirtualSnapshotPoint? position)
		{
			Bookmark[] result;
			using (TextViewBookmarkServiceImpl.LocationsResult info = this.GetLocation(tab, position))
			{
				TextViewBookmarkLocationResult? locRes2 = info.locRes;
				if (locRes2 != null)
				{
					TextViewBookmarkLocationResult locRes = locRes2.GetValueOrDefault();
					result = this.GetBookmarks(locRes);
				}
				else
				{
					result = Array.Empty<Bookmark>();
				}
			}
			return result;
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x000D7498 File Offset: 0x000D5698
		private IDocumentTab GetTab(ITextView textView)
		{
			foreach (ITabGroup tabGroup in this.documentTabService.Value.TabGroupService.TabGroups)
			{
				foreach (ITabContent tabContent in tabGroup.TabContents)
				{
					IDocumentTab tab = tabContent as IDocumentTab;
					if (this.GetTextView(tab) == textView)
					{
						return tab;
					}
				}
			}
			return null;
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000D7538 File Offset: 0x000D5738
		public override void ToggleCreateBookmark(ITextView textView)
		{
			this.ToggleCreateBookmark(this.GetToggleCreateBookmarkInfo(this.GetTab(textView), new VirtualSnapshotPoint?(textView.Caret.Position.VirtualBufferPosition)));
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x000D7570 File Offset: 0x000D5770
		public override bool CanToggleCreateBookmark
		{
			get
			{
				return this.GetToggleCreateBookmarkKind() > ToggleCreateBookmarkKind.None;
			}
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000D757C File Offset: 0x000D577C
		public override void ToggleCreateBookmark()
		{
			this.ToggleCreateBookmark(this.GetToggleCreateBookmarkInfo(this.documentTabService.Value.ActiveTab, null));
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000D75B0 File Offset: 0x000D57B0
		public override ToggleCreateBookmarkKind GetToggleCreateBookmarkKind()
		{
			ToggleCreateBookmarkKind kind;
			using (TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult info = this.GetToggleCreateBookmarkInfo(this.documentTabService.Value.ActiveTab, null))
			{
				kind = info.kind;
			}
			return kind;
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000D7608 File Offset: 0x000D5808
		private TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult GetToggleCreateBookmarkInfo(IDocumentTab tab, VirtualSnapshotPoint? position)
		{
			TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult result;
			using (TextViewBookmarkServiceImpl.LocationsResult info = this.GetLocation(tab, position))
			{
				TextViewBookmarkLocationResult? locRes = info.locRes;
				Bookmark[] bms = (locRes == null) ? Array.Empty<Bookmark>() : this.GetBookmarks(locRes.Value);
				if (bms.Length != 0)
				{
					result = new TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult(this.bookmarksService, ToggleCreateBookmarkKind.Delete, bms, null);
				}
				else if (locRes == null || locRes.Value.Location == null)
				{
					result = new TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult(this.bookmarksService, ToggleCreateBookmarkKind.None, Array.Empty<Bookmark>(), null);
				}
				else
				{
					result = new TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult(this.bookmarksService, ToggleCreateBookmarkKind.Add, Array.Empty<Bookmark>(), info.TakeOwnership(locRes.Value.Location));
				}
			}
			return result;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000D76D4 File Offset: 0x000D58D4
		private void ToggleCreateBookmark(TextViewBookmarkServiceImpl.ToggleCreateBreakpointInfoResult info)
		{
			try
			{
				switch (info.kind)
				{
				case ToggleCreateBookmarkKind.Add:
				{
					Bookmark bookmark = this.bookmarksService.Value.Add(new BookmarkInfo(info.TakeOwnershipOfLocation(), new BookmarkSettings
					{
						IsEnabled = true
					}));
					if (bookmark != null)
					{
						this.bookmarkNavigator.Value.SetActiveBookmarkNoCheck(bookmark);
					}
					break;
				}
				case ToggleCreateBookmarkKind.Delete:
					this.bookmarksService.Value.Remove(info.bookmarks);
					break;
				}
			}
			finally
			{
				info.Dispose();
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x000D7770 File Offset: 0x000D5970
		public override bool CanToggleEnableBookmark
		{
			get
			{
				return this.GetToggleEnableBookmarkInfo(this.documentTabService.Value.ActiveTab, null).Item1 > ToggleEnableBookmarkKind.None;
			}
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000D77A4 File Offset: 0x000D59A4
		public override void ToggleEnableBookmark(ITextView textView)
		{
			this.ToggleEnableBookmark(this.GetTab(textView), new VirtualSnapshotPoint?(textView.Caret.Position.VirtualBufferPosition));
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x000D77D8 File Offset: 0x000D59D8
		public override void ToggleEnableBookmark()
		{
			this.ToggleEnableBookmark(this.documentTabService.Value.ActiveTab, null);
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x000D7804 File Offset: 0x000D5A04
		private void ToggleEnableBookmark(IDocumentTab tab, VirtualSnapshotPoint? position)
		{
			ValueTuple<ToggleEnableBookmarkKind, Bookmark[]> info = this.GetToggleEnableBookmarkInfo(tab, position);
			bool newIsEnabled;
			switch (info.Item1)
			{
			case ToggleEnableBookmarkKind.None:
				return;
			case ToggleEnableBookmarkKind.Enable:
				newIsEnabled = true;
				break;
			case ToggleEnableBookmarkKind.Disable:
				newIsEnabled = false;
				break;
			default:
				return;
			}
			this.bookmarksService.Value.Modify(info.Item2.Select(delegate(Bookmark a)
			{
				BookmarkSettings newSettings = a.Settings;
				newSettings.IsEnabled = newIsEnabled;
				return new BookmarkAndSettings(a, newSettings);
			}).ToArray<BookmarkAndSettings>());
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000D787C File Offset: 0x000D5A7C
		public override ToggleEnableBookmarkKind GetToggleEnableBookmarkKind()
		{
			return this.GetToggleEnableBookmarkInfo(this.documentTabService.Value.ActiveTab, null).Item1;
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x000D78B0 File Offset: 0x000D5AB0
		[return: TupleElementNames(new string[]
		{
			"kind",
			"bookmarks"
		})]
		private ValueTuple<ToggleEnableBookmarkKind, Bookmark[]> GetToggleEnableBookmarkInfo(IDocumentTab tab, VirtualSnapshotPoint? position)
		{
			Bookmark[] bms = this.GetBookmarks(tab, position);
			if (bms.Length == 0)
			{
				return new ValueTuple<ToggleEnableBookmarkKind, Bookmark[]>(ToggleEnableBookmarkKind.None, Array.Empty<Bookmark>());
			}
			return new ValueTuple<ToggleEnableBookmarkKind, Bookmark[]>((!bms.All((Bookmark a) => a.IsEnabled)) ? ToggleEnableBookmarkKind.Enable : ToggleEnableBookmarkKind.Disable, bms);
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x000D790A File Offset: 0x000D5B0A
		public override bool CanClearBookmarks
		{
			get
			{
				return this.bookmarksService.Value.Bookmarks.Length != 0;
			}
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000D7920 File Offset: 0x000D5B20
		public override void ClearBookmarks()
		{
			this.bookmarksService.Value.Clear();
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000D7932 File Offset: 0x000D5B32
		private EnableAllBookmarksKind GetEnableAllBookmarksKind(Bookmark[] bookmarks)
		{
			if (bookmarks.Length == 0)
			{
				return EnableAllBookmarksKind.None;
			}
			if (bookmarks.All((Bookmark a) => a.IsEnabled))
			{
				return EnableAllBookmarksKind.Disable;
			}
			return EnableAllBookmarksKind.Enable;
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000D7964 File Offset: 0x000D5B64
		public override EnableAllBookmarksKind GetEnableAllBookmarksKind()
		{
			return this.GetEnableAllBookmarksKind(this.bookmarksService.Value.Bookmarks);
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x000D797C File Offset: 0x000D5B7C
		public override bool CanEnableAllBookmarks
		{
			get
			{
				return this.GetEnableAllBookmarksKind() > EnableAllBookmarksKind.None;
			}
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x000D7988 File Offset: 0x000D5B88
		public override void EnableAllBookmarks()
		{
			Bookmark[] bookmarks = this.bookmarksService.Value.Bookmarks;
			EnableAllBookmarksKind kind = this.GetEnableAllBookmarksKind(bookmarks);
			if (kind == EnableAllBookmarksKind.None)
			{
				return;
			}
			bool enable = kind == EnableAllBookmarksKind.Enable;
			List<BookmarkAndSettings> newSettings = new List<BookmarkAndSettings>(bookmarks.Length);
			foreach (Bookmark bm in bookmarks)
			{
				BookmarkSettings settings = bm.Settings;
				if (settings.IsEnabled != enable)
				{
					settings.IsEnabled = enable;
					newSettings.Add(new BookmarkAndSettings(bm, settings));
				}
			}
			if (newSettings.Count > 0)
			{
				this.bookmarksService.Value.Modify(newSettings.ToArray());
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x000D7A21 File Offset: 0x000D5C21
		public override bool CanClearAllBookmarksInDocument
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000D7A24 File Offset: 0x000D5C24
		public override void ClearAllBookmarksInDocument()
		{
			BookmarkDocument currentDoc = this.GetDocument(this.bookmarkNavigator.Value.ActiveBookmark);
			if (currentDoc == null)
			{
				return;
			}
			this.bookmarksService.Value.Remove((from a in this.bookmarksService.Value.Bookmarks
			where currentDoc.Equals(this.GetDocument(a))
			select a).ToArray<Bookmark>());
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x000D7A9C File Offset: 0x000D5C9C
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

		// Token: 0x0400150F RID: 5391
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x04001510 RID: 5392
		private readonly Lazy<IDocumentTabService> documentTabService;

		// Token: 0x04001511 RID: 5393
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x04001512 RID: 5394
		private readonly Lazy<BookmarkNavigator2> bookmarkNavigator;

		// Token: 0x04001513 RID: 5395
		private readonly Lazy<TextViewBookmarkLocationProvider>[] textViewBookmarkLocationProviders;

		// Token: 0x04001514 RID: 5396
		private readonly Lazy<BookmarkDocumentProvider, IBookmarkDocumentProviderMetadata>[] bookmarkDocumentProviders;

		// Token: 0x02000C33 RID: 3123
		private readonly struct LocationsResult : IDisposable
		{
			// Token: 0x06004BBD RID: 19389 RVA: 0x00112940 File Offset: 0x00110B40
			public LocationsResult(Lazy<BookmarksService> bookmarksService, TextViewBookmarkLocationResult? locRes, List<BookmarkLocation> allLocations)
			{
				this.bookmarksService = bookmarksService;
				this.locRes = locRes;
				this.allLocations = allLocations;
			}

			// Token: 0x06004BBE RID: 19390 RVA: 0x00112958 File Offset: 0x00110B58
			public void Dispose()
			{
				if (this.allLocations.Count > 0)
				{
					BookmarksService value = this.bookmarksService.Value;
					BMObject[] objs = this.allLocations.ToArray();
					value.Close(objs);
				}
			}

			// Token: 0x06004BBF RID: 19391 RVA: 0x00112990 File Offset: 0x00110B90
			public BookmarkLocation TakeOwnership(BookmarkLocation location)
			{
				this.allLocations.Remove(location);
				return location;
			}

			// Token: 0x04002383 RID: 9091
			public readonly TextViewBookmarkLocationResult? locRes;

			// Token: 0x04002384 RID: 9092
			private readonly Lazy<BookmarksService> bookmarksService;

			// Token: 0x04002385 RID: 9093
			private readonly List<BookmarkLocation> allLocations;
		}

		// Token: 0x02000C34 RID: 3124
		private struct ToggleCreateBreakpointInfoResult : IDisposable
		{
			// Token: 0x06004BC0 RID: 19392 RVA: 0x001129A0 File Offset: 0x00110BA0
			public ToggleCreateBreakpointInfoResult(Lazy<BookmarksService> bookmarksService, ToggleCreateBookmarkKind kind, Bookmark[] bookmarks, BookmarkLocation location)
			{
				this.bookmarksService = bookmarksService;
				this.kind = kind;
				this.bookmarks = bookmarks;
				this.location = location;
			}

			// Token: 0x06004BC1 RID: 19393 RVA: 0x001129BF File Offset: 0x00110BBF
			public void Dispose()
			{
				if (this.location != null)
				{
					this.bookmarksService.Value.Close(this.location);
				}
			}

			// Token: 0x06004BC2 RID: 19394 RVA: 0x001129DF File Offset: 0x00110BDF
			public BookmarkLocation TakeOwnershipOfLocation()
			{
				BookmarkLocation result = this.location;
				this.location = null;
				return result;
			}

			// Token: 0x04002386 RID: 9094
			private readonly Lazy<BookmarksService> bookmarksService;

			// Token: 0x04002387 RID: 9095
			public readonly ToggleCreateBookmarkKind kind;

			// Token: 0x04002388 RID: 9096
			public readonly Bookmark[] bookmarks;

			// Token: 0x04002389 RID: 9097
			public BookmarkLocation location;
		}
	}
}
