using System;
using System.Windows.Media;

namespace System.Windows.Documents
{
	// Token: 0x02000563 RID: 1379
	public class DocumentPage : IDisposable
	{
		// Token: 0x060037D0 RID: 14288 RVA: 0x00149404 File Offset: 0x00147A04
		public DocumentPage(Visual visual)
		{
			this._visual = visual;
			this._pageSize = Size.Empty;
			this._bleedBox = Rect.Empty;
			this._contentBox = Rect.Empty;
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x00149434 File Offset: 0x00147A34
		public DocumentPage(Visual visual, Size pageSize, Rect bleedBox, Rect contentBox)
		{
			this._visual = visual;
			this._pageSize = pageSize;
			this._bleedBox = bleedBox;
			this._contentBox = contentBox;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x00149459 File Offset: 0x00147A59
		public virtual void Dispose()
		{
			this._visual = null;
			this._pageSize = Size.Empty;
			this._bleedBox = Rect.Empty;
			this._contentBox = Rect.Empty;
			this.OnPageDestroyed(EventArgs.Empty);
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x0014948E File Offset: 0x00147A8E
		public virtual Visual Visual
		{
			get
			{
				return this._visual;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x060037D4 RID: 14292 RVA: 0x00149498 File Offset: 0x00147A98
		public virtual Size Size
		{
			get
			{
				if (this._pageSize == Size.Empty && this._visual != null)
				{
					return VisualTreeHelper.GetContentBounds(this._visual).Size;
				}
				return this._pageSize;
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x001494D9 File Offset: 0x00147AD9
		public virtual Rect BleedBox
		{
			get
			{
				if (this._bleedBox == Rect.Empty)
				{
					return new Rect(this.Size);
				}
				return this._bleedBox;
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x060037D6 RID: 14294 RVA: 0x001494FF File Offset: 0x00147AFF
		public virtual Rect ContentBox
		{
			get
			{
				if (this._contentBox == Rect.Empty)
				{
					return new Rect(this.Size);
				}
				return this._contentBox;
			}
		}

		// Token: 0x14000190 RID: 400
		// (add) Token: 0x060037D7 RID: 14295 RVA: 0x00149528 File Offset: 0x00147B28
		// (remove) Token: 0x060037D8 RID: 14296 RVA: 0x00149560 File Offset: 0x00147B60
		public event EventHandler PageDestroyed;

		// Token: 0x060037D9 RID: 14297 RVA: 0x00149595 File Offset: 0x00147B95
		protected void OnPageDestroyed(EventArgs e)
		{
			if (this.PageDestroyed != null)
			{
				this.PageDestroyed(this, e);
			}
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x001495AC File Offset: 0x00147BAC
		protected void SetVisual(Visual visual)
		{
			this._visual = visual;
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x001495B5 File Offset: 0x00147BB5
		protected void SetSize(Size size)
		{
			this._pageSize = size;
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x001495BE File Offset: 0x00147BBE
		protected void SetBleedBox(Rect bleedBox)
		{
			this._bleedBox = bleedBox;
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x001495C7 File Offset: 0x00147BC7
		protected void SetContentBox(Rect contentBox)
		{
			this._contentBox = contentBox;
		}

		// Token: 0x04002435 RID: 9269
		public static readonly DocumentPage Missing = new DocumentPage.MissingDocumentPage();

		// Token: 0x04002437 RID: 9271
		private Visual _visual;

		// Token: 0x04002438 RID: 9272
		private Size _pageSize;

		// Token: 0x04002439 RID: 9273
		private Rect _bleedBox;

		// Token: 0x0400243A RID: 9274
		private Rect _contentBox;

		// Token: 0x02000564 RID: 1380
		private sealed class MissingDocumentPage : DocumentPage
		{
			// Token: 0x060037DF RID: 14303 RVA: 0x001495DC File Offset: 0x00147BDC
			public MissingDocumentPage() : base(null, Size.Empty, Rect.Empty, Rect.Empty)
			{
			}

			// Token: 0x060037E0 RID: 14304 RVA: 0x00087B63 File Offset: 0x00086163
			public override void Dispose()
			{
			}
		}
	}
}
