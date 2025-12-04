using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000369 RID: 873
	[Export(typeof(HexQuickInfoBroker))]
	internal sealed class HexQuickInfoBrokerImpl : HexQuickInfoBroker
	{
		// Token: 0x06001E24 RID: 7716 RVA: 0x00075E60 File Offset: 0x00074060
		[ImportingConstructor]
		private HexQuickInfoBrokerImpl(Lazy<HexIntellisenseSessionStackMapService> intellisenseSessionStackMapService, Lazy<HexIntellisensePresenterFactoryService> intellisensePresenterFactoryService, [ImportMany] IEnumerable<Lazy<HexQuickInfoSourceProvider, IOrderable>> quickInfoSourceProviders)
		{
			this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;
			this.intellisensePresenterFactoryService = intellisensePresenterFactoryService;
			this.quickInfoSourceProviders = Orderer.Order<HexQuickInfoSourceProvider, IOrderable>(quickInfoSourceProviders).ToArray<Lazy<HexQuickInfoSourceProvider, IOrderable>>();
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x00075E88 File Offset: 0x00074088
		public override HexQuickInfoSession TriggerQuickInfo(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			HexCellPosition triggerPoint = hexView.Caret.Position.Position.ActivePosition;
			return this.TriggerQuickInfo(hexView, triggerPoint, false);
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x00075EC8 File Offset: 0x000740C8
		public override HexQuickInfoSession TriggerQuickInfo(HexView hexView, HexCellPosition triggerPoint, bool trackMouse)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (triggerPoint.IsDefault)
			{
				throw new ArgumentException();
			}
			HexQuickInfoSession session = this.CreateQuickInfoSession(hexView, triggerPoint, trackMouse);
			session.Start();
			if (!session.IsDismissed)
			{
				return session;
			}
			return null;
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x00075F10 File Offset: 0x00074110
		public override HexQuickInfoSession CreateQuickInfoSession(HexView hexView, HexCellPosition triggerPoint, bool trackMouse)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (triggerPoint.IsDefault)
			{
				throw new ArgumentException();
			}
			HexIntellisenseSessionStack stackForHexView = this.intellisenseSessionStackMapService.Value.GetStackForHexView(hexView);
			HexQuickInfoSessionImpl session = new HexQuickInfoSessionImpl(hexView, triggerPoint, trackMouse, this.intellisensePresenterFactoryService.Value, this.quickInfoSourceProviders);
			stackForHexView.PushSession(session);
			return session;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x00075F6C File Offset: 0x0007416C
		public override bool IsQuickInfoActive(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return this.GetSessions(hexView).Count != 0;
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x00075F8B File Offset: 0x0007418B
		public override ReadOnlyCollection<HexQuickInfoSession> GetSessions(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return new ReadOnlyCollection<HexQuickInfoSession>(this.intellisenseSessionStackMapService.Value.GetStackForHexView(hexView).Sessions.OfType<HexQuickInfoSession>().ToArray<HexQuickInfoSession>());
		}

		// Token: 0x04000AF3 RID: 2803
		private readonly Lazy<HexIntellisenseSessionStackMapService> intellisenseSessionStackMapService;

		// Token: 0x04000AF4 RID: 2804
		private readonly Lazy<HexIntellisensePresenterFactoryService> intellisensePresenterFactoryService;

		// Token: 0x04000AF5 RID: 2805
		private readonly Lazy<HexQuickInfoSourceProvider, IOrderable>[] quickInfoSourceProviders;
	}
}
