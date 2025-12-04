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
	// Token: 0x020002CF RID: 719
	[Export(typeof(ICompletionBroker))]
	internal sealed class CompletionBroker : ICompletionBroker
	{
		// Token: 0x0600188E RID: 6286 RVA: 0x000615E7 File Offset: 0x0005F7E7
		[ImportingConstructor]
		private CompletionBroker(Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService, Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService, Lazy<ICurrentLineSpaceReservationService> currentLineSpaceReservationService, [ImportMany] IEnumerable<Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata>> completionSourceProviders)
		{
			this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			this.currentLineSpaceReservationService = currentLineSpaceReservationService;
			this.completionSourceProviders = Orderer.Order<ICompletionSourceProvider, IOrderableContentTypeMetadata>(completionSourceProviders).ToArray<Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00061618 File Offset: 0x0005F818
		public ICompletionSession TriggerCompletion(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			ITrackingPoint triggerPoint = textView.TextSnapshot.CreateTrackingPoint(textView.Caret.Position.BufferPosition.Position, PointTrackingMode.Negative, TrackingFidelityMode.Forward);
			return this.TriggerCompletion(textView, triggerPoint, true);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00061668 File Offset: 0x0005F868
		public ICompletionSession TriggerCompletion(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			ICompletionSession session = this.CreateCompletionSession(textView, triggerPoint, trackCaret);
			session.Start();
			if (!session.IsDismissed)
			{
				return session;
			}
			return null;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x000616AC File Offset: 0x0005F8AC
		public ICompletionSession CreateCompletionSession(ITextView textView, ITrackingPoint triggerPoint, bool trackCaret)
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
			CompletionSession session = new CompletionSession(textView, triggerPoint, trackCaret, this.intellisensePresenterFactoryService.Value, this.completionSourceProviders);
			this.currentLineSpaceReservationService.Value.SessionCreated(session);
			stackForTextView.PushSession(session);
			return session;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00061718 File Offset: 0x0005F918
		public void DismissAllSessions(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			foreach (ICompletionSession completionSession in this.GetSessions(textView))
			{
				completionSession.Dismiss();
			}
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00061774 File Offset: 0x0005F974
		public bool IsCompletionActive(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return this.GetSessions(textView).Count != 0;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00061793 File Offset: 0x0005F993
		public ReadOnlyCollection<ICompletionSession> GetSessions(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ReadOnlyCollection<ICompletionSession>(this.intellisenseSessionStackMapService.Value.GetStackForTextView(textView).Sessions.OfType<ICompletionSession>().ToArray<ICompletionSession>());
		}

		// Token: 0x0400094E RID: 2382
		private readonly Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService;

		// Token: 0x0400094F RID: 2383
		private readonly Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService;

		// Token: 0x04000950 RID: 2384
		private readonly Lazy<ICurrentLineSpaceReservationService> currentLineSpaceReservationService;

		// Token: 0x04000951 RID: 2385
		private readonly Lazy<ICompletionSourceProvider, IOrderableContentTypeMetadata>[] completionSourceProviders;
	}
}
