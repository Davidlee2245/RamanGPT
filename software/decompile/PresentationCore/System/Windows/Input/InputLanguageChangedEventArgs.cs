using System;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x0200048E RID: 1166
	public class InputLanguageChangedEventArgs : InputLanguageEventArgs
	{
		// Token: 0x06003107 RID: 12551 RVA: 0x0012FF56 File Offset: 0x0012E556
		public InputLanguageChangedEventArgs(CultureInfo newLanguageId, CultureInfo previousLanguageId) : base(newLanguageId, previousLanguageId)
		{
		}
	}
}
