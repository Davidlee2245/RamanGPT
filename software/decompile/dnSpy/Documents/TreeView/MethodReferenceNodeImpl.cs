using System;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000557 RID: 1367
	internal sealed class MethodReferenceNodeImpl : MethodReferenceNode
	{
		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x000B323F File Offset: 0x000B143F
		public override Guid Guid
		{
			get
			{
				return new Guid("859E5B0F-BAD7-46EB-91EB-304E73F1D7D2");
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x000B324B File Offset: 0x000B144B
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.MethodRef.FullName);
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x000B3263 File Offset: 0x000B1463
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BCE RID: 11214 RVA: 0x000B326C File Offset: 0x000B146C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			ImageReference? imageReference = this.imageReference;
			if (imageReference == null)
			{
				MethodDef md = base.MethodRef.ResolveMethodDef();
				if (md != null)
				{
					this.imageReference = new ImageReference?(dnImgMgr.GetImageReference(md));
				}
				else
				{
					this.imageReference = new ImageReference?(DsImages.MethodPublic);
				}
			}
			return this.imageReference.Value;
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000B32C7 File Offset: 0x000B14C7
		public MethodReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, IMethod method) : base(method)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000B32D8 File Offset: 0x000B14D8
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				IMethod method = base.MethodRef.ResolveMethodDef();
				base.WriteMemberRef(output, decompiler, method ?? base.MethodRef);
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, base.MethodRef.DeclaringType.Scope);
				return;
			}
			default(NodeFormatter).WriteMethod(output, decompiler, base.MethodRef, base.GetShowToken(options));
		}

		// Token: 0x040010EB RID: 4331
		private ImageReference? imageReference;
	}
}
