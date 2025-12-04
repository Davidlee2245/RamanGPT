using System;
using dnSpy.Contracts.Text;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000677 RID: 1655
	internal sealed class TabPrinter
	{
		// Token: 0x06003201 RID: 12801 RVA: 0x000C90B3 File Offset: 0x000C72B3
		public TabPrinter(ITextColorWriter output)
		{
			this.output = output;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000C90C2 File Offset: 0x000C72C2
		public void WriteName(TabVM vm)
		{
			this.output.Write(BoxedTextColor.Text, vm.Name);
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000C90DA File Offset: 0x000C72DA
		public void WriteModule(TabVM vm)
		{
			this.output.WriteModule(vm.Module);
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x000C90EE File Offset: 0x000C72EE
		public void WritePath(TabVM vm)
		{
			this.output.WriteFilename(vm.Path);
		}

		// Token: 0x0400133E RID: 4926
		private readonly ITextColorWriter output;
	}
}
