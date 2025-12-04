using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057E RID: 1406
	[ExportDecompileNode(Order = 1.7976931348623157E+308)]
	internal sealed class DefaultDecompileNode : IDecompileNode
	{
		// Token: 0x06002C83 RID: 11395 RVA: 0x000B53F0 File Offset: 0x000B35F0
		public bool Decompile(IDecompileNodeContext context, DocumentTreeNodeData node)
		{
			new NodeDecompiler((Func<object> a) => context.UIThread<object>(() => a()), context.Output, context.Decompiler, context.DecompilationContext, context).Decompile(node);
			return true;
		}
	}
}
