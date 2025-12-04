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
	// Token: 0x02000559 RID: 1369
	internal sealed class EventReferenceNodeImpl : EventReferenceNode
	{
		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000B34AF File Offset: 0x000B16AF
		public override Guid Guid
		{
			get
			{
				return new Guid("FD9A67C7-1391-4F6A-86D9-A46352063C66");
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000B34BB File Offset: 0x000B16BB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.EventRef.FullName);
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000B34D3 File Offset: 0x000B16D3
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BDB RID: 11227 RVA: 0x000B34DC File Offset: 0x000B16DC
		private bool TryResolveDef([NotNullWhen(true)] out EventDef @event, [NotNullWhen(true)] out MethodDef method)
		{
			@event = null;
			method = base.EventRef.ResolveMethodDef();
			if (method == null)
			{
				return false;
			}
			IList<EventDef> events = method.DeclaringType.Events;
			for (int i = 0; i < events.Count; i++)
			{
				EventDef ed = events[i];
				if (ed.AddMethod == method || ed.RemoveMethod == method || ed.InvokeMethod == method)
				{
					@event = ed;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000B354C File Offset: 0x000B174C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			ImageReference? imageReference = this.imageReference;
			if (imageReference == null)
			{
				EventDef @event;
				MethodDef methodDef;
				if (this.TryResolveDef(out @event, out methodDef))
				{
					this.imageReference = new ImageReference?(dnImgMgr.GetImageReference(@event));
				}
				else
				{
					this.imageReference = new ImageReference?(DsImages.EventPublic);
				}
			}
			return this.imageReference.Value;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000B35A4 File Offset: 0x000B17A4
		public EventReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, IMethod method) : base(method)
		{
			this.TreeNodeGroup = treeNodeGroup;
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000B35B4 File Offset: 0x000B17B4
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				EventDef @event;
				MethodDef methodDef;
				IMemberRef member;
				if (!this.TryResolveDef(out @event, out methodDef))
				{
					IMemberRef memberRef = base.EventRef;
					member = memberRef;
				}
				else
				{
					IMemberRef memberRef = @event;
					member = memberRef;
				}
				base.WriteMemberRef(output, decompiler, member);
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, base.EventRef.DeclaringType.Scope);
				return;
			}
			default(NodeFormatter).WriteMethod(output, decompiler, base.EventRef, base.GetShowToken(options));
		}

		// Token: 0x040010EF RID: 4335
		private ImageReference? imageReference;
	}
}
