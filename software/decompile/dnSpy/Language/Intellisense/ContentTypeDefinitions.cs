using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002DD RID: 733
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04000991 RID: 2449
		[Export]
		[Name("CompletionItemText")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition CompletionItemText;

		// Token: 0x04000992 RID: 2450
		[Export]
		[Name("CompletionDisplayText")]
		[BaseDefinition("CompletionItemText")]
		private static readonly ContentTypeDefinition CompletionDisplayText;

		// Token: 0x04000993 RID: 2451
		[Export]
		[Name("CompletionSuffix")]
		[BaseDefinition("CompletionItemText")]
		private static readonly ContentTypeDefinition CompletionSuffix;

		// Token: 0x04000994 RID: 2452
		[Export]
		[Name("CompletionToolTip")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition CompletionToolTip;
	}
}
