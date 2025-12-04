using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Search
{
	// Token: 0x0200021E RID: 542
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04000780 RID: 1920
		[Export]
		[Name("Search")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition Search;
	}
}
