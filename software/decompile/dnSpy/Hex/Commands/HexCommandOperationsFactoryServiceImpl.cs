using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.HexGroups;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004DF RID: 1247
	[Export(typeof(HexCommandOperationsFactoryService))]
	internal sealed class HexCommandOperationsFactoryServiceImpl : HexCommandOperationsFactoryService
	{
		// Token: 0x06002860 RID: 10336 RVA: 0x000A8760 File Offset: 0x000A6960
		[ImportingConstructor]
		private HexCommandOperationsFactoryServiceImpl(IMessageBoxService messageBoxService, Lazy<HexEditorGroupFactoryService> hexEditorGroupFactoryService, Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory)
		{
			this.messageBoxService = messageBoxService;
			this.hexEditorGroupFactoryService = hexEditorGroupFactoryService;
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000A8780 File Offset: 0x000A6980
		public override HexCommandOperations GetCommandOperations(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexCommandOperationsImpl>(typeof(HexCommandOperations), () => new HexCommandOperationsImpl(this.messageBoxService, this.hexEditorGroupFactoryService, this.hexBufferFileServiceFactory, hexView));
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x000A87DA File Offset: 0x000A69DA
		internal static void RemoveFromProperties(HexCommandOperations hexCommandOperations)
		{
			hexCommandOperations.HexView.Properties.RemoveProperty(typeof(HexCommandOperations));
		}

		// Token: 0x04000F97 RID: 3991
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x04000F98 RID: 3992
		private readonly Lazy<HexEditorGroupFactoryService> hexEditorGroupFactoryService;

		// Token: 0x04000F99 RID: 3993
		private readonly Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory;
	}
}
