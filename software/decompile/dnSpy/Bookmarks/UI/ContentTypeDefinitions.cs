using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Bookmarks.UI
{
	// Token: 0x020006DA RID: 1754
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04001493 RID: 5267
		[Export]
		[Name("BookmarksWindow")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition BookmarksWindow;

		// Token: 0x04001494 RID: 5268
		[Export]
		[Name("BookmarksWindowName")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition BookmarksWindowName;

		// Token: 0x04001495 RID: 5269
		[Export]
		[Name("BookmarksWindowLabels")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition BookmarksWindowLabels;
	}
}
