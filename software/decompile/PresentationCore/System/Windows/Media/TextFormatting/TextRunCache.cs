using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A7 RID: 679
	public sealed class TextRunCache
	{
		// Token: 0x06001D80 RID: 7552 RVA: 0x000E0D80 File Offset: 0x000DF380
		public void Change(int textSourceCharacterIndex, int addition, int removal)
		{
			if (this._imp != null)
			{
				this._imp.Change(textSourceCharacterIndex, addition, removal);
			}
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x000E0D98 File Offset: 0x000DF398
		public void Invalidate()
		{
			if (this._imp != null)
			{
				this._imp = null;
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x000E0DA9 File Offset: 0x000DF3A9
		[FriendAccessAllowed]
		internal IList<TextSpan<TextRun>> GetTextRunSpans()
		{
			if (this._imp != null)
			{
				return this._imp.GetTextRunSpans();
			}
			return Array.Empty<TextSpan<TextRun>>();
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x000E0DC4 File Offset: 0x000DF3C4
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x000E0DCC File Offset: 0x000DF3CC
		internal TextRunCacheImp Imp
		{
			get
			{
				return this._imp;
			}
			set
			{
				this._imp = value;
			}
		}

		// Token: 0x040013CF RID: 5071
		private TextRunCacheImp _imp;
	}
}
