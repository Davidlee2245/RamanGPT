using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F3 RID: 755
	internal abstract class QuickInfoPresenterBase : IIntellisensePresenter, IIntellisenseCommandTarget, INotifyPropertyChanged
	{
		// Token: 0x14000071 RID: 113
		// (add) Token: 0x060019F7 RID: 6647 RVA: 0x000661F9 File Offset: 0x000643F9
		// (remove) Token: 0x060019F8 RID: 6648 RVA: 0x000661FB File Offset: 0x000643FB
		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000661FD File Offset: 0x000643FD
		public IIntellisenseSession Session
		{
			get
			{
				return this.session;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x00066205 File Offset: 0x00064405
		public IList<object> QuickInfoContent
		{
			get
			{
				return this.session.QuickInfoContent;
			}
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x00066214 File Offset: 0x00064414
		protected QuickInfoPresenterBase(IQuickInfoSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			this.session = session;
			this.control = new QuickInfoPresenterControl
			{
				DataContext = this
			};
			session.Dismissed += this.Session_Dismissed;
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00066264 File Offset: 0x00064464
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

		// Token: 0x060019FD RID: 6653 RVA: 0x000662B7 File Offset: 0x000644B7
		private void Session_Dismissed(object sender, EventArgs e)
		{
			this.session.Dismissed -= this.Session_Dismissed;
			this.OnSessionDismissed();
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x000662D6 File Offset: 0x000644D6
		protected virtual void OnSessionDismissed()
		{
		}

		// Token: 0x040009B3 RID: 2483
		protected readonly IQuickInfoSession session;

		// Token: 0x040009B4 RID: 2484
		protected readonly QuickInfoPresenterControl control;
	}
}
