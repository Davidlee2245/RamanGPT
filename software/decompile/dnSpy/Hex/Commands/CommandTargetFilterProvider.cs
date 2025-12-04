using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004CE RID: 1230
	[ExportCommandTargetFilterProvider(49999.0)]
	internal sealed class CommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x060027EA RID: 10218 RVA: 0x000A6A8E File Offset: 0x000A4C8E
		[ImportingConstructor]
		private CommandTargetFilterProvider(HexCommandOperationsFactoryService hexCommandOperationsFactoryService)
		{
			this.hexCommandOperationsFactoryService = hexCommandOperationsFactoryService;
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000A6AA0 File Offset: 0x000A4CA0
		public ICommandTargetFilter Create(object target)
		{
			HexView hexView = target as HexView;
			if (hexView != null)
			{
				return new CommandTargetFilter(hexView, this.hexCommandOperationsFactoryService.GetCommandOperations(hexView));
			}
			return null;
		}

		// Token: 0x04000F59 RID: 3929
		private readonly HexCommandOperationsFactoryService hexCommandOperationsFactoryService;
	}
}
