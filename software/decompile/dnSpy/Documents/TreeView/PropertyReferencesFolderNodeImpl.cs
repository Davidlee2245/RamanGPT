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
	// Token: 0x02000553 RID: 1363
	internal sealed class PropertyReferencesFolderNodeImpl : PropertyReferencesFolderNode
	{
		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002BAB RID: 11179 RVA: 0x000B2DD7 File Offset: 0x000B0FD7
		public override Guid Guid
		{
			get
			{
				return new Guid("BD6AABA1-4C2D-404B-BDD5-F1E615B36E0A");
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002BAC RID: 11180 RVA: 0x000B2DE3 File Offset: 0x000B0FE3
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000B2DF1 File Offset: 0x000B0FF1
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002BAE RID: 11182 RVA: 0x000B2DFF File Offset: 0x000B0FFF
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BAF RID: 11183 RVA: 0x000B2E07 File Offset: 0x000B1007
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.Property;
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000B2E10 File Offset: 0x000B1010
		public PropertyReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, Dictionary<IMethod, HashSet<IMethod>> propertyDict)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.propertyDict = propertyDict;
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in propertyDict)
			{
				ITypeDefOrRef declaringType = kv.Key.DeclaringType;
				this.scope = ((declaringType != null) ? declaringType.Scope : null);
				if (this.scope != null)
				{
					break;
				}
			}
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000B2E94 File Offset: 0x000B1094
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in this.propertyDict)
			{
				IMethod property = kv.Key;
				yield return new PropertyReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.PropertyReferenceTreeNodeGroupPropertyReferencesFolder), property);
			}
			Dictionary<IMethod, HashSet<IMethod>>.Enumerator enumerator = default(Dictionary<IMethod, HashSet<IMethod>>.Enumerator);
			this.propertyDict = null;
			yield break;
			yield break;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000B2EA4 File Offset: 0x000B10A4
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TreeViewPropertiesFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, this.scope);
			}
		}

		// Token: 0x040010DF RID: 4319
		private Dictionary<IMethod, HashSet<IMethod>> propertyDict;

		// Token: 0x040010E0 RID: 4320
		private readonly IScope scope;
	}
}
