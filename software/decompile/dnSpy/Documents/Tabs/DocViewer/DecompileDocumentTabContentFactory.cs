using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000603 RID: 1539
	[Export]
	[ExportDocumentTabContentFactory(Order = 1.7976931348623157E+308)]
	internal sealed class DecompileDocumentTabContentFactory : IDocumentTabContentFactory
	{
		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x000BED8A File Offset: 0x000BCF8A
		public IDsDocumentService DocumentService { get; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x000BED92 File Offset: 0x000BCF92
		public IDocumentTreeNodeDecompiler DocumentTreeNodeDecompiler { get; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x000BED9A File Offset: 0x000BCF9A
		public IDecompilerService DecompilerService { get; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x000BEDA2 File Offset: 0x000BCFA2
		public IDecompilationCache DecompilationCache { get; }

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x000BEDAA File Offset: 0x000BCFAA
		public IMethodAnnotations MethodAnnotations { get; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x000BEDB2 File Offset: 0x000BCFB2
		public IContentTypeRegistryService ContentTypeRegistryService { get; }

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x000BEDBA File Offset: 0x000BCFBA
		public IDocumentViewerContentFactoryProvider DocumentViewerContentFactoryProvider { get; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x000BEDC2 File Offset: 0x000BCFC2
		public IDocumentWriterService DocumentWriterService { get; }

		// Token: 0x06002F3B RID: 12091 RVA: 0x000BEDCC File Offset: 0x000BCFCC
		[ImportingConstructor]
		private DecompileDocumentTabContentFactory(IDsDocumentService documentService, IDocumentTreeNodeDecompiler documentTreeNodeDecompiler, IDecompilerService decompilerService, IDecompilationCache decompilationCache, IMethodAnnotations methodAnnotations, IContentTypeRegistryService contentTypeRegistryService, IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IDocumentWriterService documentWriterService, DecompilerTabContentContext decompilerTabContentContext)
		{
			this.DocumentService = documentService;
			this.DocumentTreeNodeDecompiler = documentTreeNodeDecompiler;
			this.DecompilerService = decompilerService;
			this.DecompilationCache = decompilationCache;
			this.MethodAnnotations = methodAnnotations;
			this.ContentTypeRegistryService = contentTypeRegistryService;
			this.DocumentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.DocumentWriterService = documentWriterService;
			this.decompilerTabContentContext = decompilerTabContentContext;
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000BEE24 File Offset: 0x000BD024
		public DocumentTabContent Create(IDocumentTabContentFactoryContext context)
		{
			return new DecompileDocumentTabContent(this, context.Nodes, this.DecompilerService.Decompiler, this.decompilerTabContentContext);
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000BEE43 File Offset: 0x000BD043
		public DecompileDocumentTabContent Create(DocumentTreeNodeData[] nodes)
		{
			return new DecompileDocumentTabContent(this, nodes, this.DecompilerService.Decompiler, this.decompilerTabContentContext);
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000BEE60 File Offset: 0x000BD060
		public Guid? Serialize(DocumentTabContent content, ISettingsSection section)
		{
			DecompileDocumentTabContent dc = content as DecompileDocumentTabContent;
			if (dc == null)
			{
				return null;
			}
			section.Attribute<Guid>("Language", dc.Decompiler.UniqueGuid);
			return new Guid?(DecompileDocumentTabContentFactory.GUID_SerializedContent);
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000BEEA4 File Offset: 0x000BD0A4
		public DocumentTabContent Deserialize(Guid guid, ISettingsSection section, IDocumentTabContentFactoryContext context)
		{
			if (guid != DecompileDocumentTabContentFactory.GUID_SerializedContent)
			{
				return null;
			}
			Guid langGuid = section.Attribute<Guid?>("Language") ?? DecompilerConstants.LANGUAGE_CSHARP;
			IDecompiler language = this.DecompilerService.FindOrDefault(langGuid);
			return new DecompileDocumentTabContent(this, context.Nodes, language, this.decompilerTabContentContext);
		}

		// Token: 0x04001214 RID: 4628
		private readonly DecompilerTabContentContext decompilerTabContentContext;

		// Token: 0x04001215 RID: 4629
		private static readonly Guid GUID_SerializedContent = new Guid("DE0390B0-747C-4F53-9CFF-1D10B93DD5DD");
	}
}
