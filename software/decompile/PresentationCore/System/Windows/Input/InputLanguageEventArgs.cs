using System;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x0200048D RID: 1165
	public abstract class InputLanguageEventArgs : EventArgs
	{
		// Token: 0x06003104 RID: 12548 RVA: 0x0012FF30 File Offset: 0x0012E530
		protected InputLanguageEventArgs(CultureInfo newLanguageId, CultureInfo previousLanguageId)
		{
			this._newLanguageId = newLanguageId;
			this._previousLanguageId = previousLanguageId;
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x0012FF46 File Offset: 0x0012E546
		public virtual CultureInfo NewLanguage
		{
			get
			{
				return this._newLanguageId;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x0012FF4E File Offset: 0x0012E54E
		public virtual CultureInfo PreviousLanguage
		{
			get
			{
				return this._previousLanguageId;
			}
		}

		// Token: 0x04001FBD RID: 8125
		private CultureInfo _newLanguageId;

		// Token: 0x04001FBE RID: 8126
		private CultureInfo _previousLanguageId;
	}
}
