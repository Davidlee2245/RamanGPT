using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense.DnSpy
{
	// Token: 0x0200037F RID: 895
	internal sealed class QuickInfoCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06001EAA RID: 7850 RVA: 0x000778AD File Offset: 0x00075AAD
		public QuickInfoCommandTargetFilter(HexQuickInfoBroker quickInfoBroker, HexView hexView)
		{
			if (quickInfoBroker == null)
			{
				throw new ArgumentNullException("quickInfoBroker");
			}
			this.quickInfoBroker = quickInfoBroker;
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000778E1 File Offset: 0x00075AE1
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (group == CommandConstants.HexEditorGroup && cmdId == 54)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000778F8 File Offset: 0x00075AF8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x00077912 File Offset: 0x00075B12
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.HexEditorGroup && cmdId == 54)
			{
				this.TriggerQuickInfo();
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x00077930 File Offset: 0x00075B30
		private void TriggerQuickInfo()
		{
			if (this.quickInfoSession != null)
			{
				this.quickInfoSession.Dismissed -= this.QuickInfoSession_Dismissed;
				this.quickInfoSession.Dismiss();
				this.quickInfoSession = null;
			}
			this.quickInfoSession = this.quickInfoBroker.TriggerQuickInfo(this.hexView, this.hexView.Caret.Position.Position.ActivePosition, false);
			HexQuickInfoSession hexQuickInfoSession = this.quickInfoSession;
			if (hexQuickInfoSession != null && !hexQuickInfoSession.IsDismissed)
			{
				this.quickInfoSession.Dismissed += this.QuickInfoSession_Dismissed;
				return;
			}
			this.quickInfoSession = null;
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000779DC File Offset: 0x00075BDC
		private void QuickInfoSession_Dismissed(object sender, EventArgs e)
		{
			HexQuickInfoSession hexQuickInfoSession = (HexQuickInfoSession)sender;
			hexQuickInfoSession.Dismissed -= this.QuickInfoSession_Dismissed;
			if (hexQuickInfoSession == this.quickInfoSession)
			{
				this.quickInfoSession = null;
			}
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00077A05 File Offset: 0x00075C05
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00077A07 File Offset: 0x00075C07
		public void Dispose()
		{
		}

		// Token: 0x04000B25 RID: 2853
		private readonly HexQuickInfoBroker quickInfoBroker;

		// Token: 0x04000B26 RID: 2854
		private readonly HexView hexView;

		// Token: 0x04000B27 RID: 2855
		private HexQuickInfoSession quickInfoSession;
	}
}
