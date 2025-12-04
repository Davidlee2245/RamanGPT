using System;
using dnSpy.Contracts.Text;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000659 RID: 1625
	internal sealed class DocumentListPrinter
	{
		// Token: 0x0600311F RID: 12575 RVA: 0x000C6F8F File Offset: 0x000C518F
		public DocumentListPrinter(ITextColorWriter output)
		{
			this.output = output;
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000C6F9E File Offset: 0x000C519E
		public void WriteName(DocumentListVM vm)
		{
			this.output.Write(BoxedTextColor.Assembly, vm.Name);
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x000C6FB8 File Offset: 0x000C51B8
		public void WriteDocumentCount(DocumentListVM vm)
		{
			this.output.Write(BoxedTextColor.Number, vm.DocumentCount.ToString());
		}

		// Token: 0x040012D5 RID: 4821
		private readonly ITextColorWriter output;
	}
}
