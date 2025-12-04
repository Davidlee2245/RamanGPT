using System;
using System.Windows;
using dnSpy.Contracts.Language.Intellisense.Classification;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E5 RID: 741
	internal interface ICompletionTextElementProvider : IDisposable
	{
		// Token: 0x0600197D RID: 6525
		FrameworkElement Create(CompletionSet completionSet, Completion completion, CompletionClassifierKind kind, bool colorize);
	}
}
