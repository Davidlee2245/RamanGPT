using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using dnlib.DotNet.Emit;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000634 RID: 1588
	[ExportReferenceHandler(1.7976931348623157E+308)]
	internal sealed class OpCodeReferenceHandler : IReferenceHandler
	{
		// Token: 0x06003070 RID: 12400 RVA: 0x000C391C File Offset: 0x000C1B1C
		[ImportingConstructor]
		private OpCodeReferenceHandler(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000C392C File Offset: 0x000C1B2C
		public bool OnFollowReference(IReferenceHandlerContext context)
		{
			TextReference textReference = context.Reference as TextReference;
			OpCode opCode = ((textReference != null) ? textReference.Reference : null) as OpCode;
			if (opCode != null)
			{
				string url = string.Format("https://docs.microsoft.com/dotnet/api/system.reflection.emit.opcodes.{0}", OpCodeReferenceHandler.GetMsdnOpCode(opCode));
				this.StartBrowser(url);
				return true;
			}
			return false;
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000C3974 File Offset: 0x000C1B74
		private static string GetMsdnOpCode(OpCode opCode)
		{
			return opCode.Name.ToLowerInvariant().Replace('.', '_').TrimEnd('_');
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x000C3994 File Offset: 0x000C1B94
		private void StartBrowser(string url)
		{
			try
			{
				Process.Start(new ProcessStartInfo(url)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				this.messageBoxService.Show(dnSpy_Resources.CouldNotStartBrowser, MsgBoxButton.OK, null);
			}
		}

		// Token: 0x04001289 RID: 4745
		private const string opCodesUrl = "https://docs.microsoft.com/dotnet/api/system.reflection.emit.opcodes.{0}";

		// Token: 0x0400128A RID: 4746
		private readonly IMessageBoxService messageBoxService;
	}
}
