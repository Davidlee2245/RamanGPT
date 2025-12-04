using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057B RID: 1403
	[ExportDocumentListListener]
	internal sealed class DecompilationCacheDocumentListListener : IDocumentListListener
	{
		// Token: 0x06002C73 RID: 11379 RVA: 0x000B4F04 File Offset: 0x000B3104
		[ImportingConstructor]
		private DecompilationCacheDocumentListListener(IDecompilationCache decompilationCache)
		{
			this.decompilationCache = decompilationCache;
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000B4F13 File Offset: 0x000B3113
		public bool CanLoad
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000B4F16 File Offset: 0x000B3116
		public bool CanReload
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000B4F19 File Offset: 0x000B3119
		public void BeforeLoad(bool isReload)
		{
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000B4F1B File Offset: 0x000B311B
		public void AfterLoad(bool isReload)
		{
			this.decompilationCache.ClearAll();
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000B4F28 File Offset: 0x000B3128
		public bool CheckCanLoad(bool isReload)
		{
			return true;
		}

		// Token: 0x04001119 RID: 4377
		private readonly IDecompilationCache decompilationCache;
	}
}
