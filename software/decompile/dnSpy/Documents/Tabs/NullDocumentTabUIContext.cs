using System;
using System.Windows;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A3 RID: 1443
	internal sealed class NullDocumentTabUIContext : DocumentTabUIContext
	{
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000B9201 File Offset: 0x000B7401
		public override IInputElement FocusedElement
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000B9204 File Offset: 0x000B7404
		public override object UIObject
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000B920B File Offset: 0x000B740B
		public override FrameworkElement ZoomElement
		{
			get
			{
				return null;
			}
		}
	}
}
