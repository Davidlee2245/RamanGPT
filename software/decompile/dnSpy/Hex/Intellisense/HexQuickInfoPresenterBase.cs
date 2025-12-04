using System;
using System.Collections.Generic;
using System.ComponentModel;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200036D RID: 877
	internal abstract class HexQuickInfoPresenterBase : HexIntellisensePresenter, IIntellisenseCommandTarget, INotifyPropertyChanged
	{
		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06001E3E RID: 7742 RVA: 0x00076801 File Offset: 0x00074A01
		// (remove) Token: 0x06001E3F RID: 7743 RVA: 0x00076803 File Offset: 0x00074A03
		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x00076805 File Offset: 0x00074A05
		public override HexIntellisenseSession Session
		{
			get
			{
				return this.session;
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0007680D File Offset: 0x00074A0D
		public IList<object> QuickInfoContent
		{
			get
			{
				return this.session.QuickInfoContent;
			}
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x0007681C File Offset: 0x00074A1C
		protected HexQuickInfoPresenterBase(HexQuickInfoSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			this.session = session;
			this.control = new HexQuickInfoPresenterControl
			{
				DataContext = this
			};
			session.Dismissed += this.Session_Dismissed;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x0007686C File Offset: 0x00074A6C
		bool IIntellisenseCommandTarget.ExecuteKeyboardCommand(IntellisenseKeyboardCommand command)
		{
			switch (command)
			{
			case IntellisenseKeyboardCommand.Escape:
				this.session.Dismiss();
				return true;
			}
			return false;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000768BF File Offset: 0x00074ABF
		private void Session_Dismissed(object sender, EventArgs e)
		{
			this.session.Dismissed -= this.Session_Dismissed;
			this.OnSessionDismissed();
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000768DE File Offset: 0x00074ADE
		protected virtual void OnSessionDismissed()
		{
		}

		// Token: 0x04000AFC RID: 2812
		protected readonly HexQuickInfoSession session;

		// Token: 0x04000AFD RID: 2813
		protected readonly HexQuickInfoPresenterControl control;
	}
}
