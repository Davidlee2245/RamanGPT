using System;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000252 RID: 594
	internal sealed class SymbolNamespaceImpl : SymbolNamespace
	{
		// Token: 0x06001CFA RID: 7418 RVA: 0x0005821C File Offset: 0x0005641C
		public SymbolNamespaceImpl(ISymUnmanagedNamespace @namespace)
		{
			this.ns = @namespace;
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0005822C File Offset: 0x0005642C
		public override string Name
		{
			get
			{
				uint num;
				this.ns.GetName(0U, out num, null);
				char[] array = new char[num];
				this.ns.GetName((uint)array.Length, out num, array);
				if (array.Length == 0)
				{
					return string.Empty;
				}
				return new string(array, 0, array.Length - 1);
			}
		}

		// Token: 0x04000AFC RID: 2812
		private readonly ISymUnmanagedNamespace ns;
	}
}
