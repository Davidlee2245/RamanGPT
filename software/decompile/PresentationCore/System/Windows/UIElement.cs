using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Input.StylusPlugIns;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Effects;
using System.Windows.Media.Media3D;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.KnownBoxes;
using MS.Internal.Media;
using MS.Internal.PresentationCore;
using MS.Utility;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x020000DE RID: 222
	[UidProperty("Uid")]
	public class UIElement : Visual, IAnimatable, IInputElement
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0009426F File Offset: 0x0009286F
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock)
		{
			this.ApplyAnimationClock(dp, clock, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00090B0C File Offset: 0x0008F10C
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (clock != null && !AnimationStorage.IsAnimationValid(dp, clock.Timeline))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					clock.Timeline.GetType(),
					dp.Name,
					dp.PropertyType
				}), "clock");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.ApplyAnimationClock(this, dp, clock, handoffBehavior);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0009427A File Offset: 0x0009287A
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation)
		{
			this.BeginAnimation(dp, animation, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00090C00 File Offset: 0x0008F200
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (animation != null && !AnimationStorage.IsAnimationValid(dp, animation))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					animation.GetType(),
					dp.Name,
					dp.PropertyType
				}), "animation");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.BeginAnimation(this, dp, animation, handoffBehavior);
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00090CDF File Offset: 0x0008F2DF
		public bool HasAnimatedProperties
		{
			get
			{
				base.VerifyAccess();
				return base.IAnimatable_HasAnimatedProperties;
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00090CF0 File Offset: 0x0008F2F0
		public object GetAnimationBaseValue(DependencyProperty dp)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			return base.GetValueEntry(base.LookupEntry(dp.GlobalIndex), dp, null, RequestFlags.AnimationBaseValue).Value;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00090D28 File Offset: 0x0008F328
		internal sealed override void EvaluateAnimatedValueCore(DependencyProperty dp, PropertyMetadata metadata, ref EffectiveValueEntry entry)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				AnimationStorage storage = AnimationStorage.GetStorage(this, dp);
				if (storage != null)
				{
					storage.EvaluateAnimatedValue(metadata, ref entry);
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00094288 File Offset: 0x00092888
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public InputBindingCollection InputBindings
		{
			get
			{
				base.VerifyAccess();
				InputBindingCollection inputBindingCollection = UIElement.InputBindingCollectionField.GetValue(this);
				if (inputBindingCollection == null)
				{
					inputBindingCollection = new InputBindingCollection(this);
					UIElement.InputBindingCollectionField.SetValue(this, inputBindingCollection);
				}
				return inputBindingCollection;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x000942BE File Offset: 0x000928BE
		internal InputBindingCollection InputBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return UIElement.InputBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000942D4 File Offset: 0x000928D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInputBindings()
		{
			InputBindingCollection value = UIElement.InputBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x000942FC File Offset: 0x000928FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandBindingCollection CommandBindings
		{
			get
			{
				base.VerifyAccess();
				CommandBindingCollection commandBindingCollection = UIElement.CommandBindingCollectionField.GetValue(this);
				if (commandBindingCollection == null)
				{
					commandBindingCollection = new CommandBindingCollection();
					UIElement.CommandBindingCollectionField.SetValue(this, commandBindingCollection);
				}
				return commandBindingCollection;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00094331 File Offset: 0x00092931
		internal CommandBindingCollection CommandBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return UIElement.CommandBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00094344 File Offset: 0x00092944
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommandBindings()
		{
			CommandBindingCollection value = UIElement.CommandBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BuildRouteCore(EventRoute route, RoutedEventArgs args)
		{
			return false;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00090E34 File Offset: 0x0008F434
		internal void BuildRoute(EventRoute route, RoutedEventArgs args)
		{
			UIElement.BuildRouteHelper(this, route, args);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00090E3E File Offset: 0x0008F43E
		public void RaiseEvent(RoutedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			e.ClearUserInitiated();
			UIElement.RaiseEventImpl(this, e);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0009436C File Offset: 0x0009296C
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

		// Token: 0x060006AA RID: 1706 RVA: 0x00090E84 File Offset: 0x0008F484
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

		// Token: 0x060006AB RID: 1707 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual object AdjustEventSource(RoutedEventArgs args)
		{
			return null;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00094394 File Offset: 0x00092994
		public void AddHandler(RoutedEvent routedEvent, Delegate handler)
		{
			this.AddHandler(routedEvent, handler, false);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000943A0 File Offset: 0x000929A0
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

		// Token: 0x060006AE RID: 1710 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnAddHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00094400 File Offset: 0x00092A00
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
					UIElement.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnRemoveHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0009447B File Offset: 0x00092A7B
		private void EventHandlersStoreAdd(EventPrivateKey key, Delegate handler)
		{
			this.EnsureEventHandlersStore();
			this.EventHandlersStore.Add(key, handler);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00094490 File Offset: 0x00092A90
		private void EventHandlersStoreRemove(EventPrivateKey key, Delegate handler)
		{
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				eventHandlersStore.Remove(key, handler);
				if (eventHandlersStore.Count == 0)
				{
					UIElement.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x000944D0 File Offset: 0x00092AD0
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

		// Token: 0x060006B4 RID: 1716 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddToEventRouteCore(EventRoute route, RoutedEventArgs args)
		{
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000945B5 File Offset: 0x00092BB5
		internal EventHandlersStore EventHandlersStore
		{
			[FriendAccessAllowed]
			get
			{
				if (!this.ReadFlag(CoreFlags.ExistsEventHandlersStore))
				{
					return null;
				}
				return UIElement.EventHandlersStoreField.GetValue(this);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000945D1 File Offset: 0x00092BD1
		[FriendAccessAllowed]
		internal void EnsureEventHandlersStore()
		{
			if (this.EventHandlersStore == null)
			{
				UIElement.EventHandlersStoreField.SetValue(this, new EventHandlersStore());
				this.WriteFlag(CoreFlags.ExistsEventHandlersStore, true);
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0009112B File Offset: 0x0008F72B
		internal virtual bool InvalidateAutomationAncestorsCore(Stack<DependencyObject> branchNodeStack, out bool continuePastVisualTree)
		{
			continuePastVisualTree = false;
			return true;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000945F8 File Offset: 0x00092BF8
		internal static void RegisterEvents(Type type)
		{
			EventManager.RegisterClassHandler(type, Mouse.PreviewMouseDownEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseDownThunk), true);
			EventManager.RegisterClassHandler(type, Mouse.MouseDownEvent, new MouseButtonEventHandler(UIElement.OnMouseDownThunk), true);
			EventManager.RegisterClassHandler(type, Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseUpThunk), true);
			EventManager.RegisterClassHandler(type, Mouse.MouseUpEvent, new MouseButtonEventHandler(UIElement.OnMouseUpThunk), true);
			EventManager.RegisterClassHandler(type, UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseLeftButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler(UIElement.OnMouseLeftButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.PreviewMouseLeftButtonUpEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseLeftButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(UIElement.OnMouseLeftButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.PreviewMouseRightButtonDownEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseRightButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.MouseRightButtonDownEvent, new MouseButtonEventHandler(UIElement.OnMouseRightButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.PreviewMouseRightButtonUpEvent, new MouseButtonEventHandler(UIElement.OnPreviewMouseRightButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, UIElement.MouseRightButtonUpEvent, new MouseButtonEventHandler(UIElement.OnMouseRightButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.PreviewMouseMoveEvent, new MouseEventHandler(UIElement.OnPreviewMouseMoveThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.MouseMoveEvent, new MouseEventHandler(UIElement.OnMouseMoveThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.PreviewMouseWheelEvent, new MouseWheelEventHandler(UIElement.OnPreviewMouseWheelThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.MouseWheelEvent, new MouseWheelEventHandler(UIElement.OnMouseWheelThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.MouseEnterEvent, new MouseEventHandler(UIElement.OnMouseEnterThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.MouseLeaveEvent, new MouseEventHandler(UIElement.OnMouseLeaveThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.GotMouseCaptureEvent, new MouseEventHandler(UIElement.OnGotMouseCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.LostMouseCaptureEvent, new MouseEventHandler(UIElement.OnLostMouseCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Mouse.QueryCursorEvent, new QueryCursorEventHandler(UIElement.OnQueryCursorThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusDownEvent, new StylusDownEventHandler(UIElement.OnPreviewStylusDownThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusDownEvent, new StylusDownEventHandler(UIElement.OnStylusDownThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusUpEvent, new StylusEventHandler(UIElement.OnPreviewStylusUpThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusUpEvent, new StylusEventHandler(UIElement.OnStylusUpThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusMoveEvent, new StylusEventHandler(UIElement.OnPreviewStylusMoveThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusMoveEvent, new StylusEventHandler(UIElement.OnStylusMoveThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusInAirMoveEvent, new StylusEventHandler(UIElement.OnPreviewStylusInAirMoveThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusInAirMoveEvent, new StylusEventHandler(UIElement.OnStylusInAirMoveThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusEnterEvent, new StylusEventHandler(UIElement.OnStylusEnterThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusLeaveEvent, new StylusEventHandler(UIElement.OnStylusLeaveThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusInRangeEvent, new StylusEventHandler(UIElement.OnPreviewStylusInRangeThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusInRangeEvent, new StylusEventHandler(UIElement.OnStylusInRangeThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusOutOfRangeEvent, new StylusEventHandler(UIElement.OnPreviewStylusOutOfRangeThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusOutOfRangeEvent, new StylusEventHandler(UIElement.OnStylusOutOfRangeThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusSystemGestureEvent, new StylusSystemGestureEventHandler(UIElement.OnPreviewStylusSystemGestureThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusSystemGestureEvent, new StylusSystemGestureEventHandler(UIElement.OnStylusSystemGestureThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.GotStylusCaptureEvent, new StylusEventHandler(UIElement.OnGotStylusCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.LostStylusCaptureEvent, new StylusEventHandler(UIElement.OnLostStylusCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusButtonDownEvent, new StylusButtonEventHandler(UIElement.OnStylusButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.StylusButtonUpEvent, new StylusButtonEventHandler(UIElement.OnStylusButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusButtonDownEvent, new StylusButtonEventHandler(UIElement.OnPreviewStylusButtonDownThunk), false);
			EventManager.RegisterClassHandler(type, Stylus.PreviewStylusButtonUpEvent, new StylusButtonEventHandler(UIElement.OnPreviewStylusButtonUpThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.PreviewKeyDownEvent, new KeyEventHandler(UIElement.OnPreviewKeyDownThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.KeyDownEvent, new KeyEventHandler(UIElement.OnKeyDownThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.PreviewKeyUpEvent, new KeyEventHandler(UIElement.OnPreviewKeyUpThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.KeyUpEvent, new KeyEventHandler(UIElement.OnKeyUpThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.PreviewGotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(UIElement.OnPreviewGotKeyboardFocusThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(UIElement.OnGotKeyboardFocusThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.PreviewLostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(UIElement.OnPreviewLostKeyboardFocusThunk), false);
			EventManager.RegisterClassHandler(type, Keyboard.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(UIElement.OnLostKeyboardFocusThunk), false);
			EventManager.RegisterClassHandler(type, TextCompositionManager.PreviewTextInputEvent, new TextCompositionEventHandler(UIElement.OnPreviewTextInputThunk), false);
			EventManager.RegisterClassHandler(type, TextCompositionManager.TextInputEvent, new TextCompositionEventHandler(UIElement.OnTextInputThunk), false);
			EventManager.RegisterClassHandler(type, CommandManager.PreviewExecutedEvent, new ExecutedRoutedEventHandler(UIElement.OnPreviewExecutedThunk), false);
			EventManager.RegisterClassHandler(type, CommandManager.ExecutedEvent, new ExecutedRoutedEventHandler(UIElement.OnExecutedThunk), false);
			EventManager.RegisterClassHandler(type, CommandManager.PreviewCanExecuteEvent, new CanExecuteRoutedEventHandler(UIElement.OnPreviewCanExecuteThunk), false);
			EventManager.RegisterClassHandler(type, CommandManager.CanExecuteEvent, new CanExecuteRoutedEventHandler(UIElement.OnCanExecuteThunk), false);
			EventManager.RegisterClassHandler(type, CommandDevice.CommandDeviceEvent, new CommandDeviceEventHandler(UIElement.OnCommandDeviceThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewQueryContinueDragEvent, new QueryContinueDragEventHandler(UIElement.OnPreviewQueryContinueDragThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.QueryContinueDragEvent, new QueryContinueDragEventHandler(UIElement.OnQueryContinueDragThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewGiveFeedbackEvent, new GiveFeedbackEventHandler(UIElement.OnPreviewGiveFeedbackThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.GiveFeedbackEvent, new GiveFeedbackEventHandler(UIElement.OnGiveFeedbackThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewDragEnterEvent, new DragEventHandler(UIElement.OnPreviewDragEnterThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.DragEnterEvent, new DragEventHandler(UIElement.OnDragEnterThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewDragOverEvent, new DragEventHandler(UIElement.OnPreviewDragOverThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.DragOverEvent, new DragEventHandler(UIElement.OnDragOverThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewDragLeaveEvent, new DragEventHandler(UIElement.OnPreviewDragLeaveThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.DragLeaveEvent, new DragEventHandler(UIElement.OnDragLeaveThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.PreviewDropEvent, new DragEventHandler(UIElement.OnPreviewDropThunk), false);
			EventManager.RegisterClassHandler(type, DragDrop.DropEvent, new DragEventHandler(UIElement.OnDropThunk), false);
			EventManager.RegisterClassHandler(type, Touch.PreviewTouchDownEvent, new EventHandler<TouchEventArgs>(UIElement.OnPreviewTouchDownThunk), false);
			EventManager.RegisterClassHandler(type, Touch.TouchDownEvent, new EventHandler<TouchEventArgs>(UIElement.OnTouchDownThunk), false);
			EventManager.RegisterClassHandler(type, Touch.PreviewTouchMoveEvent, new EventHandler<TouchEventArgs>(UIElement.OnPreviewTouchMoveThunk), false);
			EventManager.RegisterClassHandler(type, Touch.TouchMoveEvent, new EventHandler<TouchEventArgs>(UIElement.OnTouchMoveThunk), false);
			EventManager.RegisterClassHandler(type, Touch.PreviewTouchUpEvent, new EventHandler<TouchEventArgs>(UIElement.OnPreviewTouchUpThunk), false);
			EventManager.RegisterClassHandler(type, Touch.TouchUpEvent, new EventHandler<TouchEventArgs>(UIElement.OnTouchUpThunk), false);
			EventManager.RegisterClassHandler(type, Touch.GotTouchCaptureEvent, new EventHandler<TouchEventArgs>(UIElement.OnGotTouchCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Touch.LostTouchCaptureEvent, new EventHandler<TouchEventArgs>(UIElement.OnLostTouchCaptureThunk), false);
			EventManager.RegisterClassHandler(type, Touch.TouchEnterEvent, new EventHandler<TouchEventArgs>(UIElement.OnTouchEnterThunk), false);
			EventManager.RegisterClassHandler(type, Touch.TouchLeaveEvent, new EventHandler<TouchEventArgs>(UIElement.OnTouchLeaveThunk), false);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00094D88 File Offset: 0x00093388
		private static void OnPreviewMouseDownThunk(object sender, MouseButtonEventArgs e)
		{
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnPreviewMouseDown(e);
				}
				else
				{
					ContentElement contentElement = sender as ContentElement;
					if (contentElement != null)
					{
						contentElement.OnPreviewMouseDown(e);
					}
					else
					{
						((UIElement3D)sender).OnPreviewMouseDown(e);
					}
				}
			}
			UIElement.CrackMouseButtonEventAndReRaiseEvent((DependencyObject)sender, e);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00094DDC File Offset: 0x000933DC
		private static void OnMouseDownThunk(object sender, MouseButtonEventArgs e)
		{
			if (!e.Handled)
			{
				CommandManager.TranslateInput((IInputElement)sender, e);
			}
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnMouseDown(e);
				}
				else
				{
					ContentElement contentElement = sender as ContentElement;
					if (contentElement != null)
					{
						contentElement.OnMouseDown(e);
					}
					else
					{
						((UIElement3D)sender).OnMouseDown(e);
					}
				}
			}
			UIElement.CrackMouseButtonEventAndReRaiseEvent((DependencyObject)sender, e);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00094E44 File Offset: 0x00093444
		private static void OnPreviewMouseUpThunk(object sender, MouseButtonEventArgs e)
		{
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnPreviewMouseUp(e);
				}
				else
				{
					ContentElement contentElement = sender as ContentElement;
					if (contentElement != null)
					{
						contentElement.OnPreviewMouseUp(e);
					}
					else
					{
						((UIElement3D)sender).OnPreviewMouseUp(e);
					}
				}
			}
			UIElement.CrackMouseButtonEventAndReRaiseEvent((DependencyObject)sender, e);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00094E98 File Offset: 0x00093498
		private static void OnMouseUpThunk(object sender, MouseButtonEventArgs e)
		{
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnMouseUp(e);
				}
				else
				{
					ContentElement contentElement = sender as ContentElement;
					if (contentElement != null)
					{
						contentElement.OnMouseUp(e);
					}
					else
					{
						((UIElement3D)sender).OnMouseUp(e);
					}
				}
			}
			UIElement.CrackMouseButtonEventAndReRaiseEvent((DependencyObject)sender, e);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00094EEC File Offset: 0x000934EC
		private static void OnPreviewMouseLeftButtonDownThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseLeftButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseLeftButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseLeftButtonDown(e);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00094F3C File Offset: 0x0009353C
		private static void OnMouseLeftButtonDownThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseLeftButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseLeftButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnMouseLeftButtonDown(e);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00094F8C File Offset: 0x0009358C
		private static void OnPreviewMouseLeftButtonUpThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseLeftButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseLeftButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseLeftButtonUp(e);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00094FDC File Offset: 0x000935DC
		private static void OnMouseLeftButtonUpThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseLeftButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseLeftButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnMouseLeftButtonUp(e);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0009502C File Offset: 0x0009362C
		private static void OnPreviewMouseRightButtonDownThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseRightButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseRightButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseRightButtonDown(e);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0009507C File Offset: 0x0009367C
		private static void OnMouseRightButtonDownThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseRightButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseRightButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnMouseRightButtonDown(e);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000950CC File Offset: 0x000936CC
		private static void OnPreviewMouseRightButtonUpThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseRightButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseRightButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseRightButtonUp(e);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0009511C File Offset: 0x0009371C
		private static void OnMouseRightButtonUpThunk(object sender, MouseButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseRightButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseRightButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnMouseRightButtonUp(e);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0009516C File Offset: 0x0009376C
		private static void OnPreviewMouseMoveThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseMove(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseMove(e);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000951BC File Offset: 0x000937BC
		private static void OnMouseMoveThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseMove(e);
				return;
			}
			((UIElement3D)sender).OnMouseMove(e);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0009520C File Offset: 0x0009380C
		private static void OnPreviewMouseWheelThunk(object sender, MouseWheelEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewMouseWheel(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewMouseWheel(e);
				return;
			}
			((UIElement3D)sender).OnPreviewMouseWheel(e);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0009525C File Offset: 0x0009385C
		private static void OnMouseWheelThunk(object sender, MouseWheelEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.TranslateInput((IInputElement)sender, e);
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnMouseWheel(e);
					return;
				}
				ContentElement contentElement = sender as ContentElement;
				if (contentElement != null)
				{
					contentElement.OnMouseWheel(e);
					return;
				}
				((UIElement3D)sender).OnMouseWheel(e);
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000952C0 File Offset: 0x000938C0
		private static void OnMouseEnterThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseEnter(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseEnter(e);
				return;
			}
			((UIElement3D)sender).OnMouseEnter(e);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00095310 File Offset: 0x00093910
		private static void OnMouseLeaveThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnMouseLeave(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnMouseLeave(e);
				return;
			}
			((UIElement3D)sender).OnMouseLeave(e);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00095360 File Offset: 0x00093960
		private static void OnGotMouseCaptureThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnGotMouseCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnGotMouseCapture(e);
				return;
			}
			((UIElement3D)sender).OnGotMouseCapture(e);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000953B0 File Offset: 0x000939B0
		private static void OnLostMouseCaptureThunk(object sender, MouseEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnLostMouseCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnLostMouseCapture(e);
				return;
			}
			((UIElement3D)sender).OnLostMouseCapture(e);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00095400 File Offset: 0x00093A00
		private static void OnQueryCursorThunk(object sender, QueryCursorEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnQueryCursor(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnQueryCursor(e);
				return;
			}
			((UIElement3D)sender).OnQueryCursor(e);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00095450 File Offset: 0x00093A50
		private static void OnPreviewStylusDownThunk(object sender, StylusDownEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusDown(e);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000954A0 File Offset: 0x00093AA0
		private static void OnStylusDownThunk(object sender, StylusDownEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusDown(e);
				return;
			}
			((UIElement3D)sender).OnStylusDown(e);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000954F0 File Offset: 0x00093AF0
		private static void OnPreviewStylusUpThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusUp(e);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00095540 File Offset: 0x00093B40
		private static void OnStylusUpThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusUp(e);
				return;
			}
			((UIElement3D)sender).OnStylusUp(e);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00095590 File Offset: 0x00093B90
		private static void OnPreviewStylusMoveThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusMove(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusMove(e);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000955E0 File Offset: 0x00093BE0
		private static void OnStylusMoveThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusMove(e);
				return;
			}
			((UIElement3D)sender).OnStylusMove(e);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00095630 File Offset: 0x00093C30
		private static void OnPreviewStylusInAirMoveThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusInAirMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusInAirMove(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusInAirMove(e);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00095680 File Offset: 0x00093C80
		private static void OnStylusInAirMoveThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusInAirMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusInAirMove(e);
				return;
			}
			((UIElement3D)sender).OnStylusInAirMove(e);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000956D0 File Offset: 0x00093CD0
		private static void OnStylusEnterThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusEnter(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusEnter(e);
				return;
			}
			((UIElement3D)sender).OnStylusEnter(e);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00095720 File Offset: 0x00093D20
		private static void OnStylusLeaveThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusLeave(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusLeave(e);
				return;
			}
			((UIElement3D)sender).OnStylusLeave(e);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00095770 File Offset: 0x00093D70
		private static void OnPreviewStylusInRangeThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusInRange(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusInRange(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusInRange(e);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000957C0 File Offset: 0x00093DC0
		private static void OnStylusInRangeThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusInRange(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusInRange(e);
				return;
			}
			((UIElement3D)sender).OnStylusInRange(e);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00095810 File Offset: 0x00093E10
		private static void OnPreviewStylusOutOfRangeThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusOutOfRange(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusOutOfRange(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusOutOfRange(e);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00095860 File Offset: 0x00093E60
		private static void OnStylusOutOfRangeThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusOutOfRange(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusOutOfRange(e);
				return;
			}
			((UIElement3D)sender).OnStylusOutOfRange(e);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x000958B0 File Offset: 0x00093EB0
		private static void OnPreviewStylusSystemGestureThunk(object sender, StylusSystemGestureEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusSystemGesture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusSystemGesture(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusSystemGesture(e);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00095900 File Offset: 0x00093F00
		private static void OnStylusSystemGestureThunk(object sender, StylusSystemGestureEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusSystemGesture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusSystemGesture(e);
				return;
			}
			((UIElement3D)sender).OnStylusSystemGesture(e);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00095950 File Offset: 0x00093F50
		private static void OnGotStylusCaptureThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnGotStylusCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnGotStylusCapture(e);
				return;
			}
			((UIElement3D)sender).OnGotStylusCapture(e);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x000959A0 File Offset: 0x00093FA0
		private static void OnLostStylusCaptureThunk(object sender, StylusEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnLostStylusCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnLostStylusCapture(e);
				return;
			}
			((UIElement3D)sender).OnLostStylusCapture(e);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000959F0 File Offset: 0x00093FF0
		private static void OnStylusButtonDownThunk(object sender, StylusButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnStylusButtonDown(e);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00095A40 File Offset: 0x00094040
		private static void OnStylusButtonUpThunk(object sender, StylusButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnStylusButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnStylusButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnStylusButtonUp(e);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00095A90 File Offset: 0x00094090
		private static void OnPreviewStylusButtonDownThunk(object sender, StylusButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusButtonDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusButtonDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusButtonDown(e);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00095AE0 File Offset: 0x000940E0
		private static void OnPreviewStylusButtonUpThunk(object sender, StylusButtonEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewStylusButtonUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewStylusButtonUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewStylusButtonUp(e);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00095B30 File Offset: 0x00094130
		private static void OnPreviewKeyDownThunk(object sender, KeyEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewKeyDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewKeyDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewKeyDown(e);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00095B80 File Offset: 0x00094180
		private static void OnKeyDownThunk(object sender, KeyEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.TranslateInput((IInputElement)sender, e);
			if (!e.Handled)
			{
				UIElement uielement = sender as UIElement;
				if (uielement != null)
				{
					uielement.OnKeyDown(e);
					return;
				}
				ContentElement contentElement = sender as ContentElement;
				if (contentElement != null)
				{
					contentElement.OnKeyDown(e);
					return;
				}
				((UIElement3D)sender).OnKeyDown(e);
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00095BE4 File Offset: 0x000941E4
		private static void OnPreviewKeyUpThunk(object sender, KeyEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewKeyUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewKeyUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewKeyUp(e);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00095C34 File Offset: 0x00094234
		private static void OnKeyUpThunk(object sender, KeyEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnKeyUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnKeyUp(e);
				return;
			}
			((UIElement3D)sender).OnKeyUp(e);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00095C84 File Offset: 0x00094284
		private static void OnPreviewGotKeyboardFocusThunk(object sender, KeyboardFocusChangedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewGotKeyboardFocus(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewGotKeyboardFocus(e);
				return;
			}
			((UIElement3D)sender).OnPreviewGotKeyboardFocus(e);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00095CD4 File Offset: 0x000942D4
		private static void OnGotKeyboardFocusThunk(object sender, KeyboardFocusChangedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnGotKeyboardFocus(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnGotKeyboardFocus(e);
				return;
			}
			((UIElement3D)sender).OnGotKeyboardFocus(e);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00095D24 File Offset: 0x00094324
		private static void OnPreviewLostKeyboardFocusThunk(object sender, KeyboardFocusChangedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewLostKeyboardFocus(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewLostKeyboardFocus(e);
				return;
			}
			((UIElement3D)sender).OnPreviewLostKeyboardFocus(e);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00095D74 File Offset: 0x00094374
		private static void OnLostKeyboardFocusThunk(object sender, KeyboardFocusChangedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnLostKeyboardFocus(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnLostKeyboardFocus(e);
				return;
			}
			((UIElement3D)sender).OnLostKeyboardFocus(e);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00095DC4 File Offset: 0x000943C4
		private static void OnPreviewTextInputThunk(object sender, TextCompositionEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewTextInput(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewTextInput(e);
				return;
			}
			((UIElement3D)sender).OnPreviewTextInput(e);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00095E14 File Offset: 0x00094414
		private static void OnTextInputThunk(object sender, TextCompositionEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTextInput(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTextInput(e);
				return;
			}
			((UIElement3D)sender).OnTextInput(e);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00095E64 File Offset: 0x00094464
		private static void OnPreviewExecutedThunk(object sender, ExecutedRoutedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.OnExecuted(sender, e);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00095E64 File Offset: 0x00094464
		private static void OnExecutedThunk(object sender, ExecutedRoutedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.OnExecuted(sender, e);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00095E80 File Offset: 0x00094480
		private static void OnPreviewCanExecuteThunk(object sender, CanExecuteRoutedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.OnCanExecute(sender, e);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00095E80 File Offset: 0x00094480
		private static void OnCanExecuteThunk(object sender, CanExecuteRoutedEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.OnCanExecute(sender, e);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00095E9C File Offset: 0x0009449C
		private static void OnCommandDeviceThunk(object sender, CommandDeviceEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			CommandManager.OnCommandDevice(sender, e);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00095EB8 File Offset: 0x000944B8
		private static void OnPreviewQueryContinueDragThunk(object sender, QueryContinueDragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewQueryContinueDrag(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewQueryContinueDrag(e);
				return;
			}
			((UIElement3D)sender).OnPreviewQueryContinueDrag(e);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00095F08 File Offset: 0x00094508
		private static void OnQueryContinueDragThunk(object sender, QueryContinueDragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnQueryContinueDrag(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnQueryContinueDrag(e);
				return;
			}
			((UIElement3D)sender).OnQueryContinueDrag(e);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00095F58 File Offset: 0x00094558
		private static void OnPreviewGiveFeedbackThunk(object sender, GiveFeedbackEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewGiveFeedback(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewGiveFeedback(e);
				return;
			}
			((UIElement3D)sender).OnPreviewGiveFeedback(e);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00095FA8 File Offset: 0x000945A8
		private static void OnGiveFeedbackThunk(object sender, GiveFeedbackEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnGiveFeedback(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnGiveFeedback(e);
				return;
			}
			((UIElement3D)sender).OnGiveFeedback(e);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00095FF8 File Offset: 0x000945F8
		private static void OnPreviewDragEnterThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewDragEnter(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewDragEnter(e);
				return;
			}
			((UIElement3D)sender).OnPreviewDragEnter(e);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00096048 File Offset: 0x00094648
		private static void OnDragEnterThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnDragEnter(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnDragEnter(e);
				return;
			}
			((UIElement3D)sender).OnDragEnter(e);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00096098 File Offset: 0x00094698
		private static void OnPreviewDragOverThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewDragOver(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewDragOver(e);
				return;
			}
			((UIElement3D)sender).OnPreviewDragOver(e);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000960E8 File Offset: 0x000946E8
		private static void OnDragOverThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnDragOver(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnDragOver(e);
				return;
			}
			((UIElement3D)sender).OnDragOver(e);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00096138 File Offset: 0x00094738
		private static void OnPreviewDragLeaveThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewDragLeave(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewDragLeave(e);
				return;
			}
			((UIElement3D)sender).OnPreviewDragLeave(e);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00096188 File Offset: 0x00094788
		private static void OnDragLeaveThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnDragLeave(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnDragLeave(e);
				return;
			}
			((UIElement3D)sender).OnDragLeave(e);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000961D8 File Offset: 0x000947D8
		private static void OnPreviewDropThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewDrop(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewDrop(e);
				return;
			}
			((UIElement3D)sender).OnPreviewDrop(e);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00096228 File Offset: 0x00094828
		private static void OnDropThunk(object sender, DragEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnDrop(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnDrop(e);
				return;
			}
			((UIElement3D)sender).OnDrop(e);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00096278 File Offset: 0x00094878
		private static void OnPreviewTouchDownThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewTouchDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewTouchDown(e);
				return;
			}
			((UIElement3D)sender).OnPreviewTouchDown(e);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000962C8 File Offset: 0x000948C8
		private static void OnTouchDownThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTouchDown(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTouchDown(e);
				return;
			}
			((UIElement3D)sender).OnTouchDown(e);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00096318 File Offset: 0x00094918
		private static void OnPreviewTouchMoveThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewTouchMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewTouchMove(e);
				return;
			}
			((UIElement3D)sender).OnPreviewTouchMove(e);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00096368 File Offset: 0x00094968
		private static void OnTouchMoveThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTouchMove(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTouchMove(e);
				return;
			}
			((UIElement3D)sender).OnTouchMove(e);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000963B8 File Offset: 0x000949B8
		private static void OnPreviewTouchUpThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnPreviewTouchUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnPreviewTouchUp(e);
				return;
			}
			((UIElement3D)sender).OnPreviewTouchUp(e);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00096408 File Offset: 0x00094A08
		private static void OnTouchUpThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTouchUp(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTouchUp(e);
				return;
			}
			((UIElement3D)sender).OnTouchUp(e);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00096458 File Offset: 0x00094A58
		private static void OnGotTouchCaptureThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnGotTouchCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnGotTouchCapture(e);
				return;
			}
			((UIElement3D)sender).OnGotTouchCapture(e);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000964A8 File Offset: 0x00094AA8
		private static void OnLostTouchCaptureThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnLostTouchCapture(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnLostTouchCapture(e);
				return;
			}
			((UIElement3D)sender).OnLostTouchCapture(e);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000964F8 File Offset: 0x00094AF8
		private static void OnTouchEnterThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTouchEnter(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTouchEnter(e);
				return;
			}
			((UIElement3D)sender).OnTouchEnter(e);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00096548 File Offset: 0x00094B48
		private static void OnTouchLeaveThunk(object sender, TouchEventArgs e)
		{
			Invariant.Assert(!e.Handled, "Unexpected: Event has already been handled.");
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				uielement.OnTouchLeave(e);
				return;
			}
			ContentElement contentElement = sender as ContentElement;
			if (contentElement != null)
			{
				contentElement.OnTouchLeave(e);
				return;
			}
			((UIElement3D)sender).OnTouchLeave(e);
		}

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06000709 RID: 1801 RVA: 0x00096598 File Offset: 0x00094B98
		// (remove) Token: 0x0600070A RID: 1802 RVA: 0x000965A7 File Offset: 0x00094BA7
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

		// Token: 0x0600070B RID: 1803 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x0600070C RID: 1804 RVA: 0x000965B5 File Offset: 0x00094BB5
		// (remove) Token: 0x0600070D RID: 1805 RVA: 0x000965C4 File Offset: 0x00094BC4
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

		// Token: 0x0600070E RID: 1806 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x0600070F RID: 1807 RVA: 0x000965D2 File Offset: 0x00094BD2
		// (remove) Token: 0x06000710 RID: 1808 RVA: 0x000965E1 File Offset: 0x00094BE1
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

		// Token: 0x06000711 RID: 1809 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06000712 RID: 1810 RVA: 0x000965EF File Offset: 0x00094BEF
		// (remove) Token: 0x06000713 RID: 1811 RVA: 0x000965FE File Offset: 0x00094BFE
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

		// Token: 0x06000714 RID: 1812 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06000715 RID: 1813 RVA: 0x0009660C File Offset: 0x00094C0C
		// (remove) Token: 0x06000716 RID: 1814 RVA: 0x0009661B File Offset: 0x00094C1B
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

		// Token: 0x06000717 RID: 1815 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06000718 RID: 1816 RVA: 0x00096629 File Offset: 0x00094C29
		// (remove) Token: 0x06000719 RID: 1817 RVA: 0x00096638 File Offset: 0x00094C38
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

		// Token: 0x0600071A RID: 1818 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x0600071B RID: 1819 RVA: 0x00096646 File Offset: 0x00094C46
		// (remove) Token: 0x0600071C RID: 1820 RVA: 0x00096655 File Offset: 0x00094C55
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

		// Token: 0x0600071D RID: 1821 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x0600071E RID: 1822 RVA: 0x00096663 File Offset: 0x00094C63
		// (remove) Token: 0x0600071F RID: 1823 RVA: 0x00096672 File Offset: 0x00094C72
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

		// Token: 0x06000720 RID: 1824 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06000721 RID: 1825 RVA: 0x00096680 File Offset: 0x00094C80
		// (remove) Token: 0x06000722 RID: 1826 RVA: 0x0009668F File Offset: 0x00094C8F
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

		// Token: 0x06000723 RID: 1827 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06000724 RID: 1828 RVA: 0x0009669D File Offset: 0x00094C9D
		// (remove) Token: 0x06000725 RID: 1829 RVA: 0x000966AC File Offset: 0x00094CAC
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

		// Token: 0x06000726 RID: 1830 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06000727 RID: 1831 RVA: 0x000966BA File Offset: 0x00094CBA
		// (remove) Token: 0x06000728 RID: 1832 RVA: 0x000966C9 File Offset: 0x00094CC9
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

		// Token: 0x06000729 RID: 1833 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x0600072A RID: 1834 RVA: 0x000966D7 File Offset: 0x00094CD7
		// (remove) Token: 0x0600072B RID: 1835 RVA: 0x000966E6 File Offset: 0x00094CE6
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

		// Token: 0x0600072C RID: 1836 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x0600072D RID: 1837 RVA: 0x000966F4 File Offset: 0x00094CF4
		// (remove) Token: 0x0600072E RID: 1838 RVA: 0x00096703 File Offset: 0x00094D03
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

		// Token: 0x0600072F RID: 1839 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06000730 RID: 1840 RVA: 0x00096711 File Offset: 0x00094D11
		// (remove) Token: 0x06000731 RID: 1841 RVA: 0x00096720 File Offset: 0x00094D20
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

		// Token: 0x06000732 RID: 1842 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06000733 RID: 1843 RVA: 0x0009672E File Offset: 0x00094D2E
		// (remove) Token: 0x06000734 RID: 1844 RVA: 0x0009673D File Offset: 0x00094D3D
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

		// Token: 0x06000735 RID: 1845 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06000736 RID: 1846 RVA: 0x0009674B File Offset: 0x00094D4B
		// (remove) Token: 0x06000737 RID: 1847 RVA: 0x0009675A File Offset: 0x00094D5A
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

		// Token: 0x06000738 RID: 1848 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06000739 RID: 1849 RVA: 0x00096768 File Offset: 0x00094D68
		// (remove) Token: 0x0600073A RID: 1850 RVA: 0x00096777 File Offset: 0x00094D77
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

		// Token: 0x0600073B RID: 1851 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseEnter(MouseEventArgs e)
		{
		}

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x0600073C RID: 1852 RVA: 0x00096785 File Offset: 0x00094D85
		// (remove) Token: 0x0600073D RID: 1853 RVA: 0x00096794 File Offset: 0x00094D94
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

		// Token: 0x0600073E RID: 1854 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnMouseLeave(MouseEventArgs e)
		{
		}

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x0600073F RID: 1855 RVA: 0x000967A2 File Offset: 0x00094DA2
		// (remove) Token: 0x06000740 RID: 1856 RVA: 0x000967B1 File Offset: 0x00094DB1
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

		// Token: 0x06000741 RID: 1857 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnGotMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06000742 RID: 1858 RVA: 0x000967BF File Offset: 0x00094DBF
		// (remove) Token: 0x06000743 RID: 1859 RVA: 0x000967CE File Offset: 0x00094DCE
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

		// Token: 0x06000744 RID: 1860 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnLostMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06000745 RID: 1861 RVA: 0x000967DC File Offset: 0x00094DDC
		// (remove) Token: 0x06000746 RID: 1862 RVA: 0x000967EB File Offset: 0x00094DEB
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

		// Token: 0x06000747 RID: 1863 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnQueryCursor(QueryCursorEventArgs e)
		{
		}

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06000748 RID: 1864 RVA: 0x000967F9 File Offset: 0x00094DF9
		// (remove) Token: 0x06000749 RID: 1865 RVA: 0x00096808 File Offset: 0x00094E08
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

		// Token: 0x0600074A RID: 1866 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x0600074B RID: 1867 RVA: 0x00096816 File Offset: 0x00094E16
		// (remove) Token: 0x0600074C RID: 1868 RVA: 0x00096825 File Offset: 0x00094E25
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

		// Token: 0x0600074D RID: 1869 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x0600074E RID: 1870 RVA: 0x00096833 File Offset: 0x00094E33
		// (remove) Token: 0x0600074F RID: 1871 RVA: 0x00096842 File Offset: 0x00094E42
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

		// Token: 0x06000750 RID: 1872 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06000751 RID: 1873 RVA: 0x00096850 File Offset: 0x00094E50
		// (remove) Token: 0x06000752 RID: 1874 RVA: 0x0009685F File Offset: 0x00094E5F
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

		// Token: 0x06000753 RID: 1875 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06000754 RID: 1876 RVA: 0x0009686D File Offset: 0x00094E6D
		// (remove) Token: 0x06000755 RID: 1877 RVA: 0x0009687C File Offset: 0x00094E7C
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

		// Token: 0x06000756 RID: 1878 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06000757 RID: 1879 RVA: 0x0009688A File Offset: 0x00094E8A
		// (remove) Token: 0x06000758 RID: 1880 RVA: 0x00096899 File Offset: 0x00094E99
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

		// Token: 0x06000759 RID: 1881 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x0600075A RID: 1882 RVA: 0x000968A7 File Offset: 0x00094EA7
		// (remove) Token: 0x0600075B RID: 1883 RVA: 0x000968B6 File Offset: 0x00094EB6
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

		// Token: 0x0600075C RID: 1884 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x0600075D RID: 1885 RVA: 0x000968C4 File Offset: 0x00094EC4
		// (remove) Token: 0x0600075E RID: 1886 RVA: 0x000968D3 File Offset: 0x00094ED3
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

		// Token: 0x0600075F RID: 1887 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06000760 RID: 1888 RVA: 0x000968E1 File Offset: 0x00094EE1
		// (remove) Token: 0x06000761 RID: 1889 RVA: 0x000968F0 File Offset: 0x00094EF0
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

		// Token: 0x06000762 RID: 1890 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusEnter(StylusEventArgs e)
		{
		}

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06000763 RID: 1891 RVA: 0x000968FE File Offset: 0x00094EFE
		// (remove) Token: 0x06000764 RID: 1892 RVA: 0x0009690D File Offset: 0x00094F0D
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

		// Token: 0x06000765 RID: 1893 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusLeave(StylusEventArgs e)
		{
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06000766 RID: 1894 RVA: 0x0009691B File Offset: 0x00094F1B
		// (remove) Token: 0x06000767 RID: 1895 RVA: 0x0009692A File Offset: 0x00094F2A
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

		// Token: 0x06000768 RID: 1896 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06000769 RID: 1897 RVA: 0x00096938 File Offset: 0x00094F38
		// (remove) Token: 0x0600076A RID: 1898 RVA: 0x00096947 File Offset: 0x00094F47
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

		// Token: 0x0600076B RID: 1899 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x0600076C RID: 1900 RVA: 0x00096955 File Offset: 0x00094F55
		// (remove) Token: 0x0600076D RID: 1901 RVA: 0x00096964 File Offset: 0x00094F64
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

		// Token: 0x0600076E RID: 1902 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x0600076F RID: 1903 RVA: 0x00096972 File Offset: 0x00094F72
		// (remove) Token: 0x06000770 RID: 1904 RVA: 0x00096981 File Offset: 0x00094F81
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

		// Token: 0x06000771 RID: 1905 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06000772 RID: 1906 RVA: 0x0009698F File Offset: 0x00094F8F
		// (remove) Token: 0x06000773 RID: 1907 RVA: 0x0009699E File Offset: 0x00094F9E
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

		// Token: 0x06000774 RID: 1908 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06000775 RID: 1909 RVA: 0x000969AC File Offset: 0x00094FAC
		// (remove) Token: 0x06000776 RID: 1910 RVA: 0x000969BB File Offset: 0x00094FBB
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

		// Token: 0x06000777 RID: 1911 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06000778 RID: 1912 RVA: 0x000969C9 File Offset: 0x00094FC9
		// (remove) Token: 0x06000779 RID: 1913 RVA: 0x000969D8 File Offset: 0x00094FD8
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

		// Token: 0x0600077A RID: 1914 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnGotStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x0600077B RID: 1915 RVA: 0x000969E6 File Offset: 0x00094FE6
		// (remove) Token: 0x0600077C RID: 1916 RVA: 0x000969F5 File Offset: 0x00094FF5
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

		// Token: 0x0600077D RID: 1917 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnLostStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x0600077E RID: 1918 RVA: 0x00096A03 File Offset: 0x00095003
		// (remove) Token: 0x0600077F RID: 1919 RVA: 0x00096A12 File Offset: 0x00095012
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

		// Token: 0x06000780 RID: 1920 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06000781 RID: 1921 RVA: 0x00096A20 File Offset: 0x00095020
		// (remove) Token: 0x06000782 RID: 1922 RVA: 0x00096A2F File Offset: 0x0009502F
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

		// Token: 0x06000783 RID: 1923 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06000784 RID: 1924 RVA: 0x00096A3D File Offset: 0x0009503D
		// (remove) Token: 0x06000785 RID: 1925 RVA: 0x00096A4C File Offset: 0x0009504C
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

		// Token: 0x06000786 RID: 1926 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06000787 RID: 1927 RVA: 0x00096A5A File Offset: 0x0009505A
		// (remove) Token: 0x06000788 RID: 1928 RVA: 0x00096A69 File Offset: 0x00095069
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

		// Token: 0x06000789 RID: 1929 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x0600078A RID: 1930 RVA: 0x00096A77 File Offset: 0x00095077
		// (remove) Token: 0x0600078B RID: 1931 RVA: 0x00096A86 File Offset: 0x00095086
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

		// Token: 0x0600078C RID: 1932 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x0600078D RID: 1933 RVA: 0x00096A94 File Offset: 0x00095094
		// (remove) Token: 0x0600078E RID: 1934 RVA: 0x00096AA3 File Offset: 0x000950A3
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

		// Token: 0x0600078F RID: 1935 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06000790 RID: 1936 RVA: 0x00096AB1 File Offset: 0x000950B1
		// (remove) Token: 0x06000791 RID: 1937 RVA: 0x00096AC0 File Offset: 0x000950C0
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

		// Token: 0x06000792 RID: 1938 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06000793 RID: 1939 RVA: 0x00096ACE File Offset: 0x000950CE
		// (remove) Token: 0x06000794 RID: 1940 RVA: 0x00096ADD File Offset: 0x000950DD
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

		// Token: 0x06000795 RID: 1941 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x06000796 RID: 1942 RVA: 0x00096AEB File Offset: 0x000950EB
		// (remove) Token: 0x06000797 RID: 1943 RVA: 0x00096AFA File Offset: 0x000950FA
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

		// Token: 0x06000798 RID: 1944 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x06000799 RID: 1945 RVA: 0x00096B08 File Offset: 0x00095108
		// (remove) Token: 0x0600079A RID: 1946 RVA: 0x00096B17 File Offset: 0x00095117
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

		// Token: 0x0600079B RID: 1947 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x0600079C RID: 1948 RVA: 0x00096B25 File Offset: 0x00095125
		// (remove) Token: 0x0600079D RID: 1949 RVA: 0x00096B34 File Offset: 0x00095134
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

		// Token: 0x0600079E RID: 1950 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x0600079F RID: 1951 RVA: 0x00096B42 File Offset: 0x00095142
		// (remove) Token: 0x060007A0 RID: 1952 RVA: 0x00096B51 File Offset: 0x00095151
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

		// Token: 0x060007A1 RID: 1953 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x060007A2 RID: 1954 RVA: 0x00096B5F File Offset: 0x0009515F
		// (remove) Token: 0x060007A3 RID: 1955 RVA: 0x00096B6E File Offset: 0x0009516E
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

		// Token: 0x060007A4 RID: 1956 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x060007A5 RID: 1957 RVA: 0x00096B7C File Offset: 0x0009517C
		// (remove) Token: 0x060007A6 RID: 1958 RVA: 0x00096B8B File Offset: 0x0009518B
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

		// Token: 0x060007A7 RID: 1959 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x060007A8 RID: 1960 RVA: 0x00096B99 File Offset: 0x00095199
		// (remove) Token: 0x060007A9 RID: 1961 RVA: 0x00096BA8 File Offset: 0x000951A8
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

		// Token: 0x060007AA RID: 1962 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x060007AB RID: 1963 RVA: 0x00096BB6 File Offset: 0x000951B6
		// (remove) Token: 0x060007AC RID: 1964 RVA: 0x00096BC5 File Offset: 0x000951C5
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

		// Token: 0x060007AD RID: 1965 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x060007AE RID: 1966 RVA: 0x00096BD3 File Offset: 0x000951D3
		// (remove) Token: 0x060007AF RID: 1967 RVA: 0x00096BE2 File Offset: 0x000951E2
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

		// Token: 0x060007B0 RID: 1968 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x060007B1 RID: 1969 RVA: 0x00096BF0 File Offset: 0x000951F0
		// (remove) Token: 0x060007B2 RID: 1970 RVA: 0x00096BFF File Offset: 0x000951FF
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

		// Token: 0x060007B3 RID: 1971 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x060007B4 RID: 1972 RVA: 0x00096C0D File Offset: 0x0009520D
		// (remove) Token: 0x060007B5 RID: 1973 RVA: 0x00096C1C File Offset: 0x0009521C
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

		// Token: 0x060007B6 RID: 1974 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x060007B7 RID: 1975 RVA: 0x00096C2A File Offset: 0x0009522A
		// (remove) Token: 0x060007B8 RID: 1976 RVA: 0x00096C39 File Offset: 0x00095239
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

		// Token: 0x060007B9 RID: 1977 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x060007BA RID: 1978 RVA: 0x00096C47 File Offset: 0x00095247
		// (remove) Token: 0x060007BB RID: 1979 RVA: 0x00096C56 File Offset: 0x00095256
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

		// Token: 0x060007BC RID: 1980 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewDragOver(DragEventArgs e)
		{
		}

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x060007BD RID: 1981 RVA: 0x00096C64 File Offset: 0x00095264
		// (remove) Token: 0x060007BE RID: 1982 RVA: 0x00096C73 File Offset: 0x00095273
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

		// Token: 0x060007BF RID: 1983 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDragOver(DragEventArgs e)
		{
		}

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x060007C0 RID: 1984 RVA: 0x00096C81 File Offset: 0x00095281
		// (remove) Token: 0x060007C1 RID: 1985 RVA: 0x00096C90 File Offset: 0x00095290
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

		// Token: 0x060007C2 RID: 1986 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x060007C3 RID: 1987 RVA: 0x00096C9E File Offset: 0x0009529E
		// (remove) Token: 0x060007C4 RID: 1988 RVA: 0x00096CAD File Offset: 0x000952AD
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

		// Token: 0x060007C5 RID: 1989 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x060007C6 RID: 1990 RVA: 0x00096CBB File Offset: 0x000952BB
		// (remove) Token: 0x060007C7 RID: 1991 RVA: 0x00096CCA File Offset: 0x000952CA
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

		// Token: 0x060007C8 RID: 1992 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewDrop(DragEventArgs e)
		{
		}

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x060007C9 RID: 1993 RVA: 0x00096CD8 File Offset: 0x000952D8
		// (remove) Token: 0x060007CA RID: 1994 RVA: 0x00096CE7 File Offset: 0x000952E7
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

		// Token: 0x060007CB RID: 1995 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDrop(DragEventArgs e)
		{
		}

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x060007CC RID: 1996 RVA: 0x00096CF5 File Offset: 0x000952F5
		// (remove) Token: 0x060007CD RID: 1997 RVA: 0x00096D04 File Offset: 0x00095304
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

		// Token: 0x060007CE RID: 1998 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x060007CF RID: 1999 RVA: 0x00096D12 File Offset: 0x00095312
		// (remove) Token: 0x060007D0 RID: 2000 RVA: 0x00096D21 File Offset: 0x00095321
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

		// Token: 0x060007D1 RID: 2001 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x060007D2 RID: 2002 RVA: 0x00096D2F File Offset: 0x0009532F
		// (remove) Token: 0x060007D3 RID: 2003 RVA: 0x00096D3E File Offset: 0x0009533E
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

		// Token: 0x060007D4 RID: 2004 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x060007D5 RID: 2005 RVA: 0x00096D4C File Offset: 0x0009534C
		// (remove) Token: 0x060007D6 RID: 2006 RVA: 0x00096D5B File Offset: 0x0009535B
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

		// Token: 0x060007D7 RID: 2007 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x060007D8 RID: 2008 RVA: 0x00096D69 File Offset: 0x00095369
		// (remove) Token: 0x060007D9 RID: 2009 RVA: 0x00096D78 File Offset: 0x00095378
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

		// Token: 0x060007DA RID: 2010 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnPreviewTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x060007DB RID: 2011 RVA: 0x00096D86 File Offset: 0x00095386
		// (remove) Token: 0x060007DC RID: 2012 RVA: 0x00096D95 File Offset: 0x00095395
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

		// Token: 0x060007DD RID: 2013 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060007DE RID: 2014 RVA: 0x00096DA3 File Offset: 0x000953A3
		// (remove) Token: 0x060007DF RID: 2015 RVA: 0x00096DB2 File Offset: 0x000953B2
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

		// Token: 0x060007E0 RID: 2016 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnGotTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060007E1 RID: 2017 RVA: 0x00096DC0 File Offset: 0x000953C0
		// (remove) Token: 0x060007E2 RID: 2018 RVA: 0x00096DCF File Offset: 0x000953CF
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

		// Token: 0x060007E3 RID: 2019 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnLostTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x140000AB RID: 171
		// (add) Token: 0x060007E4 RID: 2020 RVA: 0x00096DDD File Offset: 0x000953DD
		// (remove) Token: 0x060007E5 RID: 2021 RVA: 0x00096DEC File Offset: 0x000953EC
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

		// Token: 0x060007E6 RID: 2022 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTouchEnter(TouchEventArgs e)
		{
		}

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x060007E7 RID: 2023 RVA: 0x00096DFA File Offset: 0x000953FA
		// (remove) Token: 0x060007E8 RID: 2024 RVA: 0x00096E09 File Offset: 0x00095409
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

		// Token: 0x060007E9 RID: 2025 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnTouchLeave(TouchEventArgs e)
		{
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00096E17 File Offset: 0x00095417
		private static void IsMouseDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseIsMouseDirectlyOverChanged(e);
		}

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x060007EB RID: 2027 RVA: 0x00096E25 File Offset: 0x00095425
		// (remove) Token: 0x060007EC RID: 2028 RVA: 0x00096E33 File Offset: 0x00095433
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

		// Token: 0x060007ED RID: 2029 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00096E41 File Offset: 0x00095441
		private void RaiseIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseDirectlyOverChangedKey, args);
		}

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x060007EF RID: 2031 RVA: 0x00096E56 File Offset: 0x00095456
		// (remove) Token: 0x060007F0 RID: 2032 RVA: 0x00096E64 File Offset: 0x00095464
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

		// Token: 0x060007F1 RID: 2033 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00096E72 File Offset: 0x00095472
		internal void RaiseIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusWithinChangedKey, args);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00096E87 File Offset: 0x00095487
		private static void IsMouseCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseIsMouseCapturedChanged(e);
		}

		// Token: 0x140000AF RID: 175
		// (add) Token: 0x060007F4 RID: 2036 RVA: 0x00096E95 File Offset: 0x00095495
		// (remove) Token: 0x060007F5 RID: 2037 RVA: 0x00096EA3 File Offset: 0x000954A3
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

		// Token: 0x060007F6 RID: 2038 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00096EB1 File Offset: 0x000954B1
		private void RaiseIsMouseCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCapturedChangedKey, args);
		}

		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x060007F8 RID: 2040 RVA: 0x00096EC6 File Offset: 0x000954C6
		// (remove) Token: 0x060007F9 RID: 2041 RVA: 0x00096ED4 File Offset: 0x000954D4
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

		// Token: 0x060007FA RID: 2042 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00096EE2 File Offset: 0x000954E2
		internal void RaiseIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCaptureWithinChangedKey, args);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00096EF7 File Offset: 0x000954F7
		private static void IsStylusDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseIsStylusDirectlyOverChanged(e);
		}

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x060007FD RID: 2045 RVA: 0x00096F05 File Offset: 0x00095505
		// (remove) Token: 0x060007FE RID: 2046 RVA: 0x00096F13 File Offset: 0x00095513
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

		// Token: 0x060007FF RID: 2047 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00096F21 File Offset: 0x00095521
		private void RaiseIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusDirectlyOverChangedKey, args);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00096F36 File Offset: 0x00095536
		private static void IsStylusCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseIsStylusCapturedChanged(e);
		}

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x06000802 RID: 2050 RVA: 0x00096F44 File Offset: 0x00095544
		// (remove) Token: 0x06000803 RID: 2051 RVA: 0x00096F52 File Offset: 0x00095552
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

		// Token: 0x06000804 RID: 2052 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00096F60 File Offset: 0x00095560
		private void RaiseIsStylusCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCapturedChangedKey, args);
		}

		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x06000806 RID: 2054 RVA: 0x00096F75 File Offset: 0x00095575
		// (remove) Token: 0x06000807 RID: 2055 RVA: 0x00096F83 File Offset: 0x00095583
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

		// Token: 0x06000808 RID: 2056 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00096F91 File Offset: 0x00095591
		internal void RaiseIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCaptureWithinChangedKey, args);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00096FA6 File Offset: 0x000955A6
		private static void IsKeyboardFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseIsKeyboardFocusedChanged(e);
		}

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x0600080B RID: 2059 RVA: 0x00096FB4 File Offset: 0x000955B4
		// (remove) Token: 0x0600080C RID: 2060 RVA: 0x00096FC2 File Offset: 0x000955C2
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

		// Token: 0x0600080D RID: 2061 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00096FD0 File Offset: 0x000955D0
		private void RaiseIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusedChangedKey, args);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00096FE5 File Offset: 0x000955E5
		internal bool ReadFlag(CoreFlags field)
		{
			return (this._flags & field) > CoreFlags.None;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00096FF2 File Offset: 0x000955F2
		internal void WriteFlag(CoreFlags field, bool value)
		{
			if (value)
			{
				this._flags |= field;
				return;
			}
			this._flags &= ~field;
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00097018 File Offset: 0x00095618
		static UIElement()
		{
			UIElement.PreviewMouseDownEvent = Mouse.PreviewMouseDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseDownEvent = Mouse.MouseDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewMouseUpEvent = Mouse.PreviewMouseUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseUpEvent = Mouse.MouseUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewMouseLeftButtonDownEvent = EventManager.RegisterRoutedEvent("PreviewMouseLeftButtonDown", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.MouseLeftButtonDownEvent = EventManager.RegisterRoutedEvent("MouseLeftButtonDown", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.PreviewMouseLeftButtonUpEvent = EventManager.RegisterRoutedEvent("PreviewMouseLeftButtonUp", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.MouseLeftButtonUpEvent = EventManager.RegisterRoutedEvent("MouseLeftButtonUp", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.PreviewMouseRightButtonDownEvent = EventManager.RegisterRoutedEvent("PreviewMouseRightButtonDown", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.MouseRightButtonDownEvent = EventManager.RegisterRoutedEvent("MouseRightButtonDown", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.PreviewMouseRightButtonUpEvent = EventManager.RegisterRoutedEvent("PreviewMouseRightButtonUp", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.MouseRightButtonUpEvent = EventManager.RegisterRoutedEvent("MouseRightButtonUp", RoutingStrategy.Direct, typeof(MouseButtonEventHandler), UIElement._typeofThis);
			UIElement.PreviewMouseMoveEvent = Mouse.PreviewMouseMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseMoveEvent = Mouse.MouseMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewMouseWheelEvent = Mouse.PreviewMouseWheelEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseWheelEvent = Mouse.MouseWheelEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseEnterEvent = Mouse.MouseEnterEvent.AddOwner(UIElement._typeofThis);
			UIElement.MouseLeaveEvent = Mouse.MouseLeaveEvent.AddOwner(UIElement._typeofThis);
			UIElement.GotMouseCaptureEvent = Mouse.GotMouseCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.LostMouseCaptureEvent = Mouse.LostMouseCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.QueryCursorEvent = Mouse.QueryCursorEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusDownEvent = Stylus.PreviewStylusDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusDownEvent = Stylus.StylusDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusUpEvent = Stylus.PreviewStylusUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusUpEvent = Stylus.StylusUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusMoveEvent = Stylus.PreviewStylusMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusMoveEvent = Stylus.StylusMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusInAirMoveEvent = Stylus.PreviewStylusInAirMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusInAirMoveEvent = Stylus.StylusInAirMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusEnterEvent = Stylus.StylusEnterEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusLeaveEvent = Stylus.StylusLeaveEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusInRangeEvent = Stylus.PreviewStylusInRangeEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusInRangeEvent = Stylus.StylusInRangeEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusOutOfRangeEvent = Stylus.PreviewStylusOutOfRangeEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusOutOfRangeEvent = Stylus.StylusOutOfRangeEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusSystemGestureEvent = Stylus.PreviewStylusSystemGestureEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusSystemGestureEvent = Stylus.StylusSystemGestureEvent.AddOwner(UIElement._typeofThis);
			UIElement.GotStylusCaptureEvent = Stylus.GotStylusCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.LostStylusCaptureEvent = Stylus.LostStylusCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusButtonDownEvent = Stylus.StylusButtonDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.StylusButtonUpEvent = Stylus.StylusButtonUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusButtonDownEvent = Stylus.PreviewStylusButtonDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewStylusButtonUpEvent = Stylus.PreviewStylusButtonUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewKeyDownEvent = Keyboard.PreviewKeyDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.KeyDownEvent = Keyboard.KeyDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewKeyUpEvent = Keyboard.PreviewKeyUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.KeyUpEvent = Keyboard.KeyUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewGotKeyboardFocusEvent = Keyboard.PreviewGotKeyboardFocusEvent.AddOwner(UIElement._typeofThis);
			UIElement.GotKeyboardFocusEvent = Keyboard.GotKeyboardFocusEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewLostKeyboardFocusEvent = Keyboard.PreviewLostKeyboardFocusEvent.AddOwner(UIElement._typeofThis);
			UIElement.LostKeyboardFocusEvent = Keyboard.LostKeyboardFocusEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewTextInputEvent = TextCompositionManager.PreviewTextInputEvent.AddOwner(UIElement._typeofThis);
			UIElement.TextInputEvent = TextCompositionManager.TextInputEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewQueryContinueDragEvent = DragDrop.PreviewQueryContinueDragEvent.AddOwner(UIElement._typeofThis);
			UIElement.QueryContinueDragEvent = DragDrop.QueryContinueDragEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewGiveFeedbackEvent = DragDrop.PreviewGiveFeedbackEvent.AddOwner(UIElement._typeofThis);
			UIElement.GiveFeedbackEvent = DragDrop.GiveFeedbackEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewDragEnterEvent = DragDrop.PreviewDragEnterEvent.AddOwner(UIElement._typeofThis);
			UIElement.DragEnterEvent = DragDrop.DragEnterEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewDragOverEvent = DragDrop.PreviewDragOverEvent.AddOwner(UIElement._typeofThis);
			UIElement.DragOverEvent = DragDrop.DragOverEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewDragLeaveEvent = DragDrop.PreviewDragLeaveEvent.AddOwner(UIElement._typeofThis);
			UIElement.DragLeaveEvent = DragDrop.DragLeaveEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewDropEvent = DragDrop.PreviewDropEvent.AddOwner(UIElement._typeofThis);
			UIElement.DropEvent = DragDrop.DropEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewTouchDownEvent = Touch.PreviewTouchDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.TouchDownEvent = Touch.TouchDownEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewTouchMoveEvent = Touch.PreviewTouchMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.TouchMoveEvent = Touch.TouchMoveEvent.AddOwner(UIElement._typeofThis);
			UIElement.PreviewTouchUpEvent = Touch.PreviewTouchUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.TouchUpEvent = Touch.TouchUpEvent.AddOwner(UIElement._typeofThis);
			UIElement.GotTouchCaptureEvent = Touch.GotTouchCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.LostTouchCaptureEvent = Touch.LostTouchCaptureEvent.AddOwner(UIElement._typeofThis);
			UIElement.TouchEnterEvent = Touch.TouchEnterEvent.AddOwner(UIElement._typeofThis);
			UIElement.TouchLeaveEvent = Touch.TouchLeaveEvent.AddOwner(UIElement._typeofThis);
			UIElement.IsMouseDirectlyOverPropertyKey = DependencyProperty.RegisterReadOnly("IsMouseDirectlyOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsMouseDirectlyOver_Changed)));
			UIElement.IsMouseDirectlyOverProperty = UIElement.IsMouseDirectlyOverPropertyKey.DependencyProperty;
			UIElement.IsMouseDirectlyOverChangedKey = new EventPrivateKey();
			UIElement.IsMouseOverPropertyKey = DependencyProperty.RegisterReadOnly("IsMouseOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsMouseOverProperty = UIElement.IsMouseOverPropertyKey.DependencyProperty;
			UIElement.IsStylusOverPropertyKey = DependencyProperty.RegisterReadOnly("IsStylusOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsStylusOverProperty = UIElement.IsStylusOverPropertyKey.DependencyProperty;
			UIElement.IsKeyboardFocusWithinPropertyKey = DependencyProperty.RegisterReadOnly("IsKeyboardFocusWithin", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsKeyboardFocusWithinProperty = UIElement.IsKeyboardFocusWithinPropertyKey.DependencyProperty;
			UIElement.IsKeyboardFocusWithinChangedKey = new EventPrivateKey();
			UIElement.IsMouseCapturedPropertyKey = DependencyProperty.RegisterReadOnly("IsMouseCaptured", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsMouseCaptured_Changed)));
			UIElement.IsMouseCapturedProperty = UIElement.IsMouseCapturedPropertyKey.DependencyProperty;
			UIElement.IsMouseCapturedChangedKey = new EventPrivateKey();
			UIElement.IsMouseCaptureWithinPropertyKey = DependencyProperty.RegisterReadOnly("IsMouseCaptureWithin", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsMouseCaptureWithinProperty = UIElement.IsMouseCaptureWithinPropertyKey.DependencyProperty;
			UIElement.IsMouseCaptureWithinChangedKey = new EventPrivateKey();
			UIElement.IsStylusDirectlyOverPropertyKey = DependencyProperty.RegisterReadOnly("IsStylusDirectlyOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsStylusDirectlyOver_Changed)));
			UIElement.IsStylusDirectlyOverProperty = UIElement.IsStylusDirectlyOverPropertyKey.DependencyProperty;
			UIElement.IsStylusDirectlyOverChangedKey = new EventPrivateKey();
			UIElement.IsStylusCapturedPropertyKey = DependencyProperty.RegisterReadOnly("IsStylusCaptured", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsStylusCaptured_Changed)));
			UIElement.IsStylusCapturedProperty = UIElement.IsStylusCapturedPropertyKey.DependencyProperty;
			UIElement.IsStylusCapturedChangedKey = new EventPrivateKey();
			UIElement.IsStylusCaptureWithinPropertyKey = DependencyProperty.RegisterReadOnly("IsStylusCaptureWithin", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsStylusCaptureWithinProperty = UIElement.IsStylusCaptureWithinPropertyKey.DependencyProperty;
			UIElement.IsStylusCaptureWithinChangedKey = new EventPrivateKey();
			UIElement.IsKeyboardFocusedPropertyKey = DependencyProperty.RegisterReadOnly("IsKeyboardFocused", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsKeyboardFocused_Changed)));
			UIElement.IsKeyboardFocusedProperty = UIElement.IsKeyboardFocusedPropertyKey.DependencyProperty;
			UIElement.IsKeyboardFocusedChangedKey = new EventPrivateKey();
			UIElement.AreAnyTouchesDirectlyOverPropertyKey = DependencyProperty.RegisterReadOnly("AreAnyTouchesDirectlyOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesDirectlyOverProperty = UIElement.AreAnyTouchesDirectlyOverPropertyKey.DependencyProperty;
			UIElement.AreAnyTouchesOverPropertyKey = DependencyProperty.RegisterReadOnly("AreAnyTouchesOver", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesOverProperty = UIElement.AreAnyTouchesOverPropertyKey.DependencyProperty;
			UIElement.AreAnyTouchesCapturedPropertyKey = DependencyProperty.RegisterReadOnly("AreAnyTouchesCaptured", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesCapturedProperty = UIElement.AreAnyTouchesCapturedPropertyKey.DependencyProperty;
			UIElement.AreAnyTouchesCapturedWithinPropertyKey = DependencyProperty.RegisterReadOnly("AreAnyTouchesCapturedWithin", typeof(bool), UIElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesCapturedWithinProperty = UIElement.AreAnyTouchesCapturedWithinPropertyKey.DependencyProperty;
			UIElement.AllowDropProperty = DependencyProperty.Register("AllowDrop", typeof(bool), typeof(UIElement), new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.RenderTransformProperty = DependencyProperty.Register("RenderTransform", typeof(Transform), typeof(UIElement), new PropertyMetadata(Transform.Identity, new PropertyChangedCallback(UIElement.RenderTransform_Changed)));
			UIElement.RenderTransformOriginProperty = DependencyProperty.Register("RenderTransformOrigin", typeof(Point), typeof(UIElement), new PropertyMetadata(new Point(0.0, 0.0), new PropertyChangedCallback(UIElement.RenderTransformOrigin_Changed)), new ValidateValueCallback(UIElement.IsRenderTransformOriginValid));
			UIElement.OpacityProperty = DependencyProperty.Register("Opacity", typeof(double), typeof(UIElement), new UIPropertyMetadata(1.0, new PropertyChangedCallback(UIElement.Opacity_Changed)));
			UIElement.OpacityMaskProperty = DependencyProperty.Register("OpacityMask", typeof(Brush), typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.OpacityMask_Changed)));
			UIElement.BitmapEffectProperty = DependencyProperty.Register("BitmapEffect", typeof(BitmapEffect), typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.OnBitmapEffectChanged)));
			UIElement.EffectProperty = DependencyProperty.Register("Effect", typeof(Effect), typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.OnEffectChanged)));
			UIElement.BitmapEffectInputProperty = DependencyProperty.Register("BitmapEffectInput", typeof(BitmapEffectInput), typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.OnBitmapEffectInputChanged)));
			UIElement.CacheModeProperty = DependencyProperty.Register("CacheMode", typeof(CacheMode), typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.OnCacheModeChanged)));
			UIElement.UidProperty = DependencyProperty.Register("Uid", typeof(string), typeof(UIElement), new UIPropertyMetadata(string.Empty));
			UIElement.VisibilityProperty = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(UIElement), new PropertyMetadata(VisibilityBoxes.VisibleBox, new PropertyChangedCallback(UIElement.OnVisibilityChanged)), new ValidateValueCallback(UIElement.ValidateVisibility));
			UIElement.ClipToBoundsProperty = DependencyProperty.Register("ClipToBounds", typeof(bool), typeof(UIElement), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.ClipToBounds_Changed)));
			UIElement.ClipProperty = DependencyProperty.Register("Clip", typeof(Geometry), typeof(UIElement), new PropertyMetadata(null, new PropertyChangedCallback(UIElement.Clip_Changed)));
			UIElement.SnapsToDevicePixelsProperty = DependencyProperty.Register("SnapsToDevicePixels", typeof(bool), typeof(UIElement), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.SnapsToDevicePixels_Changed)));
			UIElement.GotFocusEvent = FocusManager.GotFocusEvent.AddOwner(typeof(UIElement));
			UIElement.LostFocusEvent = FocusManager.LostFocusEvent.AddOwner(typeof(UIElement));
			UIElement.IsFocusedPropertyKey = DependencyProperty.RegisterReadOnly("IsFocused", typeof(bool), typeof(UIElement), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.IsFocused_Changed)));
			UIElement.IsFocusedProperty = UIElement.IsFocusedPropertyKey.DependencyProperty;
			UIElement.IsEnabledProperty = DependencyProperty.Register("IsEnabled", typeof(bool), typeof(UIElement), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(UIElement.OnIsEnabledChanged), new CoerceValueCallback(UIElement.CoerceIsEnabled)));
			UIElement.IsEnabledChangedKey = new EventPrivateKey();
			UIElement.IsHitTestVisibleProperty = DependencyProperty.Register("IsHitTestVisible", typeof(bool), typeof(UIElement), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(UIElement.OnIsHitTestVisibleChanged), new CoerceValueCallback(UIElement.CoerceIsHitTestVisible)));
			UIElement.IsHitTestVisibleChangedKey = new EventPrivateKey();
			UIElement._isVisibleMetadata = new ReadOnlyPropertyMetadata(BooleanBoxes.FalseBox, new GetReadOnlyValueCallback(UIElement.GetIsVisible), new PropertyChangedCallback(UIElement.OnIsVisibleChanged));
			UIElement.IsVisiblePropertyKey = DependencyProperty.RegisterReadOnly("IsVisible", typeof(bool), typeof(UIElement), UIElement._isVisibleMetadata);
			UIElement.IsVisibleProperty = UIElement.IsVisiblePropertyKey.DependencyProperty;
			UIElement.IsVisibleChangedKey = new EventPrivateKey();
			UIElement.FocusableProperty = DependencyProperty.Register("Focusable", typeof(bool), typeof(UIElement), new UIPropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.OnFocusableChanged)));
			UIElement.FocusableChangedKey = new EventPrivateKey();
			UIElement.IsManipulationEnabledProperty = DependencyProperty.Register("IsManipulationEnabled", typeof(bool), typeof(UIElement), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(UIElement.OnIsManipulationEnabledChanged)));
			UIElement.ManipulationStartingEvent = Manipulation.ManipulationStartingEvent.AddOwner(typeof(UIElement));
			UIElement.ManipulationStartedEvent = Manipulation.ManipulationStartedEvent.AddOwner(typeof(UIElement));
			UIElement.ManipulationDeltaEvent = Manipulation.ManipulationDeltaEvent.AddOwner(typeof(UIElement));
			UIElement.ManipulationInertiaStartingEvent = Manipulation.ManipulationInertiaStartingEvent.AddOwner(typeof(UIElement));
			UIElement.ManipulationBoundaryFeedbackEvent = Manipulation.ManipulationBoundaryFeedbackEvent.AddOwner(typeof(UIElement));
			UIElement.ManipulationCompletedEvent = Manipulation.ManipulationCompletedEvent.AddOwner(typeof(UIElement));
			UIElement.DpiScaleXValues = new List<double>(3);
			UIElement.DpiScaleYValues = new List<double>(3);
			UIElement.DpiLock = new object();
			UIElement._dpiScaleX = 1.0;
			UIElement._dpiScaleY = 1.0;
			UIElement._setDpi = true;
			UIElement.EventHandlersStoreField = new UncommonField<EventHandlersStore>();
			UIElement.InputBindingCollectionField = new UncommonField<InputBindingCollection>();
			UIElement.CommandBindingCollectionField = new UncommonField<CommandBindingCollection>();
			UIElement.LayoutUpdatedListItemsField = new UncommonField<object>();
			UIElement.LayoutUpdatedHandlersField = new UncommonField<EventHandler>();
			UIElement.StylusPlugInsField = new UncommonField<StylusPlugInCollection>();
			UIElement.AutomationPeerField = new UncommonField<AutomationPeer>();
			UIElement._positionAndSizeOfSetController = new UncommonField<WeakReference<UIElement>>();
			UIElement.AutomationNotSupportedByDefaultField = new UncommonField<bool>();
			UIElement.FocusWithinProperty = new FocusWithinProperty();
			UIElement.MouseOverProperty = new MouseOverProperty();
			UIElement.MouseCaptureWithinProperty = new MouseCaptureWithinProperty();
			UIElement.StylusOverProperty = new StylusOverProperty();
			UIElement.StylusCaptureWithinProperty = new StylusCaptureWithinProperty();
			UIElement.TouchesOverProperty = new TouchesOverProperty();
			UIElement.TouchesCapturedWithinProperty = new TouchesCapturedWithinProperty();
			UIElement.RegisterEvents(typeof(UIElement));
			RenderOptions.EdgeModeProperty.OverrideMetadata(typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.EdgeMode_Changed)));
			RenderOptions.BitmapScalingModeProperty.OverrideMetadata(typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.BitmapScalingMode_Changed)));
			RenderOptions.ClearTypeHintProperty.OverrideMetadata(typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.ClearTypeHint_Changed)));
			TextOptionsInternal.TextHintingModeProperty.OverrideMetadata(typeof(UIElement), new UIPropertyMetadata(new PropertyChangedCallback(UIElement.TextHintingMode_Changed)));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationStartingEvent, new EventHandler<ManipulationStartingEventArgs>(UIElement.OnManipulationStartingThunk));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationStartedEvent, new EventHandler<ManipulationStartedEventArgs>(UIElement.OnManipulationStartedThunk));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationDeltaEvent, new EventHandler<ManipulationDeltaEventArgs>(UIElement.OnManipulationDeltaThunk));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationInertiaStartingEvent, new EventHandler<ManipulationInertiaStartingEventArgs>(UIElement.OnManipulationInertiaStartingThunk));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationBoundaryFeedbackEvent, new EventHandler<ManipulationBoundaryFeedbackEventArgs>(UIElement.OnManipulationBoundaryFeedbackThunk));
			EventManager.RegisterClassHandler(typeof(UIElement), UIElement.ManipulationCompletedEvent, new EventHandler<ManipulationCompletedEventArgs>(UIElement.OnManipulationCompletedThunk));
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000981EE File Offset: 0x000967EE
		public UIElement()
		{
			this.Initialize();
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000981FC File Offset: 0x000967FC
		private void Initialize()
		{
			base.BeginPropertyInitialization();
			this.NeverMeasured = true;
			this.NeverArranged = true;
			this.SnapsToDevicePixelsCache = (bool)UIElement.SnapsToDevicePixelsProperty.GetDefaultValue(base.DependencyObjectType);
			this.ClipToBoundsCache = (bool)UIElement.ClipToBoundsProperty.GetDefaultValue(base.DependencyObjectType);
			this.VisibilityCache = (Visibility)UIElement.VisibilityProperty.GetDefaultValue(base.DependencyObjectType);
			base.SetFlags(true, VisualFlags.IsUIElement);
			if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Verbose))
			{
				PerfService.GetPerfElementID(this);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00098286 File Offset: 0x00096886
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x00098298 File Offset: 0x00096898
		public bool AllowDrop
		{
			get
			{
				return (bool)base.GetValue(UIElement.AllowDropProperty);
			}
			set
			{
				base.SetValue(UIElement.AllowDropProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x000982AC File Offset: 0x000968AC
		protected StylusPlugInCollection StylusPlugIns
		{
			get
			{
				StylusPlugInCollection stylusPlugInCollection = UIElement.StylusPlugInsField.GetValue(this);
				if (stylusPlugInCollection == null)
				{
					stylusPlugInCollection = new StylusPlugInCollection(this);
					UIElement.StylusPlugInsField.SetValue(this, stylusPlugInCollection);
				}
				return stylusPlugInCollection;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000982DC File Offset: 0x000968DC
		public Size DesiredSize
		{
			get
			{
				if (this.Visibility == Visibility.Collapsed)
				{
					return new Size(0.0, 0.0);
				}
				return this._desiredSize;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00098305 File Offset: 0x00096905
		internal Size PreviousConstraint
		{
			get
			{
				return this._previousAvailableSize;
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0009830D File Offset: 0x0009690D
		private bool IsRenderable()
		{
			return !this.NeverMeasured && !this.NeverArranged && !this.ReadFlag(CoreFlags.IsCollapsed) && this.IsMeasureValid && this.IsArrangeValid;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00098340 File Offset: 0x00096940
		internal void InvalidateMeasureInternal()
		{
			this.MeasureDirty = true;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00098349 File Offset: 0x00096949
		internal void InvalidateArrangeInternal()
		{
			this.ArrangeDirty = true;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00098352 File Offset: 0x00096952
		public bool IsMeasureValid
		{
			get
			{
				return !this.MeasureDirty;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0009835D File Offset: 0x0009695D
		public bool IsArrangeValid
		{
			get
			{
				return !this.ArrangeDirty;
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00098368 File Offset: 0x00096968
		public void InvalidateMeasure()
		{
			if (!this.MeasureDirty && !this.MeasureInProgress)
			{
				if (!this.NeverMeasured)
				{
					ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(base.Dispatcher);
					if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose) && contextLayoutManager.MeasureQueue.IsEmpty)
					{
						EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutInvalidated, EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, PerfService.GetPerfElementID(this));
					}
					contextLayoutManager.MeasureQueue.Add(this);
				}
				this.MeasureDirty = true;
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000983E7 File Offset: 0x000969E7
		public void InvalidateArrange()
		{
			if (!this.ArrangeDirty && !this.ArrangeInProgress)
			{
				if (!this.NeverArranged)
				{
					ContextLayoutManager.From(base.Dispatcher).ArrangeQueue.Add(this);
				}
				this.ArrangeDirty = true;
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0009841E File Offset: 0x00096A1E
		public void InvalidateVisual()
		{
			this.InvalidateArrange();
			this.RenderingInvalidated = true;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0009842D File Offset: 0x00096A2D
		protected virtual void OnChildDesiredSizeChanged(UIElement child)
		{
			if (this.IsMeasureValid)
			{
				this.InvalidateMeasure();
			}
		}

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x06000822 RID: 2082 RVA: 0x00098440 File Offset: 0x00096A40
		// (remove) Token: 0x06000823 RID: 2083 RVA: 0x00098478 File Offset: 0x00096A78
		public event EventHandler LayoutUpdated
		{
			add
			{
				if (this.getLayoutUpdatedHandler(value) == null)
				{
					LayoutEventList.ListItem item = ContextLayoutManager.From(base.Dispatcher).LayoutEvents.Add(value);
					this.addLayoutUpdatedHandler(value, item);
				}
			}
			remove
			{
				LayoutEventList.ListItem layoutUpdatedHandler = this.getLayoutUpdatedHandler(value);
				if (layoutUpdatedHandler != null)
				{
					this.removeLayoutUpdatedHandler(value);
					ContextLayoutManager.From(base.Dispatcher).LayoutEvents.Remove(layoutUpdatedHandler);
				}
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x000984B0 File Offset: 0x00096AB0
		private void addLayoutUpdatedHandler(EventHandler handler, LayoutEventList.ListItem item)
		{
			object value = UIElement.LayoutUpdatedListItemsField.GetValue(this);
			if (value == null)
			{
				UIElement.LayoutUpdatedListItemsField.SetValue(this, item);
				UIElement.LayoutUpdatedHandlersField.SetValue(this, handler);
				return;
			}
			EventHandler value2 = UIElement.LayoutUpdatedHandlersField.GetValue(this);
			if (value2 != null)
			{
				Hashtable hashtable = new Hashtable(2);
				hashtable.Add(value2, value);
				hashtable.Add(handler, item);
				UIElement.LayoutUpdatedHandlersField.ClearValue(this);
				UIElement.LayoutUpdatedListItemsField.SetValue(this, hashtable);
				return;
			}
			((Hashtable)value).Add(handler, item);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00098530 File Offset: 0x00096B30
		private LayoutEventList.ListItem getLayoutUpdatedHandler(EventHandler d)
		{
			object value = UIElement.LayoutUpdatedListItemsField.GetValue(this);
			if (value == null)
			{
				return null;
			}
			EventHandler value2 = UIElement.LayoutUpdatedHandlersField.GetValue(this);
			if (value2 == null)
			{
				return (LayoutEventList.ListItem)((Hashtable)value)[d];
			}
			if (value2 == d)
			{
				return (LayoutEventList.ListItem)value;
			}
			return null;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00098580 File Offset: 0x00096B80
		private void removeLayoutUpdatedHandler(EventHandler d)
		{
			object value = UIElement.LayoutUpdatedListItemsField.GetValue(this);
			EventHandler value2 = UIElement.LayoutUpdatedHandlersField.GetValue(this);
			if (value2 != null)
			{
				if (value2 == d)
				{
					UIElement.LayoutUpdatedListItemsField.ClearValue(this);
					UIElement.LayoutUpdatedHandlersField.ClearValue(this);
					return;
				}
			}
			else
			{
				((Hashtable)value).Remove(d);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000985D4 File Offset: 0x00096BD4
		internal static void PropagateSuspendLayout(Visual v)
		{
			if (v.CheckFlagsAnd(VisualFlags.IsLayoutIslandRoot))
			{
				return;
			}
			if (v.CheckFlagsAnd(VisualFlags.IsLayoutSuspended))
			{
				return;
			}
			if (Invariant.Strict && v.CheckFlagsAnd(VisualFlags.IsUIElement))
			{
				UIElement uielement = (UIElement)v;
				Invariant.Assert(!uielement.MeasureInProgress && !uielement.ArrangeInProgress);
			}
			v.SetFlags(true, VisualFlags.IsLayoutSuspended);
			v.TreeLevel = 0U;
			int internalVisualChildrenCount = v.InternalVisualChildrenCount;
			for (int i = 0; i < internalVisualChildrenCount; i++)
			{
				Visual visual = v.InternalGetVisualChild(i);
				if (visual != null)
				{
					UIElement.PropagateSuspendLayout(visual);
				}
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0009865C File Offset: 0x00096C5C
		internal static void PropagateResumeLayout(Visual parent, Visual v)
		{
			if (v.CheckFlagsAnd(VisualFlags.IsLayoutIslandRoot))
			{
				return;
			}
			bool flag = parent != null && parent.CheckFlagsAnd(VisualFlags.IsLayoutSuspended);
			uint num = (parent == null) ? 0U : parent.TreeLevel;
			if (flag)
			{
				return;
			}
			v.SetFlags(false, VisualFlags.IsLayoutSuspended);
			v.TreeLevel = num + 1U;
			if (v.CheckFlagsAnd(VisualFlags.IsUIElement))
			{
				UIElement uielement = (UIElement)v;
				Invariant.Assert(!uielement.MeasureInProgress && !uielement.ArrangeInProgress);
				object obj = uielement.MeasureDirty && !uielement.NeverMeasured && uielement.MeasureRequest == null;
				bool flag2 = uielement.ArrangeDirty && !uielement.NeverArranged && uielement.ArrangeRequest == null;
				object obj2 = obj;
				ContextLayoutManager contextLayoutManager = ((obj2 | flag2) != null) ? ContextLayoutManager.From(uielement.Dispatcher) : null;
				if (obj2 != null)
				{
					contextLayoutManager.MeasureQueue.Add(uielement);
				}
				if (flag2)
				{
					contextLayoutManager.ArrangeQueue.Add(uielement);
				}
			}
			int internalVisualChildrenCount = v.InternalVisualChildrenCount;
			for (int i = 0; i < internalVisualChildrenCount; i++)
			{
				Visual visual = v.InternalGetVisualChild(i);
				if (visual != null)
				{
					UIElement.PropagateResumeLayout(v, visual);
				}
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0009876C File Offset: 0x00096D6C
		public void Measure(Size availableSize)
		{
			bool flag = false;
			long num = 0L;
			if (ContextLayoutManager.From(base.Dispatcher).AutomationEvents.Count != 0)
			{
				UIElementHelper.InvalidateAutomationAncestors(this);
			}
			if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose))
			{
				num = PerfService.GetPerfElementID(this);
				flag = true;
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureElementBegin, EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, new object[]
				{
					num,
					availableSize.Width,
					availableSize.Height
				});
			}
			try
			{
				using (base.Dispatcher.DisableProcessing())
				{
					if (DoubleUtil.IsNaN(availableSize.Width) || DoubleUtil.IsNaN(availableSize.Height))
					{
						throw new InvalidOperationException(SR.Get("UIElement_Layout_NaNMeasure"));
					}
					bool neverMeasured = this.NeverMeasured;
					if (neverMeasured)
					{
						this.switchVisibilityIfNeeded(this.Visibility);
						this.pushVisualEffects();
					}
					bool flag2 = DoubleUtil.AreClose(availableSize, this._previousAvailableSize);
					if (this.Visibility == Visibility.Collapsed || base.CheckFlagsAnd(VisualFlags.IsLayoutSuspended))
					{
						if (this.MeasureRequest != null)
						{
							ContextLayoutManager.From(base.Dispatcher).MeasureQueue.Remove(this);
						}
						if (!flag2)
						{
							this.InvalidateMeasureInternal();
							this._previousAvailableSize = availableSize;
						}
					}
					else if (!this.IsMeasureValid || neverMeasured || !flag2)
					{
						this.NeverMeasured = false;
						Size desiredSize = this._desiredSize;
						this.InvalidateArrange();
						this.MeasureInProgress = true;
						Size size = new Size(0.0, 0.0);
						ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(base.Dispatcher);
						bool flag3 = true;
						try
						{
							contextLayoutManager.EnterMeasure();
							size = this.MeasureCore(availableSize);
							flag3 = false;
						}
						finally
						{
							this.MeasureInProgress = false;
							this._previousAvailableSize = availableSize;
							contextLayoutManager.ExitMeasure();
							if (flag3 && contextLayoutManager.GetLastExceptionElement() == null)
							{
								contextLayoutManager.SetLastExceptionElement(this);
							}
						}
						if (double.IsPositiveInfinity(size.Width) || double.IsPositiveInfinity(size.Height))
						{
							throw new InvalidOperationException(SR.Get("UIElement_Layout_PositiveInfinityReturned", new object[]
							{
								base.GetType().FullName
							}));
						}
						if (DoubleUtil.IsNaN(size.Width) || DoubleUtil.IsNaN(size.Height))
						{
							throw new InvalidOperationException(SR.Get("UIElement_Layout_NaNReturned", new object[]
							{
								base.GetType().FullName
							}));
						}
						this.MeasureDirty = false;
						if (this.MeasureRequest != null)
						{
							ContextLayoutManager.From(base.Dispatcher).MeasureQueue.Remove(this);
						}
						this._desiredSize = size;
						if (!this.MeasureDuringArrange && !DoubleUtil.AreClose(desiredSize, size))
						{
							UIElement uielement;
							IContentHost contentHost;
							this.GetUIParentOrICH(out uielement, out contentHost);
							if (uielement != null && !uielement.MeasureInProgress)
							{
								uielement.OnChildDesiredSizeChanged(this);
							}
							else if (contentHost != null)
							{
								contentHost.OnChildDesiredSizeChanged(this);
							}
						}
					}
				}
			}
			finally
			{
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureElementEnd, EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, new object[]
					{
						num,
						this._desiredSize.Width,
						this._desiredSize.Height
					});
				}
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00098AD4 File Offset: 0x000970D4
		internal void GetUIParentOrICH(out UIElement uiParent, out IContentHost ich)
		{
			ich = null;
			uiParent = null;
			for (Visual visual = VisualTreeHelper.GetParent(this) as Visual; visual != null; visual = (VisualTreeHelper.GetParent(visual) as Visual))
			{
				ich = (visual as IContentHost);
				if (ich != null)
				{
					break;
				}
				if (visual.CheckFlagsAnd(VisualFlags.IsUIElement))
				{
					uiParent = (UIElement)visual;
					return;
				}
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00098B24 File Offset: 0x00097124
		internal UIElement GetUIParentWithinLayoutIsland()
		{
			UIElement result = null;
			Visual visual = VisualTreeHelper.GetParent(this) as Visual;
			while (visual != null && !visual.CheckFlagsAnd(VisualFlags.IsLayoutIslandRoot))
			{
				if (visual.CheckFlagsAnd(VisualFlags.IsUIElement))
				{
					result = (UIElement)visual;
					break;
				}
				visual = (VisualTreeHelper.GetParent(visual) as Visual);
			}
			return result;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00098B70 File Offset: 0x00097170
		public void Arrange(Rect finalRect)
		{
			bool flag = false;
			long num = 0L;
			if (ContextLayoutManager.From(base.Dispatcher).AutomationEvents.Count != 0)
			{
				UIElementHelper.InvalidateAutomationAncestors(this);
			}
			if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose))
			{
				num = PerfService.GetPerfElementID(this);
				flag = true;
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeElementBegin, EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, new object[]
				{
					num,
					finalRect.Top,
					finalRect.Left,
					finalRect.Width,
					finalRect.Height
				});
			}
			try
			{
				using (base.Dispatcher.DisableProcessing())
				{
					if (double.IsPositiveInfinity(finalRect.Width) || double.IsPositiveInfinity(finalRect.Height) || DoubleUtil.IsNaN(finalRect.Width) || DoubleUtil.IsNaN(finalRect.Height))
					{
						DependencyObject dependencyObject = this.GetUIParent() as UIElement;
						throw new InvalidOperationException(SR.Get("UIElement_Layout_InfinityArrange", new object[]
						{
							(dependencyObject == null) ? "" : dependencyObject.GetType().FullName,
							base.GetType().FullName
						}));
					}
					if (this.Visibility == Visibility.Collapsed || base.CheckFlagsAnd(VisualFlags.IsLayoutSuspended))
					{
						if (this.ArrangeRequest != null)
						{
							ContextLayoutManager.From(base.Dispatcher).ArrangeQueue.Remove(this);
						}
						this._finalRect = finalRect;
					}
					else
					{
						if (this.MeasureDirty || this.NeverMeasured)
						{
							try
							{
								this.MeasureDuringArrange = true;
								if (this.NeverMeasured)
								{
									this.Measure(finalRect.Size);
								}
								else
								{
									this.Measure(this.PreviousConstraint);
								}
							}
							finally
							{
								this.MeasureDuringArrange = false;
							}
						}
						if (!this.IsArrangeValid || this.NeverArranged || !DoubleUtil.AreClose(finalRect, this._finalRect))
						{
							bool neverArranged = this.NeverArranged;
							this.NeverArranged = false;
							this.ArrangeInProgress = true;
							ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(base.Dispatcher);
							Size renderSize = this.RenderSize;
							bool flag2 = false;
							bool flag3 = true;
							if (base.CheckFlagsAnd(VisualFlags.UseLayoutRounding))
							{
								DpiScale dpi = base.GetDpi();
								finalRect = UIElement.RoundLayoutRect(finalRect, dpi.DpiScaleX, dpi.DpiScaleY);
							}
							try
							{
								contextLayoutManager.EnterArrange();
								this.ArrangeCore(finalRect);
								this.ensureClip(finalRect.Size);
								flag2 = this.markForSizeChangedIfNeeded(renderSize, this.RenderSize);
								flag3 = false;
							}
							finally
							{
								this.ArrangeInProgress = false;
								contextLayoutManager.ExitArrange();
								if (flag3 && contextLayoutManager.GetLastExceptionElement() == null)
								{
									contextLayoutManager.SetLastExceptionElement(this);
								}
							}
							this._finalRect = finalRect;
							this.ArrangeDirty = false;
							if (this.ArrangeRequest != null)
							{
								ContextLayoutManager.From(base.Dispatcher).ArrangeQueue.Remove(this);
							}
							if ((flag2 || this.RenderingInvalidated || neverArranged) && this.IsRenderable())
							{
								DrawingContext drawingContext = this.RenderOpen();
								try
								{
									bool flag4 = EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Verbose);
									if (flag4)
									{
										EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientOnRenderBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Verbose, num);
									}
									try
									{
										this.OnRender(drawingContext);
									}
									finally
									{
										if (flag4)
										{
											EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientOnRenderEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Verbose, num);
										}
									}
								}
								finally
								{
									drawingContext.Close();
									this.RenderingInvalidated = false;
								}
								this.updatePixelSnappingGuidelines();
							}
							if (neverArranged)
							{
								base.EndPropertyInitialization();
							}
						}
					}
				}
			}
			finally
			{
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeElementEnd, EventTrace.Keyword.KeywordLayout, EventTrace.Level.Verbose, new object[]
					{
						num,
						finalRect.Top,
						finalRect.Left,
						finalRect.Width,
						finalRect.Height
					});
				}
			}
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnRender(DrawingContext drawingContext)
		{
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00098FC8 File Offset: 0x000975C8
		private void updatePixelSnappingGuidelines()
		{
			if (!this.SnapsToDevicePixels || this._drawingContent == null)
			{
				base.VisualXSnappingGuidelines = (base.VisualYSnappingGuidelines = null);
				return;
			}
			DoubleCollection visualXSnappingGuidelines = base.VisualXSnappingGuidelines;
			if (visualXSnappingGuidelines == null)
			{
				base.VisualXSnappingGuidelines = new DoubleCollection
				{
					0.0,
					this.RenderSize.Width
				};
			}
			else
			{
				int index = visualXSnappingGuidelines.Count - 1;
				if (!DoubleUtil.AreClose(visualXSnappingGuidelines[index], this.RenderSize.Width))
				{
					visualXSnappingGuidelines[index] = this.RenderSize.Width;
				}
			}
			DoubleCollection visualYSnappingGuidelines = base.VisualYSnappingGuidelines;
			if (visualYSnappingGuidelines == null)
			{
				base.VisualYSnappingGuidelines = new DoubleCollection
				{
					0.0,
					this.RenderSize.Height
				};
				return;
			}
			int index2 = visualYSnappingGuidelines.Count - 1;
			if (!DoubleUtil.AreClose(visualYSnappingGuidelines[index2], this.RenderSize.Height))
			{
				visualYSnappingGuidelines[index2] = this.RenderSize.Height;
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x000990E8 File Offset: 0x000976E8
		private bool markForSizeChangedIfNeeded(Size oldSize, Size newSize)
		{
			bool flag = !DoubleUtil.AreClose(oldSize.Width, newSize.Width);
			bool flag2 = !DoubleUtil.AreClose(oldSize.Height, newSize.Height);
			SizeChangedInfo sizeChangedInfo = this.sizeChangedInfo;
			if (sizeChangedInfo != null)
			{
				sizeChangedInfo.Update(flag, flag2);
				return true;
			}
			if (flag || flag2)
			{
				sizeChangedInfo = new SizeChangedInfo(this, oldSize, flag, flag2);
				this.sizeChangedInfo = sizeChangedInfo;
				ContextLayoutManager.From(base.Dispatcher).AddToSizeChangedChain(sizeChangedInfo);
				Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
				return true;
			}
			return false;
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00099169 File Offset: 0x00097769
		internal static Size RoundLayoutSize(Size size, double dpiScaleX, double dpiScaleY)
		{
			return new Size(UIElement.RoundLayoutValue(size.Width, dpiScaleX), UIElement.RoundLayoutValue(size.Height, dpiScaleY));
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0009918C File Offset: 0x0009778C
		internal static double RoundLayoutValue(double value, double dpiScale)
		{
			double num;
			if (!DoubleUtil.AreClose(dpiScale, 1.0))
			{
				num = Math.Round(value * dpiScale) / dpiScale;
				if (DoubleUtil.IsNaN(num) || double.IsInfinity(num) || DoubleUtil.AreClose(num, 1.7976931348623157E+308))
				{
					num = value;
				}
			}
			else
			{
				num = Math.Round(value);
			}
			return num;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x000991E2 File Offset: 0x000977E2
		internal static Rect RoundLayoutRect(Rect rect, double dpiScaleX, double dpiScaleY)
		{
			return new Rect(UIElement.RoundLayoutValue(rect.X, dpiScaleX), UIElement.RoundLayoutValue(rect.Y, dpiScaleY), UIElement.RoundLayoutValue(rect.Width, dpiScaleX), UIElement.RoundLayoutValue(rect.Height, dpiScaleY));
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00099220 File Offset: 0x00097820
		internal static DpiScale EnsureDpiScale()
		{
			if (UIElement._setDpi)
			{
				UIElement._setDpi = false;
				HandleRef hWnd = new HandleRef(null, IntPtr.Zero);
				IntPtr dc = UnsafeNativeMethods.GetDC(hWnd);
				if (dc == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				try
				{
					int deviceCaps = UnsafeNativeMethods.GetDeviceCaps(new HandleRef(null, dc), 88);
					double deviceCaps2 = (double)UnsafeNativeMethods.GetDeviceCaps(new HandleRef(null, dc), 90);
					UIElement._dpiScaleX = (double)deviceCaps / 96.0;
					UIElement._dpiScaleY = deviceCaps2 / 96.0;
				}
				finally
				{
					UnsafeNativeMethods.ReleaseDC(hWnd, new HandleRef(null, dc));
				}
			}
			return new DpiScale(UIElement._dpiScaleX, UIElement._dpiScaleY);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnRenderSizeChanged(SizeChangedInfo info)
		{
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000992D0 File Offset: 0x000978D0
		protected virtual Size MeasureCore(Size availableSize)
		{
			return new Size(0.0, 0.0);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000992EC File Offset: 0x000978EC
		protected virtual void ArrangeCore(Rect finalRect)
		{
			this.RenderSize = finalRect.Size;
			Transform transform = this.RenderTransform;
			if (transform == Transform.Identity)
			{
				transform = null;
			}
			Vector visualOffset = base.VisualOffset;
			if (!DoubleUtil.AreClose(visualOffset.X, finalRect.X) || !DoubleUtil.AreClose(visualOffset.Y, finalRect.Y))
			{
				base.VisualOffset = new Vector(finalRect.X, finalRect.Y);
			}
			if (transform != null)
			{
				TransformGroup transformGroup = new TransformGroup();
				Point renderTransformOrigin = this.RenderTransformOrigin;
				bool flag = renderTransformOrigin.X != 0.0 || renderTransformOrigin.Y != 0.0;
				if (flag)
				{
					transformGroup.Children.Add(new TranslateTransform(-(finalRect.Width * renderTransformOrigin.X), -(finalRect.Height * renderTransformOrigin.Y)));
				}
				transformGroup.Children.Add(transform);
				if (flag)
				{
					transformGroup.Children.Add(new TranslateTransform(finalRect.Width * renderTransformOrigin.X, finalRect.Height * renderTransformOrigin.Y));
				}
				base.VisualTransform = transformGroup;
				return;
			}
			base.VisualTransform = null;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0009941C File Offset: 0x00097A1C
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00099442 File Offset: 0x00097A42
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Size RenderSize
		{
			get
			{
				if (this.Visibility == Visibility.Collapsed)
				{
					return default(Size);
				}
				return this._size;
			}
			set
			{
				this._size = value;
				base.InvalidateHitTestBounds();
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00099454 File Offset: 0x00097A54
		internal override Rect GetHitTestBounds()
		{
			Rect result = new Rect(this._size);
			if (this._drawingContent != null)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				BoundsDrawingContextWalker ctx = mediaContext.AcquireBoundsDrawingContextWalker();
				Rect contentBounds = this._drawingContent.GetContentBounds(ctx);
				mediaContext.ReleaseBoundsDrawingContextWalker(ctx);
				result.Union(contentBounds);
			}
			return result;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x000994A4 File Offset: 0x00097AA4
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x000994B6 File Offset: 0x00097AB6
		public Transform RenderTransform
		{
			get
			{
				return (Transform)base.GetValue(UIElement.RenderTransformProperty);
			}
			set
			{
				base.SetValue(UIElement.RenderTransformProperty, value);
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x000994C4 File Offset: 0x00097AC4
		private static void RenderTransform_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			if (!uielement.NeverMeasured && !uielement.NeverArranged && !e.IsASubPropertyChange)
			{
				uielement.InvalidateArrange();
				uielement.AreTransformsClean = false;
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00099500 File Offset: 0x00097B00
		private static bool IsRenderTransformOriginValid(object value)
		{
			Point point = (Point)value;
			return !DoubleUtil.IsNaN(point.X) && !double.IsPositiveInfinity(point.X) && !double.IsNegativeInfinity(point.X) && (!DoubleUtil.IsNaN(point.Y) && !double.IsPositiveInfinity(point.Y)) && !double.IsNegativeInfinity(point.Y);
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0009956D File Offset: 0x00097B6D
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x0009957F File Offset: 0x00097B7F
		public Point RenderTransformOrigin
		{
			get
			{
				return (Point)base.GetValue(UIElement.RenderTransformOriginProperty);
			}
			set
			{
				base.SetValue(UIElement.RenderTransformOriginProperty, value);
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00099594 File Offset: 0x00097B94
		private static void RenderTransformOrigin_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			if (!uielement.NeverMeasured && !uielement.NeverArranged)
			{
				uielement.InvalidateArrange();
				uielement.AreTransformsClean = false;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000995C8 File Offset: 0x00097BC8
		protected internal override void OnVisualParentChanged(DependencyObject oldParent)
		{
			if (this._parent != null)
			{
				DependencyObject dependencyObject = this._parent;
				if (!InputElement.IsUIElement(dependencyObject) && !InputElement.IsUIElement3D(dependencyObject))
				{
					Visual visual = dependencyObject as Visual;
					if (visual != null)
					{
						visual.VisualAncestorChanged += this.OnVisualAncestorChanged_ForceInherit;
						dependencyObject = InputElement.GetContainingUIElement(visual);
					}
					else
					{
						Visual3D visual3D = dependencyObject as Visual3D;
						if (visual3D != null)
						{
							visual3D.VisualAncestorChanged += this.OnVisualAncestorChanged_ForceInherit;
							dependencyObject = InputElement.GetContainingUIElement(visual3D);
						}
					}
				}
				if (dependencyObject != null)
				{
					UIElement.SynchronizeForceInheritProperties(this, null, null, dependencyObject);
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
					UIElement.SynchronizeForceInheritProperties(this, null, null, dependencyObject2);
				}
			}
			this.SynchronizeReverseInheritPropertyFlags(oldParent, true);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000996B8 File Offset: 0x00097CB8
		private void OnVisualAncestorChanged_ForceInherit(object sender, AncestorChangedEventArgs e)
		{
			DependencyObject dependencyObject;
			if (e.OldParent == null)
			{
				dependencyObject = InputElement.GetContainingUIElement(this._parent);
				if (dependencyObject != null && VisualTreeHelper.IsAncestorOf(e.Ancestor, dependencyObject))
				{
					dependencyObject = null;
				}
			}
			else
			{
				dependencyObject = InputElement.GetContainingUIElement(this._parent);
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
				UIElement.SynchronizeForceInheritProperties(this, null, null, dependencyObject);
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0009971C File Offset: 0x00097D1C
		internal void OnVisualAncestorChanged(object sender, AncestorChangedEventArgs e)
		{
			UIElement uielement = sender as UIElement;
			if (uielement != null)
			{
				PresentationSource.OnVisualAncestorChanged(uielement, e);
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0009973A File Offset: 0x00097D3A
		internal DependencyObject GetUIParent()
		{
			return UIElementHelper.GetUIParent(this, false);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00099743 File Offset: 0x00097D43
		internal DependencyObject GetUIParent(bool continuePastVisualTree)
		{
			return UIElementHelper.GetUIParent(this, continuePastVisualTree);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0009974C File Offset: 0x00097D4C
		internal DependencyObject GetUIParentNo3DTraversal()
		{
			return InputElement.GetContainingUIElement(base.InternalVisualParent, true);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected internal virtual DependencyObject GetUIParentCore()
		{
			return null;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0009975A File Offset: 0x00097D5A
		public void UpdateLayout()
		{
			ContextLayoutManager.From(base.Dispatcher).UpdateLayout();
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0009976C File Offset: 0x00097D6C
		internal static void BuildRouteHelper(DependencyObject e, EventRoute route, RoutedEventArgs args)
		{
			if (route == null)
			{
				throw new ArgumentNullException("route");
			}
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.Source == null)
			{
				throw new ArgumentException(SR.Get("SourceNotSet"));
			}
			if (args.RoutedEvent != route.RoutedEvent)
			{
				throw new ArgumentException(SR.Get("Mismatched_RoutedEvent"));
			}
			if (args.RoutedEvent.RoutingStrategy == RoutingStrategy.Direct)
			{
				UIElement uielement = e as UIElement;
				ContentElement contentElement = null;
				UIElement3D uielement3D = null;
				if (uielement == null)
				{
					contentElement = (e as ContentElement);
					if (contentElement == null)
					{
						uielement3D = (e as UIElement3D);
					}
				}
				if (uielement != null)
				{
					uielement.AddToEventRoute(route, args);
					return;
				}
				if (contentElement != null)
				{
					contentElement.AddToEventRoute(route, args);
					return;
				}
				if (uielement3D != null)
				{
					uielement3D.AddToEventRoute(route, args);
					return;
				}
			}
			else
			{
				int num = 0;
				while (e != null)
				{
					UIElement uielement2 = e as UIElement;
					ContentElement contentElement2 = null;
					UIElement3D uielement3D2 = null;
					if (uielement2 == null)
					{
						contentElement2 = (e as ContentElement);
						if (contentElement2 == null)
						{
							uielement3D2 = (e as UIElement3D);
						}
					}
					if (num++ > 4096)
					{
						throw new InvalidOperationException(SR.Get("TreeLoop"));
					}
					object obj = null;
					if (uielement2 != null)
					{
						obj = uielement2.AdjustEventSource(args);
					}
					else if (contentElement2 != null)
					{
						obj = contentElement2.AdjustEventSource(args);
					}
					else if (uielement3D2 != null)
					{
						obj = uielement3D2.AdjustEventSource(args);
					}
					if (obj != null)
					{
						route.AddSource(obj);
					}
					if (uielement2 != null)
					{
						uielement2.AddSynchronizedInputPreOpportunityHandler(route, args);
						bool continuePastVisualTree = uielement2.BuildRouteCore(route, args);
						uielement2.AddToEventRoute(route, args);
						uielement2.AddSynchronizedInputPostOpportunityHandler(route, args);
						e = uielement2.GetUIParent(continuePastVisualTree);
					}
					else if (contentElement2 != null)
					{
						contentElement2.AddSynchronizedInputPreOpportunityHandler(route, args);
						bool continuePastVisualTree = contentElement2.BuildRouteCore(route, args);
						contentElement2.AddToEventRoute(route, args);
						contentElement2.AddSynchronizedInputPostOpportunityHandler(route, args);
						e = contentElement2.GetUIParent(continuePastVisualTree);
					}
					else if (uielement3D2 != null)
					{
						uielement3D2.AddSynchronizedInputPreOpportunityHandler(route, args);
						bool continuePastVisualTree = uielement3D2.BuildRouteCore(route, args);
						uielement3D2.AddToEventRoute(route, args);
						uielement3D2.AddSynchronizedInputPostOpportunityHandler(route, args);
						e = uielement3D2.GetUIParent(continuePastVisualTree);
					}
					if (e == args.Source)
					{
						route.AddSource(e);
					}
				}
			}
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00099964 File Offset: 0x00097F64
		internal void AddSynchronizedInputPreOpportunityHandler(EventRoute route, RoutedEventArgs args)
		{
			if (InputManager.IsSynchronizedInput)
			{
				if (SynchronizedInputHelper.IsListening(this, args))
				{
					RoutedEventHandler eventHandler = new RoutedEventHandler(this.SynchronizedInputPreOpportunityHandler);
					SynchronizedInputHelper.AddHandlerToRoute(this, route, eventHandler, false);
					return;
				}
				this.AddSynchronizedInputPreOpportunityHandlerCore(route, args);
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddSynchronizedInputPreOpportunityHandlerCore(EventRoute route, RoutedEventArgs args)
		{
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x000999A0 File Offset: 0x00097FA0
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

		// Token: 0x0600084D RID: 2125 RVA: 0x000999DC File Offset: 0x00097FDC
		internal void SynchronizedInputPreOpportunityHandler(object sender, RoutedEventArgs args)
		{
			SynchronizedInputHelper.PreOpportunityHandler(sender, args);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000926F9 File Offset: 0x00090CF9
		internal void SynchronizedInputPostOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (args.Handled && InputManager.SynchronizedInputState == SynchronizedInputStates.HadOpportunity)
			{
				SynchronizedInputHelper.PostOpportunityHandler(sender, args);
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00092712 File Offset: 0x00090D12
		internal bool StartListeningSynchronizedInput(SynchronizedInputType inputType)
		{
			if (InputManager.IsSynchronizedInput)
			{
				return false;
			}
			InputManager.StartListeningSynchronizedInput(this, inputType);
			return true;
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00092726 File Offset: 0x00090D26
		internal void CancelSynchronizedInput()
		{
			InputManager.CancelSynchronizedInput();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000999E8 File Offset: 0x00097FE8
		[FriendAccessAllowed]
		internal static void AddHandler(DependencyObject d, RoutedEvent routedEvent, Delegate handler)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			UIElement uielement = d as UIElement;
			if (uielement != null)
			{
				uielement.AddHandler(routedEvent, handler);
				return;
			}
			ContentElement contentElement = d as ContentElement;
			if (contentElement != null)
			{
				contentElement.AddHandler(routedEvent, handler);
				return;
			}
			UIElement3D uielement3D = d as UIElement3D;
			if (uielement3D != null)
			{
				uielement3D.AddHandler(routedEvent, handler);
				return;
			}
			throw new ArgumentException(SR.Get("Invalid_IInputElement", new object[]
			{
				d.GetType()
			}));
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00099A5C File Offset: 0x0009805C
		[FriendAccessAllowed]
		internal static void RemoveHandler(DependencyObject d, RoutedEvent routedEvent, Delegate handler)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			UIElement uielement = d as UIElement;
			if (uielement != null)
			{
				uielement.RemoveHandler(routedEvent, handler);
				return;
			}
			ContentElement contentElement = d as ContentElement;
			if (contentElement != null)
			{
				contentElement.RemoveHandler(routedEvent, handler);
				return;
			}
			UIElement3D uielement3D = d as UIElement3D;
			if (uielement3D != null)
			{
				uielement3D.RemoveHandler(routedEvent, handler);
				return;
			}
			throw new ArgumentException(SR.Get("Invalid_IInputElement", new object[]
			{
				d.GetType()
			}));
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00099ACE File Offset: 0x000980CE
		internal virtual void OnPresentationSourceChanged(bool attached)
		{
			if (!attached && FocusManager.GetFocusedElement(this) != null)
			{
				FocusManager.SetFocusedElement(this, null);
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00099AE2 File Offset: 0x000980E2
		public Point TranslatePoint(Point point, UIElement relativeTo)
		{
			return InputElement.TranslatePoint(point, this, relativeTo);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00099AEC File Offset: 0x000980EC
		public IInputElement InputHitTest(Point point)
		{
			IInputElement result;
			IInputElement inputElement;
			this.InputHitTest(point, out result, out inputElement);
			return result;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00099B08 File Offset: 0x00098108
		internal void InputHitTest(Point pt, out IInputElement enabledHit, out IInputElement rawHit)
		{
			HitTestResult hitTestResult;
			this.InputHitTest(pt, out enabledHit, out rawHit, out hitTestResult);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00099B20 File Offset: 0x00098120
		internal void InputHitTest(Point pt, out IInputElement enabledHit, out IInputElement rawHit, out HitTestResult rawHitResult)
		{
			PointHitTestParameters hitTestParameters = new PointHitTestParameters(pt);
			UIElement.InputHitTestResult inputHitTestResult = new UIElement.InputHitTestResult();
			VisualTreeHelper.HitTest(this, new HitTestFilterCallback(this.InputHitTestFilterCallback), new HitTestResultCallback(inputHitTestResult.InputHitTestResultCallback), hitTestParameters);
			DependencyObject dependencyObject = inputHitTestResult.Result;
			rawHit = (dependencyObject as IInputElement);
			rawHitResult = inputHitTestResult.HitTestResult;
			enabledHit = null;
			while (dependencyObject != null)
			{
				IContentHost contentHost = dependencyObject as IContentHost;
				if (contentHost != null && (bool)InputElement.GetContainingUIElement(dependencyObject).GetValue(UIElement.IsEnabledProperty))
				{
					pt = InputElement.TranslatePoint(pt, this, dependencyObject);
					IInputElement inputElement;
					rawHit = (inputElement = contentHost.InputHitTest(pt));
					enabledHit = inputElement;
					rawHitResult = null;
					if (enabledHit != null)
					{
						break;
					}
				}
				UIElement uielement = dependencyObject as UIElement;
				if (uielement != null)
				{
					if (rawHit == null)
					{
						rawHit = uielement;
						rawHitResult = null;
					}
					if (uielement.IsEnabled)
					{
						enabledHit = uielement;
						return;
					}
				}
				UIElement3D uielement3D = dependencyObject as UIElement3D;
				if (uielement3D != null)
				{
					if (rawHit == null)
					{
						rawHit = uielement3D;
						rawHitResult = null;
					}
					if (uielement3D.IsEnabled)
					{
						enabledHit = uielement3D;
						return;
					}
				}
				if (dependencyObject == this)
				{
					break;
				}
				dependencyObject = VisualTreeHelper.GetParentInternal(dependencyObject);
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00099C1C File Offset: 0x0009821C
		private HitTestFilterBehavior InputHitTestFilterCallback(DependencyObject currentNode)
		{
			HitTestFilterBehavior result = HitTestFilterBehavior.Continue;
			if (UIElementHelper.IsUIElementOrUIElement3D(currentNode))
			{
				if (!UIElementHelper.IsVisible(currentNode))
				{
					result = HitTestFilterBehavior.ContinueSkipSelfAndChildren;
				}
				if (!UIElementHelper.IsHitTestVisible(currentNode))
				{
					result = HitTestFilterBehavior.ContinueSkipSelfAndChildren;
				}
			}
			else
			{
				result = HitTestFilterBehavior.Continue;
			}
			return result;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00099C4C File Offset: 0x0009824C
		private static RoutedEvent CrackMouseButtonEvent(MouseButtonEventArgs e)
		{
			RoutedEvent result = null;
			MouseButton changedButton = e.ChangedButton;
			if (changedButton != MouseButton.Left)
			{
				if (changedButton == MouseButton.Right)
				{
					if (e.RoutedEvent == Mouse.PreviewMouseDownEvent)
					{
						result = UIElement.PreviewMouseRightButtonDownEvent;
					}
					else if (e.RoutedEvent == Mouse.MouseDownEvent)
					{
						result = UIElement.MouseRightButtonDownEvent;
					}
					else if (e.RoutedEvent == Mouse.PreviewMouseUpEvent)
					{
						result = UIElement.PreviewMouseRightButtonUpEvent;
					}
					else
					{
						result = UIElement.MouseRightButtonUpEvent;
					}
				}
			}
			else if (e.RoutedEvent == Mouse.PreviewMouseDownEvent)
			{
				result = UIElement.PreviewMouseLeftButtonDownEvent;
			}
			else if (e.RoutedEvent == Mouse.MouseDownEvent)
			{
				result = UIElement.MouseLeftButtonDownEvent;
			}
			else if (e.RoutedEvent == Mouse.PreviewMouseUpEvent)
			{
				result = UIElement.PreviewMouseLeftButtonUpEvent;
			}
			else
			{
				result = UIElement.MouseLeftButtonUpEvent;
			}
			return result;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00099CFC File Offset: 0x000982FC
		private static void CrackMouseButtonEventAndReRaiseEvent(DependencyObject sender, MouseButtonEventArgs e)
		{
			RoutedEvent routedEvent = UIElement.CrackMouseButtonEvent(e);
			if (routedEvent != null)
			{
				UIElement.ReRaiseEventAs(sender, e, routedEvent);
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00099D1C File Offset: 0x0009831C
		private static void ReRaiseEventAs(DependencyObject sender, RoutedEventArgs args, RoutedEvent newEvent)
		{
			RoutedEvent routedEvent = args.RoutedEvent;
			args.OverrideRoutedEvent(newEvent);
			object source = args.Source;
			EventRoute eventRoute = EventRouteFactory.FetchObject(args.RoutedEvent);
			if (TraceRoutedEvent.IsEnabled)
			{
				TraceRoutedEvent.Trace(TraceEventType.Start, TraceRoutedEvent.ReRaiseEventAs, new object[]
				{
					args.RoutedEvent,
					sender,
					args,
					args.Handled
				});
			}
			try
			{
				UIElement.BuildRouteHelper(sender, eventRoute, args);
				eventRoute.ReInvokeHandlers(sender, args);
				args.OverrideSource(source);
				args.OverrideRoutedEvent(routedEvent);
			}
			finally
			{
				if (TraceRoutedEvent.IsEnabled)
				{
					TraceRoutedEvent.Trace(TraceEventType.Stop, TraceRoutedEvent.ReRaiseEventAs, new object[]
					{
						args.RoutedEvent,
						sender,
						args,
						args.Handled
					});
				}
			}
			EventRouteFactory.RecycleObject(eventRoute);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00099DF8 File Offset: 0x000983F8
		internal static void RaiseEventImpl(DependencyObject sender, RoutedEventArgs args)
		{
			EventRoute eventRoute = EventRouteFactory.FetchObject(args.RoutedEvent);
			if (TraceRoutedEvent.IsEnabled)
			{
				TraceRoutedEvent.Trace(TraceEventType.Start, TraceRoutedEvent.RaiseEvent, new object[]
				{
					args.RoutedEvent,
					sender,
					args,
					args.Handled
				});
			}
			try
			{
				args.Source = sender;
				UIElement.BuildRouteHelper(sender, eventRoute, args);
				eventRoute.InvokeHandlers(sender, args);
				args.Source = args.OriginalSource;
			}
			finally
			{
				if (TraceRoutedEvent.IsEnabled)
				{
					TraceRoutedEvent.Trace(TraceEventType.Stop, TraceRoutedEvent.RaiseEvent, new object[]
					{
						args.RoutedEvent,
						sender,
						args,
						args.Handled
					});
				}
			}
			EventRouteFactory.RecycleObject(eventRoute);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00099EC4 File Offset: 0x000984C4
		public bool IsMouseDirectlyOver
		{
			get
			{
				return this.IsMouseDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00092735 File Offset: 0x00090D35
		private bool IsMouseDirectlyOver_ComputeValue()
		{
			return Mouse.DirectlyOver == this;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00099ECC File Offset: 0x000984CC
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

		// Token: 0x06000860 RID: 2144 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BlockReverseInheritance()
		{
			return false;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00099F58 File Offset: 0x00098558
		public bool IsMouseOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseOverCache);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00099F65 File Offset: 0x00098565
		public bool IsStylusOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusOverCache);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00099F72 File Offset: 0x00098572
		public bool IsKeyboardFocusWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsKeyboardFocusWithinCache);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00099F7F File Offset: 0x0009857F
		public bool IsMouseCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsMouseCapturedProperty);
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00092805 File Offset: 0x00090E05
		public bool CaptureMouse()
		{
			return Mouse.Capture(this);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00099F91 File Offset: 0x00098591
		public void ReleaseMouseCapture()
		{
			if (Mouse.Captured == this)
			{
				Mouse.Capture(null);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00099FA2 File Offset: 0x000985A2
		public bool IsMouseCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseCaptureWithinCache);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00099FAF File Offset: 0x000985AF
		public bool IsStylusDirectlyOver
		{
			get
			{
				return this.IsStylusDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0009282B File Offset: 0x00090E2B
		private bool IsStylusDirectlyOver_ComputeValue()
		{
			return Stylus.DirectlyOver == this;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00099FB7 File Offset: 0x000985B7
		public bool IsStylusCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsStylusCapturedProperty);
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00092847 File Offset: 0x00090E47
		public bool CaptureStylus()
		{
			return Stylus.Capture(this);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0009284F File Offset: 0x00090E4F
		public void ReleaseStylusCapture()
		{
			Stylus.Capture(null);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00099FC9 File Offset: 0x000985C9
		public bool IsStylusCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusCaptureWithinCache);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00099FD6 File Offset: 0x000985D6
		public bool IsKeyboardFocused
		{
			get
			{
				return this.IsKeyboardFocused_ComputeValue();
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0009286D File Offset: 0x00090E6D
		private bool IsKeyboardFocused_ComputeValue()
		{
			return Keyboard.FocusedElement == this;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00099FE0 File Offset: 0x000985E0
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

		// Token: 0x06000871 RID: 2161 RVA: 0x000864F4 File Offset: 0x00084AF4
		public virtual bool MoveFocus(TraversalRequest request)
		{
			return false;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual DependencyObject PredictFocus(FocusNavigationDirection direction)
		{
			return null;
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0009A025 File Offset: 0x00098625
		protected virtual void OnAccessKey(AccessKeyEventArgs e)
		{
			this.Focus();
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x00092A30 File Offset: 0x00091030
		public bool IsInputMethodEnabled
		{
			get
			{
				return (bool)base.GetValue(InputMethod.IsInputMethodEnabledProperty);
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0009A02E File Offset: 0x0009862E
		private static void Opacity_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushOpacity();
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0009A03B File Offset: 0x0009863B
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0009A04D File Offset: 0x0009864D
		[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(UIElement.OpacityProperty);
			}
			set
			{
				base.SetValue(UIElement.OpacityProperty, value);
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0009A060 File Offset: 0x00098660
		private void pushOpacity()
		{
			if (this.Visibility == Visibility.Visible)
			{
				base.VisualOpacity = this.Opacity;
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0009A076 File Offset: 0x00098676
		private static void OpacityMask_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushOpacityMask();
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0009A083 File Offset: 0x00098683
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x0009A095 File Offset: 0x00098695
		public Brush OpacityMask
		{
			get
			{
				return (Brush)base.GetValue(UIElement.OpacityMaskProperty);
			}
			set
			{
				base.SetValue(UIElement.OpacityMaskProperty, value);
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0009A0A3 File Offset: 0x000986A3
		private void pushOpacityMask()
		{
			base.VisualOpacityMask = this.OpacityMask;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0009A0B1 File Offset: 0x000986B1
		private static void OnBitmapEffectChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushBitmapEffect();
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x0009A0BE File Offset: 0x000986BE
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x0009A0D0 File Offset: 0x000986D0
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffect BitmapEffect
		{
			get
			{
				return (BitmapEffect)base.GetValue(UIElement.BitmapEffectProperty);
			}
			set
			{
				base.SetValue(UIElement.BitmapEffectProperty, value);
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0009A0DE File Offset: 0x000986DE
		private void pushBitmapEffect()
		{
			base.VisualBitmapEffect = this.BitmapEffect;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0009A0EC File Offset: 0x000986EC
		private static void OnEffectChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushEffect();
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0009A0F9 File Offset: 0x000986F9
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x0009A10B File Offset: 0x0009870B
		public Effect Effect
		{
			get
			{
				return (Effect)base.GetValue(UIElement.EffectProperty);
			}
			set
			{
				base.SetValue(UIElement.EffectProperty, value);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0009A119 File Offset: 0x00098719
		private void pushEffect()
		{
			base.VisualEffect = this.Effect;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0009A127 File Offset: 0x00098727
		private static void OnBitmapEffectInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushBitmapEffectInput((BitmapEffectInput)e.NewValue);
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0009A140 File Offset: 0x00098740
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x0009A152 File Offset: 0x00098752
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffectInput BitmapEffectInput
		{
			get
			{
				return (BitmapEffectInput)base.GetValue(UIElement.BitmapEffectInputProperty);
			}
			set
			{
				base.SetValue(UIElement.BitmapEffectInputProperty, value);
			}
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0009A160 File Offset: 0x00098760
		private void pushBitmapEffectInput(BitmapEffectInput newValue)
		{
			base.VisualBitmapEffectInput = newValue;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0009A169 File Offset: 0x00098769
		private static void EdgeMode_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushEdgeMode();
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0009A176 File Offset: 0x00098776
		private void pushEdgeMode()
		{
			base.VisualEdgeMode = RenderOptions.GetEdgeMode(this);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0009A184 File Offset: 0x00098784
		private static void BitmapScalingMode_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushBitmapScalingMode();
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0009A191 File Offset: 0x00098791
		private void pushBitmapScalingMode()
		{
			base.VisualBitmapScalingMode = RenderOptions.GetBitmapScalingMode(this);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0009A19F File Offset: 0x0009879F
		private static void ClearTypeHint_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushClearTypeHint();
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0009A1AC File Offset: 0x000987AC
		private void pushClearTypeHint()
		{
			base.VisualClearTypeHint = RenderOptions.GetClearTypeHint(this);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0009A1BA File Offset: 0x000987BA
		private static void TextHintingMode_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushTextHintingMode();
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0009A1C7 File Offset: 0x000987C7
		private void pushTextHintingMode()
		{
			base.VisualTextHintingMode = TextOptionsInternal.GetTextHintingMode(this);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0009A1D5 File Offset: 0x000987D5
		private static void OnCacheModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).pushCacheMode();
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0009A1E2 File Offset: 0x000987E2
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0009A1F4 File Offset: 0x000987F4
		public CacheMode CacheMode
		{
			get
			{
				return (CacheMode)base.GetValue(UIElement.CacheModeProperty);
			}
			set
			{
				base.SetValue(UIElement.CacheModeProperty, value);
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0009A202 File Offset: 0x00098802
		private void pushCacheMode()
		{
			base.VisualCacheMode = this.CacheMode;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0009A210 File Offset: 0x00098810
		private void pushVisualEffects()
		{
			this.pushCacheMode();
			this.pushOpacity();
			this.pushOpacityMask();
			this.pushBitmapEffect();
			this.pushEdgeMode();
			this.pushBitmapScalingMode();
			this.pushClearTypeHint();
			this.pushTextHintingMode();
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0009A242 File Offset: 0x00098842
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0009A254 File Offset: 0x00098854
		public string Uid
		{
			get
			{
				return (string)base.GetValue(UIElement.UidProperty);
			}
			set
			{
				base.SetValue(UIElement.UidProperty, value);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0009A264 File Offset: 0x00098864
		private static void OnVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			Visibility visibility = (Visibility)e.NewValue;
			uielement.VisibilityCache = visibility;
			uielement.switchVisibilityIfNeeded(visibility);
			uielement.UpdateIsVisibleCache();
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0009A298 File Offset: 0x00098898
		private static bool ValidateVisibility(object o)
		{
			Visibility visibility = (Visibility)o;
			return visibility == Visibility.Visible || visibility == Visibility.Hidden || visibility == Visibility.Collapsed;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0009A2B9 File Offset: 0x000988B9
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0009A2C1 File Offset: 0x000988C1
		[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
		public Visibility Visibility
		{
			get
			{
				return this.VisibilityCache;
			}
			set
			{
				base.SetValue(UIElement.VisibilityProperty, VisibilityBoxes.Box(value));
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0009A2D4 File Offset: 0x000988D4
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

		// Token: 0x0600089D RID: 2205 RVA: 0x0009A300 File Offset: 0x00098900
		private void ensureVisible()
		{
			if (this.ReadFlag(CoreFlags.IsOpacitySuppressed))
			{
				base.VisualOpacity = this.Opacity;
				if (this.ReadFlag(CoreFlags.IsCollapsed))
				{
					this.WriteFlag(CoreFlags.IsCollapsed, false);
					this.signalDesiredSizeChange();
					this.InvalidateVisual();
				}
				this.WriteFlag(CoreFlags.IsOpacitySuppressed, false);
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0009A358 File Offset: 0x00098958
		private void ensureInvisible(bool collapsed)
		{
			if (!this.ReadFlag(CoreFlags.IsOpacitySuppressed))
			{
				base.VisualOpacity = 0.0;
				this.WriteFlag(CoreFlags.IsOpacitySuppressed, true);
			}
			if (!this.ReadFlag(CoreFlags.IsCollapsed) && collapsed)
			{
				this.WriteFlag(CoreFlags.IsCollapsed, true);
				this.signalDesiredSizeChange();
				return;
			}
			if (this.ReadFlag(CoreFlags.IsCollapsed) && !collapsed)
			{
				this.WriteFlag(CoreFlags.IsCollapsed, false);
				this.signalDesiredSizeChange();
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0009A3D4 File Offset: 0x000989D4
		private void signalDesiredSizeChange()
		{
			UIElement uielement;
			IContentHost contentHost;
			this.GetUIParentOrICH(out uielement, out contentHost);
			if (uielement != null)
			{
				uielement.OnChildDesiredSizeChanged(this);
				return;
			}
			if (contentHost != null)
			{
				contentHost.OnChildDesiredSizeChanged(this);
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0009A400 File Offset: 0x00098A00
		private void ensureClip(Size layoutSlotSize)
		{
			Geometry geometry = this.GetLayoutClip(layoutSlotSize);
			if (this.Clip != null)
			{
				if (geometry == null)
				{
					geometry = this.Clip;
				}
				else
				{
					geometry = new CombinedGeometry(GeometryCombineMode.Intersect, geometry, this.Clip);
				}
			}
			base.ChangeVisualClip(geometry, true);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0009A43F File Offset: 0x00098A3F
		protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
		{
			if (this._drawingContent != null && this._drawingContent.HitTestPoint(hitTestParameters.HitPoint))
			{
				return new PointHitTestResult(this, hitTestParameters.HitPoint);
			}
			return null;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0009A46C File Offset: 0x00098A6C
		protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			if (this._drawingContent != null && this.GetHitTestBounds().IntersectsWith(hitTestParameters.Bounds))
			{
				IntersectionDetail intersectionDetail = this._drawingContent.HitTestGeometry(hitTestParameters.InternalHitGeometry);
				if (intersectionDetail != IntersectionDetail.Empty)
				{
					return new GeometryHitTestResult(this, intersectionDetail);
				}
			}
			return null;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0009A4B6 File Offset: 0x00098AB6
		[FriendAccessAllowed]
		internal DrawingContext RenderOpen()
		{
			return new VisualDrawingContext(this);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0009A4C0 File Offset: 0x00098AC0
		internal override void RenderClose(IDrawingContent newContent)
		{
			IDrawingContent drawingContent = this._drawingContent;
			if (drawingContent == null && newContent == null)
			{
				return;
			}
			this._drawingContent = null;
			if (drawingContent != null)
			{
				drawingContent.PropagateChangedHandler(base.ContentsChangedHandler, false);
				base.DisconnectAttachedResource(VisualProxyFlags.IsContentConnected, drawingContent);
			}
			if (newContent != null)
			{
				newContent.PropagateChangedHandler(base.ContentsChangedHandler, true);
			}
			this._drawingContent = newContent;
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0009A528 File Offset: 0x00098B28
		internal override void FreeContent(DUCE.Channel channel)
		{
			if (this._drawingContent != null && base.CheckFlagsAnd(channel, VisualProxyFlags.IsContentConnected))
			{
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), DUCE.ResourceHandle.Null, channel);
				this._drawingContent.ReleaseOnChannel(channel);
				base.SetFlags(channel, false, VisualProxyFlags.IsContentConnected);
			}
			base.FreeContent(channel);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0009A584 File Offset: 0x00098B84
		internal override Rect GetContentBounds()
		{
			if (this._drawingContent != null)
			{
				Rect empty = Rect.Empty;
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				BoundsDrawingContextWalker ctx = mediaContext.AcquireBoundsDrawingContextWalker();
				Rect contentBounds = this._drawingContent.GetContentBounds(ctx);
				mediaContext.ReleaseBoundsDrawingContextWalker(ctx);
				return contentBounds;
			}
			return Rect.Empty;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0009A5CB File Offset: 0x00098BCB
		internal void WalkContent(DrawingContextWalker walker)
		{
			base.VerifyAPIReadOnly();
			if (this._drawingContent != null)
			{
				this._drawingContent.WalkContent(walker);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0009A5E8 File Offset: 0x00098BE8
		internal override void RenderContent(RenderContext ctx, bool isOnChannel)
		{
			DUCE.Channel channel = ctx.Channel;
			if (this._drawingContent != null)
			{
				DUCE.IResource drawingContent = this._drawingContent;
				drawingContent.AddRefOnChannel(channel);
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), drawingContent.GetHandle(channel), channel);
				base.SetFlags(channel, true, VisualProxyFlags.IsContentConnected);
				return;
			}
			if (isOnChannel)
			{
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), DUCE.ResourceHandle.Null, channel);
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0009A654 File Offset: 0x00098C54
		internal override DrawingGroup GetDrawing()
		{
			base.VerifyAPIReadOnly();
			DrawingGroup result = null;
			if (this._drawingContent != null)
			{
				result = DrawingServices.DrawingGroupFromRenderData((RenderData)this._drawingContent);
			}
			return result;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0009A683 File Offset: 0x00098C83
		protected virtual Geometry GetLayoutClip(Size layoutSlotSize)
		{
			if (this.ClipToBounds)
			{
				RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(this.RenderSize));
				rectangleGeometry.Freeze();
				return rectangleGeometry;
			}
			return null;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0009A6A8 File Offset: 0x00098CA8
		private static void ClipToBounds_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			uielement.ClipToBoundsCache = (bool)e.NewValue;
			if (!uielement.NeverMeasured || !uielement.NeverArranged)
			{
				uielement.InvalidateArrange();
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0009A6E4 File Offset: 0x00098CE4
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x0009A6EC File Offset: 0x00098CEC
		public bool ClipToBounds
		{
			get
			{
				return this.ClipToBoundsCache;
			}
			set
			{
				base.SetValue(UIElement.ClipToBoundsProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0009A700 File Offset: 0x00098D00
		private static void Clip_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			if (!uielement.NeverMeasured || !uielement.NeverArranged)
			{
				uielement.InvalidateArrange();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0009A72A File Offset: 0x00098D2A
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0009A73C File Offset: 0x00098D3C
		public Geometry Clip
		{
			get
			{
				return (Geometry)base.GetValue(UIElement.ClipProperty);
			}
			set
			{
				base.SetValue(UIElement.ClipProperty, value);
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0009A74C File Offset: 0x00098D4C
		private static void SnapsToDevicePixels_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			uielement.SnapsToDevicePixelsCache = (bool)e.NewValue;
			if (!uielement.NeverMeasured || !uielement.NeverArranged)
			{
				uielement.InvalidateArrange();
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0009A788 File Offset: 0x00098D88
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x0009A790 File Offset: 0x00098D90
		public bool SnapsToDevicePixels
		{
			get
			{
				return this.SnapsToDevicePixelsCache;
			}
			set
			{
				base.SetValue(UIElement.SnapsToDevicePixelsProperty, value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0009A79E File Offset: 0x00098D9E
		protected internal virtual bool HasEffectiveKeyboardFocus
		{
			get
			{
				return this.IsKeyboardFocused;
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0009A7A6 File Offset: 0x00098DA6
		internal void InvokeAccessKey(AccessKeyEventArgs e)
		{
			this.OnAccessKey(e);
		}

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x060008B6 RID: 2230 RVA: 0x0009A7AF File Offset: 0x00098DAF
		// (remove) Token: 0x060008B7 RID: 2231 RVA: 0x0009A7BD File Offset: 0x00098DBD
		public event RoutedEventHandler GotFocus
		{
			add
			{
				this.AddHandler(UIElement.GotFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(UIElement.GotFocusEvent, value);
			}
		}

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x060008B8 RID: 2232 RVA: 0x0009A7CB File Offset: 0x00098DCB
		// (remove) Token: 0x060008B9 RID: 2233 RVA: 0x0009A7D9 File Offset: 0x00098DD9
		public event RoutedEventHandler LostFocus
		{
			add
			{
				this.AddHandler(UIElement.LostFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(UIElement.LostFocusEvent, value);
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0009A7E8 File Offset: 0x00098DE8
		private static void IsFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			if ((bool)e.NewValue)
			{
				uielement.OnGotFocus(new RoutedEventArgs(UIElement.GotFocusEvent, uielement));
				return;
			}
			uielement.OnLostFocus(new RoutedEventArgs(UIElement.LostFocusEvent, uielement));
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0009A82D File Offset: 0x00098E2D
		protected virtual void OnGotFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0009A82D File Offset: 0x00098E2D
		protected virtual void OnLostFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0009A836 File Offset: 0x00098E36
		public bool IsFocused
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsFocusedProperty);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x0009A848 File Offset: 0x00098E48
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x0009A85A File Offset: 0x00098E5A
		public bool IsEnabled
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsEnabledProperty);
			}
			set
			{
				base.SetValue(UIElement.IsEnabledProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x060008C0 RID: 2240 RVA: 0x0009A86D File Offset: 0x00098E6D
		// (remove) Token: 0x060008C1 RID: 2241 RVA: 0x0009A87B File Offset: 0x00098E7B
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00087B3A File Offset: 0x0008613A
		protected virtual bool IsEnabledCore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0009A88C File Offset: 0x00098E8C
		private static object CoerceIsEnabled(DependencyObject d, object value)
		{
			UIElement uielement = (UIElement)d;
			if (!(bool)value)
			{
				return BooleanBoxes.FalseBox;
			}
			DependencyObject dependencyObject = uielement.GetUIParentCore() as ContentElement;
			if (dependencyObject == null)
			{
				dependencyObject = InputElement.GetContainingUIElement(uielement._parent);
			}
			if (dependencyObject == null || (bool)dependencyObject.GetValue(UIElement.IsEnabledProperty))
			{
				return BooleanBoxes.Box(uielement.IsEnabledCore);
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0009A8F0 File Offset: 0x00098EF0
		private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			uielement.RaiseDependencyPropertyChanged(UIElement.IsEnabledChangedKey, e);
			uielement.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
			AutomationPeer automationPeer = uielement.GetAutomationPeer();
			if (automationPeer != null)
			{
				automationPeer.InvalidatePeer();
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0009A930 File Offset: 0x00098F30
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0009A942 File Offset: 0x00098F42
		public bool IsHitTestVisible
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsHitTestVisibleProperty);
			}
			set
			{
				base.SetValue(UIElement.IsHitTestVisibleProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x060008C7 RID: 2247 RVA: 0x0009A955 File Offset: 0x00098F55
		// (remove) Token: 0x060008C8 RID: 2248 RVA: 0x0009A963 File Offset: 0x00098F63
		public event DependencyPropertyChangedEventHandler IsHitTestVisibleChanged
		{
			add
			{
				this.EventHandlersStoreAdd(UIElement.IsHitTestVisibleChangedKey, value);
			}
			remove
			{
				this.EventHandlersStoreRemove(UIElement.IsHitTestVisibleChangedKey, value);
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0009A974 File Offset: 0x00098F74
		private static object CoerceIsHitTestVisible(DependencyObject d, object value)
		{
			UIElement uielement = (UIElement)d;
			if (!(bool)value)
			{
				return BooleanBoxes.FalseBox;
			}
			DependencyObject containingUIElement = InputElement.GetContainingUIElement(uielement._parent);
			if (containingUIElement == null || UIElementHelper.IsHitTestVisible(containingUIElement))
			{
				return BooleanBoxes.TrueBox;
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0009A9B8 File Offset: 0x00098FB8
		private static void OnIsHitTestVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			uielement.RaiseDependencyPropertyChanged(UIElement.IsHitTestVisibleChangedKey, e);
			uielement.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0009A9DD File Offset: 0x00098FDD
		public bool IsVisible
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsVisibleCache);
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0009A9EA File Offset: 0x00098FEA
		private static object GetIsVisible(DependencyObject d, out BaseValueSourceInternal source)
		{
			source = BaseValueSourceInternal.Local;
			if (!((UIElement)d).IsVisible)
			{
				return BooleanBoxes.FalseBox;
			}
			return BooleanBoxes.TrueBox;
		}

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x060008CD RID: 2253 RVA: 0x0009AA08 File Offset: 0x00099008
		// (remove) Token: 0x060008CE RID: 2254 RVA: 0x0009AA16 File Offset: 0x00099016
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

		// Token: 0x060008CF RID: 2255 RVA: 0x0009AA24 File Offset: 0x00099024
		internal void UpdateIsVisibleCache()
		{
			bool flag = this.Visibility == Visibility.Visible;
			if (flag)
			{
				bool flag2 = false;
				DependencyObject containingUIElement = InputElement.GetContainingUIElement(this._parent);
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
				base.NotifyPropertyChange(new DependencyPropertyChangedEventArgs(UIElement.IsVisibleProperty, UIElement._isVisibleMetadata, BooleanBoxes.Box(!flag), BooleanBoxes.Box(flag)));
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0009AAA0 File Offset: 0x000990A0
		private static void OnIsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			UIElement uielement = (UIElement)d;
			uielement.RaiseDependencyPropertyChanged(UIElement.IsVisibleChangedKey, e);
			uielement.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0009AAC5 File Offset: 0x000990C5
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0009AAD7 File Offset: 0x000990D7
		public bool Focusable
		{
			get
			{
				return (bool)base.GetValue(UIElement.FocusableProperty);
			}
			set
			{
				base.SetValue(UIElement.FocusableProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x140000BB RID: 187
		// (add) Token: 0x060008D3 RID: 2259 RVA: 0x0009AAEA File Offset: 0x000990EA
		// (remove) Token: 0x060008D4 RID: 2260 RVA: 0x0009AAF8 File Offset: 0x000990F8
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

		// Token: 0x060008D5 RID: 2261 RVA: 0x0009AB06 File Offset: 0x00099106
		private static void OnFocusableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((UIElement)d).RaiseDependencyPropertyChanged(UIElement.FocusableChangedKey, e);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0009AB19 File Offset: 0x00099119
		protected virtual AutomationPeer OnCreateAutomationPeer()
		{
			if (!AccessibilitySwitches.ItemsControlDoesNotSupportAutomation)
			{
				UIElement.AutomationNotSupportedByDefaultField.SetValue(this, true);
			}
			return null;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual AutomationPeer OnCreateAutomationPeerInternal()
		{
			return null;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0009AB30 File Offset: 0x00099130
		internal AutomationPeer CreateAutomationPeer()
		{
			base.VerifyAccess();
			AutomationPeer automationPeer;
			if (this.HasAutomationPeer)
			{
				automationPeer = UIElement.AutomationPeerField.GetValue(this);
			}
			else
			{
				if (!AccessibilitySwitches.ItemsControlDoesNotSupportAutomation)
				{
					UIElement.AutomationNotSupportedByDefaultField.ClearValue(this);
					automationPeer = this.OnCreateAutomationPeer();
					if (automationPeer == null && !UIElement.AutomationNotSupportedByDefaultField.GetValue(this))
					{
						automationPeer = this.OnCreateAutomationPeerInternal();
					}
				}
				else
				{
					automationPeer = this.OnCreateAutomationPeer();
				}
				if (automationPeer != null)
				{
					UIElement.AutomationPeerField.SetValue(this, automationPeer);
					this.HasAutomationPeer = true;
				}
			}
			return automationPeer;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0009ABAB File Offset: 0x000991AB
		internal AutomationPeer GetAutomationPeer()
		{
			base.VerifyAccess();
			if (this.HasAutomationPeer)
			{
				return UIElement.AutomationPeerField.GetValue(this);
			}
			return null;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0009ABC8 File Offset: 0x000991C8
		internal AutomationPeer CreateGenericRootAutomationPeer()
		{
			base.VerifyAccess();
			AutomationPeer automationPeer;
			if (this.HasAutomationPeer)
			{
				automationPeer = UIElement.AutomationPeerField.GetValue(this);
			}
			else
			{
				automationPeer = new GenericRootAutomationPeer(this);
				UIElement.AutomationPeerField.SetValue(this, automationPeer);
				this.HasAutomationPeer = true;
			}
			return automationPeer;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0009AC0E File Offset: 0x0009920E
		[Obsolete("PersistId is an obsolete property and may be removed in a future release.  The value of this property is not defined.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int PersistId
		{
			get
			{
				return this._persistId;
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0009AC16 File Offset: 0x00099216
		[FriendAccessAllowed]
		internal void SetPersistId(int value)
		{
			this._persistId = value;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0009AC20 File Offset: 0x00099220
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0009AC4F File Offset: 0x0009924F
		internal Rect PreviousArrangeRect
		{
			[FriendAccessAllowed]
			get
			{
				return this._finalRect;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0009AC57 File Offset: 0x00099257
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0009AC78 File Offset: 0x00099278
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

		// Token: 0x060008E1 RID: 2273 RVA: 0x0009ACE4 File Offset: 0x000992E4
		internal static void SynchronizeForceInheritProperties(UIElement uiElement, ContentElement contentElement, UIElement3D uiElement3D, DependencyObject parent)
		{
			if (uiElement != null || uiElement3D != null)
			{
				if (!(bool)parent.GetValue(UIElement.IsEnabledProperty))
				{
					if (uiElement != null)
					{
						uiElement.CoerceValue(UIElement.IsEnabledProperty);
					}
					else
					{
						uiElement3D.CoerceValue(UIElement.IsEnabledProperty);
					}
				}
				if (!(bool)parent.GetValue(UIElement.IsHitTestVisibleProperty))
				{
					if (uiElement != null)
					{
						uiElement.CoerceValue(UIElement.IsHitTestVisibleProperty);
					}
					else
					{
						uiElement3D.CoerceValue(UIElement.IsHitTestVisibleProperty);
					}
				}
				if ((bool)parent.GetValue(UIElement.IsVisibleProperty))
				{
					if (uiElement != null)
					{
						uiElement.UpdateIsVisibleCache();
						return;
					}
					uiElement3D.UpdateIsVisibleCache();
					return;
				}
			}
			else if (contentElement != null && !(bool)parent.GetValue(UIElement.IsEnabledProperty))
			{
				contentElement.CoerceValue(UIElement.IsEnabledProperty);
			}
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0009AD94 File Offset: 0x00099394
		internal static void InvalidateForceInheritPropertyOnChildren(Visual v, DependencyProperty property)
		{
			int internalVisual2DOr3DChildrenCount = v.InternalVisual2DOr3DChildrenCount;
			for (int i = 0; i < internalVisual2DOr3DChildrenCount; i++)
			{
				DependencyObject dependencyObject = v.InternalGet2DOr3DVisualChild(i);
				Visual visual = dependencyObject as Visual;
				if (visual != null)
				{
					UIElement uielement = visual as UIElement;
					if (uielement != null)
					{
						if (property == UIElement.IsVisibleProperty)
						{
							uielement.UpdateIsVisibleCache();
						}
						else
						{
							uielement.CoerceValue(property);
						}
					}
					else
					{
						visual.InvalidateForceInheritPropertyOnChildren(property);
					}
				}
				else
				{
					Visual3D visual3D = dependencyObject as Visual3D;
					if (visual3D != null)
					{
						UIElement3D uielement3D = visual3D as UIElement3D;
						if (uielement3D != null)
						{
							if (property == UIElement.IsVisibleProperty)
							{
								uielement3D.UpdateIsVisibleCache();
							}
							else
							{
								uielement3D.CoerceValue(property);
							}
						}
						else
						{
							visual3D.InvalidateForceInheritPropertyOnChildren(property);
						}
					}
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0009AE38 File Offset: 0x00099438
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0009AE4A File Offset: 0x0009944A
		[CustomCategory("Touch_Category")]
		public bool IsManipulationEnabled
		{
			get
			{
				return (bool)base.GetValue(UIElement.IsManipulationEnabledProperty);
			}
			set
			{
				base.SetValue(UIElement.IsManipulationEnabledProperty, value);
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0009AE58 File Offset: 0x00099458
		private static void OnIsManipulationEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if ((bool)e.NewValue)
			{
				((UIElement)d).CoerceStylusProperties();
				return;
			}
			Manipulation.TryCompleteManipulation((UIElement)d);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0009AE80 File Offset: 0x00099480
		private void CoerceStylusProperties()
		{
			if (UIElement.IsDefaultValue(this, Stylus.IsFlicksEnabledProperty))
			{
				base.SetCurrentValueInternal(Stylus.IsFlicksEnabledProperty, BooleanBoxes.FalseBox);
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0009AEA0 File Offset: 0x000994A0
		private static bool IsDefaultValue(DependencyObject dependencyObject, DependencyProperty dependencyProperty)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			return dependencyObject.GetValueSource(dependencyProperty, null, out flag, out flag2, out flag3, out flag4, out flag5) == BaseValueSourceInternal.Default && !flag2 && !flag3 && !flag4;
		}

		// Token: 0x140000BC RID: 188
		// (add) Token: 0x060008E8 RID: 2280 RVA: 0x0009AECE File Offset: 0x000994CE
		// (remove) Token: 0x060008E9 RID: 2281 RVA: 0x0009AEDD File Offset: 0x000994DD
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationStartingEventArgs> ManipulationStarting
		{
			add
			{
				this.AddHandler(UIElement.ManipulationStartingEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationStartingEvent, value);
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0009AEEB File Offset: 0x000994EB
		private static void OnManipulationStartingThunk(object sender, ManipulationStartingEventArgs e)
		{
			((UIElement)sender).OnManipulationStarting(e);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationStarting(ManipulationStartingEventArgs e)
		{
		}

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x060008EC RID: 2284 RVA: 0x0009AEF9 File Offset: 0x000994F9
		// (remove) Token: 0x060008ED RID: 2285 RVA: 0x0009AF08 File Offset: 0x00099508
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationStartedEventArgs> ManipulationStarted
		{
			add
			{
				this.AddHandler(UIElement.ManipulationStartedEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationStartedEvent, value);
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0009AF16 File Offset: 0x00099516
		private static void OnManipulationStartedThunk(object sender, ManipulationStartedEventArgs e)
		{
			((UIElement)sender).OnManipulationStarted(e);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationStarted(ManipulationStartedEventArgs e)
		{
		}

		// Token: 0x140000BE RID: 190
		// (add) Token: 0x060008F0 RID: 2288 RVA: 0x0009AF24 File Offset: 0x00099524
		// (remove) Token: 0x060008F1 RID: 2289 RVA: 0x0009AF33 File Offset: 0x00099533
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationDeltaEventArgs> ManipulationDelta
		{
			add
			{
				this.AddHandler(UIElement.ManipulationDeltaEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationDeltaEvent, value);
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0009AF41 File Offset: 0x00099541
		private static void OnManipulationDeltaThunk(object sender, ManipulationDeltaEventArgs e)
		{
			((UIElement)sender).OnManipulationDelta(e);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationDelta(ManipulationDeltaEventArgs e)
		{
		}

		// Token: 0x140000BF RID: 191
		// (add) Token: 0x060008F4 RID: 2292 RVA: 0x0009AF4F File Offset: 0x0009954F
		// (remove) Token: 0x060008F5 RID: 2293 RVA: 0x0009AF5E File Offset: 0x0009955E
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationInertiaStartingEventArgs> ManipulationInertiaStarting
		{
			add
			{
				this.AddHandler(UIElement.ManipulationInertiaStartingEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationInertiaStartingEvent, value);
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0009AF6C File Offset: 0x0009956C
		private static void OnManipulationInertiaStartingThunk(object sender, ManipulationInertiaStartingEventArgs e)
		{
			((UIElement)sender).OnManipulationInertiaStarting(e);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationInertiaStarting(ManipulationInertiaStartingEventArgs e)
		{
		}

		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x060008F8 RID: 2296 RVA: 0x0009AF7A File Offset: 0x0009957A
		// (remove) Token: 0x060008F9 RID: 2297 RVA: 0x0009AF89 File Offset: 0x00099589
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationBoundaryFeedbackEventArgs> ManipulationBoundaryFeedback
		{
			add
			{
				this.AddHandler(UIElement.ManipulationBoundaryFeedbackEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationBoundaryFeedbackEvent, value);
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0009AF97 File Offset: 0x00099597
		private static void OnManipulationBoundaryFeedbackThunk(object sender, ManipulationBoundaryFeedbackEventArgs e)
		{
			((UIElement)sender).OnManipulationBoundaryFeedback(e);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationBoundaryFeedback(ManipulationBoundaryFeedbackEventArgs e)
		{
		}

		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x060008FC RID: 2300 RVA: 0x0009AFA5 File Offset: 0x000995A5
		// (remove) Token: 0x060008FD RID: 2301 RVA: 0x0009AFB4 File Offset: 0x000995B4
		[CustomCategory("Touch_Category")]
		public event EventHandler<ManipulationCompletedEventArgs> ManipulationCompleted
		{
			add
			{
				this.AddHandler(UIElement.ManipulationCompletedEvent, value, false);
			}
			remove
			{
				this.RemoveHandler(UIElement.ManipulationCompletedEvent, value);
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0009AFC2 File Offset: 0x000995C2
		private static void OnManipulationCompletedThunk(object sender, ManipulationCompletedEventArgs e)
		{
			((UIElement)sender).OnManipulationCompleted(e);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationCompleted(ManipulationCompletedEventArgs e)
		{
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0009AFD0 File Offset: 0x000995D0
		public bool AreAnyTouchesOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesOverCache);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0009AFDD File Offset: 0x000995DD
		public bool AreAnyTouchesDirectlyOver
		{
			get
			{
				return (bool)base.GetValue(UIElement.AreAnyTouchesDirectlyOverProperty);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0009AFEF File Offset: 0x000995EF
		public bool AreAnyTouchesCapturedWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesCapturedWithinCache);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0009AFFC File Offset: 0x000995FC
		public bool AreAnyTouchesCaptured
		{
			get
			{
				return (bool)base.GetValue(UIElement.AreAnyTouchesCapturedProperty);
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00092B06 File Offset: 0x00091106
		public bool CaptureTouch(TouchDevice touchDevice)
		{
			if (touchDevice == null)
			{
				throw new ArgumentNullException("touchDevice");
			}
			return touchDevice.Capture(this);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00092B1D File Offset: 0x0009111D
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

		// Token: 0x06000906 RID: 2310 RVA: 0x00092B41 File Offset: 0x00091141
		public void ReleaseAllTouchCaptures()
		{
			TouchDevice.ReleaseAllCaptures(this);
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00092B49 File Offset: 0x00091149
		public IEnumerable<TouchDevice> TouchesCaptured
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, false);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00092B52 File Offset: 0x00091152
		public IEnumerable<TouchDevice> TouchesCapturedWithin
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, true);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00092B5B File Offset: 0x0009115B
		public IEnumerable<TouchDevice> TouchesOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, true);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00092B64 File Offset: 0x00091164
		public IEnumerable<TouchDevice> TouchesDirectlyOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, false);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0009B010 File Offset: 0x00099610
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0009B039 File Offset: 0x00099639
		internal UIElement PositionAndSizeOfSetController
		{
			get
			{
				UIElement result = null;
				WeakReference<UIElement> value = UIElement._positionAndSizeOfSetController.GetValue(this);
				if (value != null)
				{
					value.TryGetTarget(out result);
				}
				return result;
			}
			set
			{
				if (value != null)
				{
					UIElement._positionAndSizeOfSetController.SetValue(this, new WeakReference<UIElement>(value));
					return;
				}
				UIElement._positionAndSizeOfSetController.ClearValue(this);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0009B05B File Offset: 0x0009965B
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0009B068 File Offset: 0x00099668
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

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0009B076 File Offset: 0x00099676
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0009B083 File Offset: 0x00099683
		private bool RenderingInvalidated
		{
			get
			{
				return this.ReadFlag(CoreFlags.RenderingInvalidated);
			}
			set
			{
				this.WriteFlag(CoreFlags.RenderingInvalidated, value);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0009B091 File Offset: 0x00099691
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0009B09A File Offset: 0x0009969A
		internal bool SnapsToDevicePixelsCache
		{
			get
			{
				return this.ReadFlag(CoreFlags.SnapsToDevicePixelsCache);
			}
			set
			{
				this.WriteFlag(CoreFlags.SnapsToDevicePixelsCache, value);
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0009B0A4 File Offset: 0x000996A4
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0009B0AD File Offset: 0x000996AD
		internal bool ClipToBoundsCache
		{
			get
			{
				return this.ReadFlag(CoreFlags.ClipToBoundsCache);
			}
			set
			{
				this.WriteFlag(CoreFlags.ClipToBoundsCache, value);
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0009B0B7 File Offset: 0x000996B7
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0009B0C0 File Offset: 0x000996C0
		internal bool MeasureDirty
		{
			get
			{
				return this.ReadFlag(CoreFlags.MeasureDirty);
			}
			set
			{
				this.WriteFlag(CoreFlags.MeasureDirty, value);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0009B0CA File Offset: 0x000996CA
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0009B0D3 File Offset: 0x000996D3
		internal bool ArrangeDirty
		{
			get
			{
				return this.ReadFlag(CoreFlags.ArrangeDirty);
			}
			set
			{
				this.WriteFlag(CoreFlags.ArrangeDirty, value);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0009B0DD File Offset: 0x000996DD
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0009B0E7 File Offset: 0x000996E7
		internal bool MeasureInProgress
		{
			get
			{
				return this.ReadFlag(CoreFlags.MeasureInProgress);
			}
			set
			{
				this.WriteFlag(CoreFlags.MeasureInProgress, value);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0009B0F2 File Offset: 0x000996F2
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0009B0FC File Offset: 0x000996FC
		internal bool ArrangeInProgress
		{
			get
			{
				return this.ReadFlag(CoreFlags.ArrangeInProgress);
			}
			set
			{
				this.WriteFlag(CoreFlags.ArrangeInProgress, value);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0009B107 File Offset: 0x00099707
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0009B111 File Offset: 0x00099711
		internal bool NeverMeasured
		{
			get
			{
				return this.ReadFlag(CoreFlags.NeverMeasured);
			}
			set
			{
				this.WriteFlag(CoreFlags.NeverMeasured, value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0009B11C File Offset: 0x0009971C
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0009B129 File Offset: 0x00099729
		internal bool NeverArranged
		{
			get
			{
				return this.ReadFlag(CoreFlags.NeverArranged);
			}
			set
			{
				this.WriteFlag(CoreFlags.NeverArranged, value);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0009B137 File Offset: 0x00099737
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0009B144 File Offset: 0x00099744
		internal bool MeasureDuringArrange
		{
			get
			{
				return this.ReadFlag(CoreFlags.MeasureDuringArrange);
			}
			set
			{
				this.WriteFlag(CoreFlags.MeasureDuringArrange, value);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0009B152 File Offset: 0x00099752
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0009B15F File Offset: 0x0009975F
		internal bool AreTransformsClean
		{
			get
			{
				return this.ReadFlag(CoreFlags.AreTransformsClean);
			}
			set
			{
				this.WriteFlag(CoreFlags.AreTransformsClean, value);
			}
		}

		// Token: 0x040005D0 RID: 1488
		private static readonly Type _typeofThis = typeof(UIElement);

		// Token: 0x0400061C RID: 1564
		internal static readonly DependencyPropertyKey IsMouseDirectlyOverPropertyKey;

		// Token: 0x0400061D RID: 1565
		public static readonly DependencyProperty IsMouseDirectlyOverProperty;

		// Token: 0x0400061E RID: 1566
		internal static readonly EventPrivateKey IsMouseDirectlyOverChangedKey;

		// Token: 0x0400061F RID: 1567
		internal static readonly DependencyPropertyKey IsMouseOverPropertyKey;

		// Token: 0x04000620 RID: 1568
		public static readonly DependencyProperty IsMouseOverProperty;

		// Token: 0x04000621 RID: 1569
		internal static readonly DependencyPropertyKey IsStylusOverPropertyKey;

		// Token: 0x04000622 RID: 1570
		public static readonly DependencyProperty IsStylusOverProperty;

		// Token: 0x04000623 RID: 1571
		internal static readonly DependencyPropertyKey IsKeyboardFocusWithinPropertyKey;

		// Token: 0x04000624 RID: 1572
		public static readonly DependencyProperty IsKeyboardFocusWithinProperty;

		// Token: 0x04000625 RID: 1573
		internal static readonly EventPrivateKey IsKeyboardFocusWithinChangedKey;

		// Token: 0x04000626 RID: 1574
		internal static readonly DependencyPropertyKey IsMouseCapturedPropertyKey;

		// Token: 0x04000627 RID: 1575
		public static readonly DependencyProperty IsMouseCapturedProperty;

		// Token: 0x04000628 RID: 1576
		internal static readonly EventPrivateKey IsMouseCapturedChangedKey;

		// Token: 0x04000629 RID: 1577
		internal static readonly DependencyPropertyKey IsMouseCaptureWithinPropertyKey;

		// Token: 0x0400062A RID: 1578
		public static readonly DependencyProperty IsMouseCaptureWithinProperty;

		// Token: 0x0400062B RID: 1579
		internal static readonly EventPrivateKey IsMouseCaptureWithinChangedKey;

		// Token: 0x0400062C RID: 1580
		internal static readonly DependencyPropertyKey IsStylusDirectlyOverPropertyKey;

		// Token: 0x0400062D RID: 1581
		public static readonly DependencyProperty IsStylusDirectlyOverProperty;

		// Token: 0x0400062E RID: 1582
		internal static readonly EventPrivateKey IsStylusDirectlyOverChangedKey;

		// Token: 0x0400062F RID: 1583
		internal static readonly DependencyPropertyKey IsStylusCapturedPropertyKey;

		// Token: 0x04000630 RID: 1584
		public static readonly DependencyProperty IsStylusCapturedProperty;

		// Token: 0x04000631 RID: 1585
		internal static readonly EventPrivateKey IsStylusCapturedChangedKey;

		// Token: 0x04000632 RID: 1586
		internal static readonly DependencyPropertyKey IsStylusCaptureWithinPropertyKey;

		// Token: 0x04000633 RID: 1587
		public static readonly DependencyProperty IsStylusCaptureWithinProperty;

		// Token: 0x04000634 RID: 1588
		internal static readonly EventPrivateKey IsStylusCaptureWithinChangedKey;

		// Token: 0x04000635 RID: 1589
		internal static readonly DependencyPropertyKey IsKeyboardFocusedPropertyKey;

		// Token: 0x04000636 RID: 1590
		public static readonly DependencyProperty IsKeyboardFocusedProperty;

		// Token: 0x04000637 RID: 1591
		internal static readonly EventPrivateKey IsKeyboardFocusedChangedKey;

		// Token: 0x04000638 RID: 1592
		internal static readonly DependencyPropertyKey AreAnyTouchesDirectlyOverPropertyKey;

		// Token: 0x04000639 RID: 1593
		public static readonly DependencyProperty AreAnyTouchesDirectlyOverProperty;

		// Token: 0x0400063A RID: 1594
		internal static readonly DependencyPropertyKey AreAnyTouchesOverPropertyKey;

		// Token: 0x0400063B RID: 1595
		public static readonly DependencyProperty AreAnyTouchesOverProperty;

		// Token: 0x0400063C RID: 1596
		internal static readonly DependencyPropertyKey AreAnyTouchesCapturedPropertyKey;

		// Token: 0x0400063D RID: 1597
		public static readonly DependencyProperty AreAnyTouchesCapturedProperty;

		// Token: 0x0400063E RID: 1598
		internal static readonly DependencyPropertyKey AreAnyTouchesCapturedWithinPropertyKey;

		// Token: 0x0400063F RID: 1599
		public static readonly DependencyProperty AreAnyTouchesCapturedWithinProperty;

		// Token: 0x04000640 RID: 1600
		private CoreFlags _flags;

		// Token: 0x04000641 RID: 1601
		public static readonly DependencyProperty AllowDropProperty;

		// Token: 0x04000642 RID: 1602
		[CommonDependencyProperty]
		public static readonly DependencyProperty RenderTransformProperty;

		// Token: 0x04000643 RID: 1603
		public static readonly DependencyProperty RenderTransformOriginProperty;

		// Token: 0x04000644 RID: 1604
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x04000645 RID: 1605
		public static readonly DependencyProperty OpacityMaskProperty;

		// Token: 0x04000646 RID: 1606
		public static readonly DependencyProperty BitmapEffectProperty;

		// Token: 0x04000647 RID: 1607
		public static readonly DependencyProperty EffectProperty;

		// Token: 0x04000648 RID: 1608
		public static readonly DependencyProperty BitmapEffectInputProperty;

		// Token: 0x04000649 RID: 1609
		public static readonly DependencyProperty CacheModeProperty;

		// Token: 0x0400064A RID: 1610
		public static readonly DependencyProperty UidProperty;

		// Token: 0x0400064B RID: 1611
		[CommonDependencyProperty]
		public static readonly DependencyProperty VisibilityProperty;

		// Token: 0x0400064C RID: 1612
		[CommonDependencyProperty]
		public static readonly DependencyProperty ClipToBoundsProperty;

		// Token: 0x0400064D RID: 1613
		public static readonly DependencyProperty ClipProperty;

		// Token: 0x0400064E RID: 1614
		public static readonly DependencyProperty SnapsToDevicePixelsProperty;

		// Token: 0x04000651 RID: 1617
		internal static readonly DependencyPropertyKey IsFocusedPropertyKey;

		// Token: 0x04000652 RID: 1618
		public static readonly DependencyProperty IsFocusedProperty;

		// Token: 0x04000653 RID: 1619
		[CommonDependencyProperty]
		public static readonly DependencyProperty IsEnabledProperty;

		// Token: 0x04000654 RID: 1620
		internal static readonly EventPrivateKey IsEnabledChangedKey;

		// Token: 0x04000655 RID: 1621
		public static readonly DependencyProperty IsHitTestVisibleProperty;

		// Token: 0x04000656 RID: 1622
		internal static readonly EventPrivateKey IsHitTestVisibleChangedKey;

		// Token: 0x04000657 RID: 1623
		private static PropertyMetadata _isVisibleMetadata;

		// Token: 0x04000658 RID: 1624
		internal static readonly DependencyPropertyKey IsVisiblePropertyKey;

		// Token: 0x04000659 RID: 1625
		public static readonly DependencyProperty IsVisibleProperty;

		// Token: 0x0400065A RID: 1626
		internal static readonly EventPrivateKey IsVisibleChangedKey;

		// Token: 0x0400065B RID: 1627
		[CommonDependencyProperty]
		public static readonly DependencyProperty FocusableProperty;

		// Token: 0x0400065C RID: 1628
		internal static readonly EventPrivateKey FocusableChangedKey;

		// Token: 0x0400065D RID: 1629
		public static readonly DependencyProperty IsManipulationEnabledProperty;

		// Token: 0x04000664 RID: 1636
		private Rect _finalRect;

		// Token: 0x04000665 RID: 1637
		private Size _desiredSize;

		// Token: 0x04000666 RID: 1638
		private Size _previousAvailableSize;

		// Token: 0x04000667 RID: 1639
		private IDrawingContent _drawingContent;

		// Token: 0x04000668 RID: 1640
		internal ContextLayoutManager.LayoutQueue.Request MeasureRequest;

		// Token: 0x04000669 RID: 1641
		internal ContextLayoutManager.LayoutQueue.Request ArrangeRequest;

		// Token: 0x0400066A RID: 1642
		private int _persistId;

		// Token: 0x0400066B RID: 1643
		internal static List<double> DpiScaleXValues;

		// Token: 0x0400066C RID: 1644
		internal static List<double> DpiScaleYValues;

		// Token: 0x0400066D RID: 1645
		internal static object DpiLock;

		// Token: 0x0400066E RID: 1646
		private static double _dpiScaleX;

		// Token: 0x0400066F RID: 1647
		private static double _dpiScaleY;

		// Token: 0x04000670 RID: 1648
		private static bool _setDpi;

		// Token: 0x04000671 RID: 1649
		internal static readonly UncommonField<EventHandlersStore> EventHandlersStoreField;

		// Token: 0x04000672 RID: 1650
		internal static readonly UncommonField<InputBindingCollection> InputBindingCollectionField;

		// Token: 0x04000673 RID: 1651
		internal static readonly UncommonField<CommandBindingCollection> CommandBindingCollectionField;

		// Token: 0x04000674 RID: 1652
		private static readonly UncommonField<object> LayoutUpdatedListItemsField;

		// Token: 0x04000675 RID: 1653
		private static readonly UncommonField<EventHandler> LayoutUpdatedHandlersField;

		// Token: 0x04000676 RID: 1654
		private static readonly UncommonField<StylusPlugInCollection> StylusPlugInsField;

		// Token: 0x04000677 RID: 1655
		private static readonly UncommonField<AutomationPeer> AutomationPeerField;

		// Token: 0x04000678 RID: 1656
		private static readonly UncommonField<WeakReference<UIElement>> _positionAndSizeOfSetController;

		// Token: 0x04000679 RID: 1657
		private static readonly UncommonField<bool> AutomationNotSupportedByDefaultField;

		// Token: 0x0400067A RID: 1658
		internal SizeChangedInfo sizeChangedInfo;

		// Token: 0x0400067B RID: 1659
		internal static readonly FocusWithinProperty FocusWithinProperty;

		// Token: 0x0400067C RID: 1660
		internal static readonly MouseOverProperty MouseOverProperty;

		// Token: 0x0400067D RID: 1661
		internal static readonly MouseCaptureWithinProperty MouseCaptureWithinProperty;

		// Token: 0x0400067E RID: 1662
		internal static readonly StylusOverProperty StylusOverProperty;

		// Token: 0x0400067F RID: 1663
		internal static readonly StylusCaptureWithinProperty StylusCaptureWithinProperty;

		// Token: 0x04000680 RID: 1664
		internal static readonly TouchesOverProperty TouchesOverProperty;

		// Token: 0x04000681 RID: 1665
		internal static readonly TouchesCapturedWithinProperty TouchesCapturedWithinProperty;

		// Token: 0x04000682 RID: 1666
		private Size _size;

		// Token: 0x04000683 RID: 1667
		internal const int MAX_ELEMENTS_IN_ROUTE = 4096;

		// Token: 0x020003D0 RID: 976
		private class InputHitTestResult
		{
			// Token: 0x060028EB RID: 10475 RVA: 0x00113E19 File Offset: 0x00112419
			public HitTestResultBehavior InputHitTestResultCallback(HitTestResult result)
			{
				this._result = result;
				return HitTestResultBehavior.Stop;
			}

			// Token: 0x170007E3 RID: 2019
			// (get) Token: 0x060028EC RID: 10476 RVA: 0x00113E23 File Offset: 0x00112423
			public DependencyObject Result
			{
				get
				{
					if (this._result == null)
					{
						return null;
					}
					return this._result.VisualHit;
				}
			}

			// Token: 0x170007E4 RID: 2020
			// (get) Token: 0x060028ED RID: 10477 RVA: 0x00113E3A File Offset: 0x0011243A
			public HitTestResult HitTestResult
			{
				get
				{
					return this._result;
				}
			}

			// Token: 0x04001CED RID: 7405
			private HitTestResult _result;
		}
	}
}
