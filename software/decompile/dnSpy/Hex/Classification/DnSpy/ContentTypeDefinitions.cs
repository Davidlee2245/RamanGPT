using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Classification.DnSpy
{
	// Token: 0x020004F3 RID: 1267
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04000FCC RID: 4044
		[Export]
		[Name("HexToolTip")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition HexToolTipContentTypeDefinition;

		// Token: 0x04000FCD RID: 4045
		[Export]
		[Name("DefaultHexToolTip")]
		[BaseDefinition("HexToolTip")]
		private static readonly ContentTypeDefinition DefaultHexToolTipContentTypeDefinition;
	}
}
