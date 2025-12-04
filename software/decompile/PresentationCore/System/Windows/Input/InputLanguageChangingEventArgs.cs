using System;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x0200048F RID: 1167
	public class InputLanguageChangingEventArgs : InputLanguageEventArgs
	{
		// Token: 0x06003108 RID: 12552 RVA: 0x0012FF60 File Offset: 0x0012E560
		public InputLanguageChangingEventArgs(CultureInfo newLanguageId, CultureInfo previousLanguageId) : base(newLanguageId, previousLanguageId)
		{
			this._rejected = false;
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x0012FF71 File Offset: 0x0012E571
		// (set) Token: 0x0600310A RID: 12554 RVA: 0x0012FF79 File Offset: 0x0012E579
		public bool Rejected
		{
			get
			{
				return this._rejected;
			}
			set
			{
				this._rejected = value;
			}
		}

		// Token: 0x04001FBF RID: 8127
		private bool _rejected;
	}
}
