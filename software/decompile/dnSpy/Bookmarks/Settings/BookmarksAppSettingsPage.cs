using System;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.Settings
{
	// Token: 0x0200071B RID: 1819
	internal sealed class BookmarksAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06003705 RID: 14085 RVA: 0x000D7EA9 File Offset: 0x000D60A9
		public override Guid Guid
		{
			get
			{
				return BookmarksAppSettingsPage.PageGuid;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06003706 RID: 14086 RVA: 0x000D7EB0 File Offset: 0x000D60B0
		public BookmarksSettingsBase Settings { get; }

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06003707 RID: 14087 RVA: 0x000D7EB8 File Offset: 0x000D60B8
		public override double Order
		{
			get
			{
				return 11000.0;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06003708 RID: 14088 RVA: 0x000D7EC3 File Offset: 0x000D60C3
		public override string Title
		{
			get
			{
				return dnSpy_Resources.BookmarksOptDlgTab;
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06003709 RID: 14089 RVA: 0x000D7ECA File Offset: 0x000D60CA
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x000D7ECD File Offset: 0x000D60CD
		public BookmarksAppSettingsPage(BookmarksSettingsImpl bookmarksSettingsImpl)
		{
			this._global_settings = bookmarksSettingsImpl;
			this.Settings = bookmarksSettingsImpl.Clone();
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x000D7EE8 File Offset: 0x000D60E8
		public override void OnApply()
		{
			this.Settings.CopyTo(this._global_settings);
		}

		// Token: 0x04001521 RID: 5409
		private readonly BookmarksSettingsImpl _global_settings;

		// Token: 0x04001522 RID: 5410
		internal static readonly Guid PageGuid = new Guid("908F7AAE-07DE-49AE-803D-7CB14065E128");
	}
}
