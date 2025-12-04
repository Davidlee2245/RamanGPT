using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A2 RID: 1442
	internal sealed class NullDocumentTabContent : DocumentTabContent
	{
		// Token: 0x06002D6A RID: 11626 RVA: 0x000B91BA File Offset: 0x000B73BA
		public override DocumentTabContent Clone()
		{
			return new NullDocumentTabContent();
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x000B91C1 File Offset: 0x000B73C1
		public override DocumentTabUIContext CreateUIContext(IDocumentTabUIContextLocator locator)
		{
			return locator.Get<NullDocumentTabUIContext>(typeof(NullDocumentTabUIContext), () => new NullDocumentTabUIContext());
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000B91F2 File Offset: 0x000B73F2
		public override string Title
		{
			get
			{
				return dnSpy_Resources.EmptyTabTitle;
			}
		}
	}
}
