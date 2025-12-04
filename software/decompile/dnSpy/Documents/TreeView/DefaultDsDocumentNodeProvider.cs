using System;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000519 RID: 1305
	[ExportDsDocumentNodeProvider(Order = 1.7976931348623157E+308)]
	internal sealed class DefaultDsDocumentNodeProvider : IDsDocumentNodeProvider
	{
		// Token: 0x06002A04 RID: 10756 RVA: 0x000ADF7C File Offset: 0x000AC17C
		public DsDocumentNode Create(IDocumentTreeView documentTreeView, DsDocumentNode owner, IDsDocument document)
		{
			IDsDotNetDocument dnDocument = document as IDsDotNetDocument;
			if (dnDocument != null)
			{
				if (document.AssemblyDef == null || owner != null)
				{
					return new ModuleDocumentNodeImpl(dnDocument);
				}
				return new AssemblyDocumentNodeImpl(dnDocument);
			}
			else
			{
				if (document.PEImage != null)
				{
					return new PEDocumentNodeImpl(document);
				}
				return null;
			}
		}
	}
}
