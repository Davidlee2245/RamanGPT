using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000552 RID: 1362
	internal sealed class MethodReferencesFolderNodeImpl : MethodReferencesFolderNode
	{
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x000B2CDF File Offset: 0x000B0EDF
		public override Guid Guid
		{
			get
			{
				return new Guid("04C761DE-E4DB-4CE0-9334-A648C2387128");
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x000B2CEB File Offset: 0x000B0EEB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000B2CF9 File Offset: 0x000B0EF9
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x000B2D07 File Offset: 0x000B0F07
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000B2D0F File Offset: 0x000B0F0F
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.MethodPublic;
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000B2D18 File Offset: 0x000B0F18
		public MethodReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, Dictionary<IMethod, HashSet<IMethod>> methodDict)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.methodDict = methodDict;
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in methodDict)
			{
				ITypeDefOrRef declaringType = kv.Key.DeclaringType;
				this.scope = ((declaringType != null) ? declaringType.Scope : null);
				if (this.scope != null)
				{
					break;
				}
			}
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000B2D9C File Offset: 0x000B0F9C
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in this.methodDict)
			{
				IMethod method = kv.Key;
				yield return new MethodReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodReferenceTreeNodeGroupMethodReferencesFolder), method);
			}
			Dictionary<IMethod, HashSet<IMethod>>.Enumerator enumerator = default(Dictionary<IMethod, HashSet<IMethod>>.Enumerator);
			this.methodDict = null;
			yield break;
			yield break;
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000B2DAC File Offset: 0x000B0FAC
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TreeViewMethodsFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, this.scope);
			}
		}

		// Token: 0x040010DC RID: 4316
		private Dictionary<IMethod, HashSet<IMethod>> methodDict;

		// Token: 0x040010DD RID: 4317
		private readonly IScope scope;
	}
}
