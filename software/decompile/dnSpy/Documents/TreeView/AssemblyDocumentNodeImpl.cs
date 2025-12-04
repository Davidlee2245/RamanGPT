using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Decompiler;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000512 RID: 1298
	internal sealed class AssemblyDocumentNodeImpl : AssemblyDocumentNode
	{
		// Token: 0x060029D3 RID: 10707 RVA: 0x000AD937 File Offset: 0x000ABB37
		public AssemblyDocumentNodeImpl(IDsDotNetDocument document) : base(document)
		{
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x000AD940 File Offset: 0x000ABB40
		public override Guid Guid
		{
			get
			{
				return new Guid("AB10C139-2735-4595-9E47-2EE0EE247C6D");
			}
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000AD94C File Offset: 0x000ABB4C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReference(base.Document.AssemblyDef);
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000AD95F File Offset: 0x000ABB5F
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000AD96D File Offset: 0x000ABB6D
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (IDsDocument document in base.Document.Children)
			{
				yield return base.Context.DocumentTreeView.CreateNode(this, document);
			}
			IEnumerator<IDsDocument> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000AD980 File Offset: 0x000ABB80
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) == DocumentNodeWriteOptions.None)
			{
				default(NodeFormatter).Write(output, decompiler, base.Document.AssemblyDef, false, base.Context.ShowAssemblyVersion, base.Context.ShowAssemblyPublicKeyToken);
				return;
			}
			output.Write(base.Document.AssemblyDef);
			output.WriteLine<ITextColorWriter>();
			output.Write(BoxedTextColor.Text, TargetFrameworkInfo.Create(base.Document.AssemblyDef.ManifestModule).ToString());
			output.WriteLine<ITextColorWriter>();
			output.Write(BoxedTextColor.Text, TargetFrameworkUtils.GetArchString(base.Document.AssemblyDef.ManifestModule));
			output.WriteLine<ITextColorWriter>();
			output.WriteFilename(base.Document.Filename);
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000ADA4C File Offset: 0x000ABC4C
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(base.Document.AssemblyDef).FilterType;
		}
	}
}
