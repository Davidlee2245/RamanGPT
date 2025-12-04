using System;
using System.Windows;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Adornments;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000371 RID: 881
	internal sealed class HexSpaceReservationQuickInfoPresenter : HexQuickInfoPresenterBase, IHexPopupIntellisensePresenter, IHexIntellisensePresenter
	{
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x00076EE4 File Offset: 0x000750E4
		UIElement IHexPopupIntellisensePresenter.SurfaceElement
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x00076EEC File Offset: 0x000750EC
		PopupStyles IHexPopupIntellisensePresenter.PopupStyles
		{
			get
			{
				return PopupStyles.PositionClosest;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00076EF3 File Offset: 0x000750F3
		string IHexPopupIntellisensePresenter.SpaceReservationManagerName
		{
			get
			{
				return "QuickInfoSpaceReservationManagerName";
			}
		}

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x06001E6B RID: 7787 RVA: 0x00076EFA File Offset: 0x000750FA
		// (remove) Token: 0x06001E6C RID: 7788 RVA: 0x00076EFC File Offset: 0x000750FC
		event EventHandler IHexPopupIntellisensePresenter.SurfaceElementChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x06001E6D RID: 7789 RVA: 0x00076EFE File Offset: 0x000750FE
		// (remove) Token: 0x06001E6E RID: 7790 RVA: 0x00076F00 File Offset: 0x00075100
		event EventHandler<ValueChangedEventArgs<PopupStyles>> IHexPopupIntellisensePresenter.PopupStylesChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x06001E6F RID: 7791 RVA: 0x00076F04 File Offset: 0x00075104
		// (remove) Token: 0x06001E70 RID: 7792 RVA: 0x00076F3C File Offset: 0x0007513C
		public event EventHandler PresentationSpanChanged;

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001E71 RID: 7793 RVA: 0x00076F71 File Offset: 0x00075171
		// (set) Token: 0x06001E72 RID: 7794 RVA: 0x00076F7E File Offset: 0x0007517E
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

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x00076F8C File Offset: 0x0007518C
		public HexBufferSpanSelection PresentationSpan
		{
			get
			{
				return this.presentationSpan;
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x00076F94 File Offset: 0x00075194
		private void SetPresentationSpan(HexBufferSpanSelection newValue, HexCellPosition triggerPoint)
		{
			newValue = new HexBufferSpanSelection(newValue.BufferSpan, HexSpanSelectionFlags.Cell | ((triggerPoint.Column == HexColumnType.Values) ? HexSpanSelectionFlags.Values : HexSpanSelectionFlags.Ascii));
			if (!this.presentationSpan.Equals(newValue))
			{
				this.presentationSpan = newValue;
				EventHandler presentationSpanChanged = this.PresentationSpanChanged;
				if (presentationSpanChanged == null)
				{
					return;
				}
				presentationSpanChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00076FEB File Offset: 0x000751EB
		public HexSpaceReservationQuickInfoPresenter(HexQuickInfoSession session) : base(session)
		{
			this.SetPresentationSpan(session.ApplicableToSpan, session.TriggerPoint);
			session.ApplicableToSpanChanged += this.Session_ApplicableToSpanChanged;
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x00077018 File Offset: 0x00075218
		private void Session_ApplicableToSpanChanged(object sender, EventArgs e)
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			this.SetPresentationSpan(this.session.ApplicableToSpan, this.session.TriggerPoint);
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x00077044 File Offset: 0x00075244
		protected override void OnSessionDismissed()
		{
			this.session.ApplicableToSpanChanged -= this.Session_ApplicableToSpanChanged;
		}

		// Token: 0x04000B10 RID: 2832
		private HexBufferSpanSelection presentationSpan;
	}
}
