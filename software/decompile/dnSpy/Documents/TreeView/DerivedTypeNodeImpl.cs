using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051A RID: 1306
	internal sealed class DerivedTypeNodeImpl : DerivedTypeNode
	{
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002A06 RID: 10758 RVA: 0x000ADFC4 File Offset: 0x000AC1C4
		public override Guid Guid
		{
			get
			{
				return new Guid("497D974B-53C0-453C-A8B4-026884B2E5D1");
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002A07 RID: 10759 RVA: 0x000ADFD0 File Offset: 0x000AC1D0
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, this.TypeDef.FullName);
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x000ADFE8 File Offset: 0x000AC1E8
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000ADFF0 File Offset: 0x000AC1F0
		public override TypeDef TypeDef
		{
			get
			{
				return this.TryGetTypeDef() ?? new TypeDefUser("???");
			}
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000AE00B File Offset: 0x000AC20B
		private TypeDef TryGetTypeDef()
		{
			return (TypeDef)this.weakRefTypeDef.Target;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000AE020 File Offset: 0x000AC220
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			TypeDef td = this.TryGetTypeDef();
			if (td != null)
			{
				return dnImgMgr.GetImageReference(td);
			}
			return DsImages.ClassPublic;
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000AE044 File Offset: 0x000AC244
		public DerivedTypeNodeImpl(ITreeNodeGroup treeNodeGroup, TypeDef type)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.weakRefTypeDef = new WeakReference(type);
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000AE060 File Offset: 0x000AC260
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = (this.createChildren = DerivedTypesFinder.QuickCheck(this.TryGetTypeDef()));
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x000AE08C File Offset: 0x000AC28C
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			if (!this.createChildren)
			{
				yield break;
			}
			if (this.derivedTypesFinder != null)
			{
				this.derivedTypesFinder.Cancel();
				this.derivedTypesFinder = null;
			}
			TypeDef td = this.TryGetTypeDef();
			if (td != null)
			{
				this.derivedTypesFinder = new DerivedTypesFinder(this, td);
			}
			yield break;
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000AE09C File Offset: 0x000AC29C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			TypeDef td = this.TryGetTypeDef();
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				if (td == null)
				{
					output.Write(BoxedTextColor.Error, "???");
				}
				else
				{
					base.WriteMemberRef(output, decompiler, td);
				}
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			if (td == null)
			{
				output.Write(BoxedTextColor.Error, "???");
				return;
			}
			default(NodeFormatter).Write(output, decompiler, td, base.GetShowToken(options));
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000AE110 File Offset: 0x000AC310
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(this);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			TypeDef type = this.TypeDef;
			if (type.IsNested && !base.Context.Decompiler.ShowMember(type))
			{
				return FilterType.Hide;
			}
			return FilterType.Visible;
		}

		// Token: 0x0400103E RID: 4158
		private readonly WeakReference weakRefTypeDef;

		// Token: 0x0400103F RID: 4159
		private bool createChildren;

		// Token: 0x04001040 RID: 4160
		private DerivedTypesFinder derivedTypesFinder;
	}
}
