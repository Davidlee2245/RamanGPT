using System;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065F RID: 1631
	internal interface IExportTask
	{
		// Token: 0x06003138 RID: 12600
		void Execute(ExportToProjectVM vm);

		// Token: 0x06003139 RID: 12601
		void Cancel(ExportToProjectVM vm);
	}
}
