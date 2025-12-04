using System;
using dnlib.DotNet;
using dnlib.DotNet.Resources;
using dnlib.IO;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView.Resources
{
	// Token: 0x0200055D RID: 1373
	[ExportResourceNodeProvider(Order = 1000.0)]
	internal sealed class ImageResourceNodeProvider : IResourceNodeProvider
	{
		// Token: 0x06002BF0 RID: 11248 RVA: 0x000B3924 File Offset: 0x000B1B24
		public DocumentTreeNodeData Create(ModuleDef module, Resource resource, ITreeNodeGroup treeNodeGroup)
		{
			EmbeddedResource er = resource as EmbeddedResource;
			if (er == null)
			{
				return null;
			}
			DataReader reader = er.CreateReader();
			if (!ImageResourceNodeProvider.CouldBeImage(er.Name, ref reader))
			{
				return null;
			}
			return new ImageResourceNodeImpl(treeNodeGroup, er);
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000B3964 File Offset: 0x000B1B64
		public DocumentTreeNodeData Create(ModuleDef module, ResourceElement resourceElement, ITreeNodeGroup treeNodeGroup)
		{
			if (resourceElement.ResourceData.Code != ResourceTypeCode.ByteArray && resourceElement.ResourceData.Code != ResourceTypeCode.Stream)
			{
				return null;
			}
			DataReader reader = ByteArrayDataReaderFactory.CreateReader((byte[])((BuiltInResourceData)resourceElement.ResourceData).Data);
			if (!ImageResourceNodeProvider.CouldBeImage(resourceElement.Name, ref reader))
			{
				return null;
			}
			return new ImageResourceElementNodeImpl(treeNodeGroup, resourceElement);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000B39C4 File Offset: 0x000B1BC4
		private static bool CouldBeImage(string name, ref DataReader reader)
		{
			return ImageResourceNodeProvider.CouldBeImage(name) || ImageResourceNodeProvider.CouldBeImage(ref reader);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000B39D8 File Offset: 0x000B1BD8
		private static bool CouldBeImage(string name)
		{
			foreach (string ext in ImageResourceNodeProvider.fileExtensions)
			{
				if (name.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000B3A0C File Offset: 0x000B1C0C
		private static bool CouldBeImage(ref DataReader reader)
		{
			reader.Position = 0U;
			if (reader.Length < 22U)
			{
				return false;
			}
			uint d = reader.ReadUInt32();
			if ((ushort)d == 19778)
			{
				reader.Position -= 2U;
				uint size = reader.ReadUInt32();
				if (size > reader.Length)
				{
					return false;
				}
				reader.Position += 4U;
				return reader.ReadUInt32() < size;
			}
			else
			{
				if (d == 944130375U)
				{
					return (d = (uint)reader.ReadUInt16()) == 24889U || d == 24887U;
				}
				if (d == 1196314761U)
				{
					return reader.ReadUInt32() == 169478669U;
				}
				if (d != 65536U && d != 131072U)
				{
					return false;
				}
				if (reader.ReadUInt16() <= 0)
				{
					return false;
				}
				reader.Position += 8U;
				uint size2 = reader.ReadUInt32();
				uint num = reader.ReadUInt32();
				uint end = num + size2;
				return num <= end && end <= reader.Length;
			}
		}

		// Token: 0x040010F2 RID: 4338
		private static readonly string[] fileExtensions = new string[]
		{
			".png",
			".gif",
			".bmp",
			".dib",
			".jpg",
			".jpeg",
			".jpe",
			".jif",
			".jfif",
			".jfi",
			".ico",
			".cur"
		};
	}
}
