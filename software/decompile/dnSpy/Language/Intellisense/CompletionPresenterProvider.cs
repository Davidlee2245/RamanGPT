using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D4 RID: 724
	[Export(typeof(IIntellisensePresenterProvider))]
	[Name("Default Completion Presenter")]
	[ContentType("any")]
	internal sealed class CompletionPresenterProvider : IIntellisensePresenterProvider
	{
		// Token: 0x06001912 RID: 6418 RVA: 0x000632A9 File Offset: 0x000614A9
		[ImportingConstructor]
		private CompletionPresenterProvider(Lazy<ICompletionTextElementProviderService> completionTextElementProviderService, [ImportMany] IEnumerable<Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>> completionUIElementProviders)
		{
			this.completionTextElementProviderService = completionTextElementProviderService;
			this.completionUIElementProviders = Orderer.Order<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>(completionUIElementProviders).ToArray<Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x000632CC File Offset: 0x000614CC
		public IIntellisensePresenter TryCreateIntellisensePresenter(IIntellisenseSession session)
		{
			ICompletionSession completionSession = session as ICompletionSession;
			if (completionSession == null)
			{
				return null;
			}
			return new CompletionPresenter(completionSession, this.completionTextElementProviderService.Value.Create(), this.completionUIElementProviders);
		}

		// Token: 0x0400096E RID: 2414
		private readonly Lazy<ICompletionTextElementProviderService> completionTextElementProviderService;

		// Token: 0x0400096F RID: 2415
		private readonly Lazy<IUIElementProvider<Completion, ICompletionSession>, IOrderableContentTypeMetadata>[] completionUIElementProviders;
	}
}
