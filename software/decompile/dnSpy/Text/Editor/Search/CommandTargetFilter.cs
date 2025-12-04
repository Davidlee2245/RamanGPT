using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000187 RID: 391
	internal sealed class CommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06000D3E RID: 3390 RVA: 0x0003CF6E File Offset: 0x0003B16E
		public CommandTargetFilter(ISearchServiceProvider searchServiceProvider, IWpfTextView wpfTextView)
		{
			this.searchService = searchServiceProvider.Get(wpfTextView);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0003CF84 File Offset: 0x0003B184
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (group == CommandConstants.StandardGroup && cmdId - 6 <= 7)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0003CFAC File Offset: 0x0003B1AC
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0003CFC8 File Offset: 0x0003B1C8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 6:
					this.searchService.ShowFind();
					return CommandTargetStatus.Handled;
				case 7:
					this.searchService.ShowReplace();
					return CommandTargetStatus.Handled;
				case 8:
					this.searchService.ShowIncrementalSearch(true);
					return CommandTargetStatus.Handled;
				case 9:
					this.searchService.ShowIncrementalSearch(false);
					return CommandTargetStatus.Handled;
				case 10:
					this.searchService.FindNext(true);
					return CommandTargetStatus.Handled;
				case 11:
					this.searchService.FindNext(false);
					return CommandTargetStatus.Handled;
				case 12:
					this.searchService.FindNextSelected(true);
					return CommandTargetStatus.Handled;
				case 13:
					this.searchService.FindNextSelected(false);
					return CommandTargetStatus.Handled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0003D080 File Offset: 0x0003B280
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0003D082 File Offset: 0x0003B282
		public void Dispose()
		{
		}

		// Token: 0x040004A3 RID: 1187
		private readonly ISearchService searchService;
	}
}
