using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000515 RID: 1301
	internal sealed class AssemblyReferenceNodeImpl : AssemblyReferenceNode
	{
		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000ADC29 File Offset: 0x000ABE29
		public override AssemblyRef AssemblyRef { get; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x000ADC31 File Offset: 0x000ABE31
		public override Guid Guid
		{
			get
			{
				return new Guid("13151761-85EA-4A95-9C2D-4F7A6AC3A69D");
			}
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000ADC3D File Offset: 0x000ABE3D
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return dnImgMgr.GetImageReferenceAssemblyRef();
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060029E6 RID: 10726 RVA: 0x000ADC45 File Offset: 0x000ABE45
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, this.AssemblyRef.FullName);
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060029E7 RID: 10727 RVA: 0x000ADC5D File Offset: 0x000ABE5D
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x060029E8 RID: 10728 RVA: 0x000ADC65 File Offset: 0x000ABE65
		public AssemblyReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleDef asmRefOwnerModule, AssemblyRef assemblyRef)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.asmRefOwnerModule = new WeakReference(asmRefOwnerModule);
			this.AssemblyRef = assemblyRef.ToAssemblyRef();
			this.AssemblyRef.Rid = assemblyRef.Rid;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000ADC9D File Offset: 0x000ABE9D
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000ADCAC File Offset: 0x000ABEAC
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.Write(this.AssemblyRef);
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, this.AssemblyRef, base.GetShowToken(options));
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000ADCF7 File Offset: 0x000ABEF7
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			IDsDotNetDocument document = base.Context.DocumentTreeView.DocumentService.Resolve(this.AssemblyRef, (ModuleDef)this.asmRefOwnerModule.Target) as IDsDotNetDocument;
			if (document == null)
			{
				yield break;
			}
			ModuleDef mod = document.ModuleDef;
			if (mod == null)
			{
				yield break;
			}
			foreach (AssemblyRef asmRef in mod.GetAssemblyRefs())
			{
				yield return new AssemblyReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.AssemblyRefTreeNodeGroupAssemblyRef), mod, asmRef);
			}
			IEnumerator<AssemblyRef> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000ADD07 File Offset: 0x000ABF07
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(this.AssemblyRef).FilterType;
		}

		// Token: 0x04001035 RID: 4149
		private readonly WeakReference asmRefOwnerModule;
	}
}
