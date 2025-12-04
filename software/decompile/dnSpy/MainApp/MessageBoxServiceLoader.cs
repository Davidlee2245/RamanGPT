using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Extension;

namespace dnSpy.MainApp
{
	// Token: 0x020002B2 RID: 690
	[ExportAutoLoaded(LoadType = AutoLoadedLoadType.BeforeExtensions, Order = -1.7976931348623157E+308)]
	internal sealed class MessageBoxServiceLoader : IAutoLoaded
	{
		// Token: 0x060017E3 RID: 6115 RVA: 0x0005F654 File Offset: 0x0005D854
		[ImportingConstructor]
		private MessageBoxServiceLoader(IMessageBoxService messageBoxService)
		{
			MsgBox.Instance = messageBoxService;
		}
	}
}
