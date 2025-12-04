using System;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A4 RID: 420
	internal sealed class LanguageAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00040274 File Offset: 0x0003E474
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("E1BA254B-C5EA-4305-801A-9336BDFA33FB");
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00040280 File Offset: 0x0003E480
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00040288 File Offset: 0x0003E488
		public override double Order
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00040290 File Offset: 0x0003E490
		public override string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00040298 File Offset: 0x0003E498
		public override object UIObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0004029B File Offset: 0x0003E49B
		public override void OnApply()
		{
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0004029D File Offset: 0x0003E49D
		public LanguageAppSettingsPage(Guid guid, double order, string title)
		{
			this.guid = guid;
			this.order = order;
			this.title = title;
		}

		// Token: 0x040004F4 RID: 1268
		private readonly Guid guid;

		// Token: 0x040004F5 RID: 1269
		private readonly double order;

		// Token: 0x040004F6 RID: 1270
		private readonly string title;
	}
}
