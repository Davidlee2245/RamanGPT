using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200036F RID: 879
	[Export(typeof(HexIntellisensePresenterProvider))]
	[Name("Default Quick Info Presenter")]
	internal sealed class HexQuickInfoPresenterProvider : HexIntellisensePresenterProvider
	{
		// Token: 0x06001E49 RID: 7753 RVA: 0x0007692C File Offset: 0x00074B2C
		public override HexIntellisensePresenter TryCreateIntellisensePresenter(HexIntellisenseSession session)
		{
			HexQuickInfoSession quickInfoSession = session as HexQuickInfoSession;
			if (quickInfoSession == null)
			{
				return null;
			}
			if (quickInfoSession.TrackMouse)
			{
				return new HexQuickInfoPresenter(quickInfoSession);
			}
			return new HexSpaceReservationQuickInfoPresenter(quickInfoSession);
		}
	}
}
