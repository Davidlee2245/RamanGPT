using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000378 RID: 888
	internal sealed class HexToolTipServiceQuickInfoSource : HexQuickInfoSource
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x00077329 File Offset: 0x00075529
		public HexToolTipServiceQuickInfoSource(HexToolTipService hexToolTipService)
		{
			if (hexToolTipService == null)
			{
				throw new ArgumentNullException("hexToolTipService");
			}
			this.hexToolTipService = hexToolTipService;
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x00077348 File Offset: 0x00075548
		public override void AugmentQuickInfoSession(HexQuickInfoSession session, IList<object> quickInfoContent, out HexBufferSpanSelection applicableToSpan)
		{
			applicableToSpan = default(HexBufferSpanSelection);
			this.RemoveToolTipInfo();
			this.toolTipInfoCollection = this.hexToolTipService.GetToolTipInfo(session.TriggerPoint.BufferPosition);
			if (this.toolTipInfoCollection == null)
			{
				return;
			}
			applicableToSpan = new HexBufferSpanSelection(this.toolTipInfoCollection.BufferSpan, HexSpanSelectionFlags.Selection);
			this.hexToolTipService.SetActiveToolTip(this.toolTipInfoCollection);
			session.Dismissed += this.Session_Dismissed;
			foreach (HexToolTipInfo info in this.toolTipInfoCollection)
			{
				if (info.ToolTip != null)
				{
					quickInfoContent.Add(info.ToolTip);
				}
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x00077414 File Offset: 0x00075614
		private void RemoveToolTipInfo()
		{
			if (this.toolTipInfoCollection != null)
			{
				this.hexToolTipService.RemoveActiveToolTip(this.toolTipInfoCollection);
				this.toolTipInfoCollection = null;
			}
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x00077436 File Offset: 0x00075636
		private void Session_Dismissed(object sender, EventArgs e)
		{
			((HexQuickInfoSession)sender).Dismissed -= this.Session_Dismissed;
			this.RemoveToolTipInfo();
		}

		// Token: 0x04000B19 RID: 2841
		private readonly HexToolTipService hexToolTipService;

		// Token: 0x04000B1A RID: 2842
		private HexToolTipInfoCollection toolTipInfoCollection;
	}
}
