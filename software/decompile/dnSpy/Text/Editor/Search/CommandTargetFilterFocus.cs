using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000188 RID: 392
	internal sealed class CommandTargetFilterFocus : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06000D44 RID: 3396 RVA: 0x0003D084 File Offset: 0x0003B284
		public CommandTargetFilterFocus(ISearchServiceProvider searchServiceProvider, IWpfTextView wpfTextView)
		{
			this.searchService = searchServiceProvider.Get(wpfTextView);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0003D099 File Offset: 0x0003B299
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			return this.searchService.CanExecuteSearchControl(group, cmdId);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0003D0A8 File Offset: 0x0003B2A8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0003D0C2 File Offset: 0x0003B2C2
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			return this.searchService.ExecuteSearchControl(group, cmdId, args, ref result);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0003D0D4 File Offset: 0x0003B2D4
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0003D0D6 File Offset: 0x0003B2D6
		public void Dispose()
		{
		}

		// Token: 0x040004A4 RID: 1188
		private readonly ISearchService searchService;
	}
}
