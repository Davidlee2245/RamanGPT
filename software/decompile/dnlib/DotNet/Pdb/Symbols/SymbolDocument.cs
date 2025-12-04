using System;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x02000206 RID: 518
	public abstract class SymbolDocument
	{
		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001A18 RID: 6680
		public abstract string URL { get; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001A19 RID: 6681
		public abstract Guid Language { get; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001A1A RID: 6682
		public abstract Guid LanguageVendor { get; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001A1B RID: 6683
		public abstract Guid DocumentType { get; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001A1C RID: 6684
		public abstract Guid CheckSumAlgorithmId { get; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001A1D RID: 6685
		public abstract byte[] CheckSum { get; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001A1E RID: 6686
		public abstract PdbCustomDebugInfo[] CustomDebugInfos { get; }
	}
}
