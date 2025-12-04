using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Text;
using dnSpy.Properties;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A3 RID: 1699
	[ExportDocumentViewerToolTipProvider]
	internal sealed class DocumentViewerToolTipProvider : IDocumentViewerToolTipProvider
	{
		// Token: 0x060033B3 RID: 13235 RVA: 0x000CEB60 File Offset: 0x000CCD60
		public object Create(IDocumentViewerToolTipProviderContext context, object @ref)
		{
			MnemonicReference mnemonicRef = @ref as MnemonicReference;
			if (mnemonicRef != null)
			{
				return DocumentViewerToolTipProvider.Create(context, mnemonicRef);
			}
			return null;
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x000CEB80 File Offset: 0x000CCD80
		private static object Create(IDocumentViewerToolTipProviderContext context, MnemonicReference mnemonicRef)
		{
			ICodeToolTipProvider codeToolTipProvider = context.Create();
			OpCodeInfo opCode = mnemonicRef.Code.ToOpCode();
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, dnSpy_Resources.ToolTip_OpCode + ": " + opCode.ToOpCodeString());
			codeToolTipProvider.Output.WriteLine<ICodeToolTipWriter>();
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, dnSpy_Resources.ToolTip_Instruction + ": " + opCode.ToInstructionString());
			codeToolTipProvider.Output.WriteLine<ICodeToolTipWriter>();
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, "CPUID: " + string.Join<CpuidFeature>(", ", mnemonicRef.CpuidFeatures));
			return codeToolTipProvider.Create();
		}
	}
}
