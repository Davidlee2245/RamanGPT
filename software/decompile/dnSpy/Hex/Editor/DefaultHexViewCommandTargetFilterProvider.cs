using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000422 RID: 1058
	[ExportCommandTargetFilterProvider(50000.0)]
	internal sealed class DefaultHexViewCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06002327 RID: 8999 RVA: 0x00090AB1 File Offset: 0x0008ECB1
		[ImportingConstructor]
		private DefaultHexViewCommandTargetFilterProvider(Lazy<HexEditorOperationsFactoryService> editorOperationsFactoryService)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x00090AC0 File Offset: 0x0008ECC0
		public ICommandTargetFilter Create(object target)
		{
			HexView hexView = target as HexView;
			if (hexView != null)
			{
				return new DefaultHexViewCommandTarget(hexView, this.editorOperationsFactoryService.Value);
			}
			return null;
		}

		// Token: 0x04000DA4 RID: 3492
		private readonly Lazy<HexEditorOperationsFactoryService> editorOperationsFactoryService;
	}
}
