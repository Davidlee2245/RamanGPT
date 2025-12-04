using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F5 RID: 757
	[Export(typeof(IIntellisensePresenterProvider))]
	[Name("Default Quick Info Presenter")]
	[ContentType("any")]
	internal sealed class QuickInfoPresenterProvider : IIntellisensePresenterProvider
	{
		// Token: 0x06001A02 RID: 6658 RVA: 0x00066324 File Offset: 0x00064524
		public IIntellisensePresenter TryCreateIntellisensePresenter(IIntellisenseSession session)
		{
			IQuickInfoSession quickInfoSession = session as IQuickInfoSession;
			if (quickInfoSession == null)
			{
				return null;
			}
			if (quickInfoSession.TrackMouse)
			{
				return new QuickInfoPresenter(quickInfoSession);
			}
			return new SpaceReservationQuickInfoPresenter(quickInfoSession);
		}
	}
}
