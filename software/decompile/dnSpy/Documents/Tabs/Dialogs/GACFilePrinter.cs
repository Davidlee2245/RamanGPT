using System;
using dnSpy.Contracts.Text;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000665 RID: 1637
	internal sealed class GACFilePrinter
	{
		// Token: 0x06003187 RID: 12679 RVA: 0x000C7BA4 File Offset: 0x000C5DA4
		public GACFilePrinter(ITextColorWriter output)
		{
			this.output = output;
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x000C7BB3 File Offset: 0x000C5DB3
		public void WriteName(GACFileVM vm)
		{
			this.output.Write(vm.IsExe ? BoxedTextColor.AssemblyExe : BoxedTextColor.Assembly, vm.Name);
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x000C7BDA File Offset: 0x000C5DDA
		public void WriteVersion(GACFileVM vm)
		{
			this.output.Write(vm.Version);
		}

		// Token: 0x04001301 RID: 4865
		private readonly ITextColorWriter output;
	}
}
