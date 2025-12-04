using System;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x0200038F RID: 911
	internal sealed class MainAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x00078A93 File Offset: 0x00076C93
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("81B4DA71-3489-4A2D-BE18-9D0BA0D49E71");
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x00078A9F File Offset: 0x00076C9F
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001EFB RID: 7931 RVA: 0x00078AA7 File Offset: 0x00076CA7
		public override double Order
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001EFC RID: 7932 RVA: 0x00078AAF File Offset: 0x00076CAF
		public override string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x00078AB7 File Offset: 0x00076CB7
		public override object UIObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x00078ABA File Offset: 0x00076CBA
		public override void OnApply()
		{
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x00078ABC File Offset: 0x00076CBC
		public MainAppSettingsPage(Guid guid, double order, string title)
		{
			this.guid = guid;
			this.order = order;
			this.title = title;
		}

		// Token: 0x04000B53 RID: 2899
		private readonly Guid guid;

		// Token: 0x04000B54 RID: 2900
		private readonly double order;

		// Token: 0x04000B55 RID: 2901
		private readonly string title;
	}
}
