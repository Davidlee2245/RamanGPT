using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x02000209 RID: 521
	public abstract class SymbolReader : IDisposable
	{
		// Token: 0x06001A27 RID: 6695
		public abstract void Initialize(ModuleDef module);

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001A28 RID: 6696
		public abstract PdbFileKind PdbFileKind { get; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001A29 RID: 6697
		public abstract int UserEntryPoint { get; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001A2A RID: 6698
		public abstract IList<SymbolDocument> Documents { get; }

		// Token: 0x06001A2B RID: 6699
		public abstract SymbolMethod GetMethod(MethodDef method, int version);

		// Token: 0x06001A2C RID: 6700
		public abstract void GetCustomDebugInfos(int token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result);

		// Token: 0x06001A2D RID: 6701 RVA: 0x00051790 File Offset: 0x0004F990
		public virtual void Dispose()
		{
		}
	}
}
