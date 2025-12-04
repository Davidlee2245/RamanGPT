using System;
using System.ComponentModel;

namespace System.Windows.Documents
{
	// Token: 0x02000568 RID: 1384
	public class GetPageCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060037FF RID: 14335 RVA: 0x001497FE File Offset: 0x00147DFE
		public GetPageCompletedEventArgs(DocumentPage page, int pageNumber, Exception error, bool cancelled, object userState) : base(error, cancelled, userState)
		{
			this._page = page;
			this._pageNumber = pageNumber;
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x00149819 File Offset: 0x00147E19
		public DocumentPage DocumentPage
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this._page;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06003801 RID: 14337 RVA: 0x00149827 File Offset: 0x00147E27
		public int PageNumber
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this._pageNumber;
			}
		}

		// Token: 0x0400243E RID: 9278
		private readonly DocumentPage _page;

		// Token: 0x0400243F RID: 9279
		private readonly int _pageNumber;
	}
}
