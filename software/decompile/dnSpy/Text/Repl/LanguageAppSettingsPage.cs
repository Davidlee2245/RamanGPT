using System;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006E RID: 110
	internal sealed class LanguageAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00012A2A File Offset: 0x00010C2A
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("6AF674BC-0AB4-4A0C-9F41-6F83ED992DAB");
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00012A36 File Offset: 0x00010C36
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00012A3E File Offset: 0x00010C3E
		public override double Order
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00012A46 File Offset: 0x00010C46
		public override string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00012A4E File Offset: 0x00010C4E
		public override object UIObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012A51 File Offset: 0x00010C51
		public override void OnApply()
		{
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012A53 File Offset: 0x00010C53
		public LanguageAppSettingsPage(Guid guid, double order, string title)
		{
			this.guid = guid;
			this.order = order;
			this.title = title;
		}

		// Token: 0x04000168 RID: 360
		private readonly Guid guid;

		// Token: 0x04000169 RID: 361
		private readonly double order;

		// Token: 0x0400016A RID: 362
		private readonly string title;
	}
}
