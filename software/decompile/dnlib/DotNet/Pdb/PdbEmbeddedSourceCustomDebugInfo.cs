using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DD RID: 477
	public sealed class PdbEmbeddedSourceCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x0004DCE9 File Offset: 0x0004BEE9
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.EmbeddedSource;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x0004DCF0 File Offset: 0x0004BEF0
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.EmbeddedSource;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x0004DCF7 File Offset: 0x0004BEF7
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x0004DCFF File Offset: 0x0004BEFF
		public byte[] SourceCodeBlob { get; set; }

		// Token: 0x060018E8 RID: 6376 RVA: 0x0004DD08 File Offset: 0x0004BF08
		public PdbEmbeddedSourceCustomDebugInfo()
		{
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x0004DD10 File Offset: 0x0004BF10
		public PdbEmbeddedSourceCustomDebugInfo(byte[] sourceCodeBlob)
		{
			this.SourceCodeBlob = sourceCodeBlob;
		}
	}
}
