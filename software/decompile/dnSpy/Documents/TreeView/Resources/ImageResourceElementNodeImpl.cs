using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x0200055F RID: 1375
	internal sealed class ImageResourceElementNodeImpl : ImageResourceElementNode
	{
		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002BFE RID: 11262 RVA: 0x000B3C53 File Offset: 0x000B1E53
		public override Guid Guid
		{
			get
			{
				return new Guid("17E968F8-3C66-4028-804A-1DDA6BC8AD60");
			}
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000B3C5F File Offset: 0x000B1E5F
		protected override ImageReference GetIcon()
		{
			return DsImages.Image;
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000B3C66 File Offset: 0x000B1E66
		public ImageResourceElementNodeImpl(ITreeNodeGroup treeNodeGroup, ResourceElement resourceElement) : base(treeNodeGroup, resourceElement)
		{
			this.InitializeImageData();
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000B3C76 File Offset: 0x000B1E76
		private void InitializeImageData()
		{
			this.imageData = (byte[])((BuiltInResourceData)base.ResourceElement.ResourceData).Data;
			this.imageSource = ImageResourceUtilities.CreateImageSource(this.imageData);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x000B3CAC File Offset: 0x000B1EAC
		public override void WriteShort(IDecompilerOutput output, IDecompiler decompiler, bool showOffset)
		{
			IDocumentViewerOutput documentViewerOutput = output as IDocumentViewerOutput;
			if (documentViewerOutput != null)
			{
				decompiler.WriteCommentBegin(output, true);
				output.WriteOffsetComment(this, showOffset);
				documentViewerOutput.AddUIElement(() => new Image
				{
					Source = this.imageSource
				});
				output.Write(" = ", BoxedTextColor.Comment);
				output.Write(NameUtilities.CleanName(base.Name) + "‎", this, DecompilerReferenceFlags.Definition | DecompilerReferenceFlags.Local, BoxedTextColor.Comment);
				decompiler.WriteCommentEnd(output, true);
				output.WriteLine();
				return;
			}
			base.WriteShort(output, decompiler, showOffset);
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000B3D2F File Offset: 0x000B1F2F
		protected override IEnumerable<ResourceData> GetDeserializedData()
		{
			byte[] id = this.imageData;
			yield return new ResourceData(base.ResourceElement.Name, (CancellationToken token) => new MemoryStream(id));
			yield break;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000B3D40 File Offset: 0x000B1F40
		public override string CheckCanUpdateData(ResourceElement newResElem)
		{
			string res = base.CheckCanUpdateData(newResElem);
			if (!string.IsNullOrEmpty(res))
			{
				return res;
			}
			try
			{
				ImageResourceUtilities.CreateImageSource((byte[])((BuiltInResourceData)newResElem.ResourceData).Data);
			}
			catch
			{
				return dnSpy_Resources.NewDataIsNotAnImage;
			}
			return null;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000B3D9C File Offset: 0x000B1F9C
		public override void UpdateData(ResourceElement newResElem)
		{
			base.UpdateData(newResElem);
			this.InitializeImageData();
		}

		// Token: 0x040010F5 RID: 4341
		private ImageSource imageSource;

		// Token: 0x040010F6 RID: 4342
		private byte[] imageData;
	}
}
