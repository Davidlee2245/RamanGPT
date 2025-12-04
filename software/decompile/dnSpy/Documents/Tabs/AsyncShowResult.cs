using System;
using System.Threading.Tasks;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056A RID: 1386
	internal sealed class AsyncShowResult : IAsyncShowResult
	{
		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000B4787 File Offset: 0x000B2987
		public Exception Exception { get; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000B478F File Offset: 0x000B298F
		public bool IsCanceled { get; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x000B4797 File Offset: 0x000B2997
		public bool CanShowOutput { get; }

		// Token: 0x06002C44 RID: 11332 RVA: 0x000B479F File Offset: 0x000B299F
		public AsyncShowResult()
		{
			this.CanShowOutput = 1;
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000B47AE File Offset: 0x000B29AE
		public AsyncShowResult(Task t, bool canShowOutput)
		{
			this.Exception = t.Exception;
			this.IsCanceled = t.IsCanceled;
			this.CanShowOutput = canShowOutput;
		}
	}
}
