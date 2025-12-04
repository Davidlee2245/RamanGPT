using System;
using dnSpy.Contracts.Disassembly;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A6 RID: 1702
	internal static class SymbolKindUtils
	{
		// Token: 0x060033BD RID: 13245 RVA: 0x000CF4A6 File Offset: 0x000CD6A6
		public static SymbolKind ToSymbolKind(FormatterTextKind kind)
		{
			if (kind == (FormatterTextKind)(-1))
			{
				return SymbolKind.Unknown;
			}
			switch (kind)
			{
			case FormatterTextKind.Data:
				return SymbolKind.Data;
			case FormatterTextKind.Label:
				return SymbolKind.Label;
			case FormatterTextKind.Function:
				return SymbolKind.Function;
			default:
				return SymbolKind.Unknown;
			}
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x000CF4CC File Offset: 0x000CD6CC
		public static FormatterTextKind ToFormatterOutputTextKind(SymbolKind kind)
		{
			switch (kind)
			{
			case SymbolKind.Unknown:
				return (FormatterTextKind)(-1);
			case SymbolKind.Label:
				return FormatterTextKind.Label;
			case SymbolKind.Function:
				return FormatterTextKind.Function;
			case SymbolKind.Data:
				return FormatterTextKind.Data;
			default:
				return FormatterTextKind.Text;
			}
		}
	}
}
