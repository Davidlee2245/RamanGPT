using System;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000694 RID: 1684
	internal sealed class X86DisassemblerVM : ViewModelBase
	{
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x000CCDB6 File Offset: 0x000CAFB6
		public X86Disassembler Disassembler { get; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x000CCDBE File Offset: 0x000CAFBE
		public string Name { get; }

		// Token: 0x0600335C RID: 13148 RVA: 0x000CCDC6 File Offset: 0x000CAFC6
		public X86DisassemblerVM(X86Disassembler disassembler, string name)
		{
			this.Disassembler = disassembler;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
		}
	}
}
