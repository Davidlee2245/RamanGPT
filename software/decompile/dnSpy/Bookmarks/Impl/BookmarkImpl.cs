using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000723 RID: 1827
	internal sealed class BookmarkImpl : Bookmark
	{
		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06003750 RID: 14160 RVA: 0x000D8D31 File Offset: 0x000D6F31
		public override int Id { get; }

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000D8D39 File Offset: 0x000D6F39
		public override BookmarkLocation Location { get; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x000D8D44 File Offset: 0x000D6F44
		// (set) Token: 0x06003753 RID: 14163 RVA: 0x000D8D88 File Offset: 0x000D6F88
		public override BookmarkSettings Settings
		{
			get
			{
				object obj = this.lockObj;
				BookmarkSettings result;
				lock (obj)
				{
					result = this.settings;
				}
				return result;
			}
			set
			{
				this.owner.Modify(this, value);
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003754 RID: 14164 RVA: 0x000D8D98 File Offset: 0x000D6F98
		// (set) Token: 0x06003755 RID: 14165 RVA: 0x000D8DB4 File Offset: 0x000D6FB4
		public override bool IsEnabled
		{
			get
			{
				return this.Settings.IsEnabled;
			}
			set
			{
				BookmarkSettings settings = this.Settings;
				if (settings.IsEnabled == value)
				{
					return;
				}
				settings.IsEnabled = value;
				this.Settings = settings;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003756 RID: 14166 RVA: 0x000D8DE4 File Offset: 0x000D6FE4
		// (set) Token: 0x06003757 RID: 14167 RVA: 0x000D8E00 File Offset: 0x000D7000
		public override string Name
		{
			get
			{
				return this.Settings.Name;
			}
			set
			{
				BookmarkSettings settings = this.Settings;
				settings.Name = value;
				this.Settings = settings;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003758 RID: 14168 RVA: 0x000D8E24 File Offset: 0x000D7024
		// (set) Token: 0x06003759 RID: 14169 RVA: 0x000D8E40 File Offset: 0x000D7040
		public override ReadOnlyCollection<string> Labels
		{
			get
			{
				return this.Settings.Labels;
			}
			set
			{
				BookmarkSettings settings = this.Settings;
				settings.Labels = value;
				this.Settings = settings;
			}
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000D8E64 File Offset: 0x000D7064
		public BookmarkImpl(BookmarksServiceImpl owner, int id, BookmarkLocation location, BookmarkSettings settings)
		{
			this.lockObj = new object();
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			this.Id = id;
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			this.Location = location;
			this.settings = settings;
			if (this.settings.Name == null)
			{
				this.settings.Name = string.Format(dnSpy_Resources.BookmarkDefaultName, id.ToString());
			}
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x000D8EE8 File Offset: 0x000D70E8
		internal void WriteSettings_BMThread(BookmarkSettings newSettings)
		{
			this.owner.Dispatcher.VerifyAccess();
			object obj = this.lockObj;
			lock (obj)
			{
				this.settings = newSettings;
				if (this.settings.Name == null)
				{
					this.settings.Name = string.Empty;
				}
				if (this.settings.Labels == null)
				{
					this.settings.Labels = BookmarkImpl.emptyLabels;
				}
			}
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x000D8F74 File Offset: 0x000D7174
		public override void Remove()
		{
			this.owner.Remove(this);
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000D8F82 File Offset: 0x000D7182
		protected override void CloseCore()
		{
			this.owner.Dispatcher.VerifyAccess();
			this.Location.Close();
		}

		// Token: 0x0400153D RID: 5437
		private BookmarkSettings settings;

		// Token: 0x0400153E RID: 5438
		private readonly object lockObj;

		// Token: 0x0400153F RID: 5439
		private readonly BookmarksServiceImpl owner;

		// Token: 0x04001540 RID: 5440
		private static readonly ReadOnlyCollection<string> emptyLabels = new ReadOnlyCollection<string>(Array.Empty<string>());
	}
}
