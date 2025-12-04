using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x0200055E RID: 1374
	internal sealed class ImageResourceNodeImpl : ImageResourceNode
	{
		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000B3B80 File Offset: 0x000B1D80
		public override Guid Guid
		{
			get
			{
				return new Guid("E98B5242-9BB4-4895-B228-225612CBB73E");
			}
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000B3B8C File Offset: 0x000B1D8C
		protected override ImageReference GetIcon()
		{
			return DsImages.Image;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000B3B94 File Offset: 0x000B1D94
		public ImageResourceNodeImpl(ITreeNodeGroup treeNodeGroup, EmbeddedResource resource) : base(treeNodeGroup, resource)
		{
			this.imageData = resource.CreateReader().ToArray();
			this.imageSource = ImageResourceUtilities.CreateImageSource(this.imageData);
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000B3BD0 File Offset: 0x000B1DD0
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				documentViewerOutput.AddUIElement(() => new Image
				{
					Source = this.imageSource
				});
			}
			base.WriteShort(output, decompiler, showOffset);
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

		// Token: 0x06002BFB RID: 11259 RVA: 0x000B3C28 File Offset: 0x000B1E28
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			byte[] id = this.imageData;
			yield return new ResourceData(base.Resource.Name, (CancellationToken token) => new MemoryStream(id));
			yield break;
		}

		// Token: 0x040010F3 RID: 4339
		private readonly ImageSource imageSource;

		// Token: 0x040010F4 RID: 4340
		private readonly byte[] imageData;
	}
}
