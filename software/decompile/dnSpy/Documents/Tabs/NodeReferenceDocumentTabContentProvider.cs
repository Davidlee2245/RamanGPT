using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Search;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A1 RID: 1441
	[ExportReferenceDocumentTabContentProvider(Order = 20000.0)]
	internal sealed class NodeReferenceDocumentTabContentProvider : IReferenceDocumentTabContentProvider
	{
		// Token: 0x06002D62 RID: 11618 RVA: 0x000B8F96 File Offset: 0x000B7196
		[ImportingConstructor]
		private NodeReferenceDocumentTabContentProvider(IDocumentTabContentFactoryService documentTabContentFactoryService, IDocumentTreeView documentTreeView)
		{
			this.documentTabContentFactoryService = documentTabContentFactoryService;
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000B8FAC File Offset: 0x000B71AC
		public DocumentTabReferenceResult Create(IDocumentTabService documentTabService, DocumentTabContent sourceContent, object @ref)
		{
			TextReference textRef = @ref as TextReference;
			if (textRef != null)
			{
				@ref = textRef.Reference;
			}
			DocumentTreeNodeData node = @ref as DocumentTreeNodeData;
			if (node != null)
			{
				return this.Create(node);
			}
			NamespaceRef nsRef = @ref as NamespaceRef;
			if (nsRef != null)
			{
				return this.Create(nsRef);
			}
			NamespaceReference nsRef2 = @ref as NamespaceReference;
			if (nsRef2 != null)
			{
				return this.Create(nsRef2);
			}
			IDsDocument document = @ref as IDsDocument;
			if (document != null)
			{
				return this.Create(document);
			}
			AssemblyDef asm = @ref as AssemblyDef;
			if (asm != null)
			{
				return this.Create(asm);
			}
			ModuleDef mod = @ref as ModuleDef;
			if (mod != null)
			{
				return this.Create(mod);
			}
			IAssembly asmRef = @ref as IAssembly;
			if (asmRef != null)
			{
				IDsDocument doc = this.documentTreeView.DocumentService.Resolve(asmRef, null);
				if (doc != null)
				{
					return this.Create(doc);
				}
			}
			return null;
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000B9070 File Offset: 0x000B7270
		private DocumentTabReferenceResult Create(DocumentTreeNodeData node)
		{
			DocumentTabContent content = this.documentTabContentFactoryService.CreateTabContent(new DocumentTreeNodeData[]
			{
				node
			});
			if (content == null)
			{
				return null;
			}
			return new DocumentTabReferenceResult(content, null, null);
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000B90A0 File Offset: 0x000B72A0
		private DocumentTabReferenceResult Create(NamespaceRef nsRef)
		{
			NamespaceNode node = this.documentTreeView.FindNamespaceNode(nsRef.Module, nsRef.Namespace);
			if (node != null)
			{
				return this.Create(node);
			}
			return null;
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000B90D4 File Offset: 0x000B72D4
		private DocumentTabReferenceResult Create(NamespaceReference nsRef)
		{
			if (nsRef.Assembly == null)
			{
				return null;
			}
			IDsDotNetDocument asm = this.documentTreeView.DocumentService.Resolve(nsRef.Assembly, null) as IDsDotNetDocument;
			if (asm == null)
			{
				return null;
			}
			IDsDotNetDocument mod = asm.Children.FirstOrDefault<IDsDocument>() as IDsDotNetDocument;
			if (mod == null)
			{
				return null;
			}
			NamespaceNode node = this.documentTreeView.FindNamespaceNode(mod, nsRef.Namespace);
			if (node != null)
			{
				return this.Create(node);
			}
			return null;
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000B9144 File Offset: 0x000B7344
		private DocumentTabReferenceResult Create(IDsDocument document)
		{
			DsDocumentNode node = this.documentTreeView.FindNode(document);
			if (node != null)
			{
				return this.Create(node);
			}
			return null;
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000B916C File Offset: 0x000B736C
		private DocumentTabReferenceResult Create(AssemblyDef asm)
		{
			AssemblyDocumentNode node = this.documentTreeView.FindNode(asm);
			if (node != null)
			{
				return this.Create(node);
			}
			return null;
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000B9194 File Offset: 0x000B7394
		private DocumentTabReferenceResult Create(ModuleDef mod)
		{
			ModuleDocumentNode node = this.documentTreeView.FindNode(mod);
			if (node != null)
			{
				return this.Create(node);
			}
			return null;
		}

		// Token: 0x04001182 RID: 4482
		private readonly IDocumentTabContentFactoryService documentTabContentFactoryService;

		// Token: 0x04001183 RID: 4483
		private readonly IDocumentTreeView documentTreeView;
	}
}
