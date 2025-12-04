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
	// Token: 0x020002EF RID: 751
	[Export(typeof(IQuickInfoBroker))]
	internal sealed class QuickInfoBroker : IQuickInfoBroker
	{
		// Token: 0x060019DB RID: 6619 RVA: 0x00065929 File Offset: 0x00063B29
		[ImportingConstructor]
		private QuickInfoBroker(Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService, Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService, [ImportMany] IEnumerable<Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>> quickInfoSourceProviders)
		{
			this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			this.quickInfoSourceProviders = Orderer.Order<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>(quickInfoSourceProviders).ToArray<Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00065950 File Offset: 0x00063B50
		public IQuickInfoSession TriggerQuickInfo(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			SnapshotPoint pos = textView.Caret.Position.BufferPosition;
			ITrackingPoint triggerPoint = pos.Snapshot.CreateTrackingPoint(pos.Position, PointTrackingMode.Negative, TrackingFidelityMode.Forward);
			return this.TriggerQuickInfo(textView, triggerPoint, false);
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000659A0 File Offset: 0x00063BA0
		public IQuickInfoSession TriggerQuickInfo(ITextView textView, ITrackingPoint triggerPoint, bool trackMouse)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (triggerPoint == null)
			{
				throw new ArgumentNullException("triggerPoint");
			}
			IQuickInfoSession session = this.CreateQuickInfoSession(textView, triggerPoint, trackMouse);
			session.Start();
			if (!session.IsDismissed)
			{
				return session;
			}
			return null;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000659E4 File Offset: 0x00063BE4
		public IQuickInfoSession CreateQuickInfoSession(ITextView textView, ITrackingPoint triggerPoint, bool trackMouse)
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
			QuickInfoSession session = new QuickInfoSession(textView, triggerPoint, trackMouse, this.intellisensePresenterFactoryService.Value, this.quickInfoSourceProviders);
			stackForTextView.PushSession(session);
			return session;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00065A3F File Offset: 0x00063C3F
		public bool IsQuickInfoActive(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return this.GetSessions(textView).Count != 0;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x00065A5E File Offset: 0x00063C5E
		public ReadOnlyCollection<IQuickInfoSession> GetSessions(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ReadOnlyCollection<IQuickInfoSession>(this.intellisenseSessionStackMapService.Value.GetStackForTextView(textView).Sessions.OfType<IQuickInfoSession>().ToArray<IQuickInfoSession>());
		}

		// Token: 0x040009AA RID: 2474
		private readonly Lazy<IIntellisenseSessionStackMapService> intellisenseSessionStackMapService;

		// Token: 0x040009AB RID: 2475
		private readonly Lazy<IIntellisensePresenterFactoryService> intellisensePresenterFactoryService;

		// Token: 0x040009AC RID: 2476
		private readonly Lazy<IQuickInfoSourceProvider, IOrderableContentTypeMetadata>[] quickInfoSourceProviders;
	}
}
