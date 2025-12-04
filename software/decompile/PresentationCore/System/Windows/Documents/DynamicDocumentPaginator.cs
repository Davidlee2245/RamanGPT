using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Documents
{
	// Token: 0x0200056B RID: 1387
	public abstract class DynamicDocumentPaginator : DocumentPaginator
	{
		// Token: 0x06003806 RID: 14342
		public abstract int GetPageNumber(ContentPosition contentPosition);

		// Token: 0x06003807 RID: 14343 RVA: 0x0014985B File Offset: 0x00147E5B
		public virtual void GetPageNumberAsync(ContentPosition contentPosition)
		{
			this.GetPageNumberAsync(contentPosition, null);
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x00149868 File Offset: 0x00147E68
		public virtual void GetPageNumberAsync(ContentPosition contentPosition, object userState)
		{
			if (contentPosition == null)
			{
				throw new ArgumentNullException("contentPosition");
			}
			if (contentPosition == ContentPosition.Missing)
			{
				throw new ArgumentException(SR.Get("PaginatorMissingContentPosition"), "contentPosition");
			}
			int pageNumber = this.GetPageNumber(contentPosition);
			this.OnGetPageNumberCompleted(new GetPageNumberCompletedEventArgs(contentPosition, pageNumber, null, false, userState));
		}

		// Token: 0x06003809 RID: 14345
		public abstract ContentPosition GetPagePosition(DocumentPage page);

		// Token: 0x0600380A RID: 14346
		public abstract ContentPosition GetObjectPosition(object value);

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x0600380B RID: 14347 RVA: 0x000864F4 File Offset: 0x00084AF4
		// (set) Token: 0x0600380C RID: 14348 RVA: 0x00087B63 File Offset: 0x00086163
		public virtual bool IsBackgroundPaginationEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x14000194 RID: 404
		// (add) Token: 0x0600380D RID: 14349 RVA: 0x001498B8 File Offset: 0x00147EB8
		// (remove) Token: 0x0600380E RID: 14350 RVA: 0x001498F0 File Offset: 0x00147EF0
		public event GetPageNumberCompletedEventHandler GetPageNumberCompleted;

		// Token: 0x14000195 RID: 405
		// (add) Token: 0x0600380F RID: 14351 RVA: 0x00149928 File Offset: 0x00147F28
		// (remove) Token: 0x06003810 RID: 14352 RVA: 0x00149960 File Offset: 0x00147F60
		public event EventHandler PaginationCompleted;

		// Token: 0x14000196 RID: 406
		// (add) Token: 0x06003811 RID: 14353 RVA: 0x00149998 File Offset: 0x00147F98
		// (remove) Token: 0x06003812 RID: 14354 RVA: 0x001499D0 File Offset: 0x00147FD0
		public event PaginationProgressEventHandler PaginationProgress;

		// Token: 0x06003813 RID: 14355 RVA: 0x00149A05 File Offset: 0x00148005
		protected virtual void OnGetPageNumberCompleted(GetPageNumberCompletedEventArgs e)
		{
			if (this.GetPageNumberCompleted != null)
			{
				this.GetPageNumberCompleted(this, e);
			}
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x00149A1C File Offset: 0x0014801C
		protected virtual void OnPaginationProgress(PaginationProgressEventArgs e)
		{
			if (this.PaginationProgress != null)
			{
				this.PaginationProgress(this, e);
			}
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x00149A33 File Offset: 0x00148033
		protected virtual void OnPaginationCompleted(EventArgs e)
		{
			if (this.PaginationCompleted != null)
			{
				this.PaginationCompleted(this, e);
			}
		}
	}
}
