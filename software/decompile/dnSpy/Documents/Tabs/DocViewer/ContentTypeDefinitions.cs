using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000608 RID: 1544
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04001225 RID: 4645
		[Export]
		[Name("DecompilerTabContentToolTip")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition DecompilerTabContentToolTip;
	}
}
