using System;
using System.ComponentModel;

namespace System.Windows.Documents
{
	// Token: 0x0200056E RID: 1390
	public class GetPageNumberCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600381F RID: 14367 RVA: 0x00149A52 File Offset: 0x00148052
		public GetPageNumberCompletedEventArgs(ContentPosition contentPosition, int pageNumber, Exception error, bool cancelled, object userState) : base(error, cancelled, userState)
		{
			this._contentPosition = contentPosition;
			this._pageNumber = pageNumber;
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06003820 RID: 14368 RVA: 0x00149A6D File Offset: 0x0014806D
		public ContentPosition ContentPosition
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this._contentPosition;
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06003821 RID: 14369 RVA: 0x00149A7B File Offset: 0x0014807B
		public int PageNumber
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this._pageNumber;
			}
		}

		// Token: 0x04002445 RID: 9285
		private readonly ContentPosition _contentPosition;

		// Token: 0x04002446 RID: 9286
		private readonly int _pageNumber;
	}
}
