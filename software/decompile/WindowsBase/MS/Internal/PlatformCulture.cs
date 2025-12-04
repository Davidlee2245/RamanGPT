using System;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200004F RID: 79
	[FriendAccessAllowed]
	internal static class PlatformCulture
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00031509 File Offset: 0x0002FB09
		public static CultureInfo Value
		{
			get
			{
				string text = SR.Get("WPF_UILanguage");
				Invariant.Assert(!string.IsNullOrEmpty(text), "No UILanguage was specified in stringtable.");
				return new CultureInfo(text);
			}
		}
	}
}
