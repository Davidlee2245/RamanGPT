using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000154 RID: 340
	internal static class SystemTextCaret
	{
		// Token: 0x06000B07 RID: 2823
		[DllImport("user32")]
		private static extern int GetCaretBlinkTime();

		// Token: 0x06000B08 RID: 2824 RVA: 0x000331B4 File Offset: 0x000313B4
		static SystemTextCaret()
		{
			SystemEvents.UserPreferenceChanged += delegate(object s, UserPreferenceChangedEventArgs e)
			{
				if (e.Category == UserPreferenceCategory.Keyboard)
				{
					SystemTextCaret.BlinkTimeMilliSeconds = SystemTextCaret.GetCaretBlinkTime();
				}
			};
			SystemTextCaret.BlinkTimeMilliSeconds = SystemTextCaret.GetCaretBlinkTime();
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000331D5 File Offset: 0x000313D5
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x000331DC File Offset: 0x000313DC
		public static int BlinkTimeMilliSeconds { get; private set; }
	}
}
