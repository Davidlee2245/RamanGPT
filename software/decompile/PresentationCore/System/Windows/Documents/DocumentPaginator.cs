using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Documents
{
	// Token: 0x02000565 RID: 1381
	public abstract class DocumentPaginator
	{
		// Token: 0x060037E1 RID: 14305
		public abstract DocumentPage GetPage(int pageNumber);

		// Token: 0x060037E2 RID: 14306 RVA: 0x001495F4 File Offset: 0x00147BF4
		public virtual void GetPageAsync(int pageNumber)
		{
			this.GetPageAsync(pageNumber, null);
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x00149600 File Offset: 0x00147C00
		public virtual void GetPageAsync(int pageNumber, object userState)
		{
			if (pageNumber < 0)
			{
				throw new ArgumentOutOfRangeException("pageNumber", SR.Get("PaginatorNegativePageNumber"));
			}
			DocumentPage page = this.GetPage(pageNumber);
			this.OnGetPageCompleted(new GetPageCompletedEventArgs(page, pageNumber, null, false, userState));
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0014963E File Offset: 0x00147C3E
		public virtual void ComputePageCount()
		{
			this.GetPage(int.MaxValue);
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x0014964C File Offset: 0x00147C4C
		public virtual void ComputePageCountAsync()
		{
			this.ComputePageCountAsync(null);
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x00149655 File Offset: 0x00147C55
		public virtual void ComputePageCountAsync(object userState)
		{
			this.ComputePageCount();
			this.OnComputePageCountCompleted(new AsyncCompletedEventArgs(null, false, userState));
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x00087B63 File Offset: 0x00086163
		public virtual void CancelAsync(object userState)
		{
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060037E8 RID: 14312
		public abstract bool IsPageCountValid { get; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060037E9 RID: 14313
		public abstract int PageCount { get; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060037EA RID: 14314
		// (set) Token: 0x060037EB RID: 14315
		public abstract Size PageSize { get; set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060037EC RID: 14316
		public abstract IDocumentPaginatorSource Source { get; }

		// Token: 0x14000191 RID: 401
		// (add) Token: 0x060037ED RID: 14317 RVA: 0x0014966C File Offset: 0x00147C6C
		// (remove) Token: 0x060037EE RID: 14318 RVA: 0x001496A4 File Offset: 0x00147CA4
		public event GetPageCompletedEventHandler GetPageCompleted;

		// Token: 0x14000192 RID: 402
		// (add) Token: 0x060037EF RID: 14319 RVA: 0x001496DC File Offset: 0x00147CDC
		// (remove) Token: 0x060037F0 RID: 14320 RVA: 0x00149714 File Offset: 0x00147D14
		public event AsyncCompletedEventHandler ComputePageCountCompleted;

		// Token: 0x14000193 RID: 403
		// (add) Token: 0x060037F1 RID: 14321 RVA: 0x0014974C File Offset: 0x00147D4C
		// (remove) Token: 0x060037F2 RID: 14322 RVA: 0x00149784 File Offset: 0x00147D84
		public event PagesChangedEventHandler PagesChanged;

		// Token: 0x060037F3 RID: 14323 RVA: 0x001497B9 File Offset: 0x00147DB9
		protected virtual void OnGetPageCompleted(GetPageCompletedEventArgs e)
		{
			if (this.GetPageCompleted != null)
			{
				this.GetPageCompleted(this, e);
			}
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x001497D0 File Offset: 0x00147DD0
		protected virtual void OnComputePageCountCompleted(AsyncCompletedEventArgs e)
		{
			if (this.ComputePageCountCompleted != null)
			{
				this.ComputePageCountCompleted(this, e);
			}
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x001497E7 File Offset: 0x00147DE7
		protected virtual void OnPagesChanged(PagesChangedEventArgs e)
		{
			if (this.PagesChanged != null)
			{
				this.PagesChanged(this, e);
			}
		}
	}
}
