using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DA RID: 474
	internal sealed class PdbAsyncMethodSteppingInformationCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0004DC43 File Offset: 0x0004BE43
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.Unknown;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0004DC4A File Offset: 0x0004BE4A
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.AsyncMethodSteppingInformationBlob;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x0004DC51 File Offset: 0x0004BE51
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x0004DC59 File Offset: 0x0004BE59
		public Instruction CatchHandler { get; set; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0004DC62 File Offset: 0x0004BE62
		public IList<PdbAsyncStepInfo> AsyncStepInfos
		{
			get
			{
				return this.asyncStepInfos;
			}
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0004DC6A File Offset: 0x0004BE6A
		public PdbAsyncMethodSteppingInformationCustomDebugInfo()
		{
			this.asyncStepInfos = new List<PdbAsyncStepInfo>();
		}

		// Token: 0x040008E7 RID: 2279
		private readonly IList<PdbAsyncStepInfo> asyncStepInfos;
	}
}
