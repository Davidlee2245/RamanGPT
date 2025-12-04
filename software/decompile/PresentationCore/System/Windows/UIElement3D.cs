using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020000F3 RID: 243
	public abstract class UIElement3D : Visual3D, IInputElement
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0009C9E4 File Offset: 0x0009AFE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public InputBindingCollection InputBindings
		{
			get
			{
				base.VerifyAccess();
				InputBindingCollection inputBindingCollection = UIElement3D.InputBindingCollectionField.GetValue(this);
				if (inputBindingCollection == null)
				{
					inputBindingCollection = new InputBindingCollection(this);
					UIElement3D.InputBindingCollectionField.SetValue(this, inputBindingCollection);
				}
				return inputBindingCollection;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0009CA1A File Offset: 0x0009B01A
		internal InputBindingCollection InputBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return UIElement3D.InputBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0009CA30 File Offset: 0x0009B030
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInputBindings()
		{
			InputBindingCollection value = UIElement3D.InputBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0009CA58 File Offset: 0x0009B058
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandBindingCollection CommandBindings
		{
			get
			{
				base.VerifyAccess();
				CommandBindingCollection commandBindingCollection = UIElement3D.CommandBindingCollectionField.GetValue(this);
				if (commandBindingCollection == null)
				{
					commandBindingCollection = new CommandBindingCollection();
					UIElement3D.CommandBindingCollectionField.SetValue(this, commandBindingCollection);
				}
				return commandBindingCollection;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0009CA8D File Offset: 0x0009B08D
		internal CommandBindingCollection CommandBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return UIElement3D.CommandBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0009CAA0 File Offset: 0x0009B0A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommandBindings()
		{
			CommandBindingCollection value = UIElement3D.CommandBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BuildRouteCore(EventRoute route, RoutedEventArgs args)
		{
			return false;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00090E34 File Offset: 0x0008F434
		internal void BuildRoute(EventRoute route, RoutedEventArgs args)
		{
			UIElement.BuildRouteHelper(this, route, args);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00090E3E File Offset: 0x0008F43E
		public void RaiseEvent(RoutedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			e.ClearUserInitiated();
			UIElement.RaiseEventImpl(this, e);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0009CAC8 File Offset: 0x0009B0C8
		internal void RaiseEvent(RoutedEventArgs args, bool trusted)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (trusted)
			{
				this.RaiseTrustedEvent(args);
				return;
			}
			args.ClearUserInitiated();
			UIElement.RaiseEventImpl(this, args);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00090E84 File Offset: 0x0008F484
		internal void RaiseTrustedEvent(RoutedEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.MarkAsUserInitiated();
			try
			{
				UIElement.RaiseEventImpl(this, args);
			}
			finally
			{
				args.ClearUserInitiated();
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual object AdjustEventSource(RoutedEventArgs args)
		{
			return null;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0009CAF0 File Offset: 0x0009B0F0
		public void AddHandler(RoutedEvent routedEvent, Delegate handler)
		{
			this.AddHandler(routedEvent, handler, false);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0009CAFC File Offset: 0x0009B0FC
		public void AddHandler(RoutedEvent routedEvent, Delegate handler, bool handledEventsToo)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (!routedEvent.IsLegalHandler(handler))
			{
				throw new ArgumentException(SR.Get("HandlerTypeIllegal"));
			}
			this.EnsureEventHandlersStore();
			this.EventHandlersStore.AddRoutedEventHandler(routedEvent, handler, handledEventsToo);
			this.OnAddHandler(routedEvent, handler);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnAddHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0009CB5C File Offset: 0x0009B15C
		public void RemoveHandler(RoutedEvent routedEvent, Delegate handler)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (!routedEvent.IsLegalHandler(handler))
			{
				throw new ArgumentException(SR.Get("HandlerTypeIllegal"));
			}
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				eventHandlersStore.RemoveRoutedEventHandler(routedEvent, handler);
				this.OnRemoveHandler(routedEvent, handler);
				if (eventHandlersStore.Count == 0)
				{
					UIElement3D.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnRemoveHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0009CBD7 File Offset: 0x0009B1D7
		private void EventHandlersStoreAdd(EventPrivateKey key, Delegate handler)
		{
			this.EnsureEventHandlersStore();
			this.EventHandlersStore.Add(key, handler);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0009CBEC File Offset: 0x0009B1EC
		private void EventHandlersStoreRemove(EventPrivateKey key, Delegate handler)
		{
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				eventHandlersStore.Remove(key, handler);
				if (eventHandlersStore.Count == 0)
				{
					UIElement3D.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0009CC2C File Offset: 0x0009B22C
		public void AddToEventRoute(EventRoute route, RoutedEventArgs e)
		{
			if (route == null)
			{
				throw new ArgumentNullException("route");
			}
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			for (RoutedEventHandlerInfoList routedEventHandlerInfoList = GlobalEventManager.GetDTypedClassListeners(base.DependencyObjectType, e.RoutedEvent); routedEventHandlerInfoList != null; routedEventHandlerInfoList = routedEventHandlerInfoList.Next)
			{
				for (int i = 0; i < routedEventHandlerInfoList.Handlers.Length; i++)
				{
					route.Add(this, routedEventHandlerInfoList.Handlers[i].Handler, routedEventHandlerInfoList.Handlers[i].InvokeHandledEventsToo);
				}
			}
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = eventHandlersStore[e.RoutedEvent];
				if (frugalObjectList != null)
				{
					for (int j = 0; j < frugalObjectList.Count; j++)
					{
						route.Add(this, frugalObjectList[j].Handler, frugalObjectList[j].InvokeHandledEventsToo);
					}
				}
			}
			this.AddToEventRouteCore(route, e);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddToEventRouteCore(EventRoute route, RoutedEventArgs args)
		{
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0009CD11 File Offset: 0x0009B311
		internal EventHandlersStore EventHandlersStore
		{
			[FriendAccessAllowed]
			get
			{
				if (!this.ReadFlag(CoreFlags.ExistsEventHandlersStore))
				{
					return null;
				}
				return UIElement3D.EventHandlersStoreField.GetValue(this);
			}
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0009CD2D File Offset: 0x0009B32D
		[FriendAccessAllowed]
		internal void EnsureEventHandlersStore()
		{
			if (this.EventHandlersStore == null)
			{
				UIElement3D.EventHandlersStoreField.SetValue(this, new EventHandlersStore());
				this.WriteFlag(CoreFlags.ExistsEventHandlersStore, true);
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0009112B File Offset: 0x0008F72B
		internal virtual bool InvalidateAutomationAncestorsCore(Stack<DependencyObject> branchNodeStack, out bool continuePastVisualTree)
		{
			continuePastVisualTree = false;
			return true;
		}

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x060009E9 RID: 2537 RVA: 0x0009CD53 File Offset: 0x0009B353
		// (remove) Token: 0x060009EA RID: 2538 RVA: 0x0009CD62 File Offset: 0x0009B362
		public event MouseButtonEventHandler PreviewMouseDown
		{
			add
			{
				this.AddHandler(Mouse.PreviewMouseDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.PreviewMouseDownEvent, value);
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x060009EC RID: 2540 RVA: 0x0009CD70 File Offset: 0x0009B370
		// (remove) Token: 0x060009ED RID: 2541 RVA: 0x0009CD7F File Offset: 0x0009B37F
		public event MouseButtonEventHandler MouseDown
		{
			add
			{
				this.AddHandler(Mouse.MouseDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseDownEvent, value);
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x060009EF RID: 2543 RVA: 0x0009CD8D File Offset: 0x0009B38D
		// (remove) Token: 0x060009F0 RID: 2544 RVA: 0x0009CD9C File Offset: 0x0009B39C
		public event MouseButtonEventHandler PreviewMouseUp
		{
			add
			{
				this.AddHandler(Mouse.PreviewMouseUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.PreviewMouseUpEvent, value);
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x060009F2 RID: 2546 RVA: 0x0009CDAA File Offset: 0x0009B3AA
		// (remove) Token: 0x060009F3 RID: 2547 RVA: 0x0009CDB9 File Offset: 0x0009B3B9
		public event MouseButtonEventHandler MouseUp
		{
			add
			{
				this.AddHandler(Mouse.MouseUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseUpEvent, value);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x060009F5 RID: 2549 RVA: 0x0009CDC7 File Offset: 0x0009B3C7
		// (remove) Token: 0x060009F6 RID: 2550 RVA: 0x0009CDD6 File Offset: 0x0009B3D6
		public event MouseButtonEventHandler PreviewMouseLeftButtonDown
		{
			add
			{
				this.AddHandler(UIElement.PreviewMouseLeftButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.PreviewMouseLeftButtonDownEvent, value);
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x060009F8 RID: 2552 RVA: 0x0009CDE4 File Offset: 0x0009B3E4
		// (remove) Token: 0x060009F9 RID: 2553 RVA: 0x0009CDF3 File Offset: 0x0009B3F3
		public event MouseButtonEventHandler MouseLeftButtonDown
		{
			add
			{
				this.AddHandler(UIElement.MouseLeftButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.MouseLeftButtonDownEvent, value);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x060009FB RID: 2555 RVA: 0x0009CE01 File Offset: 0x0009B401
		// (remove) Token: 0x060009FC RID: 2556 RVA: 0x0009CE10 File Offset: 0x0009B410
		public event MouseButtonEventHandler PreviewMouseLeftButtonUp
		{
			add
			{
				this.AddHandler(UIElement.PreviewMouseLeftButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.PreviewMouseLeftButtonUpEvent, value);
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x060009FE RID: 2558 RVA: 0x0009CE1E File Offset: 0x0009B41E
		// (remove) Token: 0x060009FF RID: 2559 RVA: 0x0009CE2D File Offset: 0x0009B42D
		public event MouseButtonEventHandler MouseLeftButtonUp
		{
			add
			{
				this.AddHandler(UIElement.MouseLeftButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.MouseLeftButtonUpEvent, value);
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x06000A01 RID: 2561 RVA: 0x0009CE3B File Offset: 0x0009B43B
		// (remove) Token: 0x06000A02 RID: 2562 RVA: 0x0009CE4A File Offset: 0x0009B44A
		public event MouseButtonEventHandler PreviewMouseRightButtonDown
		{
			add
			{
				this.AddHandler(UIElement.PreviewMouseRightButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.PreviewMouseRightButtonDownEvent, value);
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000CB RID: 203
		// (add) Token: 0x06000A04 RID: 2564 RVA: 0x0009CE58 File Offset: 0x0009B458
		// (remove) Token: 0x06000A05 RID: 2565 RVA: 0x0009CE67 File Offset: 0x0009B467
		public event MouseButtonEventHandler MouseRightButtonDown
		{
			add
			{
				this.AddHandler(UIElement.MouseRightButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.MouseRightButtonDownEvent, value);
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x06000A07 RID: 2567 RVA: 0x0009CE75 File Offset: 0x0009B475
		// (remove) Token: 0x06000A08 RID: 2568 RVA: 0x0009CE84 File Offset: 0x0009B484
		public event MouseButtonEventHandler PreviewMouseRightButtonUp
		{
			add
			{
				this.AddHandler(UIElement.PreviewMouseRightButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.PreviewMouseRightButtonUpEvent, value);
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000CD RID: 205
		// (add) Token: 0x06000A0A RID: 2570 RVA: 0x0009CE92 File Offset: 0x0009B492
		// (remove) Token: 0x06000A0B RID: 2571 RVA: 0x0009CEA1 File Offset: 0x0009B4A1
		public event MouseButtonEventHandler MouseRightButtonUp
		{
			add
			{
				this.AddHandler(UIElement.MouseRightButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.MouseRightButtonUpEvent, value);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x06000A0D RID: 2573 RVA: 0x0009CEAF File Offset: 0x0009B4AF
		// (remove) Token: 0x06000A0E RID: 2574 RVA: 0x0009CEBE File Offset: 0x0009B4BE
		public event MouseEventHandler PreviewMouseMove
		{
			add
			{
				this.AddHandler(Mouse.PreviewMouseMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.PreviewMouseMoveEvent, value);
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x06000A10 RID: 2576 RVA: 0x0009CECC File Offset: 0x0009B4CC
		// (remove) Token: 0x06000A11 RID: 2577 RVA: 0x0009CEDB File Offset: 0x0009B4DB
		public event MouseEventHandler MouseMove
		{
			add
			{
				this.AddHandler(Mouse.MouseMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseMoveEvent, value);
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x06000A13 RID: 2579 RVA: 0x0009CEE9 File Offset: 0x0009B4E9
		// (remove) Token: 0x06000A14 RID: 2580 RVA: 0x0009CEF8 File Offset: 0x0009B4F8
		public event MouseWheelEventHandler PreviewMouseWheel
		{
			add
			{
				this.AddHandler(Mouse.PreviewMouseWheelEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.PreviewMouseWheelEvent, value);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x06000A16 RID: 2582 RVA: 0x0009CF06 File Offset: 0x0009B506
		// (remove) Token: 0x06000A17 RID: 2583 RVA: 0x0009CF15 File Offset: 0x0009B515
		public event MouseWheelEventHandler MouseWheel
		{
			add
			{
				this.AddHandler(Mouse.MouseWheelEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseWheelEvent, value);
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x06000A19 RID: 2585 RVA: 0x0009CF23 File Offset: 0x0009B523
		// (remove) Token: 0x06000A1A RID: 2586 RVA: 0x0009CF32 File Offset: 0x0009B532
		public event MouseEventHandler MouseEnter
		{
			add
			{
				this.AddHandler(Mouse.MouseEnterEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseEnterEvent, value);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseEnter(MouseEventArgs e)
		{
		}

		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x06000A1C RID: 2588 RVA: 0x0009CF40 File Offset: 0x0009B540
		// (remove) Token: 0x06000A1D RID: 2589 RVA: 0x0009CF4F File Offset: 0x0009B54F
		public event MouseEventHandler MouseLeave
		{
			add
			{
				this.AddHandler(Mouse.MouseLeaveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.MouseLeaveEvent, value);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeave(MouseEventArgs e)
		{
		}

		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x06000A1F RID: 2591 RVA: 0x0009CF5D File Offset: 0x0009B55D
		// (remove) Token: 0x06000A20 RID: 2592 RVA: 0x0009CF6C File Offset: 0x0009B56C
		public event MouseEventHandler GotMouseCapture
		{
			add
			{
				this.AddHandler(Mouse.GotMouseCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.GotMouseCaptureEvent, value);
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x06000A22 RID: 2594 RVA: 0x0009CF7A File Offset: 0x0009B57A
		// (remove) Token: 0x06000A23 RID: 2595 RVA: 0x0009CF89 File Offset: 0x0009B589
		public event MouseEventHandler LostMouseCapture
		{
			add
			{
				this.AddHandler(Mouse.LostMouseCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.LostMouseCaptureEvent, value);
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x06000A25 RID: 2597 RVA: 0x0009CF97 File Offset: 0x0009B597
		// (remove) Token: 0x06000A26 RID: 2598 RVA: 0x0009CFA6 File Offset: 0x0009B5A6
		public event QueryCursorEventHandler QueryCursor
		{
			add
			{
				this.AddHandler(Mouse.QueryCursorEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Mouse.QueryCursorEvent, value);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnQueryCursor(QueryCursorEventArgs e)
		{
		}

		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x06000A28 RID: 2600 RVA: 0x0009CFB4 File Offset: 0x0009B5B4
		// (remove) Token: 0x06000A29 RID: 2601 RVA: 0x0009CFC3 File Offset: 0x0009B5C3
		public event StylusDownEventHandler PreviewStylusDown
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusDownEvent, value);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x06000A2B RID: 2603 RVA: 0x0009CFD1 File Offset: 0x0009B5D1
		// (remove) Token: 0x06000A2C RID: 2604 RVA: 0x0009CFE0 File Offset: 0x0009B5E0
		public event StylusDownEventHandler StylusDown
		{
			add
			{
				this.AddHandler(Stylus.StylusDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusDownEvent, value);
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x140000D9 RID: 217
		// (add) Token: 0x06000A2E RID: 2606 RVA: 0x0009CFEE File Offset: 0x0009B5EE
		// (remove) Token: 0x06000A2F RID: 2607 RVA: 0x0009CFFD File Offset: 0x0009B5FD
		public event StylusEventHandler PreviewStylusUp
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusUpEvent, value);
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x140000DA RID: 218
		// (add) Token: 0x06000A31 RID: 2609 RVA: 0x0009D00B File Offset: 0x0009B60B
		// (remove) Token: 0x06000A32 RID: 2610 RVA: 0x0009D01A File Offset: 0x0009B61A
		public event StylusEventHandler StylusUp
		{
			add
			{
				this.AddHandler(Stylus.StylusUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusUpEvent, value);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x140000DB RID: 219
		// (add) Token: 0x06000A34 RID: 2612 RVA: 0x0009D028 File Offset: 0x0009B628
		// (remove) Token: 0x06000A35 RID: 2613 RVA: 0x0009D037 File Offset: 0x0009B637
		public event StylusEventHandler PreviewStylusMove
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusMoveEvent, value);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06000A37 RID: 2615 RVA: 0x0009D045 File Offset: 0x0009B645
		// (remove) Token: 0x06000A38 RID: 2616 RVA: 0x0009D054 File Offset: 0x0009B654
		public event StylusEventHandler StylusMove
		{
			add
			{
				this.AddHandler(Stylus.StylusMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusMoveEvent, value);
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x140000DD RID: 221
		// (add) Token: 0x06000A3A RID: 2618 RVA: 0x0009D062 File Offset: 0x0009B662
		// (remove) Token: 0x06000A3B RID: 2619 RVA: 0x0009D071 File Offset: 0x0009B671
		public event StylusEventHandler PreviewStylusInAirMove
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusInAirMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusInAirMoveEvent, value);
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x140000DE RID: 222
		// (add) Token: 0x06000A3D RID: 2621 RVA: 0x0009D07F File Offset: 0x0009B67F
		// (remove) Token: 0x06000A3E RID: 2622 RVA: 0x0009D08E File Offset: 0x0009B68E
		public event StylusEventHandler StylusInAirMove
		{
			add
			{
				this.AddHandler(Stylus.StylusInAirMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusInAirMoveEvent, value);
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x140000DF RID: 223
		// (add) Token: 0x06000A40 RID: 2624 RVA: 0x0009D09C File Offset: 0x0009B69C
		// (remove) Token: 0x06000A41 RID: 2625 RVA: 0x0009D0AB File Offset: 0x0009B6AB
		public event StylusEventHandler StylusEnter
		{
			add
			{
				this.AddHandler(Stylus.StylusEnterEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusEnterEvent, value);
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusEnter(StylusEventArgs e)
		{
		}

		// Token: 0x140000E0 RID: 224
		// (add) Token: 0x06000A43 RID: 2627 RVA: 0x0009D0B9 File Offset: 0x0009B6B9
		// (remove) Token: 0x06000A44 RID: 2628 RVA: 0x0009D0C8 File Offset: 0x0009B6C8
		public event StylusEventHandler StylusLeave
		{
			add
			{
				this.AddHandler(Stylus.StylusLeaveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusLeaveEvent, value);
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusLeave(StylusEventArgs e)
		{
		}

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x06000A46 RID: 2630 RVA: 0x0009D0D6 File Offset: 0x0009B6D6
		// (remove) Token: 0x06000A47 RID: 2631 RVA: 0x0009D0E5 File Offset: 0x0009B6E5
		public event StylusEventHandler PreviewStylusInRange
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusInRangeEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusInRangeEvent, value);
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x06000A49 RID: 2633 RVA: 0x0009D0F3 File Offset: 0x0009B6F3
		// (remove) Token: 0x06000A4A RID: 2634 RVA: 0x0009D102 File Offset: 0x0009B702
		public event StylusEventHandler StylusInRange
		{
			add
			{
				this.AddHandler(Stylus.StylusInRangeEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusInRangeEvent, value);
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x140000E3 RID: 227
		// (add) Token: 0x06000A4C RID: 2636 RVA: 0x0009D110 File Offset: 0x0009B710
		// (remove) Token: 0x06000A4D RID: 2637 RVA: 0x0009D11F File Offset: 0x0009B71F
		public event StylusEventHandler PreviewStylusOutOfRange
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusOutOfRangeEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusOutOfRangeEvent, value);
			}
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x140000E4 RID: 228
		// (add) Token: 0x06000A4F RID: 2639 RVA: 0x0009D12D File Offset: 0x0009B72D
		// (remove) Token: 0x06000A50 RID: 2640 RVA: 0x0009D13C File Offset: 0x0009B73C
		public event StylusEventHandler StylusOutOfRange
		{
			add
			{
				this.AddHandler(Stylus.StylusOutOfRangeEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusOutOfRangeEvent, value);
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x140000E5 RID: 229
		// (add) Token: 0x06000A52 RID: 2642 RVA: 0x0009D14A File Offset: 0x0009B74A
		// (remove) Token: 0x06000A53 RID: 2643 RVA: 0x0009D159 File Offset: 0x0009B759
		public event StylusSystemGestureEventHandler PreviewStylusSystemGesture
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusSystemGestureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusSystemGestureEvent, value);
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x140000E6 RID: 230
		// (add) Token: 0x06000A55 RID: 2645 RVA: 0x0009D167 File Offset: 0x0009B767
		// (remove) Token: 0x06000A56 RID: 2646 RVA: 0x0009D176 File Offset: 0x0009B776
		public event StylusSystemGestureEventHandler StylusSystemGesture
		{
			add
			{
				this.AddHandler(Stylus.StylusSystemGestureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusSystemGestureEvent, value);
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x140000E7 RID: 231
		// (add) Token: 0x06000A58 RID: 2648 RVA: 0x0009D184 File Offset: 0x0009B784
		// (remove) Token: 0x06000A59 RID: 2649 RVA: 0x0009D193 File Offset: 0x0009B793
		public event StylusEventHandler GotStylusCapture
		{
			add
			{
				this.AddHandler(Stylus.GotStylusCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.GotStylusCaptureEvent, value);
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x140000E8 RID: 232
		// (add) Token: 0x06000A5B RID: 2651 RVA: 0x0009D1A1 File Offset: 0x0009B7A1
		// (remove) Token: 0x06000A5C RID: 2652 RVA: 0x0009D1B0 File Offset: 0x0009B7B0
		public event StylusEventHandler LostStylusCapture
		{
			add
			{
				this.AddHandler(Stylus.LostStylusCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.LostStylusCaptureEvent, value);
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x140000E9 RID: 233
		// (add) Token: 0x06000A5E RID: 2654 RVA: 0x0009D1BE File Offset: 0x0009B7BE
		// (remove) Token: 0x06000A5F RID: 2655 RVA: 0x0009D1CD File Offset: 0x0009B7CD
		public event StylusButtonEventHandler StylusButtonDown
		{
			add
			{
				this.AddHandler(Stylus.StylusButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusButtonDownEvent, value);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x140000EA RID: 234
		// (add) Token: 0x06000A61 RID: 2657 RVA: 0x0009D1DB File Offset: 0x0009B7DB
		// (remove) Token: 0x06000A62 RID: 2658 RVA: 0x0009D1EA File Offset: 0x0009B7EA
		public event StylusButtonEventHandler StylusButtonUp
		{
			add
			{
				this.AddHandler(Stylus.StylusButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.StylusButtonUpEvent, value);
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x140000EB RID: 235
		// (add) Token: 0x06000A64 RID: 2660 RVA: 0x0009D1F8 File Offset: 0x0009B7F8
		// (remove) Token: 0x06000A65 RID: 2661 RVA: 0x0009D207 File Offset: 0x0009B807
		public event StylusButtonEventHandler PreviewStylusButtonDown
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusButtonDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusButtonDownEvent, value);
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x140000EC RID: 236
		// (add) Token: 0x06000A67 RID: 2663 RVA: 0x0009D215 File Offset: 0x0009B815
		// (remove) Token: 0x06000A68 RID: 2664 RVA: 0x0009D224 File Offset: 0x0009B824
		public event StylusButtonEventHandler PreviewStylusButtonUp
		{
			add
			{
				this.AddHandler(Stylus.PreviewStylusButtonUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Stylus.PreviewStylusButtonUpEvent, value);
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x140000ED RID: 237
		// (add) Token: 0x06000A6A RID: 2666 RVA: 0x0009D232 File Offset: 0x0009B832
		// (remove) Token: 0x06000A6B RID: 2667 RVA: 0x0009D241 File Offset: 0x0009B841
		public event KeyEventHandler PreviewKeyDown
		{
			add
			{
				this.AddHandler(Keyboard.PreviewKeyDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.PreviewKeyDownEvent, value);
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x140000EE RID: 238
		// (add) Token: 0x06000A6D RID: 2669 RVA: 0x0009D24F File Offset: 0x0009B84F
		// (remove) Token: 0x06000A6E RID: 2670 RVA: 0x0009D25E File Offset: 0x0009B85E
		public event KeyEventHandler KeyDown
		{
			add
			{
				this.AddHandler(Keyboard.KeyDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.KeyDownEvent, value);
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x140000EF RID: 239
		// (add) Token: 0x06000A70 RID: 2672 RVA: 0x0009D26C File Offset: 0x0009B86C
		// (remove) Token: 0x06000A71 RID: 2673 RVA: 0x0009D27B File Offset: 0x0009B87B
		public event KeyEventHandler PreviewKeyUp
		{
			add
			{
				this.AddHandler(Keyboard.PreviewKeyUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.PreviewKeyUpEvent, value);
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x140000F0 RID: 240
		// (add) Token: 0x06000A73 RID: 2675 RVA: 0x0009D289 File Offset: 0x0009B889
		// (remove) Token: 0x06000A74 RID: 2676 RVA: 0x0009D298 File Offset: 0x0009B898
		public event KeyEventHandler KeyUp
		{
			add
			{
				this.AddHandler(Keyboard.KeyUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.KeyUpEvent, value);
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x140000F1 RID: 241
		// (add) Token: 0x06000A76 RID: 2678 RVA: 0x0009D2A6 File Offset: 0x0009B8A6
		// (remove) Token: 0x06000A77 RID: 2679 RVA: 0x0009D2B5 File Offset: 0x0009B8B5
		public event KeyboardFocusChangedEventHandler PreviewGotKeyboardFocus
		{
			add
			{
				this.AddHandler(Keyboard.PreviewGotKeyboardFocusEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.PreviewGotKeyboardFocusEvent, value);
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x140000F2 RID: 242
		// (add) Token: 0x06000A79 RID: 2681 RVA: 0x0009D2C3 File Offset: 0x0009B8C3
		// (remove) Token: 0x06000A7A RID: 2682 RVA: 0x0009D2D2 File Offset: 0x0009B8D2
		public event KeyboardFocusChangedEventHandler GotKeyboardFocus
		{
			add
			{
				this.AddHandler(Keyboard.GotKeyboardFocusEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.GotKeyboardFocusEvent, value);
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x140000F3 RID: 243
		// (add) Token: 0x06000A7C RID: 2684 RVA: 0x0009D2E0 File Offset: 0x0009B8E0
		// (remove) Token: 0x06000A7D RID: 2685 RVA: 0x0009D2EF File Offset: 0x0009B8EF
		public event KeyboardFocusChangedEventHandler PreviewLostKeyboardFocus
		{
			add
			{
				this.AddHandler(Keyboard.PreviewLostKeyboardFocusEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.PreviewLostKeyboardFocusEvent, value);
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x140000F4 RID: 244
		// (add) Token: 0x06000A7F RID: 2687 RVA: 0x0009D2FD File Offset: 0x0009B8FD
		// (remove) Token: 0x06000A80 RID: 2688 RVA: 0x0009D30C File Offset: 0x0009B90C
		public event KeyboardFocusChangedEventHandler LostKeyboardFocus
		{
			add
			{
				this.AddHandler(Keyboard.LostKeyboardFocusEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Keyboard.LostKeyboardFocusEvent, value);
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x140000F5 RID: 245
		// (add) Token: 0x06000A82 RID: 2690 RVA: 0x0009D31A File Offset: 0x0009B91A
		// (remove) Token: 0x06000A83 RID: 2691 RVA: 0x0009D329 File Offset: 0x0009B929
		public event TextCompositionEventHandler PreviewTextInput
		{
			add
			{
				this.AddHandler(TextCompositionManager.PreviewTextInputEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(TextCompositionManager.PreviewTextInputEvent, value);
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x140000F6 RID: 246
		// (add) Token: 0x06000A85 RID: 2693 RVA: 0x0009D337 File Offset: 0x0009B937
		// (remove) Token: 0x06000A86 RID: 2694 RVA: 0x0009D346 File Offset: 0x0009B946
		public event TextCompositionEventHandler TextInput
		{
			add
			{
				this.AddHandler(TextCompositionManager.TextInputEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(TextCompositionManager.TextInputEvent, value);
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x140000F7 RID: 247
		// (add) Token: 0x06000A88 RID: 2696 RVA: 0x0009D354 File Offset: 0x0009B954
		// (remove) Token: 0x06000A89 RID: 2697 RVA: 0x0009D363 File Offset: 0x0009B963
		public event QueryContinueDragEventHandler PreviewQueryContinueDrag
		{
			add
			{
				this.AddHandler(DragDrop.PreviewQueryContinueDragEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewQueryContinueDragEvent, value);
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x140000F8 RID: 248
		// (add) Token: 0x06000A8B RID: 2699 RVA: 0x0009D371 File Offset: 0x0009B971
		// (remove) Token: 0x06000A8C RID: 2700 RVA: 0x0009D380 File Offset: 0x0009B980
		public event QueryContinueDragEventHandler QueryContinueDrag
		{
			add
			{
				this.AddHandler(DragDrop.QueryContinueDragEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.QueryContinueDragEvent, value);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x140000F9 RID: 249
		// (add) Token: 0x06000A8E RID: 2702 RVA: 0x0009D38E File Offset: 0x0009B98E
		// (remove) Token: 0x06000A8F RID: 2703 RVA: 0x0009D39D File Offset: 0x0009B99D
		public event GiveFeedbackEventHandler PreviewGiveFeedback
		{
			add
			{
				this.AddHandler(DragDrop.PreviewGiveFeedbackEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewGiveFeedbackEvent, value);
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x140000FA RID: 250
		// (add) Token: 0x06000A91 RID: 2705 RVA: 0x0009D3AB File Offset: 0x0009B9AB
		// (remove) Token: 0x06000A92 RID: 2706 RVA: 0x0009D3BA File Offset: 0x0009B9BA
		public event GiveFeedbackEventHandler GiveFeedback
		{
			add
			{
				this.AddHandler(DragDrop.GiveFeedbackEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.GiveFeedbackEvent, value);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x140000FB RID: 251
		// (add) Token: 0x06000A94 RID: 2708 RVA: 0x0009D3C8 File Offset: 0x0009B9C8
		// (remove) Token: 0x06000A95 RID: 2709 RVA: 0x0009D3D7 File Offset: 0x0009B9D7
		public event DragEventHandler PreviewDragEnter
		{
			add
			{
				this.AddHandler(DragDrop.PreviewDragEnterEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewDragEnterEvent, value);
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x140000FC RID: 252
		// (add) Token: 0x06000A97 RID: 2711 RVA: 0x0009D3E5 File Offset: 0x0009B9E5
		// (remove) Token: 0x06000A98 RID: 2712 RVA: 0x0009D3F4 File Offset: 0x0009B9F4
		public event DragEventHandler DragEnter
		{
			add
			{
				this.AddHandler(DragDrop.DragEnterEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.DragEnterEvent, value);
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x140000FD RID: 253
		// (add) Token: 0x06000A9A RID: 2714 RVA: 0x0009D402 File Offset: 0x0009BA02
		// (remove) Token: 0x06000A9B RID: 2715 RVA: 0x0009D411 File Offset: 0x0009BA11
		public event DragEventHandler PreviewDragOver
		{
			add
			{
				this.AddHandler(DragDrop.PreviewDragOverEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewDragOverEvent, value);
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragOver(DragEventArgs e)
		{
		}

		// Token: 0x140000FE RID: 254
		// (add) Token: 0x06000A9D RID: 2717 RVA: 0x0009D41F File Offset: 0x0009BA1F
		// (remove) Token: 0x06000A9E RID: 2718 RVA: 0x0009D42E File Offset: 0x0009BA2E
		public event DragEventHandler DragOver
		{
			add
			{
				this.AddHandler(DragDrop.DragOverEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.DragOverEvent, value);
			}
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragOver(DragEventArgs e)
		{
		}

		// Token: 0x140000FF RID: 255
		// (add) Token: 0x06000AA0 RID: 2720 RVA: 0x0009D43C File Offset: 0x0009BA3C
		// (remove) Token: 0x06000AA1 RID: 2721 RVA: 0x0009D44B File Offset: 0x0009BA4B
		public event DragEventHandler PreviewDragLeave
		{
			add
			{
				this.AddHandler(DragDrop.PreviewDragLeaveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewDragLeaveEvent, value);
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x14000100 RID: 256
		// (add) Token: 0x06000AA3 RID: 2723 RVA: 0x0009D459 File Offset: 0x0009BA59
		// (remove) Token: 0x06000AA4 RID: 2724 RVA: 0x0009D468 File Offset: 0x0009BA68
		public event DragEventHandler DragLeave
		{
			add
			{
				this.AddHandler(DragDrop.DragLeaveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.DragLeaveEvent, value);
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x14000101 RID: 257
		// (add) Token: 0x06000AA6 RID: 2726 RVA: 0x0009D476 File Offset: 0x0009BA76
		// (remove) Token: 0x06000AA7 RID: 2727 RVA: 0x0009D485 File Offset: 0x0009BA85
		public event DragEventHandler PreviewDrop
		{
			add
			{
				this.AddHandler(DragDrop.PreviewDropEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.PreviewDropEvent, value);
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDrop(DragEventArgs e)
		{
		}

		// Token: 0x14000102 RID: 258
		// (add) Token: 0x06000AA9 RID: 2729 RVA: 0x0009D493 File Offset: 0x0009BA93
		// (remove) Token: 0x06000AAA RID: 2730 RVA: 0x0009D4A2 File Offset: 0x0009BAA2
		public event DragEventHandler Drop
		{
			add
			{
				this.AddHandler(DragDrop.DropEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(DragDrop.DropEvent, value);
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDrop(DragEventArgs e)
		{
		}

		// Token: 0x14000103 RID: 259
		// (add) Token: 0x06000AAC RID: 2732 RVA: 0x0009D4B0 File Offset: 0x0009BAB0
		// (remove) Token: 0x06000AAD RID: 2733 RVA: 0x0009D4BF File Offset: 0x0009BABF
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> PreviewTouchDown
		{
			add
			{
				this.AddHandler(Touch.PreviewTouchDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.PreviewTouchDownEvent, value);
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x14000104 RID: 260
		// (add) Token: 0x06000AAF RID: 2735 RVA: 0x0009D4CD File Offset: 0x0009BACD
		// (remove) Token: 0x06000AB0 RID: 2736 RVA: 0x0009D4DC File Offset: 0x0009BADC
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> TouchDown
		{
			add
			{
				this.AddHandler(Touch.TouchDownEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.TouchDownEvent, value);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x14000105 RID: 261
		// (add) Token: 0x06000AB2 RID: 2738 RVA: 0x0009D4EA File Offset: 0x0009BAEA
		// (remove) Token: 0x06000AB3 RID: 2739 RVA: 0x0009D4F9 File Offset: 0x0009BAF9
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> PreviewTouchMove
		{
			add
			{
				this.AddHandler(Touch.PreviewTouchMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.PreviewTouchMoveEvent, value);
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x14000106 RID: 262
		// (add) Token: 0x06000AB5 RID: 2741 RVA: 0x0009D507 File Offset: 0x0009BB07
		// (remove) Token: 0x06000AB6 RID: 2742 RVA: 0x0009D516 File Offset: 0x0009BB16
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> TouchMove
		{
			add
			{
				this.AddHandler(Touch.TouchMoveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.TouchMoveEvent, value);
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x14000107 RID: 263
		// (add) Token: 0x06000AB8 RID: 2744 RVA: 0x0009D524 File Offset: 0x0009BB24
		// (remove) Token: 0x06000AB9 RID: 2745 RVA: 0x0009D533 File Offset: 0x0009BB33
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> PreviewTouchUp
		{
			add
			{
				this.AddHandler(Touch.PreviewTouchUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.PreviewTouchUpEvent, value);
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x14000108 RID: 264
		// (add) Token: 0x06000ABB RID: 2747 RVA: 0x0009D541 File Offset: 0x0009BB41
		// (remove) Token: 0x06000ABC RID: 2748 RVA: 0x0009D550 File Offset: 0x0009BB50
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> TouchUp
		{
			add
			{
				this.AddHandler(Touch.TouchUpEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.TouchUpEvent, value);
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x14000109 RID: 265
		// (add) Token: 0x06000ABE RID: 2750 RVA: 0x0009D55E File Offset: 0x0009BB5E
		// (remove) Token: 0x06000ABF RID: 2751 RVA: 0x0009D56D File Offset: 0x0009BB6D
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> GotTouchCapture
		{
			add
			{
				this.AddHandler(Touch.GotTouchCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.GotTouchCaptureEvent, value);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x1400010A RID: 266
		// (add) Token: 0x06000AC1 RID: 2753 RVA: 0x0009D57B File Offset: 0x0009BB7B
		// (remove) Token: 0x06000AC2 RID: 2754 RVA: 0x0009D58A File Offset: 0x0009BB8A
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> LostTouchCapture
		{
			add
			{
				this.AddHandler(Touch.LostTouchCaptureEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.LostTouchCaptureEvent, value);
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x1400010B RID: 267
		// (add) Token: 0x06000AC4 RID: 2756 RVA: 0x0009D598 File Offset: 0x0009BB98
		// (remove) Token: 0x06000AC5 RID: 2757 RVA: 0x0009D5A7 File Offset: 0x0009BBA7
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> TouchEnter
		{
			add
			{
				this.AddHandler(Touch.TouchEnterEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.TouchEnterEvent, value);
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchEnter(TouchEventArgs e)
		{
		}

		// Token: 0x1400010C RID: 268
		// (add) Token: 0x06000AC7 RID: 2759 RVA: 0x0009D5B5 File Offset: 0x0009BBB5
		// (remove) Token: 0x06000AC8 RID: 2760 RVA: 0x0009D5C4 File Offset: 0x0009BBC4
		[CustomCategory("Touch_Category")]
		public event EventHandler<TouchEventArgs> TouchLeave
		{
			add
			{
				this.AddHandler(Touch.TouchLeaveEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(Touch.TouchLeaveEvent, value);
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchLeave(TouchEventArgs e)
		{
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0009D5D2 File Offset: 0x0009BBD2
		private static void IsMouseDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseIsMouseDirectlyOverChanged(e);
		}

		// Token: 0x1400010D RID: 269
		// (add) Token: 0x06000ACB RID: 2763 RVA: 0x0009D5E0 File Offset: 0x0009BBE0
		// (remove) Token: 0x06000ACC RID: 2764 RVA: 0x0009D5EE File Offset: 0x0009BBEE
		public event DependencyPropertyChangedEventHandler IsMouseDirectlyOverChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsMouseDirectlyOverChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsMouseDirectlyOverChangedKey, value);
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0009D5FC File Offset: 0x0009BBFC
		private void RaiseIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseDirectlyOverChangedKey, args);
		}

		// Token: 0x1400010E RID: 270
		// (add) Token: 0x06000ACF RID: 2767 RVA: 0x0009D611 File Offset: 0x0009BC11
		// (remove) Token: 0x06000AD0 RID: 2768 RVA: 0x0009D61F File Offset: 0x0009BC1F
		public event DependencyPropertyChangedEventHandler IsKeyboardFocusWithinChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsKeyboardFocusWithinChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsKeyboardFocusWithinChangedKey, value);
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0009D62D File Offset: 0x0009BC2D
		internal void RaiseIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusWithinChangedKey, args);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0009D642 File Offset: 0x0009BC42
		private static void IsMouseCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseIsMouseCapturedChanged(e);
		}

		// Token: 0x1400010F RID: 271
		// (add) Token: 0x06000AD4 RID: 2772 RVA: 0x0009D650 File Offset: 0x0009BC50
		// (remove) Token: 0x06000AD5 RID: 2773 RVA: 0x0009D65E File Offset: 0x0009BC5E
		public event DependencyPropertyChangedEventHandler IsMouseCapturedChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsMouseCapturedChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsMouseCapturedChangedKey, value);
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0009D66C File Offset: 0x0009BC6C
		private void RaiseIsMouseCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCapturedChangedKey, args);
		}

		// Token: 0x14000110 RID: 272
		// (add) Token: 0x06000AD8 RID: 2776 RVA: 0x0009D681 File Offset: 0x0009BC81
		// (remove) Token: 0x06000AD9 RID: 2777 RVA: 0x0009D68F File Offset: 0x0009BC8F
		public event DependencyPropertyChangedEventHandler IsMouseCaptureWithinChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsMouseCaptureWithinChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsMouseCaptureWithinChangedKey, value);
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0009D69D File Offset: 0x0009BC9D
		internal void RaiseIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCaptureWithinChangedKey, args);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0009D6B2 File Offset: 0x0009BCB2
		private static void IsStylusDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseIsStylusDirectlyOverChanged(e);
		}

		// Token: 0x14000111 RID: 273
		// (add) Token: 0x06000ADD RID: 2781 RVA: 0x0009D6C0 File Offset: 0x0009BCC0
		// (remove) Token: 0x06000ADE RID: 2782 RVA: 0x0009D6CE File Offset: 0x0009BCCE
		public event DependencyPropertyChangedEventHandler IsStylusDirectlyOverChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsStylusDirectlyOverChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsStylusDirectlyOverChangedKey, value);
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0009D6DC File Offset: 0x0009BCDC
		private void RaiseIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusDirectlyOverChangedKey, args);
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0009D6F1 File Offset: 0x0009BCF1
		private static void IsStylusCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseIsStylusCapturedChanged(e);
		}

		// Token: 0x14000112 RID: 274
		// (add) Token: 0x06000AE2 RID: 2786 RVA: 0x0009D6FF File Offset: 0x0009BCFF
		// (remove) Token: 0x06000AE3 RID: 2787 RVA: 0x0009D70D File Offset: 0x0009BD0D
		public event DependencyPropertyChangedEventHandler IsStylusCapturedChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsStylusCapturedChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsStylusCapturedChangedKey, value);
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0009D71B File Offset: 0x0009BD1B
		private void RaiseIsStylusCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCapturedChangedKey, args);
		}

		// Token: 0x14000113 RID: 275
		// (add) Token: 0x06000AE6 RID: 2790 RVA: 0x0009D730 File Offset: 0x0009BD30
		// (remove) Token: 0x06000AE7 RID: 2791 RVA: 0x0009D73E File Offset: 0x0009BD3E
		public event DependencyPropertyChangedEventHandler IsStylusCaptureWithinChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsStylusCaptureWithinChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsStylusCaptureWithinChangedKey, value);
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0009D74C File Offset: 0x0009BD4C
		internal void RaiseIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCaptureWithinChangedKey, args);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0009D761 File Offset: 0x0009BD61
		private static void IsKeyboardFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseIsKeyboardFocusedChanged(e);
		}

		// Token: 0x14000114 RID: 276
		// (add) Token: 0x06000AEB RID: 2795 RVA: 0x0009D76F File Offset: 0x0009BD6F
		// (remove) Token: 0x06000AEC RID: 2796 RVA: 0x0009D77D File Offset: 0x0009BD7D
		public event DependencyPropertyChangedEventHandler IsKeyboardFocusedChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsKeyboardFocusedChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsKeyboardFocusedChangedKey, value);
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0009D78B File Offset: 0x0009BD8B
		private void RaiseIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusedChangedKey, args);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0009D7A0 File Offset: 0x0009BDA0
		internal bool ReadFlag(CoreFlags field)
		{
			return (this._flags & field) > CoreFlags.None;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0009D7AD File Offset: 0x0009BDAD
		internal void WriteFlag(CoreFlags field, bool value)
		{
			if (value)
			{
				this._flags |= field;
				return;
			}
			this._flags &= ~field;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0009D7D0 File Offset: 0x0009BDD0
		static UIElement3D()
		{
			UIElement3D.PreviewMouseDownEvent = Mouse.PreviewMouseDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseDownEvent = Mouse.MouseDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseUpEvent = Mouse.PreviewMouseUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseUpEvent = Mouse.MouseUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseLeftButtonDownEvent = UIElement.PreviewMouseLeftButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseLeftButtonDownEvent = UIElement.MouseLeftButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseLeftButtonUpEvent = UIElement.PreviewMouseLeftButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseLeftButtonUpEvent = UIElement.MouseLeftButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseRightButtonDownEvent = UIElement.PreviewMouseRightButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseRightButtonDownEvent = UIElement.MouseRightButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseRightButtonUpEvent = UIElement.PreviewMouseRightButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseRightButtonUpEvent = UIElement.MouseRightButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseMoveEvent = Mouse.PreviewMouseMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseMoveEvent = Mouse.MouseMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewMouseWheelEvent = Mouse.PreviewMouseWheelEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseWheelEvent = Mouse.MouseWheelEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseEnterEvent = Mouse.MouseEnterEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.MouseLeaveEvent = Mouse.MouseLeaveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.GotMouseCaptureEvent = Mouse.GotMouseCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.LostMouseCaptureEvent = Mouse.LostMouseCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.QueryCursorEvent = Mouse.QueryCursorEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusDownEvent = Stylus.PreviewStylusDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusDownEvent = Stylus.StylusDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusUpEvent = Stylus.PreviewStylusUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusUpEvent = Stylus.StylusUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusMoveEvent = Stylus.PreviewStylusMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusMoveEvent = Stylus.StylusMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusInAirMoveEvent = Stylus.PreviewStylusInAirMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusInAirMoveEvent = Stylus.StylusInAirMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusEnterEvent = Stylus.StylusEnterEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusLeaveEvent = Stylus.StylusLeaveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusInRangeEvent = Stylus.PreviewStylusInRangeEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusInRangeEvent = Stylus.StylusInRangeEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusOutOfRangeEvent = Stylus.PreviewStylusOutOfRangeEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusOutOfRangeEvent = Stylus.StylusOutOfRangeEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusSystemGestureEvent = Stylus.PreviewStylusSystemGestureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusSystemGestureEvent = Stylus.StylusSystemGestureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.GotStylusCaptureEvent = Stylus.GotStylusCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.LostStylusCaptureEvent = Stylus.LostStylusCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusButtonDownEvent = Stylus.StylusButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.StylusButtonUpEvent = Stylus.StylusButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusButtonDownEvent = Stylus.PreviewStylusButtonDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewStylusButtonUpEvent = Stylus.PreviewStylusButtonUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewKeyDownEvent = Keyboard.PreviewKeyDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.KeyDownEvent = Keyboard.KeyDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewKeyUpEvent = Keyboard.PreviewKeyUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.KeyUpEvent = Keyboard.KeyUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewGotKeyboardFocusEvent = Keyboard.PreviewGotKeyboardFocusEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.GotKeyboardFocusEvent = Keyboard.GotKeyboardFocusEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewLostKeyboardFocusEvent = Keyboard.PreviewLostKeyboardFocusEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.LostKeyboardFocusEvent = Keyboard.LostKeyboardFocusEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewTextInputEvent = TextCompositionManager.PreviewTextInputEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TextInputEvent = TextCompositionManager.TextInputEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewQueryContinueDragEvent = DragDrop.PreviewQueryContinueDragEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.QueryContinueDragEvent = DragDrop.QueryContinueDragEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewGiveFeedbackEvent = DragDrop.PreviewGiveFeedbackEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.GiveFeedbackEvent = DragDrop.GiveFeedbackEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewDragEnterEvent = DragDrop.PreviewDragEnterEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.DragEnterEvent = DragDrop.DragEnterEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewDragOverEvent = DragDrop.PreviewDragOverEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.DragOverEvent = DragDrop.DragOverEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewDragLeaveEvent = DragDrop.PreviewDragLeaveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.DragLeaveEvent = DragDrop.DragLeaveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewDropEvent = DragDrop.PreviewDropEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.DropEvent = DragDrop.DropEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewTouchDownEvent = Touch.PreviewTouchDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TouchDownEvent = Touch.TouchDownEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewTouchMoveEvent = Touch.PreviewTouchMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TouchMoveEvent = Touch.TouchMoveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.PreviewTouchUpEvent = Touch.PreviewTouchUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TouchUpEvent = Touch.TouchUpEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.GotTouchCaptureEvent = Touch.GotTouchCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.LostTouchCaptureEvent = Touch.LostTouchCaptureEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TouchEnterEvent = Touch.TouchEnterEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.TouchLeaveEvent = Touch.TouchLeaveEvent.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsMouseDirectlyOverProperty = UIElement.IsMouseDirectlyOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsMouseOverProperty = UIElement.IsMouseOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsStylusOverProperty = UIElement.IsStylusOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsKeyboardFocusWithinProperty = UIElement.IsKeyboardFocusWithinProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsMouseCapturedProperty = UIElement.IsMouseCapturedProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsMouseCaptureWithinProperty = UIElement.IsMouseCaptureWithinProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsStylusDirectlyOverProperty = UIElement.IsStylusDirectlyOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsStylusCapturedProperty = UIElement.IsStylusCapturedProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsStylusCaptureWithinProperty = UIElement.IsStylusCaptureWithinProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.IsKeyboardFocusedProperty = UIElement.IsKeyboardFocusedProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.AreAnyTouchesDirectlyOverProperty = UIElement.AreAnyTouchesDirectlyOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.AreAnyTouchesOverProperty = UIElement.AreAnyTouchesOverProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.AreAnyTouchesCapturedProperty = UIElement.AreAnyTouchesCapturedProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.AreAnyTouchesCapturedWithinProperty = UIElement.AreAnyTouchesCapturedWithinProperty.AddOwner(UIElement3D._typeofThis);
			UIElement3D.AllowDropProperty = UIElement.AllowDropProperty.AddOwner(typeof(UIElement3D), new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement3D.VisibilityProperty = UIElement.VisibilityProperty.AddOwner(typeof(UIElement3D), new PropertyMetadata(VisibilityBoxes.VisibleBox, new PropertyChangedCallback(UIElement3D.OnVisibilityChanged)));
			UIElement3D.GotFocusEvent = FocusManager.GotFocusEvent.AddOwner(typeof(UIElement3D));
			UIElement3D.LostFocusEvent = FocusManager.LostFocusEvent.AddOwner(typeof(UIElement3D));
			UIElement3D.IsEnabledProperty = UIElement.IsEnabledProperty.AddOwner(typeof(UIElement3D), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(UIElement3D.OnIsEnabledChanged), new CoerceValueCallback(UIElement3D.CoerceIsEnabled)));
			UIElement3D.IsHitTestVisibleProperty = UIElement.IsHitTestVisibleProperty.AddOwner(typeof(UIElement3D), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(UIElement3D.OnIsHitTestVisibleChanged), new CoerceValueCallback(UIElement3D.CoerceIsHitTestVisible)));
			UIElement3D.IsHitTestVisibleChangedKey = new EventPrivateKey();
			UIElement3D.IsVisibleChangedKey = new EventPrivateKey();
			UIElement3D.FocusableProperty = UIElement.FocusableProperty.AddOwner(typeof(UIElement3D), new UIPropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement3D.OnFocusableChanged)));
			UIElement3D.EventHandlersStoreField = new UncommonField<EventHandlersStore>();
			UIElement3D.InputBindingCollectionField = new UncommonField<InputBindingCollection>();
			UIElement3D.CommandBindingCollectionField = new UncommonField<CommandBindingCollection>();
			UIElement3D.AutomationPeerField = new UncommonField<AutomationPeer>();
			UIElement.RegisterEvents(typeof(UIElement3D));
			UIElement3D.IsVisibleProperty = UIElement.IsVisibleProperty.AddOwner(typeof(UIElement3D));
			UIElement3D._isVisibleMetadata = new ReadOnlyPropertyMetadata(BooleanBoxes.FalseBox, new GetReadOnlyValueCallback(UIElement3D.GetIsVisible), new PropertyChangedCallback(UIElement3D.OnIsVisibleChanged));
			UIElement3D.IsVisibleProperty.OverrideMetadata(typeof(UIElement3D), UIElement3D._isVisibleMetadata, UIElement.IsVisiblePropertyKey);
			UIElement3D.IsFocusedProperty = UIElement.IsFocusedProperty.AddOwner(typeof(UIElement3D));
			UIElement3D.IsFocusedProperty.OverrideMetadata(typeof(UIElement3D), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement3D.IsFocused_Changed)), UIElement.IsFocusedPropertyKey);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0009E0FA File Offset: 0x0009C6FA
		protected UIElement3D()
		{
			this._children = new Visual3DCollection(this);
			this.Initialize();
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0009E114 File Offset: 0x0009C714
		private void Initialize()
		{
			base.BeginPropertyInitialization();
			this.VisibilityCache = (Visibility)UIElement3D.VisibilityProperty.GetDefaultValue(base.DependencyObjectType);
			this.InvalidateModel();
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0009E13D File Offset: 0x0009C73D
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x0009E14F File Offset: 0x0009C74F
		public bool AllowDrop
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.AllowDropProperty);
			}
			set
			{
				base.SetValue(UIElement3D.AllowDropProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0009E162 File Offset: 0x0009C762
		private object CallRenderCallback(object o)
		{
			this.OnUpdateModel();
			this._renderRequestPosted = false;
			return null;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0009E172 File Offset: 0x0009C772
		public void InvalidateModel()
		{
			if (!this._renderRequestPosted)
			{
				MediaContext.From(base.Dispatcher).BeginInvokeOnRender(new DispatcherOperationCallback(this.CallRenderCallback), this);
				this._renderRequestPosted = true;
			}
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnUpdateModel()
		{
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0009E1A0 File Offset: 0x0009C7A0
		protected internal override void OnVisualParentChanged(DependencyObject oldParent)
		{
			if (base.InternalVisualParent != null)
			{
				DependencyObject dependencyObject = base.InternalVisualParent;
				if (!InputElement.IsUIElement(dependencyObject) && !InputElement.IsUIElement3D(dependencyObject))
				{
					Visual visual = dependencyObject as Visual;
					if (visual != null)
					{
						visual.VisualAncestorChanged += this.OnVisualAncestorChanged_ForceInherit;
					}
					else
					{
						Visual3D visual3D = dependencyObject as Visual3D;
						if (visual3D != null)
						{
							visual3D.VisualAncestorChanged += this.OnVisualAncestorChanged_ForceInherit;
						}
					}
					dependencyObject = InputElement.GetContainingUIElement(visual);
				}
				if (dependencyObject != null)
				{
					UIElement.SynchronizeForceInheritProperties(null, null, this, dependencyObject);
				}
			}
			else
			{
				DependencyObject dependencyObject2 = oldParent;
				if (!InputElement.IsUIElement(dependencyObject2) && !InputElement.IsUIElement3D(dependencyObject2))
				{
					if (oldParent is Visual)
					{
						((Visual)oldParent).VisualAncestorChanged -= this.OnVisualAncestorChanged_ForceInherit;
					}
					else if (oldParent is Visual3D)
					{
						((Visual3D)oldParent).VisualAncestorChanged -= this.OnVisualAncestorChanged_ForceInherit;
					}
					dependencyObject2 = InputElement.GetContainingUIElement(oldParent);
				}
				if (dependencyObject2 != null)
				{
					UIElement.SynchronizeForceInheritProperties(null, null, this, dependencyObject2);
				}
			}
			this.SynchronizeReverseInheritPropertyFlags(oldParent, true);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0009E288 File Offset: 0x0009C888
		private void OnVisualAncestorChanged_ForceInherit(object sender, AncestorChangedEventArgs e)
		{
			DependencyObject dependencyObject;
			if (e.OldParent == null)
			{
				dependencyObject = InputElement.GetContainingUIElement(base.InternalVisualParent);
				if (dependencyObject != null && VisualTreeHelper.IsAncestorOf(e.Ancestor, dependencyObject))
				{
					dependencyObject = null;
				}
			}
			else
			{
				dependencyObject = InputElement.GetContainingUIElement(base.InternalVisualParent);
				if (dependencyObject != null)
				{
					dependencyObject = null;
				}
				else
				{
					dependencyObject = InputElement.GetContainingUIElement(e.OldParent);
				}
			}
			if (dependencyObject != null)
			{
				UIElement.SynchronizeForceInheritProperties(null, null, this, dependencyObject);
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0009E2EC File Offset: 0x0009C8EC
		internal void OnVisualAncestorChanged(object sender, AncestorChangedEventArgs e)
		{
			UIElement3D uielement3D = sender as UIElement3D;
			if (uielement3D != null)
			{
				PresentationSource.OnVisualAncestorChanged(uielement3D, e);
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00099743 File Offset: 0x00097D43
		internal DependencyObject GetUIParent(bool continuePastVisualTree)
		{
			return UIElementHelper.GetUIParent(this, continuePastVisualTree);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected internal DependencyObject GetUIParentCore()
		{
			return null;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00099ACE File Offset: 0x000980CE
		internal virtual void OnPresentationSourceChanged(bool attached)
		{
			if (!attached && FocusManager.GetFocusedElement(this) != null)
			{
				FocusManager.SetFocusedElement(this, null);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0009E30A File Offset: 0x0009C90A
		public bool IsMouseDirectlyOver
		{
			get
			{
				return this.IsMouseDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00092735 File Offset: 0x00090D35
		private bool IsMouseDirectlyOver_ComputeValue()
		{
			return Mouse.DirectlyOver == this;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0009E314 File Offset: 0x0009C914
		[FriendAccessAllowed]
		internal void SynchronizeReverseInheritPropertyFlags(DependencyObject oldParent, bool isCoreParent)
		{
			if (this.IsKeyboardFocusWithin)
			{
				Keyboard.PrimaryDevice.ReevaluateFocusAsync(this, oldParent, isCoreParent);
			}
			if (this.IsStylusOver)
			{
				StylusLogic.CurrentStylusLogicReevaluateStylusOver(this, oldParent, isCoreParent);
			}
			if (this.IsStylusCaptureWithin)
			{
				StylusLogic.CurrentStylusLogicReevaluateCapture(this, oldParent, isCoreParent);
			}
			if (this.IsMouseOver)
			{
				Mouse.PrimaryDevice.ReevaluateMouseOver(this, oldParent, isCoreParent);
			}
			if (this.IsMouseCaptureWithin)
			{
				Mouse.PrimaryDevice.ReevaluateCapture(this, oldParent, isCoreParent);
			}
			if (this.AreAnyTouchesOver)
			{
				TouchDevice.ReevaluateDirectlyOver(this, oldParent, isCoreParent);
			}
			if (this.AreAnyTouchesCapturedWithin)
			{
				TouchDevice.ReevaluateCapturedWithin(this, oldParent, isCoreParent);
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BlockReverseInheritance()
		{
			return false;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0009E3A0 File Offset: 0x0009C9A0
		public bool IsMouseOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseOverCache);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x0009E3AD File Offset: 0x0009C9AD
		public bool IsStylusOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusOverCache);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0009E3BA File Offset: 0x0009C9BA
		public bool IsKeyboardFocusWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsKeyboardFocusWithinCache);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0009E3C7 File Offset: 0x0009C9C7
		public bool IsMouseCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.IsMouseCapturedProperty);
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00092805 File Offset: 0x00090E05
		public bool CaptureMouse()
		{
			return Mouse.Capture(this);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00099F91 File Offset: 0x00098591
		public void ReleaseMouseCapture()
		{
			if (Mouse.Captured == this)
			{
				Mouse.Capture(null);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0009E3D9 File Offset: 0x0009C9D9
		public bool IsMouseCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseCaptureWithinCache);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0009E3E6 File Offset: 0x0009C9E6
		public bool IsStylusDirectlyOver
		{
			get
			{
				return this.IsStylusDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0009282B File Offset: 0x00090E2B
		private bool IsStylusDirectlyOver_ComputeValue()
		{
			return Stylus.DirectlyOver == this;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0009E3EE File Offset: 0x0009C9EE
		public bool IsStylusCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.IsStylusCapturedProperty);
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00092847 File Offset: 0x00090E47
		public bool CaptureStylus()
		{
			return Stylus.Capture(this);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0009284F File Offset: 0x00090E4F
		public void ReleaseStylusCapture()
		{
			Stylus.Capture(null);
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x0009E400 File Offset: 0x0009CA00
		public bool IsStylusCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusCaptureWithinCache);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x0009E40D File Offset: 0x0009CA0D
		public bool IsKeyboardFocused
		{
			get
			{
				return this.IsKeyboardFocused_ComputeValue();
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0009286D File Offset: 0x00090E6D
		private bool IsKeyboardFocused_ComputeValue()
		{
			return Keyboard.FocusedElement == this;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0009E418 File Offset: 0x0009CA18
		public bool Focus()
		{
			if (Keyboard.Focus(this) == this)
			{
				TipTsfHelper.Show(this);
				return true;
			}
			if (this.Focusable && this.IsEnabled)
			{
				DependencyObject focusScope = FocusManager.GetFocusScope(this);
				if (FocusManager.GetFocusedElement(focusScope) == null)
				{
					FocusManager.SetFocusedElement(focusScope, this);
				}
			}
			return false;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x000864F4 File Offset: 0x00084AF4
		public virtual bool MoveFocus(TraversalRequest request)
		{
			return false;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual DependencyObject PredictFocus(FocusNavigationDirection direction)
		{
			return null;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0009E45D File Offset: 0x0009CA5D
		protected virtual void OnAccessKey(AccessKeyEventArgs e)
		{
			this.Focus();
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00092A30 File Offset: 0x00091030
		public bool IsInputMethodEnabled
		{
			get
			{
				return (bool)base.GetValue(InputMethod.IsInputMethodEnabledProperty);
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0009E468 File Offset: 0x0009CA68
		private static void OnVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			Visibility visibility = (Visibility)e.NewValue;
			uielement3D.VisibilityCache = visibility;
			uielement3D.switchVisibilityIfNeeded(visibility);
			uielement3D.UpdateIsVisibleCache();
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0009A298 File Offset: 0x00098898
		private static bool ValidateVisibility(object o)
		{
			Visibility visibility = (Visibility)o;
			return visibility == Visibility.Visible || visibility == Visibility.Hidden || visibility == Visibility.Collapsed;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x0009E49B File Offset: 0x0009CA9B
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x0009E4A3 File Offset: 0x0009CAA3
		[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
		public Visibility Visibility
		{
			get
			{
				return this.VisibilityCache;
			}
			set
			{
				base.SetValue(UIElement3D.VisibilityProperty, VisibilityBoxes.Box(value));
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0009E4B6 File Offset: 0x0009CAB6
		private void switchVisibilityIfNeeded(Visibility visibility)
		{
			switch (visibility)
			{
			case Visibility.Visible:
				this.ensureVisible();
				return;
			case Visibility.Hidden:
				this.ensureInvisible(false);
				return;
			case Visibility.Collapsed:
				this.ensureInvisible(true);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0009E4E1 File Offset: 0x0009CAE1
		private void ensureVisible()
		{
			base.InternalIsVisible = true;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0009E4EC File Offset: 0x0009CAEC
		private void ensureInvisible(bool collapsed)
		{
			base.InternalIsVisible = false;
			if (!this.ReadFlag(CoreFlags.IsCollapsed) && collapsed)
			{
				this.WriteFlag(CoreFlags.IsCollapsed, true);
				return;
			}
			if (this.ReadFlag(CoreFlags.IsCollapsed) && !collapsed)
			{
				this.WriteFlag(CoreFlags.IsCollapsed, false);
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0009E53B File Offset: 0x0009CB3B
		internal void InvokeAccessKey(AccessKeyEventArgs e)
		{
			this.OnAccessKey(e);
		}

		// Token: 0x14000115 RID: 277
		// (add) Token: 0x06000B1F RID: 2847 RVA: 0x0009E544 File Offset: 0x0009CB44
		// (remove) Token: 0x06000B20 RID: 2848 RVA: 0x0009E552 File Offset: 0x0009CB52
		public event RoutedEventHandler GotFocus
		{
			add
			{
				this.AddHandler(UIElement3D.GotFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(UIElement3D.GotFocusEvent, value);
			}
		}

		// Token: 0x14000116 RID: 278
		// (add) Token: 0x06000B21 RID: 2849 RVA: 0x0009E560 File Offset: 0x0009CB60
		// (remove) Token: 0x06000B22 RID: 2850 RVA: 0x0009E56E File Offset: 0x0009CB6E
		public event RoutedEventHandler LostFocus
		{
			add
			{
				this.AddHandler(UIElement3D.LostFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(UIElement3D.LostFocusEvent, value);
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0009E57C File Offset: 0x0009CB7C
		private static void IsFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			if ((bool)e.NewValue)
			{
				uielement3D.OnGotFocus(new RoutedEventArgs(UIElement3D.GotFocusEvent, uielement3D));
				return;
			}
			uielement3D.OnLostFocus(new RoutedEventArgs(UIElement3D.LostFocusEvent, uielement3D));
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0009E5C1 File Offset: 0x0009CBC1
		protected virtual void OnGotFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0009E5C1 File Offset: 0x0009CBC1
		protected virtual void OnLostFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0009E5CA File Offset: 0x0009CBCA
		public bool IsFocused
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.IsFocusedProperty);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0009E5DC File Offset: 0x0009CBDC
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0009E5EE File Offset: 0x0009CBEE
		public bool IsEnabled
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.IsEnabledProperty);
			}
			set
			{
				base.SetValue(UIElement3D.IsEnabledProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x14000117 RID: 279
		// (add) Token: 0x06000B29 RID: 2857 RVA: 0x0009E601 File Offset: 0x0009CC01
		// (remove) Token: 0x06000B2A RID: 2858 RVA: 0x0009E60F File Offset: 0x0009CC0F
		public event DependencyPropertyChangedEventHandler IsEnabledChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsEnabledChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsEnabledChangedKey, value);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00087B3A File Offset: 0x0008613A
		protected virtual bool IsEnabledCore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0009E620 File Offset: 0x0009CC20
		private static object CoerceIsEnabled(DependencyObject d, object value)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			if (!(bool)value)
			{
				return BooleanBoxes.FalseBox;
			}
			DependencyObject dependencyObject = uielement3D.GetUIParentCore() as ContentElement;
			if (dependencyObject == null)
			{
				dependencyObject = InputElement.GetContainingUIElement(uielement3D.InternalVisualParent);
			}
			if (dependencyObject == null || (bool)dependencyObject.GetValue(UIElement.IsEnabledProperty))
			{
				return BooleanBoxes.Box(uielement3D.IsEnabledCore);
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0009E684 File Offset: 0x0009CC84
		private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			uielement3D.RaiseDependencyPropertyChanged(UIElement.IsEnabledChangedKey, e);
			uielement3D.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
			AutomationPeer automationPeer = uielement3D.GetAutomationPeer();
			if (automationPeer != null)
			{
				automationPeer.InvalidatePeer();
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0009E6C4 File Offset: 0x0009CCC4
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x0009E6D6 File Offset: 0x0009CCD6
		public bool IsHitTestVisible
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.IsHitTestVisibleProperty);
			}
			set
			{
				base.SetValue(UIElement3D.IsHitTestVisibleProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x14000118 RID: 280
		// (add) Token: 0x06000B30 RID: 2864 RVA: 0x0009E6E9 File Offset: 0x0009CCE9
		// (remove) Token: 0x06000B31 RID: 2865 RVA: 0x0009E6F7 File Offset: 0x0009CCF7
		public event DependencyPropertyChangedEventHandler IsHitTestVisibleChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement3D.IsHitTestVisibleChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement3D.IsHitTestVisibleChangedKey, value);
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0009E708 File Offset: 0x0009CD08
		private static object CoerceIsHitTestVisible(DependencyObject d, object value)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			if (!(bool)value)
			{
				return BooleanBoxes.FalseBox;
			}
			DependencyObject containingUIElement = InputElement.GetContainingUIElement(uielement3D.InternalVisualParent);
			if (containingUIElement == null || UIElementHelper.IsHitTestVisible(containingUIElement))
			{
				return BooleanBoxes.TrueBox;
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0009E74C File Offset: 0x0009CD4C
		private static void OnIsHitTestVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			uielement3D.RaiseDependencyPropertyChanged(UIElement3D.IsHitTestVisibleChangedKey, e);
			uielement3D.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0009E771 File Offset: 0x0009CD71
		public bool IsVisible
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsVisibleCache);
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0009E77E File Offset: 0x0009CD7E
		private static object GetIsVisible(DependencyObject d, out BaseValueSourceInternal source)
		{
			source = BaseValueSourceInternal.Local;
			if (!((UIElement3D)d).IsVisible)
			{
				return BooleanBoxes.FalseBox;
			}
			return BooleanBoxes.TrueBox;
		}

		// Token: 0x14000119 RID: 281
		// (add) Token: 0x06000B36 RID: 2870 RVA: 0x0009E79C File Offset: 0x0009CD9C
		// (remove) Token: 0x06000B37 RID: 2871 RVA: 0x0009E7AA File Offset: 0x0009CDAA
		public event DependencyPropertyChangedEventHandler IsVisibleChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsVisibleChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsVisibleChangedKey, value);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0009E7B8 File Offset: 0x0009CDB8
		internal void UpdateIsVisibleCache()
		{
			bool flag = this.Visibility == Visibility.Visible;
			if (flag)
			{
				bool flag2 = false;
				DependencyObject containingUIElement = InputElement.GetContainingUIElement(base.InternalVisualParent);
				if (containingUIElement != null)
				{
					flag2 = UIElementHelper.IsVisible(containingUIElement);
				}
				else if (PresentationSource.CriticalFromVisual(this) != null)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					flag = false;
				}
			}
			if (flag != this.IsVisible)
			{
				this.WriteFlag(CoreFlags.IsVisibleCache, flag);
				base.NotifyPropertyChange(new DependencyPropertyChangedEventArgs(UIElement3D.IsVisibleProperty, UIElement3D._isVisibleMetadata, !flag, flag));
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0009E834 File Offset: 0x0009CE34
		private static void OnIsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement3D uielement3D = (UIElement3D)d;
			uielement3D.RaiseDependencyPropertyChanged(UIElement3D.IsVisibleChangedKey, e);
			uielement3D.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0009E859 File Offset: 0x0009CE59
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x0009E86B File Offset: 0x0009CE6B
		public bool Focusable
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.FocusableProperty);
			}
			set
			{
				base.SetValue(UIElement3D.FocusableProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x1400011A RID: 282
		// (add) Token: 0x06000B3C RID: 2876 RVA: 0x0009E87E File Offset: 0x0009CE7E
		// (remove) Token: 0x06000B3D RID: 2877 RVA: 0x0009E88C File Offset: 0x0009CE8C
		public event DependencyPropertyChangedEventHandler FocusableChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.FocusableChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.FocusableChangedKey, value);
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0009E89A File Offset: 0x0009CE9A
		private static void OnFocusableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement3D)d).RaiseDependencyPropertyChanged(UIElement.FocusableChangedKey, e);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected virtual AutomationPeer OnCreateAutomationPeer()
		{
			return null;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0009E8B0 File Offset: 0x0009CEB0
		internal AutomationPeer CreateAutomationPeer()
		{
			base.VerifyAccess();
			AutomationPeer automationPeer;
			if (this.HasAutomationPeer)
			{
				automationPeer = UIElement3D.AutomationPeerField.GetValue(this);
			}
			else
			{
				automationPeer = this.OnCreateAutomationPeer();
				if (automationPeer != null)
				{
					UIElement3D.AutomationPeerField.SetValue(this, automationPeer);
					this.HasAutomationPeer = true;
				}
			}
			return automationPeer;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0009E8F9 File Offset: 0x0009CEF9
		internal AutomationPeer GetAutomationPeer()
		{
			base.VerifyAccess();
			if (this.HasAutomationPeer)
			{
				return UIElement3D.AutomationPeerField.GetValue(this);
			}
			return null;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0009E918 File Offset: 0x0009CF18
		internal void AddSynchronizedInputPreOpportunityHandler(EventRoute route, RoutedEventArgs args)
		{
			if (InputManager.IsSynchronizedInput && SynchronizedInputHelper.IsListening(this, args))
			{
				RoutedEventHandler eventHandler = new RoutedEventHandler(this.SynchronizedInputPreOpportunityHandler);
				SynchronizedInputHelper.AddHandlerToRoute(this, route, eventHandler, false);
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0009E94C File Offset: 0x0009CF4C
		internal void AddSynchronizedInputPostOpportunityHandler(EventRoute route, RoutedEventArgs args)
		{
			if (InputManager.IsSynchronizedInput)
			{
				if (SynchronizedInputHelper.IsListening(this, args))
				{
					RoutedEventHandler eventHandler = new RoutedEventHandler(this.SynchronizedInputPostOpportunityHandler);
					SynchronizedInputHelper.AddHandlerToRoute(this, route, eventHandler, true);
					return;
				}
				SynchronizedInputHelper.AddParentPreOpportunityHandler(this, route, args);
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000926E8 File Offset: 0x00090CE8
		internal void SynchronizedInputPreOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (!args.Handled)
			{
				SynchronizedInputHelper.PreOpportunityHandler(sender, args);
			}
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000926F9 File Offset: 0x00090CF9
		internal void SynchronizedInputPostOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (args.Handled && InputManager.SynchronizedInputState == SynchronizedInputStates.HadOpportunity)
			{
				SynchronizedInputHelper.PostOpportunityHandler(sender, args);
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00092712 File Offset: 0x00090D12
		internal bool StartListeningSynchronizedInput(SynchronizedInputType inputType)
		{
			if (InputManager.IsSynchronizedInput)
			{
				return false;
			}
			InputManager.StartListeningSynchronizedInput(this, inputType);
			return true;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00092726 File Offset: 0x00090D26
		internal void CancelSynchronizedInput()
		{
			InputManager.CancelSynchronizedInput();
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0009E988 File Offset: 0x0009CF88
		private void RaiseDependencyPropertyChanged(EventPrivateKey key, DependencyPropertyChangedEventArgs args)
		{
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				Delegate @delegate = eventHandlersStore.Get(key);
				if (@delegate != null)
				{
					((DependencyPropertyChangedEventHandler)@delegate)(this, args);
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0009E9B7 File Offset: 0x0009CFB7
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0009E9D8 File Offset: 0x0009CFD8
		private Visibility VisibilityCache
		{
			get
			{
				if (base.CheckFlagsAnd(VisualFlags.VisibilityCache_Visible))
				{
					return Visibility.Visible;
				}
				if (base.CheckFlagsAnd(VisualFlags.VisibilityCache_TakesSpace))
				{
					return Visibility.Hidden;
				}
				return Visibility.Collapsed;
			}
			set
			{
				switch (value)
				{
				case Visibility.Visible:
					base.SetFlags(true, VisualFlags.VisibilityCache_Visible);
					base.SetFlags(false, VisualFlags.VisibilityCache_TakesSpace);
					return;
				case Visibility.Hidden:
					base.SetFlags(false, VisualFlags.VisibilityCache_Visible);
					base.SetFlags(true, VisualFlags.VisibilityCache_TakesSpace);
					return;
				case Visibility.Collapsed:
					base.SetFlags(false, VisualFlags.VisibilityCache_Visible);
					base.SetFlags(false, VisualFlags.VisibilityCache_TakesSpace);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0009EA44 File Offset: 0x0009D044
		internal static void InvalidateForceInheritPropertyOnChildren(Visual3D v, DependencyProperty property)
		{
			int internalVisual2DOr3DChildrenCount = v.InternalVisual2DOr3DChildrenCount;
			for (int i = 0; i < internalVisual2DOr3DChildrenCount; i++)
			{
				DependencyObject dependencyObject = v.InternalGet2DOr3DVisualChild(i);
				if (dependencyObject != null)
				{
					UIElement uielement = dependencyObject as UIElement;
					UIElement3D uielement3D = dependencyObject as UIElement3D;
					if (uielement3D != null)
					{
						if (property == UIElement3D.IsVisibleProperty)
						{
							uielement3D.UpdateIsVisibleCache();
						}
						else
						{
							uielement3D.CoerceValue(property);
						}
					}
					else if (uielement != null)
					{
						if (property == UIElement3D.IsVisibleProperty)
						{
							uielement.UpdateIsVisibleCache();
						}
						else
						{
							uielement.CoerceValue(property);
						}
					}
					else if (dependencyObject is Visual)
					{
						((Visual)dependencyObject).InvalidateForceInheritPropertyOnChildren(property);
					}
					else
					{
						((Visual3D)dependencyObject).InvalidateForceInheritPropertyOnChildren(property);
					}
				}
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0009EADB File Offset: 0x0009D0DB
		public bool AreAnyTouchesOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesOverCache);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0009EAE8 File Offset: 0x0009D0E8
		public bool AreAnyTouchesDirectlyOver
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.AreAnyTouchesDirectlyOverProperty);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0009EAFA File Offset: 0x0009D0FA
		public bool AreAnyTouchesCapturedWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesCapturedWithinCache);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0009EB07 File Offset: 0x0009D107
		public bool AreAnyTouchesCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement3D.AreAnyTouchesCapturedProperty);
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00092B06 File Offset: 0x00091106
		public bool CaptureTouch(TouchDevice touchDevice)
		{
			if (touchDevice == null)
			{
				throw new ArgumentNullException("touchDevice");
			}
			return touchDevice.Capture(this);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00092B1D File Offset: 0x0009111D
		public bool ReleaseTouchCapture(TouchDevice touchDevice)
		{
			if (touchDevice == null)
			{
				throw new ArgumentNullException("touchDevice");
			}
			if (touchDevice.Captured == this)
			{
				touchDevice.Capture(null);
				return true;
			}
			return false;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00092B41 File Offset: 0x00091141
		public void ReleaseAllTouchCaptures()
		{
			TouchDevice.ReleaseAllCaptures(this);
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00092B49 File Offset: 0x00091149
		public IEnumerable<TouchDevice> TouchesCaptured
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, false);
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00092B52 File Offset: 0x00091152
		public IEnumerable<TouchDevice> TouchesCapturedWithin
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, true);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x00092B5B File Offset: 0x0009115B
		public IEnumerable<TouchDevice> TouchesOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, true);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00092B64 File Offset: 0x00091164
		public IEnumerable<TouchDevice> TouchesDirectlyOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, false);
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0009EB19 File Offset: 0x0009D119
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x0009EB26 File Offset: 0x0009D126
		internal bool HasAutomationPeer
		{
			get
			{
				return this.ReadFlag(CoreFlags.HasAutomationPeer);
			}
			set
			{
				this.WriteFlag(CoreFlags.HasAutomationPeer, value);
			}
		}

		// Token: 0x040006A8 RID: 1704
		private static readonly Type _typeofThis = typeof(UIElement3D);

		// Token: 0x040006F4 RID: 1780
		public static readonly DependencyProperty IsMouseDirectlyOverProperty;

		// Token: 0x040006F5 RID: 1781
		public static readonly DependencyProperty IsMouseOverProperty;

		// Token: 0x040006F6 RID: 1782
		public static readonly DependencyProperty IsStylusOverProperty;

		// Token: 0x040006F7 RID: 1783
		public static readonly DependencyProperty IsKeyboardFocusWithinProperty;

		// Token: 0x040006F8 RID: 1784
		public static readonly DependencyProperty IsMouseCapturedProperty;

		// Token: 0x040006F9 RID: 1785
		public static readonly DependencyProperty IsMouseCaptureWithinProperty;

		// Token: 0x040006FA RID: 1786
		public static readonly DependencyProperty IsStylusDirectlyOverProperty;

		// Token: 0x040006FB RID: 1787
		public static readonly DependencyProperty IsStylusCapturedProperty;

		// Token: 0x040006FC RID: 1788
		public static readonly DependencyProperty IsStylusCaptureWithinProperty;

		// Token: 0x040006FD RID: 1789
		public static readonly DependencyProperty IsKeyboardFocusedProperty;

		// Token: 0x040006FE RID: 1790
		public static readonly DependencyProperty AreAnyTouchesDirectlyOverProperty;

		// Token: 0x040006FF RID: 1791
		public static readonly DependencyProperty AreAnyTouchesOverProperty;

		// Token: 0x04000700 RID: 1792
		public static readonly DependencyProperty AreAnyTouchesCapturedProperty;

		// Token: 0x04000701 RID: 1793
		public static readonly DependencyProperty AreAnyTouchesCapturedWithinProperty;

		// Token: 0x04000702 RID: 1794
		private CoreFlags _flags;

		// Token: 0x04000703 RID: 1795
		public static readonly DependencyProperty AllowDropProperty;

		// Token: 0x04000704 RID: 1796
		[CommonDependencyProperty]
		public static readonly DependencyProperty VisibilityProperty;

		// Token: 0x04000707 RID: 1799
		public static readonly DependencyProperty IsFocusedProperty;

		// Token: 0x04000708 RID: 1800
		[CommonDependencyProperty]
		public static readonly DependencyProperty IsEnabledProperty;

		// Token: 0x04000709 RID: 1801
		public static readonly DependencyProperty IsHitTestVisibleProperty;

		// Token: 0x0400070A RID: 1802
		internal static readonly EventPrivateKey IsHitTestVisibleChangedKey;

		// Token: 0x0400070B RID: 1803
		private static PropertyMetadata _isVisibleMetadata;

		// Token: 0x0400070C RID: 1804
		public static readonly DependencyProperty IsVisibleProperty;

		// Token: 0x0400070D RID: 1805
		internal static readonly EventPrivateKey IsVisibleChangedKey;

		// Token: 0x0400070E RID: 1806
		[CommonDependencyProperty]
		public static readonly DependencyProperty FocusableProperty;

		// Token: 0x0400070F RID: 1807
		private readonly Visual3DCollection _children;

		// Token: 0x04000710 RID: 1808
		private bool _renderRequestPosted;

		// Token: 0x04000711 RID: 1809
		internal static readonly UncommonField<EventHandlersStore> EventHandlersStoreField;

		// Token: 0x04000712 RID: 1810
		internal static readonly UncommonField<InputBindingCollection> InputBindingCollectionField;

		// Token: 0x04000713 RID: 1811
		internal static readonly UncommonField<CommandBindingCollection> CommandBindingCollectionField;

		// Token: 0x04000714 RID: 1812
		private static readonly UncommonField<AutomationPeer> AutomationPeerField;
	}
}
