using System;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200055A RID: 1370
	internal sealed class FieldReferenceNodeImpl : FieldReferenceNode
	{
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000B3623 File Offset: 0x000B1823
		public override Guid Guid
		{
			get
			{
				return new Guid("BF9CB347-9B00-4EEC-8602-9C0331352C6E");
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x000B362F File Offset: 0x000B182F
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.FieldRef.FullName);
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x000B3647 File Offset: 0x000B1847
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000B3650 File Offset: 0x000B1850
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			ImageReference? imageReference = this.imageReference;
			if (imageReference == null)
			{
				FieldDef fd = base.FieldRef.ResolveFieldDef();
				if (fd != null)
				{
					this.imageReference = new ImageReference?(dnImgMgr.GetImageReference(fd));
				}
				else
				{
					this.imageReference = new ImageReference?(DsImages.FieldPublic);
				}
			}
			return this.imageReference.Value;
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000B36AB File Offset: 0x000B18AB
		public FieldReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, MemberRef field) : base(field)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000B36BC File Offset: 0x000B18BC
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				IMemberRef memberRef = base.FieldRef.ResolveFieldDef();
				base.WriteMemberRef(output, decompiler, memberRef ?? base.FieldRef);
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, base.FieldRef.DeclaringType.Scope);
				return;
			}
			default(NodeFormatter).WriteField(output, decompiler, base.FieldRef, base.GetShowToken(options));
		}

		// Token: 0x040010F1 RID: 4337
		private ImageReference? imageReference;
	}
}
