using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.UI;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x0200072E RID: 1838
	[Export(typeof(BookmarksService))]
	internal sealed class BookmarksServiceImpl : BookmarksService
	{
		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003782 RID: 14210 RVA: 0x000D9635 File Offset: 0x000D7835
		internal UIDispatcher Dispatcher
		{
			get
			{
				return this.uiDispatcher;
			}
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000D9640 File Offset: 0x000D7840
		[ImportingConstructor]
		private BookmarksServiceImpl(UIDispatcher uiDispatcher, [ImportMany] IEnumerable<Lazy<IBookmarksServiceListener>> bookmarksServiceListener)
		{
			this.lockObj = new object();
			this.bookmarks = new HashSet<BookmarkImpl>();
			this.locationToBookmark = new Dictionary<BookmarkLocation, BookmarkImpl>();
			this.uiDispatcher = uiDispatcher;
			this.bookmarkId = 0;
			foreach (Lazy<IBookmarksServiceListener> lazy in bookmarksServiceListener)
			{
				lazy.Value.Initialize(this);
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x000D96C0 File Offset: 0x000D78C0
		private void BMThread(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x000D96D0 File Offset: 0x000D78D0
		public override void Modify(BookmarkAndSettings[] settings)
		{
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			this.BMThread(delegate
			{
				this.ModifyCore(settings);
			});
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x000D9718 File Offset: 0x000D7918
		private void ModifyCore(BookmarkAndSettings[] settings)
		{
			this.uiDispatcher.VerifyAccess();
			List<BookmarkAndOldSettings> bms = new List<BookmarkAndOldSettings>(settings.Length);
			object obj = this.lockObj;
			lock (obj)
			{
				foreach (BookmarkAndSettings info in settings)
				{
					BookmarkImpl bmImpl = info.Bookmark as BookmarkImpl;
					if (bmImpl != null && this.bookmarks.Contains(bmImpl))
					{
						BookmarkSettings currentSettings = bmImpl.Settings;
						if (!(currentSettings == info.Settings))
						{
							bms.Add(new BookmarkAndOldSettings(bmImpl, currentSettings));
							bmImpl.WriteSettings_BMThread(info.Settings);
						}
					}
				}
			}
			if (bms.Count > 0)
			{
				EventHandler<BookmarksModifiedEventArgs> bookmarksModified = this.BookmarksModified;
				if (bookmarksModified == null)
				{
					return;
				}
				bookmarksModified(this, new BookmarksModifiedEventArgs(new ReadOnlyCollection<BookmarkAndOldSettings>(bms)));
			}
		}

		// Token: 0x140000EC RID: 236
		// (add) Token: 0x06003787 RID: 14215 RVA: 0x000D9800 File Offset: 0x000D7A00
		// (remove) Token: 0x06003788 RID: 14216 RVA: 0x000D9838 File Offset: 0x000D7A38
		public override event EventHandler<BookmarksModifiedEventArgs> BookmarksModified;

		// Token: 0x140000ED RID: 237
		// (add) Token: 0x06003789 RID: 14217 RVA: 0x000D9870 File Offset: 0x000D7A70
		// (remove) Token: 0x0600378A RID: 14218 RVA: 0x000D98A8 File Offset: 0x000D7AA8
		public override event EventHandler<CollectionChangedEventArgs<Bookmark>> BookmarksChanged;

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x000D98E0 File Offset: 0x000D7AE0
		public override Bookmark[] Bookmarks
		{
			get
			{
				object obj = this.lockObj;
				Bookmark[] array;
				lock (obj)
				{
					array = this.bookmarks.ToArray<BookmarkImpl>();
					array = array;
				}
				return array;
			}
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x000D992C File Offset: 0x000D7B2C
		public override Bookmark[] Add(BookmarkInfo[] bookmarks)
		{
			if (bookmarks == null)
			{
				throw new ArgumentNullException("bookmarks");
			}
			List<BookmarkImpl> bmImpls = new List<BookmarkImpl>(bookmarks.Length);
			List<BMObject> objsToClose = null;
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = 0; i < bookmarks.Length; i++)
				{
					BookmarkLocation location = bookmarks[i].Location;
					if (this.locationToBookmark.ContainsKey(location))
					{
						if (objsToClose == null)
						{
							objsToClose = new List<BMObject>();
						}
						objsToClose.Add(location);
					}
					else
					{
						int num = this.bookmarkId;
						this.bookmarkId = num + 1;
						BookmarkImpl bm = new BookmarkImpl(this, num, location, bookmarks[i].Settings);
						bmImpls.Add(bm);
					}
				}
				this.BMThread(delegate
				{
					this.AddCore(bmImpls, objsToClose);
				});
			}
			return bmImpls.ToArray();
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x000D9A3C File Offset: 0x000D7C3C
		private void AddCore(List<BookmarkImpl> bookmarks, List<BMObject> objsToClose)
		{
			this.uiDispatcher.VerifyAccess();
			List<Bookmark> added = new List<Bookmark>(bookmarks.Count);
			object obj = this.lockObj;
			lock (obj)
			{
				foreach (BookmarkImpl bm in bookmarks)
				{
					if (!this.bookmarks.Contains(bm))
					{
						if (this.locationToBookmark.ContainsKey(bm.Location))
						{
							if (objsToClose == null)
							{
								objsToClose = new List<BMObject>();
							}
							objsToClose.Add(bm);
						}
						else
						{
							added.Add(bm);
							this.bookmarks.Add(bm);
							this.locationToBookmark.Add(bm.Location, bm);
						}
					}
				}
			}
			if (objsToClose != null)
			{
				foreach (BMObject bmobject in objsToClose)
				{
					bmobject.Close();
				}
			}
			if (added.Count > 0)
			{
				EventHandler<CollectionChangedEventArgs<Bookmark>> bookmarksChanged = this.BookmarksChanged;
				if (bookmarksChanged == null)
				{
					return;
				}
				bookmarksChanged(this, new CollectionChangedEventArgs<Bookmark>(added, true));
			}
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x000D9B84 File Offset: 0x000D7D84
		public override void Remove(Bookmark[] bookmarks)
		{
			if (bookmarks == null)
			{
				throw new ArgumentNullException("bookmarks");
			}
			this.BMThread(delegate
			{
				this.RemoveCore(bookmarks);
			});
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x000D9BCC File Offset: 0x000D7DCC
		private void RemoveCore(Bookmark[] bookmarks)
		{
			this.uiDispatcher.VerifyAccess();
			List<Bookmark> removed = new List<Bookmark>(bookmarks.Length);
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = 0; i < bookmarks.Length; i++)
				{
					BookmarkImpl bmImpl = bookmarks[i] as BookmarkImpl;
					if (bmImpl != null && this.bookmarks.Contains(bmImpl))
					{
						removed.Add(bmImpl);
						this.bookmarks.Remove(bmImpl);
						this.locationToBookmark.Remove(bmImpl.Location);
					}
				}
			}
			if (removed.Count > 0)
			{
				EventHandler<CollectionChangedEventArgs<Bookmark>> bookmarksChanged = this.BookmarksChanged;
				if (bookmarksChanged != null)
				{
					bookmarksChanged(this, new CollectionChangedEventArgs<Bookmark>(removed, false));
				}
				foreach (Bookmark bookmark in removed)
				{
					bookmark.Close();
				}
			}
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x000D9CD4 File Offset: 0x000D7ED4
		public override void Clear()
		{
			this.BMThread(delegate
			{
				this.ClearCore();
			});
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x000D9CE8 File Offset: 0x000D7EE8
		private void ClearCore()
		{
			this.uiDispatcher.VerifyAccess();
			object obj = this.lockObj;
			Bookmark[] removed;
			lock (obj)
			{
				Bookmark[] array = this.bookmarks.ToArray<BookmarkImpl>();
				removed = array;
				this.bookmarks.Clear();
				this.locationToBookmark.Clear();
			}
			if (removed.Length != 0)
			{
				EventHandler<CollectionChangedEventArgs<Bookmark>> bookmarksChanged = this.BookmarksChanged;
				if (bookmarksChanged != null)
				{
					bookmarksChanged(this, new CollectionChangedEventArgs<Bookmark>(removed, false));
				}
				Bookmark[] array = removed;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Close();
				}
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x000D9D8C File Offset: 0x000D7F8C
		public override void Close(BMObject[] objs)
		{
			if (objs == null)
			{
				throw new ArgumentNullException("objs");
			}
			this.BMThread(delegate
			{
				this.Close_BMThread(objs);
			});
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x000D9DD4 File Offset: 0x000D7FD4
		private void Close_BMThread(BMObject[] objs)
		{
			this.uiDispatcher.VerifyAccess();
			for (int i = 0; i < objs.Length; i++)
			{
				objs[i].Close();
			}
		}

		// Token: 0x04001553 RID: 5459
		private readonly object lockObj;

		// Token: 0x04001554 RID: 5460
		private readonly HashSet<BookmarkImpl> bookmarks;

		// Token: 0x04001555 RID: 5461
		private readonly Dictionary<BookmarkLocation, BookmarkImpl> locationToBookmark;

		// Token: 0x04001556 RID: 5462
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x04001557 RID: 5463
		private int bookmarkId;
	}
}
