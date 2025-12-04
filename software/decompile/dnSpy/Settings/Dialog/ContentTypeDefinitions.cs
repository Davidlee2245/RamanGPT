using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000200 RID: 512
	internal static class ContentTypeDefinitions
	{
		// Token: 0x0400074B RID: 1867
		[Export]
		[Name("TreeViewNodeAppSettings")]
		[BaseDefinition("TreeViewNode")]
		private static readonly ContentTypeDefinition TreeViewNodeAppSettings;
	}
}
