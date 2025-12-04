using System;
using dnSpy.Contracts.Bookmarks;

namespace dnSpy.Bookmarks.Settings
{
	// Token: 0x0200071C RID: 1820
	internal class BookmarksSettingsBase : BookmarksSettings
	{
		// Token: 0x0600370D RID: 14093 RVA: 0x000D7F0D File Offset: 0x000D610D
		protected BookmarksSettingsBase()
		{
			this.lockObj = new object();
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x0600370E RID: 14094 RVA: 0x000D7F28 File Offset: 0x000D6128
		// (set) Token: 0x0600370F RID: 14095 RVA: 0x000D7F6C File Offset: 0x000D616C
		public override bool SyntaxHighlight
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.syntaxHighlight;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.syntaxHighlight != value);
					this.syntaxHighlight = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("SyntaxHighlight");
				}
			}
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000D7FC8 File Offset: 0x000D61C8
		public BookmarksSettingsBase Clone()
		{
			return this.CopyTo(new BookmarksSettingsBase());
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000D7FD5 File Offset: 0x000D61D5
		public BookmarksSettingsBase CopyTo(BookmarksSettingsBase other)
		{
			other.SyntaxHighlight = this.SyntaxHighlight;
			return other;
		}

		// Token: 0x04001524 RID: 5412
		private readonly object lockObj;

		// Token: 0x04001525 RID: 5413
		private bool syntaxHighlight = true;
	}
}
