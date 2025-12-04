using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F7 RID: 759
	[Export(typeof(ISignatureHelpBroker))]
	internal sealed class SignatureHelpBroker : ISignatureHelpBroker
	{
		// Token: 0x06001A25 RID: 6693 RVA: 0x0006697C File Offset: 0x00064B7C
		[ImportingConstructor]
		private SignatureHelpBroker(Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService, Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService, Lazy<ICurrentLineSpaceReservationService> currentLineSpaceReservationService, [ImportMany] IEnumerable<Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>> signatureHelpSourceProviders)
		{
			this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			this.currentLineSpaceReservationService = currentLineSpaceReservationService;
			this.signatureHelpSourceProviders = Orderer.Order<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>(signatureHelpSourceProviders).ToArray<Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x000669AC File Offset: 0x00064BAC
		public ISignatureHelpSession TriggerSignatureHelp(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			ITrackingPoint triggerPoint = textView.TextSnapshot.CreateTrackingPoint(textView.Caret.Position.BufferPosition.Position, PointTrackingMode.Negative, TrackingFidelityMode.Forward);
			return this.TriggerSignatureHelp(textView, triggerPoint, true);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000669FC File Offset: 0x00064BFC
		public ISignatureHelpSession TriggerSignatureHelp(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			ISignatureHelpSession session = this.CreateSignatureHelpSession(textView, triggerPoint, trackCaret);
			session.Start();
			if (!session.IsDismissed)
			{
				return session;
			}
			return null;
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x00066A40 File Offset: 0x00064C40
		public ISignatureHelpSession CreateSignatureHelpSession(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			IIntellisenseSessionStack stackForTextView = this.intellisenseSessionStackMapService.Value.GetStackForTextView(textView);
			SignatureHelpSession session = new SignatureHelpSession(textView, triggerPoint, trackCaret, this.intellisensePresenterFactoryService.Value, this.signatureHelpSourceProviders);
			this.currentLineSpaceReservationService.Value.SessionCreated(session);
			stackForTextView.PushSession(session);
			return session;
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x00066AAC File Offset: 0x00064CAC
		public void DismissAllSessions(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			foreach (ISignatureHelpSession signatureHelpSession in this.GetSessions(textView))
			{
				signatureHelpSession.Dismiss();
			}
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x00066B08 File Offset: 0x00064D08
		public bool IsSignatureHelpActive(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return this.GetSessions(textView).Count != 0;
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x00066B27 File Offset: 0x00064D27
		public ReadOnlyCollection<ISignatureHelpSession> GetSessions(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ReadOnlyCollection<ISignatureHelpSession>(this.intellisenseSessionStackMapService.Value.GetStackForTextView(textView).Sessions.OfType<ISignatureHelpSession>().ToArray<ISignatureHelpSession>());
		}

		// Token: 0x040009C7 RID: 2503
		private readonly Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService;

		// Token: 0x040009C8 RID: 2504
		private readonly Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService;

		// Token: 0x040009C9 RID: 2505
		private readonly Lazy<ICurrentLineSpaceReservationService> currentLineSpaceReservationService;

		// Token: 0x040009CA RID: 2506
		private readonly Lazy<ISignatureHelpSourceProvider, IOrderableContentTypeMetadata>[] signatureHelpSourceProviders;
	}
}
