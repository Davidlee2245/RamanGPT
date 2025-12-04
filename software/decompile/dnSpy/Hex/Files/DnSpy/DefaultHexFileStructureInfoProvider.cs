using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.ToolTips;
using dnSpy.Contracts.Images;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000400 RID: 1024
	internal sealed class DefaultHexFileStructureInfoProvider : HexFileStructureInfoProvider
	{
		// Token: 0x06002264 RID: 8804 RVA: 0x0008CE0C File Offset: 0x0008B00C
		public DefaultHexFileStructureInfoProvider(ToolTipCreatorFactory toolTipCreatorFactory, Lazy<HexFileImageReferenceProvider>[] hexFileImageReferenceProviders)
		{
			if (toolTipCreatorFactory == null)
			{
				throw new ArgumentNullException("toolTipCreatorFactory");
			}
			this.toolTipCreatorFactory = toolTipCreatorFactory;
			if (hexFileImageReferenceProviders == null)
			{
				throw new ArgumentNullException("hexFileImageReferenceProviders");
			}
			this.hexFileImageReferenceProviders = hexFileImageReferenceProviders;
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x0008CE40 File Offset: 0x0008B040
		public override object GetToolTip(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator toolTipContentCreator = toolTipCreator.ToolTipContentCreator;
			toolTipContentCreator.Image = this.GetImage(structure, position);
			toolTipContentCreator.Writer.WriteFieldAndValue(structure, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0008CE78 File Offset: 0x0008B078
		private ImageReference GetImage(ComplexData structure, HexPosition position)
		{
			Lazy<HexFileImageReferenceProvider>[] array = this.hexFileImageReferenceProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ImageReference? imgRef = array[i].Value.GetImage(structure, position);
				if (imgRef != null)
				{
					return imgRef.Value;
				}
			}
			return DsImages.FieldPublic;
		}

		// Token: 0x04000D5E RID: 3422
		private readonly ToolTipCreatorFactory toolTipCreatorFactory;

		// Token: 0x04000D5F RID: 3423
		private readonly Lazy<HexFileImageReferenceProvider>[] hexFileImageReferenceProviders;
	}
}
