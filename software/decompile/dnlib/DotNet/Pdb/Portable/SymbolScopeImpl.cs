using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x0200021C RID: 540
	internal sealed class SymbolScopeImpl : SymbolScope
	{
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00054DBC File Offset: 0x00052FBC
		public override SymbolMethod Method
		{
			get
			{
				if (this.method != null)
				{
					return this.method;
				}
				SymbolScopeImpl symbolScopeImpl = this.parent;
				if (symbolScopeImpl == null)
				{
					return this.method;
				}
				while (symbolScopeImpl.parent != null)
				{
					symbolScopeImpl = symbolScopeImpl.parent;
				}
				return this.method = symbolScopeImpl.method;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x00054E09 File Offset: 0x00053009
		public override SymbolScope Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x00054E11 File Offset: 0x00053011
		public override int StartOffset
		{
			get
			{
				return this.startOffset;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00054E19 File Offset: 0x00053019
		public override int EndOffset
		{
			get
			{
				return this.endOffset;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x00054E21 File Offset: 0x00053021
		public override IList<SymbolScope> Children
		{
			get
			{
				return this.childrenList;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x00054E29 File Offset: 0x00053029
		public override IList<SymbolVariable> Locals
		{
			get
			{
				return this.localsList;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x00054E31 File Offset: 0x00053031
		public override IList<SymbolNamespace> Namespaces
		{
			get
			{
				return Array2.Empty<SymbolNamespace>();
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x00054E38 File Offset: 0x00053038
		public override IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x00054E40 File Offset: 0x00053040
		public override PdbImportScope ImportScope
		{
			get
			{
				return this.importScope;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00054E48 File Offset: 0x00053048
		public SymbolScopeImpl(PortablePdbReader owner, SymbolScopeImpl parent, int startOffset, int endOffset, PdbCustomDebugInfo[] customDebugInfos)
		{
			this.owner = owner;
			this.method = null;
			this.parent = parent;
			this.startOffset = startOffset;
			this.endOffset = endOffset;
			this.childrenList = new List<SymbolScope>();
			this.localsList = new List<SymbolVariable>();
			this.customDebugInfos = customDebugInfos;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00054E9D File Offset: 0x0005309D
		internal void SetConstants(Metadata metadata, uint constantList, uint constantListEnd)
		{
			this.constantsMetadata = metadata;
			this.constantList = constantList;
			this.constantListEnd = constantListEnd;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00054EB4 File Offset: 0x000530B4
		public override IList<PdbConstant> GetConstants(ModuleDef module, GenericParamContext gpContext)
		{
			if (this.constantList >= this.constantListEnd)
			{
				return Array2.Empty<PdbConstant>();
			}
			PdbConstant[] array = new PdbConstant[this.constantListEnd - this.constantList];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				uint rid = this.constantList + (uint)i;
				RawLocalConstantRow rawLocalConstantRow;
				this.constantsMetadata.TablesStream.TryReadLocalConstantRow(rid, out rawLocalConstantRow);
				UTF8String s = this.constantsMetadata.StringsStream.Read(rawLocalConstantRow.Name);
				DataReader dataReader;
				TypeSig type;
				object value;
				if (this.constantsMetadata.BlobStream.TryCreateReader(rawLocalConstantRow.Signature, out dataReader) && new LocalConstantSigBlobReader(module, ref dataReader, gpContext).Read(out type, out value))
				{
					PdbConstant pdbConstant = new PdbConstant(s, type, value);
					int token = new MDToken(Table.LocalConstant, rid).ToInt32();
					this.owner.GetCustomDebugInfos(token, gpContext, pdbConstant.CustomDebugInfos);
					array[num++] = pdbConstant;
				}
			}
			if (array.Length != num)
			{
				Array.Resize<PdbConstant>(ref array, num);
			}
			return array;
		}

		// Token: 0x040009AE RID: 2478
		private readonly PortablePdbReader owner;

		// Token: 0x040009AF RID: 2479
		internal SymbolMethod method;

		// Token: 0x040009B0 RID: 2480
		private readonly SymbolScopeImpl parent;

		// Token: 0x040009B1 RID: 2481
		private readonly int startOffset;

		// Token: 0x040009B2 RID: 2482
		private readonly int endOffset;

		// Token: 0x040009B3 RID: 2483
		internal readonly List<SymbolScope> childrenList;

		// Token: 0x040009B4 RID: 2484
		internal readonly List<SymbolVariable> localsList;

		// Token: 0x040009B5 RID: 2485
		internal PdbImportScope importScope;

		// Token: 0x040009B6 RID: 2486
		private readonly PdbCustomDebugInfo[] customDebugInfos;

		// Token: 0x040009B7 RID: 2487
		private Metadata constantsMetadata;

		// Token: 0x040009B8 RID: 2488
		private uint constantList;

		// Token: 0x040009B9 RID: 2489
		private uint constantListEnd;
	}
}
