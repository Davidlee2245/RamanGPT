using System;
using System.Collections.Generic;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000255 RID: 597
	internal sealed class SymbolScopeImpl : SymbolScope
	{
		// Token: 0x06001D17 RID: 7447 RVA: 0x00058997 File Offset: 0x00056B97
		public SymbolScopeImpl(ISymUnmanagedScope scope, SymbolMethod method, SymbolScope parent)
		{
			this.scope = scope;
			this.method = method;
			this.parent = parent;
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x000589B4 File Offset: 0x00056BB4
		public override SymbolMethod Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x000589BC File Offset: 0x00056BBC
		public override SymbolScope Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x000589C4 File Offset: 0x00056BC4
		public override int StartOffset
		{
			get
			{
				uint result;
				this.scope.GetStartOffset(out result);
				return (int)result;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000589E0 File Offset: 0x00056BE0
		public override int EndOffset
		{
			get
			{
				uint result;
				this.scope.GetEndOffset(out result);
				return (int)result;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000589FC File Offset: 0x00056BFC
		public override IList<SymbolScope> Children
		{
			get
			{
				if (this.children == null)
				{
					uint num;
					this.scope.GetChildren(0U, out num, null);
					ISymUnmanagedScope[] array = new ISymUnmanagedScope[num];
					this.scope.GetChildren((uint)array.Length, out num, array);
					SymbolScope[] array2 = new SymbolScope[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array2[(int)num2] = new SymbolScopeImpl(array[(int)num2], this.method, this);
					}
					this.children = array2;
				}
				return this.children;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x00058A70 File Offset: 0x00056C70
		public override IList<SymbolVariable> Locals
		{
			get
			{
				if (this.locals == null)
				{
					uint num;
					this.scope.GetLocals(0U, out num, null);
					ISymUnmanagedVariable[] array = new ISymUnmanagedVariable[num];
					this.scope.GetLocals((uint)array.Length, out num, array);
					SymbolVariable[] array2 = new SymbolVariable[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array2[(int)num2] = new SymbolVariableImpl(array[(int)num2]);
					}
					this.locals = array2;
				}
				return this.locals;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x00058AE0 File Offset: 0x00056CE0
		public override IList<SymbolNamespace> Namespaces
		{
			get
			{
				if (this.namespaces == null)
				{
					uint num;
					this.scope.GetNamespaces(0U, out num, null);
					ISymUnmanagedNamespace[] array = new ISymUnmanagedNamespace[num];
					this.scope.GetNamespaces((uint)array.Length, out num, array);
					SymbolNamespace[] array2 = new SymbolNamespace[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array2[(int)num2] = new SymbolNamespaceImpl(array[(int)num2]);
					}
					this.namespaces = array2;
				}
				return this.namespaces;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x00058B4D File Offset: 0x00056D4D
		public override IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return Array2.Empty<PdbCustomDebugInfo>();
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x00058B54 File Offset: 0x00056D54
		public override PdbImportScope ImportScope
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x00058B58 File Offset: 0x00056D58
		public override IList<PdbConstant> GetConstants(ModuleDef module, GenericParamContext gpContext)
		{
			ISymUnmanagedScope2 symUnmanagedScope = this.scope as ISymUnmanagedScope2;
			if (symUnmanagedScope == null)
			{
				return Array2.Empty<PdbConstant>();
			}
			uint num;
			symUnmanagedScope.GetConstants(0U, out num, null);
			if (num == 0U)
			{
				return Array2.Empty<PdbConstant>();
			}
			ISymUnmanagedConstant[] array = new ISymUnmanagedConstant[num];
			symUnmanagedScope.GetConstants((uint)array.Length, out num, array);
			PdbConstant[] array2 = new PdbConstant[num];
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				ISymUnmanagedConstant symUnmanagedConstant = array[(int)num2];
				string name = this.GetName(symUnmanagedConstant);
				object value;
				symUnmanagedConstant.GetValue(out value);
				byte[] signatureBytes = this.GetSignatureBytes(symUnmanagedConstant);
				TypeSig type;
				if (signatureBytes.Length == 0)
				{
					type = null;
				}
				else
				{
					type = SignatureReader.ReadTypeSig(module, module.CorLibTypes, signatureBytes, gpContext);
				}
				array2[(int)num2] = new PdbConstant(name, type, value);
			}
			return array2;
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00058C08 File Offset: 0x00056E08
		private string GetName(ISymUnmanagedConstant unc)
		{
			uint num;
			unc.GetName(0U, out num, null);
			char[] array = new char[num];
			unc.GetName((uint)array.Length, out num, array);
			if (array.Length == 0)
			{
				return string.Empty;
			}
			return new string(array, 0, array.Length - 1);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00058C48 File Offset: 0x00056E48
		private byte[] GetSignatureBytes(ISymUnmanagedConstant unc)
		{
			uint num;
			int signature = unc.GetSignature(0U, out num, null);
			if (num == 0U || (signature < 0 && signature != -2147467259 && signature != -2147467263))
			{
				return Array2.Empty<byte>();
			}
			byte[] array = new byte[num];
			signature = unc.GetSignature((uint)array.Length, out num, array);
			if (signature != 0)
			{
				return Array2.Empty<byte>();
			}
			return array;
		}

		// Token: 0x04000B07 RID: 2823
		private readonly ISymUnmanagedScope scope;

		// Token: 0x04000B08 RID: 2824
		private readonly SymbolMethod method;

		// Token: 0x04000B09 RID: 2825
		private readonly SymbolScope parent;

		// Token: 0x04000B0A RID: 2826
		private volatile SymbolScope[] children;

		// Token: 0x04000B0B RID: 2827
		private volatile SymbolVariable[] locals;

		// Token: 0x04000B0C RID: 2828
		private volatile SymbolNamespace[] namespaces;
	}
}
