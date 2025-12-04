using System;

namespace System.Windows.Documents
{
	// Token: 0x02000561 RID: 1377
	public abstract class ContentPosition
	{
		// Token: 0x04002434 RID: 9268
		public static readonly ContentPosition Missing = new ContentPosition.MissingContentPosition();

		// Token: 0x02000562 RID: 1378
		private class MissingContentPosition : ContentPosition
		{
		}
	}
}
