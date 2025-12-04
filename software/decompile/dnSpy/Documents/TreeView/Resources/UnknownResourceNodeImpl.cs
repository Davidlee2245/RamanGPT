using System;
using System.Threading;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000567 RID: 1383
	internal sealed class UnknownResourceNodeImpl : UnknownResourceNode, IDecompileSelf
	{
		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x000B4444 File Offset: 0x000B2644
		public override Guid Guid
		{
			get
			{
				return new Guid("69EA14DC-0C68-4956-8100-956CD29C4B79");
			}
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x000B4450 File Offset: 0x000B2650
		public UnknownResourceNodeImpl(ITreeNodeGroup treeNodeGroup, Resource resource) : base(treeNodeGroup, resource)
		{
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x000B445C File Offset: 0x000B265C
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			base.WriteShort(output, decompiler, showOffset);
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				documentViewerOutput.AddButton(dnSpy_Resources.SaveResourceButton, delegate
				{
					base.Save();
				});
				documentViewerOutput.WriteLine();
				documentViewerOutput.WriteLine();
			}
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000B44A0 File Offset: 0x000B26A0
		public override string ToString(CancellationToken token, bool canDecompile)
		{
			EmbeddedResource er = base.Resource as EmbeddedResource;
			if (er != null)
			{
				return ResourceUtilities.TryGetString(er.CreateReader().AsStream());
			}
			return null;
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000B44D4 File Offset: 0x000B26D4
		public bool Decompile(IDecompileNodeContext context)
		{
			EmbeddedResource er = base.Resource as EmbeddedResource;
			return er != null && ResourceUtilities.Decompile(context, er.CreateReader().AsStream(), er.Name);
		}
	}
}
