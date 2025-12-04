using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Disassembly;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000692 RID: 1682
	internal sealed class CachedSymbolResolver
	{
		// Token: 0x06003347 RID: 13127 RVA: 0x000CCAD6 File Offset: 0x000CACD6
		public CachedSymbolResolver()
		{
			this.symbols = new Dictionary<ulong, ValueTuple<SymbolResolverResult, bool>>();
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000CCAE9 File Offset: 0x000CACE9
		public void AddSymbol(ulong address, SymbolResolverResult symbol, bool fakeSymbol)
		{
			this.AddSymbolCore(address, symbol, fakeSymbol);
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x000CCAF4 File Offset: 0x000CACF4
		private void AddSymbolCore(ulong address, SymbolResolverResult symbol, bool fakeSymbol)
		{
			this.symbols[address] = new ValueTuple<SymbolResolverResult, bool>(new SymbolResolverResult(symbol.Kind, SymbolResolverUtils.FixSymbol(symbol.Symbol), symbol.Address), fakeSymbol);
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x000CCB28 File Offset: 0x000CAD28
		public void AddSymbols(ulong[] addresses, SymbolResolverResult[] symbolResolverResults, bool fakeSymbol)
		{
			for (int i = 0; i < symbolResolverResults.Length; i++)
			{
				if (!symbolResolverResults[i].IsDefault)
				{
					this.AddSymbolCore(addresses[i], symbolResolverResults[i], fakeSymbol);
				}
			}
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000CCB64 File Offset: 0x000CAD64
		public bool TryResolve(ulong address, out SymbolResolverResult result, out bool fakeSymbol)
		{
			ValueTuple<SymbolResolverResult, bool> info;
			if (!this.symbols.TryGetValue(address, out info))
			{
				result = default(SymbolResolverResult);
				fakeSymbol = false;
				return false;
			}
			result = info.Item1;
			fakeSymbol = info.Item2;
			return true;
		}

		// Token: 0x040013C9 RID: 5065
		[TupleElementNames(new string[]
		{
			"result",
			"fakeSymbol"
		})]
		private readonly Dictionary<ulong, ValueTuple<SymbolResolverResult, bool>> symbols;
	}
}
