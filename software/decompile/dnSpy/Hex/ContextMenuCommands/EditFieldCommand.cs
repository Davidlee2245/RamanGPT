using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C9 RID: 1225
	[ExportMenuItem(Header = "res:HexEditFieldCommand", Guid = "415A06C7-AA07-430D-853B-61CF2ADD5BC9", Group = "1000,63AE7AC9-B507-4474-9BB3-9B64B2036D34", Order = 20.0)]
	internal sealed class EditFieldCommand : EditFieldCommandTargetMenuItemBase
	{
		// Token: 0x060027DD RID: 10205 RVA: 0x000A6469 File Offset: 0x000A4669
		[ImportingConstructor]
		private EditFieldCommand(Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory) : base(hexBufferFileServiceFactory)
		{
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x000A6472 File Offset: 0x000A4672
		public override void Execute(EditFieldCommandContext context)
		{
		}
	}
}
