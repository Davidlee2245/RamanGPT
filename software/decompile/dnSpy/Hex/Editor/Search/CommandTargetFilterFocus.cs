using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200047C RID: 1148
	internal sealed class CommandTargetFilterFocus : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06002687 RID: 9863 RVA: 0x000A2800 File Offset: 0x000A0A00
		public CommandTargetFilterFocus(HexViewSearchServiceProvider hexViewSearchServiceProvider, WpfHexView wpfHexView)
		{
			this.hexViewSearchService = hexViewSearchServiceProvider.Get(wpfHexView);
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000A2815 File Offset: 0x000A0A15
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			return this.hexViewSearchService.CanExecuteSearchControl(group, cmdId);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x000A2824 File Offset: 0x000A0A24
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x000A283E File Offset: 0x000A0A3E
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			return this.hexViewSearchService.ExecuteSearchControl(group, cmdId, args, ref result);
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x000A2850 File Offset: 0x000A0A50
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x000A2852 File Offset: 0x000A0A52
		public void Dispose()
		{
		}

		// Token: 0x04000EFA RID: 3834
		private readonly HexViewSearchService hexViewSearchService;
	}
}
