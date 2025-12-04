using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Adornments;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044A RID: 1098
	internal sealed class HexSpaceReservationManagerImpl : HexSpaceReservationManager
	{
		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x0009BCFA File Offset: 0x00099EFA
		public override ReadOnlyCollection<HexSpaceReservationAgent> Agents { get; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x0009BD02 File Offset: 0x00099F02
		public override bool HasAggregateFocus
		{
			get
			{
				return this.hasAggregateFocus;
			}
		}

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x060024FA RID: 9466 RVA: 0x0009BD0C File Offset: 0x00099F0C
		// (remove) Token: 0x060024FB RID: 9467 RVA: 0x0009BD44 File Offset: 0x00099F44
		public override event EventHandler<HexSpaceReservationAgentChangedEventArgs> AgentChanged;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x060024FC RID: 9468 RVA: 0x0009BD7C File Offset: 0x00099F7C
		// (remove) Token: 0x060024FD RID: 9469 RVA: 0x0009BDB4 File Offset: 0x00099FB4
		public override event EventHandler GotAggregateFocus;

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060024FE RID: 9470 RVA: 0x0009BDEC File Offset: 0x00099FEC
		// (remove) Token: 0x060024FF RID: 9471 RVA: 0x0009BE24 File Offset: 0x0009A024
		public override event EventHandler LostAggregateFocus;

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x0009BE5C File Offset: 0x0009A05C
		public override bool IsMouseOver
		{
			get
			{
				using (List<HexSpaceReservationAgent>.Enumerator enumerator = this.spaceReservationAgents.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsMouseOver)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x0009BEB8 File Offset: 0x0009A0B8
		public HexSpaceReservationManagerImpl(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.spaceReservationAgents = new List<HexSpaceReservationAgent>();
			this.Agents = new ReadOnlyCollection<HexSpaceReservationAgent>(this.spaceReservationAgents);
			wpfHexView.Closed += this.WpfHexView_Closed;
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x0009BF10 File Offset: 0x0009A110
		public override void AddAgent(HexSpaceReservationAgent agent)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (agent == null)
			{
				throw new ArgumentNullException("agent");
			}
			if (this.spaceReservationAgents.Contains(agent))
			{
				throw new InvalidOperationException();
			}
			this.spaceReservationAgents.Add(agent);
			agent.GotFocus += this.HexSpaceReservationAgent_GotFocus;
			agent.LostFocus += this.HexSpaceReservationAgent_LostFocus;
			EventHandler<HexSpaceReservationAgentChangedEventArgs> agentChanged = this.AgentChanged;
			if (agentChanged != null)
			{
				agentChanged(this, new HexSpaceReservationAgentChangedEventArgs(null, agent));
			}
			this.UpdateAggregateFocus();
			this.wpfHexView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x0009BFAC File Offset: 0x0009A1AC
		public override bool RemoveAgent(HexSpaceReservationAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("agent");
			}
			if (!this.spaceReservationAgents.Remove(agent))
			{
				return false;
			}
			agent.GotFocus -= this.HexSpaceReservationAgent_GotFocus;
			agent.LostFocus -= this.HexSpaceReservationAgent_LostFocus;
			agent.Hide();
			EventHandler<HexSpaceReservationAgentChangedEventArgs> agentChanged = this.AgentChanged;
			if (agentChanged != null)
			{
				agentChanged(this, new HexSpaceReservationAgentChangedEventArgs(agent, null));
			}
			this.UpdateAggregateFocus();
			this.wpfHexView.QueueSpaceReservationStackRefresh();
			return true;
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x0009C02C File Offset: 0x0009A22C
		public override HexSpaceReservationAgent CreatePopupAgent(HexLineSpan lineSpan, PopupStyles style, UIElement content)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (lineSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			return new HexPopupSpaceReservationAgent(this, this.wpfHexView, lineSpan, style, content);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x0009C08C File Offset: 0x0009A28C
		public override void UpdatePopupAgent(HexSpaceReservationAgent agent, HexLineSpan lineSpan, PopupStyles styles)
		{
			if (this.wpfHexView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (agent == null)
			{
				throw new ArgumentNullException("agent");
			}
			if (lineSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if ((styles & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("styles");
			}
			if (!this.spaceReservationAgents.Contains(agent))
			{
				throw new ArgumentOutOfRangeException("agent");
			}
			HexPopupSpaceReservationAgent hexPopupSpaceReservationAgent = agent as HexPopupSpaceReservationAgent;
			if (hexPopupSpaceReservationAgent == null)
			{
				throw new ArgumentException();
			}
			hexPopupSpaceReservationAgent.Update(lineSpan, styles);
			this.UpdateAggregateFocus();
			this.wpfHexView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x0009C11C File Offset: 0x0009A31C
		private void HexSpaceReservationAgent_GotFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x0009C124 File Offset: 0x0009A324
		private void HexSpaceReservationAgent_LostFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x0009C12C File Offset: 0x0009A32C
		private void UpdateAggregateFocus()
		{
			bool newValue = this.CalculateAggregateFocus();
			if (newValue != this.HasAggregateFocus)
			{
				this.hasAggregateFocus = newValue;
				if (newValue)
				{
					EventHandler gotAggregateFocus = this.GotAggregateFocus;
					if (gotAggregateFocus == null)
					{
						return;
					}
					gotAggregateFocus(this, EventArgs.Empty);
					return;
				}
				else
				{
					EventHandler lostAggregateFocus = this.LostAggregateFocus;
					if (lostAggregateFocus == null)
					{
						return;
					}
					lostAggregateFocus(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x0009C180 File Offset: 0x0009A380
		private bool CalculateAggregateFocus()
		{
			using (List<HexSpaceReservationAgent>.Enumerator enumerator = this.spaceReservationAgents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasFocus)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x0009C1DC File Offset: 0x0009A3DC
		internal void PositionAndDisplay(GeometryGroup reservedSpace)
		{
			if (this.spaceReservationAgents.Count == 0)
			{
				return;
			}
			bool isVisible = this.wpfHexView.VisualElement.IsVisible;
			for (int i = this.spaceReservationAgents.Count - 1; i >= 0; i--)
			{
				HexSpaceReservationAgent agent = this.spaceReservationAgents[i];
				Geometry geometry = isVisible ? agent.PositionAndDisplay(reservedSpace) : null;
				if (geometry == null)
				{
					this.RemoveAgent(agent);
				}
				else if (!geometry.IsEmpty())
				{
					reservedSpace.Children.Add(geometry);
				}
			}
			this.UpdateAggregateFocus();
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x0009C264 File Offset: 0x0009A464
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			while (this.spaceReservationAgents.Count > 0)
			{
				this.RemoveAgent(this.spaceReservationAgents[this.spaceReservationAgents.Count - 1]);
			}
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
		}

		// Token: 0x04000E59 RID: 3673
		private bool hasAggregateFocus;

		// Token: 0x04000E5D RID: 3677
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E5E RID: 3678
		private readonly List<HexSpaceReservationAgent> spaceReservationAgents;
	}
}
