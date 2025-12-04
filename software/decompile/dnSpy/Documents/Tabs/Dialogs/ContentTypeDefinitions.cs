using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000657 RID: 1623
	internal static class ContentTypeDefinitions
	{
		// Token: 0x040012D2 RID: 4818
		[Export]
		[Name("TabsDialog")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition TabsDialog;

		// Token: 0x040012D3 RID: 4819
		[Export]
		[Name("GacDialog")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition GacDialog;

		// Token: 0x040012D4 RID: 4820
		[Export]
		[Name("DocListDialog")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition DocListDialog;
	}
}
