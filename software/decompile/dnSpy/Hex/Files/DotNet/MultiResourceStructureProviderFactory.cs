using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DD RID: 989
	[Export(typeof(StructureProviderFactory))]
	[Name("DotNetMultiResource")]
	internal sealed class MultiResourceStructureProviderFactory : StructureProviderFactory
	{
		// Token: 0x060021C3 RID: 8643 RVA: 0x00088D75 File Offset: 0x00086F75
		public override StructureProvider Create(HexBufferFile file)
		{
			return new MultiResourceStructureProvider(file);
		}
	}
}
