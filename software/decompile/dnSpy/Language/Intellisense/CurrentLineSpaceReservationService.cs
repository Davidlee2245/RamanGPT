using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002DF RID: 735
	[Export(typeof(ICurrentLineSpaceReservationService))]
	internal sealed class CurrentLineSpaceReservationService : ICurrentLineSpaceReservationService
	{
		// Token: 0x06001956 RID: 6486 RVA: 0x00064374 File Offset: 0x00062574
		public void SessionCreated(IIntellisenseSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			if (!CurrentLineSpaceReservationAgent.IsSupportedSession(session))
			{
				return;
			}
			IWpfTextView wpfTextView = session.TextView as IWpfTextView;
			if (wpfTextView == null)
			{
				return;
			}
			session.TextView.Properties.GetOrCreateSingletonProperty<CurrentLineSpaceReservationAgent>(typeof(CurrentLineSpaceReservationAgent), () => new CurrentLineSpaceReservationAgent(wpfTextView)).SessionCreated(session);
		}
	}
}
