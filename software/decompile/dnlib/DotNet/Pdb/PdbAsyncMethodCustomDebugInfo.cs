using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E0 RID: 480
	public sealed class PdbAsyncMethodCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0004DD8B File Offset: 0x0004BF8B
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.AsyncMethod;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x0004DD92 File Offset: 0x0004BF92
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x0004DD99 File Offset: 0x0004BF99
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x0004DDA1 File Offset: 0x0004BFA1
		public MethodDef KickoffMethod { get; set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x0004DDAA File Offset: 0x0004BFAA
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x0004DDB2 File Offset: 0x0004BFB2
		public Instruction CatchHandlerInstruction { get; set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x0004DDBB File Offset: 0x0004BFBB
		public IList<PdbAsyncStepInfo> StepInfos
		{
			get
			{
				return this.asyncStepInfos;
			}
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0004DDC3 File Offset: 0x0004BFC3
		public PdbAsyncMethodCustomDebugInfo()
		{
			this.asyncStepInfos = new List<PdbAsyncStepInfo>();
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0004DDD6 File Offset: 0x0004BFD6
		public PdbAsyncMethodCustomDebugInfo(int stepInfosCapacity)
		{
			this.asyncStepInfos = new List<PdbAsyncStepInfo>(stepInfosCapacity);
		}

		// Token: 0x040008EE RID: 2286
		private readonly IList<PdbAsyncStepInfo> asyncStepInfos;
	}
}
