using System;
using dnSpy.Contracts.Decompiler;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x0200069E RID: 1694
	internal static class SymbolResolverUtils
	{
		// Token: 0x0600338F RID: 13199 RVA: 0x000CD8C4 File Offset: 0x000CBAC4
		public static string FixSymbol(string symbol)
		{
			return IdentifierEscaper.Escape(symbol, 1024, true);
		}

		// Token: 0x040013F6 RID: 5110
		private const int MAX_SYM_NAME_LEN = 1024;
	}
}
