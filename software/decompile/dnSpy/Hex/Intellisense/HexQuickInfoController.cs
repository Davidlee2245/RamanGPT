using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200036A RID: 874
	internal sealed class HexQuickInfoController : HexIntellisenseController
	{
		// Token: 0x06001E2A RID: 7722 RVA: 0x00075FC0 File Offset: 0x000741C0
		public HexQuickInfoController(HexQuickInfoBroker quickInfoBroker, HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			if (quickInfoBroker == null)
			{
				throw new ArgumentNullException("quickInfoBroker");
			}
			this.quickInfoBroker = quickInfoBroker;
			hexView.MouseHover += this.HexView_MouseHover;
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x00076014 File Offset: 0x00074214
		private void HexView_MouseHover(object sender, HexMouseHoverEventArgs e)
		{
			HexLinePositionInfo posInfo = e.Line.GetLinePositionInfo(e.TextPosition);
			HexCellPosition triggerPoint;
			if (posInfo.IsAsciiCell && posInfo.Cell.HasData)
			{
				triggerPoint = new HexCellPosition(HexColumnType.Ascii, posInfo.Cell.BufferStart, posInfo.CellPosition);
			}
			else if (posInfo.IsValueCell && posInfo.Cell.HasData)
			{
				triggerPoint = new HexCellPosition(HexColumnType.Values, this.hexView.BufferLines.GetValueBufferSpan(posInfo.Cell, posInfo.CellPosition).Start, posInfo.CellPosition);
			}
			else
			{
				if (!posInfo.IsValueCellSeparator || !posInfo.Cell.HasData)
				{
					return;
				}
				triggerPoint = new HexCellPosition(HexColumnType.Values, this.hexView.BufferLines.GetValueBufferSpan(posInfo.Cell, posInfo.Cell.CellSpan.Length - 1).Start, posInfo.Cell.CellSpan.Length - 1);
			}
			ReadOnlyCollection<HexQuickInfoSession> sessions = this.quickInfoBroker.GetSessions(this.hexView);
			foreach (HexQuickInfoSession session in sessions)
			{
				if (this.Intersects(session.ApplicableToSpan, triggerPoint))
				{
					return;
				}
				if (session.HasInteractiveContent)
				{
					foreach (object obj in session.QuickInfoContent)
					{
						IHexInteractiveQuickInfoContent io = obj as IHexInteractiveQuickInfoContent;
						if (io != null && (io.KeepQuickInfoOpen || io.IsMouseOverAggregated))
						{
							return;
						}
					}
				}
			}
			foreach (HexQuickInfoSession hexQuickInfoSession in sessions)
			{
				hexQuickInfoSession.Dismiss();
			}
			this.quickInfoBroker.TriggerQuickInfo(this.hexView, triggerPoint, true);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x00076238 File Offset: 0x00074438
		private bool Intersects(HexBufferSpanSelection span, HexCellPosition point)
		{
			return !span.IsDefault && point.BufferPosition.Buffer == span.BufferSpan.Buffer && span.BufferSpan.IntersectsWith(new HexSpan(point.BufferPosition, 0UL));
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x00076294 File Offset: 0x00074494
		public override void Detach(HexView hexView)
		{
			hexView.MouseHover -= this.HexView_MouseHover;
		}

		// Token: 0x04000AF6 RID: 2806
		private readonly HexQuickInfoBroker quickInfoBroker;

		// Token: 0x04000AF7 RID: 2807
		private readonly HexView hexView;
	}
}
