using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014F RID: 335
	internal sealed class SpaceReservationManager : ISpaceReservationManager
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0003262C File Offset: 0x0003082C
		public ReadOnlyCollection<ISpaceReservationAgent> Agents { get; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00032634 File Offset: 0x00030834
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x0003263C File Offset: 0x0003083C
		public bool HasAggregateFocus { get; private set; }

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000AD8 RID: 2776 RVA: 0x00032648 File Offset: 0x00030848
		// (remove) Token: 0x06000AD9 RID: 2777 RVA: 0x00032680 File Offset: 0x00030880
		public event EventHandler<SpaceReservationAgentChangedEventArgs> AgentChanged;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000ADA RID: 2778 RVA: 0x000326B8 File Offset: 0x000308B8
		// (remove) Token: 0x06000ADB RID: 2779 RVA: 0x000326F0 File Offset: 0x000308F0
		public event EventHandler GotAggregateFocus;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000ADC RID: 2780 RVA: 0x00032728 File Offset: 0x00030928
		// (remove) Token: 0x06000ADD RID: 2781 RVA: 0x00032760 File Offset: 0x00030960
		public event EventHandler LostAggregateFocus;

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00032798 File Offset: 0x00030998
		public bool IsMouseOver
		{
			get
			{
				using (List<ISpaceReservationAgent>.Enumerator enumerator = this.spaceReservationAgents.GetEnumerator())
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

		// Token: 0x06000ADF RID: 2783 RVA: 0x000327F4 File Offset: 0x000309F4
		public SpaceReservationManager(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.spaceReservationAgents = new List<ISpaceReservationAgent>();
			this.Agents = new ReadOnlyCollection<ISpaceReservationAgent>(this.spaceReservationAgents);
			wpfTextView.Closed += this.WpfTextView_Closed;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0003284C File Offset: 0x00030A4C
		public void AddAgent(ISpaceReservationAgent agent)
		{
			if (this.wpfTextView.IsClosed)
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
			agent.GotFocus += this.SpaceReservationAgent_GotFocus;
			agent.LostFocus += this.SpaceReservationAgent_LostFocus;
			EventHandler<SpaceReservationAgentChangedEventArgs> agentChanged = this.AgentChanged;
			if (agentChanged != null)
			{
				agentChanged(this, new SpaceReservationAgentChangedEventArgs(null, agent));
			}
			this.UpdateAggregateFocus();
			this.wpfTextView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x000328E8 File Offset: 0x00030AE8
		public bool RemoveAgent(ISpaceReservationAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("agent");
			}
			if (!this.spaceReservationAgents.Remove(agent))
			{
				return false;
			}
			agent.GotFocus -= this.SpaceReservationAgent_GotFocus;
			agent.LostFocus -= this.SpaceReservationAgent_LostFocus;
			agent.Hide();
			EventHandler<SpaceReservationAgentChangedEventArgs> agentChanged = this.AgentChanged;
			if (agentChanged != null)
			{
				agentChanged(this, new SpaceReservationAgentChangedEventArgs(agent, null));
			}
			this.UpdateAggregateFocus();
			this.wpfTextView.QueueSpaceReservationStackRefresh();
			return true;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00032968 File Offset: 0x00030B68
		public ISpaceReservationAgent CreatePopupAgent(ITrackingSpan visualSpan, PopupStyles style, UIElement content)
		{
			if (this.wpfTextView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (visualSpan == null)
			{
				throw new ArgumentNullException("visualSpan");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			return new PopupSpaceReservationAgent(this, this.wpfTextView, visualSpan, style, content);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x000329C8 File Offset: 0x00030BC8
		public void UpdatePopupAgent(ISpaceReservationAgent agent, ITrackingSpan visualSpan, PopupStyles styles)
		{
			if (this.wpfTextView.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (agent == null)
			{
				throw new ArgumentNullException("agent");
			}
			if (visualSpan == null)
			{
				throw new ArgumentNullException("visualSpan");
			}
			if ((styles & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("styles");
			}
			if (!this.spaceReservationAgents.Contains(agent))
			{
				throw new ArgumentOutOfRangeException("agent");
			}
			PopupSpaceReservationAgent popupSpaceReservationAgent = agent as PopupSpaceReservationAgent;
			if (popupSpaceReservationAgent == null)
			{
				throw new ArgumentException();
			}
			popupSpaceReservationAgent.Update(visualSpan, styles);
			this.UpdateAggregateFocus();
			this.wpfTextView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00032A57 File Offset: 0x00030C57
		private void SpaceReservationAgent_GotFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00032A5F File Offset: 0x00030C5F
		private void SpaceReservationAgent_LostFocus(object sender, EventArgs e)
		{
			this.UpdateAggregateFocus();
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00032A68 File Offset: 0x00030C68
		private void UpdateAggregateFocus()
		{
			bool newValue = this.CalculateAggregateFocus();
			if (newValue != this.HasAggregateFocus)
			{
				this.HasAggregateFocus = newValue;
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

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00032ABC File Offset: 0x00030CBC
		private bool CalculateAggregateFocus()
		{
			using (List<ISpaceReservationAgent>.Enumerator enumerator = this.spaceReservationAgents.GetEnumerator())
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

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00032B18 File Offset: 0x00030D18
		internal void PositionAndDisplay(GeometryGroup reservedSpace)
		{
			if (this.spaceReservationAgents.Count == 0)
			{
				return;
			}
			bool isVisible = this.wpfTextView.VisualElement.IsVisible;
			for (int i = this.spaceReservationAgents.Count - 1; i >= 0; i--)
			{
				ISpaceReservationAgent agent = this.spaceReservationAgents[i];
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

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00032BA0 File Offset: 0x00030DA0
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			while (this.spaceReservationAgents.Count > 0)
			{
				this.RemoveAgent(this.spaceReservationAgents[this.spaceReservationAgents.Count - 1]);
			}
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
		}

		// Token: 0x040003B4 RID: 948
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040003B5 RID: 949
		private readonly List<ISpaceReservationAgent> spaceReservationAgents;
	}
}
