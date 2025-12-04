using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200047B RID: 1147
	internal sealed class CommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06002681 RID: 9857 RVA: 0x000A26EB File Offset: 0x000A08EB
		public CommandTargetFilter(HexViewSearchServiceProvider hexViewSearchServiceProvider, WpfHexView wpfHexView)
		{
			this.hexViewSearchService = hexViewSearchServiceProvider.Get(wpfHexView);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000A2700 File Offset: 0x000A0900
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (group == CommandConstants.StandardGroup && cmdId - 6 <= 7)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000A2728 File Offset: 0x000A0928
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000A2744 File Offset: 0x000A0944
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 6:
					this.hexViewSearchService.ShowFind();
					return CommandTargetStatus.Handled;
				case 7:
					this.hexViewSearchService.ShowReplace();
					return CommandTargetStatus.Handled;
				case 8:
					this.hexViewSearchService.ShowIncrementalSearch(true);
					return CommandTargetStatus.Handled;
				case 9:
					this.hexViewSearchService.ShowIncrementalSearch(false);
					return CommandTargetStatus.Handled;
				case 10:
					this.hexViewSearchService.FindNext(true);
					return CommandTargetStatus.Handled;
				case 11:
					this.hexViewSearchService.FindNext(false);
					return CommandTargetStatus.Handled;
				case 12:
					this.hexViewSearchService.FindNextSelected(true);
					return CommandTargetStatus.Handled;
				case 13:
					this.hexViewSearchService.FindNextSelected(false);
					return CommandTargetStatus.Handled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000A27FC File Offset: 0x000A09FC
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x000A27FE File Offset: 0x000A09FE
		public void Dispose()
		{
		}

		// Token: 0x04000EF9 RID: 3833
		private readonly HexViewSearchService hexViewSearchService;
	}
}
