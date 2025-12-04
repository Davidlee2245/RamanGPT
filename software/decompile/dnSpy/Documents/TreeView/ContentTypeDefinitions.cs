using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000518 RID: 1304
	internal static class ContentTypeDefinitions
	{
		// Token: 0x0400103C RID: 4156
		[Export]
		[Name("TreeViewNodeAssemblyExplorer")]
		[BaseDefinition("TreeViewNode")]
		private static readonly ContentTypeDefinition TreeViewNodeAssemblyExplorer;
	}
}
