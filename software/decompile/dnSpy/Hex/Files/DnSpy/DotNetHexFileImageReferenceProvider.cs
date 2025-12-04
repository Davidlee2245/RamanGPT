using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Images;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000401 RID: 1025
	[Export(typeof(HexFileImageReferenceProvider))]
	internal sealed class DotNetHexFileImageReferenceProvider : HexFileImageReferenceProvider
	{
		// Token: 0x06002267 RID: 8807 RVA: 0x0008CEC0 File Offset: 0x0008B0C0
		public override ImageReference? GetImage(ComplexData structure, HexPosition position)
		{
			MultiResourceUnicodeNameAndOffsetData nameOffset = structure as MultiResourceUnicodeNameAndOffsetData;
			if (nameOffset != null)
			{
				return this.GetImageReference(nameOffset);
			}
			return null;
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x0008CEE8 File Offset: 0x0008B0E8
		private ImageReference? GetImageReference(MultiResourceUnicodeNameAndOffsetData nameOffset)
		{
			return ImageReferenceUtils.GetImageReference(nameOffset.ResourceName.Data.String.Data.ReadValue());
		}
	}
}
