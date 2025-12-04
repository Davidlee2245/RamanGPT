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
	// Token: 0x02000555 RID: 1365
	internal sealed class FieldReferencesFolderNodeImpl : FieldReferencesFolderNode
	{
		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000B2FC7 File Offset: 0x000B11C7
		public override Guid Guid
		{
			get
			{
				return new Guid("1C8C675B-ABBA-474F-A4FA-B8540D83B9B5");
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000B2FD3 File Offset: 0x000B11D3
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000B2FE1 File Offset: 0x000B11E1
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000B2FEF File Offset: 0x000B11EF
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BBF RID: 11199 RVA: 0x000B2FF7 File Offset: 0x000B11F7
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.FieldPublic;
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000B3000 File Offset: 0x000B1200
		public FieldReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, Dictionary<MemberRef, MemberRef> fieldDict)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.fieldDict = fieldDict;
			foreach (KeyValuePair<MemberRef, MemberRef> kv in fieldDict)
			{
				ITypeDefOrRef declaringType = kv.Key.DeclaringType;
				this.scope = ((declaringType != null) ? declaringType.Scope : null);
				if (this.scope != null)
				{
					break;
				}
			}
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x000B3084 File Offset: 0x000B1284
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (KeyValuePair<MemberRef, MemberRef> kv in this.fieldDict)
			{
				MemberRef field = kv.Key;
				yield return new FieldReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.FieldReferenceTreeNodeGroupFieldReferencesFolder), field);
			}
			Dictionary<MemberRef, MemberRef>.Enumerator enumerator = default(Dictionary<MemberRef, MemberRef>.Enumerator);
			this.fieldDict = null;
			yield break;
			yield break;
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000B3094 File Offset: 0x000B1294
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TreeViewFieldsFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, this.scope);
			}
		}

		// Token: 0x040010E5 RID: 4325
		private Dictionary<MemberRef, MemberRef> fieldDict;

		// Token: 0x040010E6 RID: 4326
		private readonly IScope scope;
	}
}
