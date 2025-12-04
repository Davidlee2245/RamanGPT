using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000558 RID: 1368
	internal sealed class PropertyReferenceNodeImpl : PropertyReferenceNode
	{
		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x000B3345 File Offset: 0x000B1545
		public override Guid Guid
		{
			get
			{
				return new Guid("8A3FF9AB-F79D-477B-8F94-5606969EDAC9");
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002BD2 RID: 11218 RVA: 0x000B3351 File Offset: 0x000B1551
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.PropertyRef.FullName);
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x000B3369 File Offset: 0x000B1569
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000B3374 File Offset: 0x000B1574
		private bool TryResolveDef([NotNullWhen(true)] out PropertyDef property, [NotNullWhen(true)] out MethodDef method)
		{
			property = null;
			method = base.PropertyRef.ResolveMethodDef();
			if (method == null)
			{
				return false;
			}
			IList<PropertyDef> props = method.DeclaringType.Properties;
			for (int i = 0; i < props.Count; i++)
			{
				PropertyDef pd = props[i];
				if (pd.GetMethod == method || pd.SetMethod == method)
				{
					property = pd;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000B33D8 File Offset: 0x000B15D8
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			ImageReference? imageReference = this.imageReference;
			if (imageReference == null)
			{
				PropertyDef property;
				MethodDef methodDef;
				if (this.TryResolveDef(out property, out methodDef))
				{
					this.imageReference = new ImageReference?(dnImgMgr.GetImageReference(property));
				}
				else
				{
					this.imageReference = new ImageReference?(DsImages.Property);
				}
			}
			return this.imageReference.Value;
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000B3430 File Offset: 0x000B1630
		public PropertyReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, IMethod method) : base(method)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000B3440 File Offset: 0x000B1640
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				PropertyDef property;
				MethodDef methodDef;
				IMemberRef member;
				if (!this.TryResolveDef(out property, out methodDef))
				{
					IMemberRef memberRef = base.PropertyRef;
					member = memberRef;
				}
				else
				{
					IMemberRef memberRef = property;
					member = memberRef;
				}
				base.WriteMemberRef(output, decompiler, member);
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, base.PropertyRef.DeclaringType.Scope);
				return;
			}
			default(NodeFormatter).WriteMethod(output, decompiler, base.PropertyRef, base.GetShowToken(options));
		}

		// Token: 0x040010ED RID: 4333
		private ImageReference? imageReference;
	}
}
