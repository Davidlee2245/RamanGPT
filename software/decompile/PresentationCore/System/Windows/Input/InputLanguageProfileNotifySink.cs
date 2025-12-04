using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000493 RID: 1171
	internal class InputLanguageProfileNotifySink : UnsafeNativeMethods.ITfLanguageProfileNotifySink
	{
		// Token: 0x06003134 RID: 12596 RVA: 0x0013067F File Offset: 0x0012EC7F
		internal InputLanguageProfileNotifySink(InputLanguageSource target)
		{
			this._target = target;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x0013068E File Offset: 0x0012EC8E
		public void OnLanguageChange(short langid, out bool accept)
		{
			accept = this._target.OnLanguageChange(langid);
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x0013069E File Offset: 0x0012EC9E
		public void OnLanguageChanged()
		{
			this._target.OnLanguageChanged();
		}

		// Token: 0x04001FCA RID: 8138
		private InputLanguageSource _target;
	}
}
