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
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x02000566 RID: 1382
	internal sealed class SerializedImageResourceElementNodeImpl : SerializedImageResourceElementNode
	{
		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002C28 RID: 11304 RVA: 0x000B42C6 File Offset: 0x000B24C6
		public ImageSource ImageSource
		{
			get
			{
				return this.imageSource;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000B42CE File Offset: 0x000B24CE
		public override Guid Guid
		{
			get
			{
				return new Guid("51AA3974-BD7A-4035-9D23-C2225776D965");
			}
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000B42DA File Offset: 0x000B24DA
		protected override ImageReference GetIcon()
		{
			return DsImages.Image;
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000B42E1 File Offset: 0x000B24E1
		public SerializedImageResourceElementNodeImpl(ITreeNodeGroup treeNodeGroup, ResourceElement resourceElement, byte[] imageData) : base(treeNodeGroup, resourceElement)
		{
			this.InitializeImageData(imageData);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000B42F2 File Offset: 0x000B24F2
		private void InitializeImageData(byte[] imageData)
		{
			this.imageData = imageData;
			this.imageSource = ImageResourceUtilities.CreateImageSource(imageData);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000B4308 File Offset: 0x000B2508
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				documentViewerOutput.AddUIElement(() => new Image
				{
					Source = this.ImageSource
				});
			}
			base.WriteShort(output, decompiler, showOffset);
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x000B433A File Offset: 0x000B253A
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			byte[] id = this.imageData;
			yield return new ResourceData(base.ResourceElement.Name, (CancellationToken token) => new MemoryStream(id));
			yield break;
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000B434A File Offset: 0x000B254A
		public override ResourceElement GetAsRawImage()
		{
			return new ResourceElement
			{
				Name = base.ResourceElement.Name,
				ResourceData = new BuiltInResourceData(ResourceTypeCode.ByteArray, this.imageData)
			};
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000B4378 File Offset: 0x000B2578
		public override string CheckCanUpdateData(ResourceElement newResElem)
		{
			string res = base.CheckCanUpdateData(newResElem);
			if (!string.IsNullOrEmpty(res))
			{
				return res;
			}
			BinaryResourceData binData = (BinaryResourceData)newResElem.ResourceData;
			byte[] imageData;
			if (!SerializedImageUtilities.GetImageData(this.GetModule(), binData.TypeName, binData.Data, out imageData))
			{
				return dnSpy_Resources.NewDataIsNotAnImage;
			}
			try
			{
				ImageResourceUtilities.CreateImageSource(imageData);
			}
			catch
			{
				return dnSpy_Resources.NewDataIsNotAnImage;
			}
			return string.Empty;
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x000B43F0 File Offset: 0x000B25F0
		public override void UpdateData(ResourceElement newResElem)
		{
			base.UpdateData(newResElem);
			BinaryResourceData binData = (BinaryResourceData)newResElem.ResourceData;
			byte[] imageData;
			SerializedImageUtilities.GetImageData(this.GetModule(), binData.TypeName, binData.Data, out imageData);
			this.InitializeImageData(imageData);
		}

		// Token: 0x040010FC RID: 4348
		private ImageSource imageSource;

		// Token: 0x040010FD RID: 4349
		private byte[] imageData;
	}
}
