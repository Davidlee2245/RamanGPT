using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020000FA RID: 250
	public sealed class EventRoute
	{
		// Token: 0x06000C32 RID: 3122 RVA: 0x000A13A1 File Offset: 0x0009F9A1
		public EventRoute(RoutedEvent routedEvent)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			this._routedEvent = routedEvent;
			this._routeItemList = new FrugalStructList<RouteItem>(16);
			this._sourceItemList = new FrugalStructList<SourceItem>(16);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000A13D8 File Offset: 0x0009F9D8
		public void Add(object target, Delegate handler, bool handledEventsToo)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			RouteItem value = new RouteItem(target, new RoutedEventHandlerInfo(handler, handledEventsToo));
			this._routeItemList.Add(value);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000A141D File Offset: 0x0009FA1D
		internal void InvokeHandlers(object source, RoutedEventArgs args)
		{
			this.InvokeHandlersImpl(source, args, false);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000A1428 File Offset: 0x0009FA28
		internal void ReInvokeHandlers(object source, RoutedEventArgs args)
		{
			this.InvokeHandlersImpl(source, args, true);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000A1434 File Offset: 0x0009FA34
		private void InvokeHandlersImpl(object source, RoutedEventArgs args, bool reRaised)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.Source == null)
			{
				throw new ArgumentException(SR.Get("SourceNotSet"));
			}
			if (args.RoutedEvent != this._routedEvent)
			{
				throw new ArgumentException(SR.Get("Mismatched_RoutedEvent"));
			}
			if (args.RoutedEvent.RoutingStrategy == RoutingStrategy.Bubble || args.RoutedEvent.RoutingStrategy == RoutingStrategy.Direct)
			{
				int num = 0;
				for (int i = 0; i < this._routeItemList.Count; i++)
				{
					if (i >= num)
					{
						object bubbleSource = this.GetBubbleSource(i, out num);
						if (!reRaised)
						{
							if (bubbleSource == null)
							{
								args.Source = source;
							}
							else
							{
								args.Source = bubbleSource;
							}
						}
					}
					if (TraceRoutedEvent.IsEnabled)
					{
						TraceRoutedEvent.Trace(TraceEventType.Start, TraceRoutedEvent.InvokeHandlers, this._routeItemList[i].Target, args, args.Handled);
					}
					this._routeItemList[i].InvokeHandler(args);
					if (TraceRoutedEvent.IsEnabled)
					{
						TraceRoutedEvent.Trace(TraceEventType.Stop, TraceRoutedEvent.InvokeHandlers, this._routeItemList[i].Target, args, args.Handled);
					}
				}
				return;
			}
			int count = this._routeItemList.Count;
			int num2;
			for (int j = this._routeItemList.Count - 1; j >= 0; j = num2)
			{
				object target = this._routeItemList[j].Target;
				num2 = j;
				while (num2 >= 0 && this._routeItemList[num2].Target == target)
				{
					num2--;
				}
				for (int k = num2 + 1; k <= j; k++)
				{
					if (k < count)
					{
						object tunnelSource = this.GetTunnelSource(k, out count);
						if (tunnelSource == null)
						{
							args.Source = source;
						}
						else
						{
							args.Source = tunnelSource;
						}
					}
					if (TraceRoutedEvent.IsEnabled)
					{
						TraceRoutedEvent.Trace(TraceEventType.Start, TraceRoutedEvent.InvokeHandlers, this._routeItemList[k].Target, args, args.Handled);
					}
					this._routeItemList[k].InvokeHandler(args);
					if (TraceRoutedEvent.IsEnabled)
					{
						TraceRoutedEvent.Trace(TraceEventType.Stop, TraceRoutedEvent.InvokeHandlers, this._routeItemList[k].Target, args, args.Handled);
					}
				}
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000A16AC File Offset: 0x0009FCAC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void PushBranchNode(object node, object source)
		{
			EventRoute.BranchNode item = default(EventRoute.BranchNode);
			item.Node = node;
			item.Source = source;
			this.BranchNodeStack.Push(item);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x000A16DD File Offset: 0x0009FCDD
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object PopBranchNode()
		{
			if (this.BranchNodeStack.Count == 0)
			{
				return null;
			}
			return this.BranchNodeStack.Pop().Node;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000A16FE File Offset: 0x0009FCFE
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object PeekBranchNode()
		{
			if (this.BranchNodeStack.Count == 0)
			{
				return null;
			}
			return this.BranchNodeStack.Peek().Node;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000A171F File Offset: 0x0009FD1F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object PeekBranchSource()
		{
			if (this.BranchNodeStack.Count == 0)
			{
				return null;
			}
			return this.BranchNodeStack.Peek().Source;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x000A1740 File Offset: 0x0009FD40
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x000A1748 File Offset: 0x0009FD48
		internal RoutedEvent RoutedEvent
		{
			get
			{
				return this._routedEvent;
			}
			set
			{
				this._routedEvent = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x000A1751 File Offset: 0x0009FD51
		private Stack<EventRoute.BranchNode> BranchNodeStack
		{
			get
			{
				if (this._branchNodeStack == null)
				{
					this._branchNodeStack = new Stack<EventRoute.BranchNode>(1);
				}
				return this._branchNodeStack;
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x000A1770 File Offset: 0x0009FD70
		internal void AddSource(object source)
		{
			int count = this._routeItemList.Count;
			this._sourceItemList.Add(new SourceItem(count, source));
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x000A179C File Offset: 0x0009FD9C
		private object GetBubbleSource(int index, out int endIndex)
		{
			if (this._sourceItemList.Count == 0)
			{
				endIndex = this._routeItemList.Count;
				return null;
			}
			if (index < this._sourceItemList[0].StartIndex)
			{
				endIndex = this._sourceItemList[0].StartIndex;
				return null;
			}
			for (int i = 0; i < this._sourceItemList.Count - 1; i++)
			{
				if (index >= this._sourceItemList[i].StartIndex && index < this._sourceItemList[i + 1].StartIndex)
				{
					endIndex = this._sourceItemList[i + 1].StartIndex;
					return this._sourceItemList[i].Source;
				}
			}
			endIndex = this._routeItemList.Count;
			return this._sourceItemList[this._sourceItemList.Count - 1].Source;
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x000A1898 File Offset: 0x0009FE98
		private object GetTunnelSource(int index, out int startIndex)
		{
			if (this._sourceItemList.Count == 0)
			{
				startIndex = 0;
				return null;
			}
			if (index < this._sourceItemList[0].StartIndex)
			{
				startIndex = 0;
				return null;
			}
			for (int i = 0; i < this._sourceItemList.Count - 1; i++)
			{
				if (index >= this._sourceItemList[i].StartIndex && index < this._sourceItemList[i + 1].StartIndex)
				{
					startIndex = this._sourceItemList[i].StartIndex;
					return this._sourceItemList[i].Source;
				}
			}
			startIndex = this._sourceItemList[this._sourceItemList.Count - 1].StartIndex;
			return this._sourceItemList[this._sourceItemList.Count - 1].Source;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000A1988 File Offset: 0x0009FF88
		internal void Clear()
		{
			this._routedEvent = null;
			this._routeItemList.Clear();
			if (this._branchNodeStack != null)
			{
				this._branchNodeStack.Clear();
			}
			this._sourceItemList.Clear();
		}

		// Token: 0x0400076D RID: 1901
		private RoutedEvent _routedEvent;

		// Token: 0x0400076E RID: 1902
		private FrugalStructList<RouteItem> _routeItemList;

		// Token: 0x0400076F RID: 1903
		private Stack<EventRoute.BranchNode> _branchNodeStack;

		// Token: 0x04000770 RID: 1904
		private FrugalStructList<SourceItem> _sourceItemList;

		// Token: 0x0200044A RID: 1098
		private struct BranchNode
		{
			// Token: 0x04001EE4 RID: 7908
			public object Node;

			// Token: 0x04001EE5 RID: 7909
			public object Source;
		}
	}
}
