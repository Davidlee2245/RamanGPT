using System;
using System.Windows;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x02000300 RID: 768
	internal sealed class SpaceReservationQuickInfoPresenter : QuickInfoPresenterBase, IPopupIntellisensePresenter, IIntellisensePresenter
	{
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x000684C7 File Offset: 0x000666C7
		UIElement IPopupIntellisensePresenter.SurfaceElement
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000684CF File Offset: 0x000666CF
		PopupStyles IPopupIntellisensePresenter.PopupStyles
		{
			get
			{
				return PopupStyles.PositionClosest;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000684D6 File Offset: 0x000666D6
		string IPopupIntellisensePresenter.SpaceReservationManagerName
		{
			get
			{
				return "quickinfo";
			}
		}

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06001A98 RID: 6808 RVA: 0x000684DD File Offset: 0x000666DD
		// (remove) Token: 0x06001A99 RID: 6809 RVA: 0x000684DF File Offset: 0x000666DF
		event EventHandler IPopupIntellisensePresenter.SurfaceElementChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06001A9A RID: 6810 RVA: 0x000684E1 File Offset: 0x000666E1
		// (remove) Token: 0x06001A9B RID: 6811 RVA: 0x000684E3 File Offset: 0x000666E3
		event EventHandler<ValueChangedEventArgs<PopupStyles>> IPopupIntellisensePresenter.PopupStylesChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06001A9C RID: 6812 RVA: 0x000684E8 File Offset: 0x000666E8
		// (remove) Token: 0x06001A9D RID: 6813 RVA: 0x00068520 File Offset: 0x00066720
		public event EventHandler PresentationSpanChanged;

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x00068555 File Offset: 0x00066755
		// (set) Token: 0x06001A9F RID: 6815 RVA: 0x00068562 File Offset: 0x00066762
		public double Opacity
		{
			get
			{
				return this.control.Opacity;
			}
			set
			{
				this.control.Opacity = value;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x00068570 File Offset: 0x00066770
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x00068578 File Offset: 0x00066778
		public ITrackingSpan PresentationSpan
		{
			get
			{
				return this.presentationSpan;
			}
			private set
			{
				if (!TrackingSpanHelpers.IsSameTrackingSpan(this.presentationSpan, value))
				{
					this.presentationSpan = value;
					EventHandler presentationSpanChanged = this.PresentationSpanChanged;
					if (presentationSpanChanged == null)
					{
						return;
					}
					presentationSpanChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000685A5 File Offset: 0x000667A5
		public SpaceReservationQuickInfoPresenter(IQuickInfoSession session) : base(session)
		{
			this.PresentationSpan = session.ApplicableToSpan;
			session.ApplicableToSpanChanged += this.Session_ApplicableToSpanChanged;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000685CC File Offset: 0x000667CC
		private void Session_ApplicableToSpanChanged(object sender, EventArgs e)
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			this.PresentationSpan = this.session.ApplicableToSpan;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000685ED File Offset: 0x000667ED
		protected override void OnSessionDismissed()
		{
			this.session.ApplicableToSpanChanged -= this.Session_ApplicableToSpanChanged;
		}

		// Token: 0x04000A04 RID: 2564
		private ITrackingSpan presentationSpan;
	}
}
