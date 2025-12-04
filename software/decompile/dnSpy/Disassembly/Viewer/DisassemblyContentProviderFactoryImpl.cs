using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Disassembly.Viewer.X86;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000696 RID: 1686
	[Export(typeof(dnSpy.Contracts.Disassembly.Viewer.DisassemblyContentProviderFactory))]
	internal sealed class DisassemblyContentProviderFactoryImpl : dnSpy.Contracts.Disassembly.Viewer.DisassemblyContentProviderFactory
	{
		// Token: 0x06003363 RID: 13155 RVA: 0x000CCF48 File Offset: 0x000CB148
		[ImportingConstructor]
		private DisassemblyContentProviderFactoryImpl(DisassemblyContentProviderFactoryDependencies x86Deps)
		{
			this.x86Deps = x86Deps;
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x000CCF58 File Offset: 0x000CB158
		public override DisassemblyContentProvider Create(NativeCode code, DisassemblyContentFormatterOptions formatterOptions, ISymbolResolver symbolResolver, string header)
		{
			if (code.Blocks == null)
			{
				throw new ArgumentException();
			}
			switch (code.Kind)
			{
			case NativeCodeKind.X86_16:
				return new dnSpy.Disassembly.Viewer.X86.DisassemblyContentProviderFactory(this.x86Deps, 16, formatterOptions, symbolResolver, header, code.Optimization, code.Blocks, code.CodeInfo, code.VariableInfo, code.MethodName, code.ShortMethodName, code.ModuleName).Create();
			case NativeCodeKind.X86_32:
				return new dnSpy.Disassembly.Viewer.X86.DisassemblyContentProviderFactory(this.x86Deps, 32, formatterOptions, symbolResolver, header, code.Optimization, code.Blocks, code.CodeInfo, code.VariableInfo, code.MethodName, code.ShortMethodName, code.ModuleName).Create();
			case NativeCodeKind.X86_64:
				return new dnSpy.Disassembly.Viewer.X86.DisassemblyContentProviderFactory(this.x86Deps, 64, formatterOptions, symbolResolver, header, code.Optimization, code.Blocks, code.CodeInfo, code.VariableInfo, code.MethodName, code.ShortMethodName, code.ModuleName).Create();
			}
			throw new ArgumentException();
		}

		// Token: 0x040013D5 RID: 5077
		private readonly DisassemblyContentProviderFactoryDependencies x86Deps;
	}
}
