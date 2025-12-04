using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000564 RID: 1380
	internal sealed class SerializedImageListStreamerResourceElementNodeImpl : SerializedImageListStreamerResourceElementNode
	{
		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x000B412E File Offset: 0x000B232E
		public override Guid Guid
		{
			get
			{
				return new Guid("20DFF130-CD6B-4D8A-A629-E82ED9B15D5A");
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000B413A File Offset: 0x000B233A
		public override ImageListOptions ImageListOptions
		{
			get
			{
				return new ImageListOptions(this.imageListOptions)
				{
					Name = base.Name
				};
			}
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000B4153 File Offset: 0x000B2353
		protected override ImageReference GetIcon()
		{
			return DsImages.Image;
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000B415A File Offset: 0x000B235A
		public SerializedImageListStreamerResourceElementNodeImpl(ITreeNodeGroup treeNodeGroup, ResourceElement resourceElement, byte[] imageData) : base(treeNodeGroup, resourceElement)
		{
			this.InitializeImageData(imageData);
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000B416B File Offset: 0x000B236B
		private void InitializeImageData(byte[] imageData)
		{
			this.imageListOptions = SerializedImageListStreamerUtilities.ReadImageData(imageData);
			this.imageData = imageData;
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000B4180 File Offset: 0x000B2380
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				for (int i = 0; i < this.imageListOptions.ImageSources.Count; i++)
				{
					if (i > 0)
					{
						output.Write(" ", BoxedTextColor.Text);
					}
					ImageSource imageSource = this.imageListOptions.ImageSources[i];
					documentViewerOutput.AddUIElement(() => new Image
					{
						Source = imageSource
					});
				}
			}
			base.WriteShort(output, decompiler, showOffset);
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000B41FE File Offset: 0x000B23FE
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			byte[] id = this.imageData;
			yield return new ResourceData(base.ResourceElement.Name, (CancellationToken token) => new MemoryStream(id));
			yield break;
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000B4210 File Offset: 0x000B2410
		public override string CheckCanUpdateData(ResourceElement newResElem)
		{
			string res = base.CheckCanUpdateData(newResElem);
			if (!string.IsNullOrEmpty(res))
			{
				return res;
			}
			return SerializedImageListStreamerUtilities.CheckCanUpdateData(this.GetModule(), newResElem);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000B423C File Offset: 0x000B243C
		public override void UpdateData(ResourceElement newResElem)
		{
			base.UpdateData(newResElem);
			BinaryResourceData binData = (BinaryResourceData)newResElem.ResourceData;
			byte[] imageData;
			SerializedImageListStreamerUtilities.GetImageData(this.GetModule(), binData.TypeName, binData.Data, out imageData);
			this.InitializeImageData(imageData);
		}

		// Token: 0x040010FA RID: 4346
		private ImageListOptions imageListOptions;

		// Token: 0x040010FB RID: 4347
		private byte[] imageData;
	}
}
