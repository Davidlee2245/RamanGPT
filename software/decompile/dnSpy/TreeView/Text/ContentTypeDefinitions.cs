using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.TreeView.Text
{
	// Token: 0x0200000F RID: 15
	internal static class ContentTypeDefinitions
	{
		// Token: 0x0400001A RID: 26
		[Export]
		[Name("TreeViewNode")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition TreeViewNode;
	}
}
