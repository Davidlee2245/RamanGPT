using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020000DA RID: 218
	public class ContentElement : DependencyObject, IAnimatable, IInputElement
	{
		// Token: 0x060004A7 RID: 1191 RVA: 0x00090AFF File Offset: 0x0008F0FF
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock)
		{
			this.ApplyAnimationClock(dp, clock, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00090B0C File Offset: 0x0008F10C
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

		// Token: 0x060004A9 RID: 1193 RVA: 0x00090BF5 File Offset: 0x0008F1F5
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation)
		{
			this.BeginAnimation(dp, animation, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00090C00 File Offset: 0x0008F200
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

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00090CDF File Offset: 0x0008F2DF
		public bool HasAnimatedProperties
		{
			get
			{
				base.VerifyAccess();
				return base.IAnimatable_HasAnimatedProperties;
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00090CF0 File Offset: 0x0008F2F0
		public object GetAnimationBaseValue(DependencyProperty dp)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			return base.GetValueEntry(base.LookupEntry(dp.GlobalIndex), dp, null, RequestFlags.AnimationBaseValue).Value;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00090D28 File Offset: 0x0008F328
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

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00090D50 File Offset: 0x0008F350
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public InputBindingCollection InputBindings
		{
			get
			{
				base.VerifyAccess();
				InputBindingCollection inputBindingCollection = ContentElement.InputBindingCollectionField.GetValue(this);
				if (inputBindingCollection == null)
				{
					inputBindingCollection = new InputBindingCollection(this);
					ContentElement.InputBindingCollectionField.SetValue(this, inputBindingCollection);
				}
				return inputBindingCollection;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00090D86 File Offset: 0x0008F386
		internal InputBindingCollection InputBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return ContentElement.InputBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00090D9C File Offset: 0x0008F39C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInputBindings()
		{
			InputBindingCollection value = ContentElement.InputBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00090DC4 File Offset: 0x0008F3C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandBindingCollection CommandBindings
		{
			get
			{
				base.VerifyAccess();
				CommandBindingCollection commandBindingCollection = ContentElement.CommandBindingCollectionField.GetValue(this);
				if (commandBindingCollection == null)
				{
					commandBindingCollection = new CommandBindingCollection();
					ContentElement.CommandBindingCollectionField.SetValue(this, commandBindingCollection);
				}
				return commandBindingCollection;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00090DF9 File Offset: 0x0008F3F9
		internal CommandBindingCollection CommandBindingsInternal
		{
			get
			{
				base.VerifyAccess();
				return ContentElement.CommandBindingCollectionField.GetValue(this);
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00090E0C File Offset: 0x0008F40C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommandBindings()
		{
			CommandBindingCollection value = ContentElement.CommandBindingCollectionField.GetValue(this);
			return value != null && value.Count > 0;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BuildRouteCore(EventRoute route, RoutedEventArgs args)
		{
			return false;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00090E34 File Offset: 0x0008F434
		internal void BuildRoute(EventRoute route, RoutedEventArgs args)
		{
			UIElement.BuildRouteHelper(this, route, args);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00090E3E File Offset: 0x0008F43E
		public void RaiseEvent(RoutedEventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			e.ClearUserInitiated();
			UIElement.RaiseEventImpl(this, e);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00090E5B File Offset: 0x0008F45B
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

		// Token: 0x060004B8 RID: 1208 RVA: 0x00090E84 File Offset: 0x0008F484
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

		// Token: 0x060004B9 RID: 1209 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual object AdjustEventSource(RoutedEventArgs args)
		{
			return null;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00090EC8 File Offset: 0x0008F4C8
		public void AddHandler(RoutedEvent routedEvent, Delegate handler)
		{
			this.AddHandler(routedEvent, handler, false);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00090ED4 File Offset: 0x0008F4D4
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

		// Token: 0x060004BC RID: 1212 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnAddHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00090F34 File Offset: 0x0008F534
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
					ContentElement.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnRemoveHandler(RoutedEvent routedEvent, Delegate handler)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00090FAF File Offset: 0x0008F5AF
		private void EventHandlersStoreAdd(EventPrivateKey key, Delegate handler)
		{
			this.EnsureEventHandlersStore();
			this.EventHandlersStore.Add(key, handler);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00090FC4 File Offset: 0x0008F5C4
		private void EventHandlersStoreRemove(EventPrivateKey key, Delegate handler)
		{
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				eventHandlersStore.Remove(key, handler);
				if (eventHandlersStore.Count == 0)
				{
					ContentElement.EventHandlersStoreField.ClearValue(this);
					this.WriteFlag(CoreFlags.ExistsEventHandlersStore, false);
				}
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00091004 File Offset: 0x0008F604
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

		// Token: 0x060004C2 RID: 1218 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddToEventRouteCore(EventRoute route, RoutedEventArgs args)
		{
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000910E9 File Offset: 0x0008F6E9
		internal EventHandlersStore EventHandlersStore
		{
			[FriendAccessAllowed]
			get
			{
				if (!this.ReadFlag(CoreFlags.ExistsEventHandlersStore))
				{
					return null;
				}
				return ContentElement.EventHandlersStoreField.GetValue(this);
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00091105 File Offset: 0x0008F705
		[FriendAccessAllowed]
		internal void EnsureEventHandlersStore()
		{
			if (this.EventHandlersStore == null)
			{
				ContentElement.EventHandlersStoreField.SetValue(this, new EventHandlersStore());
				this.WriteFlag(CoreFlags.ExistsEventHandlersStore, true);
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0009112B File Offset: 0x0008F72B
		internal virtual bool InvalidateAutomationAncestorsCore(Stack<DependencyObject> branchNodeStack, out bool continuePastVisualTree)
		{
			continuePastVisualTree = false;
			return true;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00091134 File Offset: 0x0008F734
		private static void RegisterProperties()
		{
			UIElement.IsMouseDirectlyOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsMouseDirectlyOver_Changed)));
			UIElement.IsMouseOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsStylusOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsKeyboardFocusWithinPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsMouseCapturedPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsMouseCaptured_Changed)));
			UIElement.IsMouseCaptureWithinPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsStylusDirectlyOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsStylusDirectlyOver_Changed)));
			UIElement.IsStylusCapturedPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsStylusCaptured_Changed)));
			UIElement.IsStylusCaptureWithinPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.IsKeyboardFocusedPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsKeyboardFocused_Changed)));
			UIElement.AreAnyTouchesDirectlyOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesOverPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesCapturedPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
			UIElement.AreAnyTouchesCapturedWithinPropertyKey.OverrideMetadata(ContentElement._typeofThis, new PropertyMetadata(BooleanBoxes.FalseBox));
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060004C7 RID: 1223 RVA: 0x000912DB File Offset: 0x0008F8DB
		// (remove) Token: 0x060004C8 RID: 1224 RVA: 0x000912EA File Offset: 0x0008F8EA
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

		// Token: 0x060004C9 RID: 1225 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060004CA RID: 1226 RVA: 0x000912F8 File Offset: 0x0008F8F8
		// (remove) Token: 0x060004CB RID: 1227 RVA: 0x00091307 File Offset: 0x0008F907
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

		// Token: 0x060004CC RID: 1228 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060004CD RID: 1229 RVA: 0x00091315 File Offset: 0x0008F915
		// (remove) Token: 0x060004CE RID: 1230 RVA: 0x00091324 File Offset: 0x0008F924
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

		// Token: 0x060004CF RID: 1231 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060004D0 RID: 1232 RVA: 0x00091332 File Offset: 0x0008F932
		// (remove) Token: 0x060004D1 RID: 1233 RVA: 0x00091341 File Offset: 0x0008F941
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

		// Token: 0x060004D2 RID: 1234 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060004D3 RID: 1235 RVA: 0x0009134F File Offset: 0x0008F94F
		// (remove) Token: 0x060004D4 RID: 1236 RVA: 0x0009135E File Offset: 0x0008F95E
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

		// Token: 0x060004D5 RID: 1237 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060004D6 RID: 1238 RVA: 0x0009136C File Offset: 0x0008F96C
		// (remove) Token: 0x060004D7 RID: 1239 RVA: 0x0009137B File Offset: 0x0008F97B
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

		// Token: 0x060004D8 RID: 1240 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeftButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060004D9 RID: 1241 RVA: 0x00091389 File Offset: 0x0008F989
		// (remove) Token: 0x060004DA RID: 1242 RVA: 0x00091398 File Offset: 0x0008F998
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

		// Token: 0x060004DB RID: 1243 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060004DC RID: 1244 RVA: 0x000913A6 File Offset: 0x0008F9A6
		// (remove) Token: 0x060004DD RID: 1245 RVA: 0x000913B5 File Offset: 0x0008F9B5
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

		// Token: 0x060004DE RID: 1246 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeftButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060004DF RID: 1247 RVA: 0x000913C3 File Offset: 0x0008F9C3
		// (remove) Token: 0x060004E0 RID: 1248 RVA: 0x000913D2 File Offset: 0x0008F9D2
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

		// Token: 0x060004E1 RID: 1249 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060004E2 RID: 1250 RVA: 0x000913E0 File Offset: 0x0008F9E0
		// (remove) Token: 0x060004E3 RID: 1251 RVA: 0x000913EF File Offset: 0x0008F9EF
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

		// Token: 0x060004E4 RID: 1252 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseRightButtonDown(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060004E5 RID: 1253 RVA: 0x000913FD File Offset: 0x0008F9FD
		// (remove) Token: 0x060004E6 RID: 1254 RVA: 0x0009140C File Offset: 0x0008FA0C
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

		// Token: 0x060004E7 RID: 1255 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060004E8 RID: 1256 RVA: 0x0009141A File Offset: 0x0008FA1A
		// (remove) Token: 0x060004E9 RID: 1257 RVA: 0x00091429 File Offset: 0x0008FA29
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

		// Token: 0x060004EA RID: 1258 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseRightButtonUp(MouseButtonEventArgs e)
		{
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060004EB RID: 1259 RVA: 0x00091437 File Offset: 0x0008FA37
		// (remove) Token: 0x060004EC RID: 1260 RVA: 0x00091446 File Offset: 0x0008FA46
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

		// Token: 0x060004ED RID: 1261 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060004EE RID: 1262 RVA: 0x00091454 File Offset: 0x0008FA54
		// (remove) Token: 0x060004EF RID: 1263 RVA: 0x00091463 File Offset: 0x0008FA63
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

		// Token: 0x060004F0 RID: 1264 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseMove(MouseEventArgs e)
		{
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060004F1 RID: 1265 RVA: 0x00091471 File Offset: 0x0008FA71
		// (remove) Token: 0x060004F2 RID: 1266 RVA: 0x00091480 File Offset: 0x0008FA80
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

		// Token: 0x060004F3 RID: 1267 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060004F4 RID: 1268 RVA: 0x0009148E File Offset: 0x0008FA8E
		// (remove) Token: 0x060004F5 RID: 1269 RVA: 0x0009149D File Offset: 0x0008FA9D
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

		// Token: 0x060004F6 RID: 1270 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseWheel(MouseWheelEventArgs e)
		{
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060004F7 RID: 1271 RVA: 0x000914AB File Offset: 0x0008FAAB
		// (remove) Token: 0x060004F8 RID: 1272 RVA: 0x000914BA File Offset: 0x0008FABA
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

		// Token: 0x060004F9 RID: 1273 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseEnter(MouseEventArgs e)
		{
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060004FA RID: 1274 RVA: 0x000914C8 File Offset: 0x0008FAC8
		// (remove) Token: 0x060004FB RID: 1275 RVA: 0x000914D7 File Offset: 0x0008FAD7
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

		// Token: 0x060004FC RID: 1276 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnMouseLeave(MouseEventArgs e)
		{
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060004FD RID: 1277 RVA: 0x000914E5 File Offset: 0x0008FAE5
		// (remove) Token: 0x060004FE RID: 1278 RVA: 0x000914F4 File Offset: 0x0008FAF4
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

		// Token: 0x060004FF RID: 1279 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000500 RID: 1280 RVA: 0x00091502 File Offset: 0x0008FB02
		// (remove) Token: 0x06000501 RID: 1281 RVA: 0x00091511 File Offset: 0x0008FB11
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

		// Token: 0x06000502 RID: 1282 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostMouseCapture(MouseEventArgs e)
		{
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000503 RID: 1283 RVA: 0x0009151F File Offset: 0x0008FB1F
		// (remove) Token: 0x06000504 RID: 1284 RVA: 0x0009152E File Offset: 0x0008FB2E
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

		// Token: 0x06000505 RID: 1285 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnQueryCursor(QueryCursorEventArgs e)
		{
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000506 RID: 1286 RVA: 0x0009153C File Offset: 0x0008FB3C
		// (remove) Token: 0x06000507 RID: 1287 RVA: 0x0009154B File Offset: 0x0008FB4B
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

		// Token: 0x06000508 RID: 1288 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000509 RID: 1289 RVA: 0x00091559 File Offset: 0x0008FB59
		// (remove) Token: 0x0600050A RID: 1290 RVA: 0x00091568 File Offset: 0x0008FB68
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

		// Token: 0x0600050B RID: 1291 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusDown(StylusDownEventArgs e)
		{
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x0600050C RID: 1292 RVA: 0x00091576 File Offset: 0x0008FB76
		// (remove) Token: 0x0600050D RID: 1293 RVA: 0x00091585 File Offset: 0x0008FB85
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

		// Token: 0x0600050E RID: 1294 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600050F RID: 1295 RVA: 0x00091593 File Offset: 0x0008FB93
		// (remove) Token: 0x06000510 RID: 1296 RVA: 0x000915A2 File Offset: 0x0008FBA2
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

		// Token: 0x06000511 RID: 1297 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusUp(StylusEventArgs e)
		{
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000512 RID: 1298 RVA: 0x000915B0 File Offset: 0x0008FBB0
		// (remove) Token: 0x06000513 RID: 1299 RVA: 0x000915BF File Offset: 0x0008FBBF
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

		// Token: 0x06000514 RID: 1300 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000515 RID: 1301 RVA: 0x000915CD File Offset: 0x0008FBCD
		// (remove) Token: 0x06000516 RID: 1302 RVA: 0x000915DC File Offset: 0x0008FBDC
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

		// Token: 0x06000517 RID: 1303 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusMove(StylusEventArgs e)
		{
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000518 RID: 1304 RVA: 0x000915EA File Offset: 0x0008FBEA
		// (remove) Token: 0x06000519 RID: 1305 RVA: 0x000915F9 File Offset: 0x0008FBF9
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

		// Token: 0x0600051A RID: 1306 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600051B RID: 1307 RVA: 0x00091607 File Offset: 0x0008FC07
		// (remove) Token: 0x0600051C RID: 1308 RVA: 0x00091616 File Offset: 0x0008FC16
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

		// Token: 0x0600051D RID: 1309 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusInAirMove(StylusEventArgs e)
		{
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x0600051E RID: 1310 RVA: 0x00091624 File Offset: 0x0008FC24
		// (remove) Token: 0x0600051F RID: 1311 RVA: 0x00091633 File Offset: 0x0008FC33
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

		// Token: 0x06000520 RID: 1312 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusEnter(StylusEventArgs e)
		{
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000521 RID: 1313 RVA: 0x00091641 File Offset: 0x0008FC41
		// (remove) Token: 0x06000522 RID: 1314 RVA: 0x00091650 File Offset: 0x0008FC50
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

		// Token: 0x06000523 RID: 1315 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusLeave(StylusEventArgs e)
		{
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000524 RID: 1316 RVA: 0x0009165E File Offset: 0x0008FC5E
		// (remove) Token: 0x06000525 RID: 1317 RVA: 0x0009166D File Offset: 0x0008FC6D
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

		// Token: 0x06000526 RID: 1318 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000527 RID: 1319 RVA: 0x0009167B File Offset: 0x0008FC7B
		// (remove) Token: 0x06000528 RID: 1320 RVA: 0x0009168A File Offset: 0x0008FC8A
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

		// Token: 0x06000529 RID: 1321 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusInRange(StylusEventArgs e)
		{
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600052A RID: 1322 RVA: 0x00091698 File Offset: 0x0008FC98
		// (remove) Token: 0x0600052B RID: 1323 RVA: 0x000916A7 File Offset: 0x0008FCA7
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

		// Token: 0x0600052C RID: 1324 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600052D RID: 1325 RVA: 0x000916B5 File Offset: 0x0008FCB5
		// (remove) Token: 0x0600052E RID: 1326 RVA: 0x000916C4 File Offset: 0x0008FCC4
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

		// Token: 0x0600052F RID: 1327 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusOutOfRange(StylusEventArgs e)
		{
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000530 RID: 1328 RVA: 0x000916D2 File Offset: 0x0008FCD2
		// (remove) Token: 0x06000531 RID: 1329 RVA: 0x000916E1 File Offset: 0x0008FCE1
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

		// Token: 0x06000532 RID: 1330 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000533 RID: 1331 RVA: 0x000916EF File Offset: 0x0008FCEF
		// (remove) Token: 0x06000534 RID: 1332 RVA: 0x000916FE File Offset: 0x0008FCFE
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

		// Token: 0x06000535 RID: 1333 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000536 RID: 1334 RVA: 0x0009170C File Offset: 0x0008FD0C
		// (remove) Token: 0x06000537 RID: 1335 RVA: 0x0009171B File Offset: 0x0008FD1B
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

		// Token: 0x06000538 RID: 1336 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000539 RID: 1337 RVA: 0x00091729 File Offset: 0x0008FD29
		// (remove) Token: 0x0600053A RID: 1338 RVA: 0x00091738 File Offset: 0x0008FD38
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

		// Token: 0x0600053B RID: 1339 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostStylusCapture(StylusEventArgs e)
		{
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x0600053C RID: 1340 RVA: 0x00091746 File Offset: 0x0008FD46
		// (remove) Token: 0x0600053D RID: 1341 RVA: 0x00091755 File Offset: 0x0008FD55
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

		// Token: 0x0600053E RID: 1342 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x0600053F RID: 1343 RVA: 0x00091763 File Offset: 0x0008FD63
		// (remove) Token: 0x06000540 RID: 1344 RVA: 0x00091772 File Offset: 0x0008FD72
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

		// Token: 0x06000541 RID: 1345 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000542 RID: 1346 RVA: 0x00091780 File Offset: 0x0008FD80
		// (remove) Token: 0x06000543 RID: 1347 RVA: 0x0009178F File Offset: 0x0008FD8F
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

		// Token: 0x06000544 RID: 1348 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusButtonDown(StylusButtonEventArgs e)
		{
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000545 RID: 1349 RVA: 0x0009179D File Offset: 0x0008FD9D
		// (remove) Token: 0x06000546 RID: 1350 RVA: 0x000917AC File Offset: 0x0008FDAC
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

		// Token: 0x06000547 RID: 1351 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewStylusButtonUp(StylusButtonEventArgs e)
		{
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000548 RID: 1352 RVA: 0x000917BA File Offset: 0x0008FDBA
		// (remove) Token: 0x06000549 RID: 1353 RVA: 0x000917C9 File Offset: 0x0008FDC9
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

		// Token: 0x0600054A RID: 1354 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600054B RID: 1355 RVA: 0x000917D7 File Offset: 0x0008FDD7
		// (remove) Token: 0x0600054C RID: 1356 RVA: 0x000917E6 File Offset: 0x0008FDE6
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

		// Token: 0x0600054D RID: 1357 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnKeyDown(KeyEventArgs e)
		{
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x0600054E RID: 1358 RVA: 0x000917F4 File Offset: 0x0008FDF4
		// (remove) Token: 0x0600054F RID: 1359 RVA: 0x00091803 File Offset: 0x0008FE03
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

		// Token: 0x06000550 RID: 1360 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06000551 RID: 1361 RVA: 0x00091811 File Offset: 0x0008FE11
		// (remove) Token: 0x06000552 RID: 1362 RVA: 0x00091820 File Offset: 0x0008FE20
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

		// Token: 0x06000553 RID: 1363 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnKeyUp(KeyEventArgs e)
		{
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06000554 RID: 1364 RVA: 0x0009182E File Offset: 0x0008FE2E
		// (remove) Token: 0x06000555 RID: 1365 RVA: 0x0009183D File Offset: 0x0008FE3D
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

		// Token: 0x06000556 RID: 1366 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06000557 RID: 1367 RVA: 0x0009184B File Offset: 0x0008FE4B
		// (remove) Token: 0x06000558 RID: 1368 RVA: 0x0009185A File Offset: 0x0008FE5A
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

		// Token: 0x06000559 RID: 1369 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600055A RID: 1370 RVA: 0x00091868 File Offset: 0x0008FE68
		// (remove) Token: 0x0600055B RID: 1371 RVA: 0x00091877 File Offset: 0x0008FE77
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

		// Token: 0x0600055C RID: 1372 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x0600055D RID: 1373 RVA: 0x00091885 File Offset: 0x0008FE85
		// (remove) Token: 0x0600055E RID: 1374 RVA: 0x00091894 File Offset: 0x0008FE94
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

		// Token: 0x0600055F RID: 1375 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06000560 RID: 1376 RVA: 0x000918A2 File Offset: 0x0008FEA2
		// (remove) Token: 0x06000561 RID: 1377 RVA: 0x000918B1 File Offset: 0x0008FEB1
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

		// Token: 0x06000562 RID: 1378 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06000563 RID: 1379 RVA: 0x000918BF File Offset: 0x0008FEBF
		// (remove) Token: 0x06000564 RID: 1380 RVA: 0x000918CE File Offset: 0x0008FECE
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

		// Token: 0x06000565 RID: 1381 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTextInput(TextCompositionEventArgs e)
		{
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06000566 RID: 1382 RVA: 0x000918DC File Offset: 0x0008FEDC
		// (remove) Token: 0x06000567 RID: 1383 RVA: 0x000918EB File Offset: 0x0008FEEB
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

		// Token: 0x06000568 RID: 1384 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06000569 RID: 1385 RVA: 0x000918F9 File Offset: 0x0008FEF9
		// (remove) Token: 0x0600056A RID: 1386 RVA: 0x00091908 File Offset: 0x0008FF08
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

		// Token: 0x0600056B RID: 1387 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x0600056C RID: 1388 RVA: 0x00091916 File Offset: 0x0008FF16
		// (remove) Token: 0x0600056D RID: 1389 RVA: 0x00091925 File Offset: 0x0008FF25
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

		// Token: 0x0600056E RID: 1390 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600056F RID: 1391 RVA: 0x00091933 File Offset: 0x0008FF33
		// (remove) Token: 0x06000570 RID: 1392 RVA: 0x00091942 File Offset: 0x0008FF42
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

		// Token: 0x06000571 RID: 1393 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06000572 RID: 1394 RVA: 0x00091950 File Offset: 0x0008FF50
		// (remove) Token: 0x06000573 RID: 1395 RVA: 0x0009195F File Offset: 0x0008FF5F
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

		// Token: 0x06000574 RID: 1396 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06000575 RID: 1397 RVA: 0x0009196D File Offset: 0x0008FF6D
		// (remove) Token: 0x06000576 RID: 1398 RVA: 0x0009197C File Offset: 0x0008FF7C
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

		// Token: 0x06000577 RID: 1399 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragEnter(DragEventArgs e)
		{
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000578 RID: 1400 RVA: 0x0009198A File Offset: 0x0008FF8A
		// (remove) Token: 0x06000579 RID: 1401 RVA: 0x00091999 File Offset: 0x0008FF99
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

		// Token: 0x0600057A RID: 1402 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragOver(DragEventArgs e)
		{
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600057B RID: 1403 RVA: 0x000919A7 File Offset: 0x0008FFA7
		// (remove) Token: 0x0600057C RID: 1404 RVA: 0x000919B6 File Offset: 0x0008FFB6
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

		// Token: 0x0600057D RID: 1405 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragOver(DragEventArgs e)
		{
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600057E RID: 1406 RVA: 0x000919C4 File Offset: 0x0008FFC4
		// (remove) Token: 0x0600057F RID: 1407 RVA: 0x000919D3 File Offset: 0x0008FFD3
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

		// Token: 0x06000580 RID: 1408 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06000581 RID: 1409 RVA: 0x000919E1 File Offset: 0x0008FFE1
		// (remove) Token: 0x06000582 RID: 1410 RVA: 0x000919F0 File Offset: 0x0008FFF0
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

		// Token: 0x06000583 RID: 1411 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDragLeave(DragEventArgs e)
		{
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06000584 RID: 1412 RVA: 0x000919FE File Offset: 0x0008FFFE
		// (remove) Token: 0x06000585 RID: 1413 RVA: 0x00091A0D File Offset: 0x0009000D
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

		// Token: 0x06000586 RID: 1414 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewDrop(DragEventArgs e)
		{
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000587 RID: 1415 RVA: 0x00091A1B File Offset: 0x0009001B
		// (remove) Token: 0x06000588 RID: 1416 RVA: 0x00091A2A File Offset: 0x0009002A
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

		// Token: 0x06000589 RID: 1417 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnDrop(DragEventArgs e)
		{
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600058A RID: 1418 RVA: 0x00091A38 File Offset: 0x00090038
		// (remove) Token: 0x0600058B RID: 1419 RVA: 0x00091A47 File Offset: 0x00090047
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

		// Token: 0x0600058C RID: 1420 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x0600058D RID: 1421 RVA: 0x00091A55 File Offset: 0x00090055
		// (remove) Token: 0x0600058E RID: 1422 RVA: 0x00091A64 File Offset: 0x00090064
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

		// Token: 0x0600058F RID: 1423 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchDown(TouchEventArgs e)
		{
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000590 RID: 1424 RVA: 0x00091A72 File Offset: 0x00090072
		// (remove) Token: 0x06000591 RID: 1425 RVA: 0x00091A81 File Offset: 0x00090081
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

		// Token: 0x06000592 RID: 1426 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000593 RID: 1427 RVA: 0x00091A8F File Offset: 0x0009008F
		// (remove) Token: 0x06000594 RID: 1428 RVA: 0x00091A9E File Offset: 0x0009009E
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

		// Token: 0x06000595 RID: 1429 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchMove(TouchEventArgs e)
		{
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06000596 RID: 1430 RVA: 0x00091AAC File Offset: 0x000900AC
		// (remove) Token: 0x06000597 RID: 1431 RVA: 0x00091ABB File Offset: 0x000900BB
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

		// Token: 0x06000598 RID: 1432 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnPreviewTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06000599 RID: 1433 RVA: 0x00091AC9 File Offset: 0x000900C9
		// (remove) Token: 0x0600059A RID: 1434 RVA: 0x00091AD8 File Offset: 0x000900D8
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

		// Token: 0x0600059B RID: 1435 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchUp(TouchEventArgs e)
		{
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x0600059C RID: 1436 RVA: 0x00091AE6 File Offset: 0x000900E6
		// (remove) Token: 0x0600059D RID: 1437 RVA: 0x00091AF5 File Offset: 0x000900F5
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

		// Token: 0x0600059E RID: 1438 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnGotTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x0600059F RID: 1439 RVA: 0x00091B03 File Offset: 0x00090103
		// (remove) Token: 0x060005A0 RID: 1440 RVA: 0x00091B12 File Offset: 0x00090112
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

		// Token: 0x060005A1 RID: 1441 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnLostTouchCapture(TouchEventArgs e)
		{
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x060005A2 RID: 1442 RVA: 0x00091B20 File Offset: 0x00090120
		// (remove) Token: 0x060005A3 RID: 1443 RVA: 0x00091B2F File Offset: 0x0009012F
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

		// Token: 0x060005A4 RID: 1444 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchEnter(TouchEventArgs e)
		{
		}

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060005A5 RID: 1445 RVA: 0x00091B3D File Offset: 0x0009013D
		// (remove) Token: 0x060005A6 RID: 1446 RVA: 0x00091B4C File Offset: 0x0009014C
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

		// Token: 0x060005A7 RID: 1447 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnTouchLeave(TouchEventArgs e)
		{
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00091B5A File Offset: 0x0009015A
		private static void IsMouseDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseIsMouseDirectlyOverChanged(e);
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060005A9 RID: 1449 RVA: 0x00091B68 File Offset: 0x00090168
		// (remove) Token: 0x060005AA RID: 1450 RVA: 0x00091B76 File Offset: 0x00090176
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

		// Token: 0x060005AB RID: 1451 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00091B84 File Offset: 0x00090184
		private void RaiseIsMouseDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseDirectlyOverChangedKey, args);
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060005AD RID: 1453 RVA: 0x00091B99 File Offset: 0x00090199
		// (remove) Token: 0x060005AE RID: 1454 RVA: 0x00091BA7 File Offset: 0x000901A7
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

		// Token: 0x060005AF RID: 1455 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00091BB5 File Offset: 0x000901B5
		internal void RaiseIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusWithinChangedKey, args);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00091BCA File Offset: 0x000901CA
		private static void IsMouseCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseIsMouseCapturedChanged(e);
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060005B2 RID: 1458 RVA: 0x00091BD8 File Offset: 0x000901D8
		// (remove) Token: 0x060005B3 RID: 1459 RVA: 0x00091BE6 File Offset: 0x000901E6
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

		// Token: 0x060005B4 RID: 1460 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00091BF4 File Offset: 0x000901F4
		private void RaiseIsMouseCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCapturedChangedKey, args);
		}

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060005B6 RID: 1462 RVA: 0x00091C09 File Offset: 0x00090209
		// (remove) Token: 0x060005B7 RID: 1463 RVA: 0x00091C17 File Offset: 0x00090217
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

		// Token: 0x060005B8 RID: 1464 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00091C25 File Offset: 0x00090225
		internal void RaiseIsMouseCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsMouseCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsMouseCaptureWithinChangedKey, args);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00091C3A File Offset: 0x0009023A
		private static void IsStylusDirectlyOver_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseIsStylusDirectlyOverChanged(e);
		}

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x060005BB RID: 1467 RVA: 0x00091C48 File Offset: 0x00090248
		// (remove) Token: 0x060005BC RID: 1468 RVA: 0x00091C56 File Offset: 0x00090256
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

		// Token: 0x060005BD RID: 1469 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00091C64 File Offset: 0x00090264
		private void RaiseIsStylusDirectlyOverChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusDirectlyOverChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusDirectlyOverChangedKey, args);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00091C79 File Offset: 0x00090279
		private static void IsStylusCaptured_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseIsStylusCapturedChanged(e);
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x060005C0 RID: 1472 RVA: 0x00091C87 File Offset: 0x00090287
		// (remove) Token: 0x060005C1 RID: 1473 RVA: 0x00091C95 File Offset: 0x00090295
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

		// Token: 0x060005C2 RID: 1474 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCapturedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00091CA3 File Offset: 0x000902A3
		private void RaiseIsStylusCapturedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCapturedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCapturedChangedKey, args);
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x060005C4 RID: 1476 RVA: 0x00091CB8 File Offset: 0x000902B8
		// (remove) Token: 0x060005C5 RID: 1477 RVA: 0x00091CC6 File Offset: 0x000902C6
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

		// Token: 0x060005C6 RID: 1478 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00091CD4 File Offset: 0x000902D4
		internal void RaiseIsStylusCaptureWithinChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsStylusCaptureWithinChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsStylusCaptureWithinChangedKey, args);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00091CE9 File Offset: 0x000902E9
		private static void IsKeyboardFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseIsKeyboardFocusedChanged(e);
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x060005C9 RID: 1481 RVA: 0x00091CF7 File Offset: 0x000902F7
		// (remove) Token: 0x060005CA RID: 1482 RVA: 0x00091D05 File Offset: 0x00090305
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

		// Token: 0x060005CB RID: 1483 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00091D13 File Offset: 0x00090313
		private void RaiseIsKeyboardFocusedChanged(DependencyPropertyChangedEventArgs args)
		{
			this.OnIsKeyboardFocusedChanged(args);
			this.RaiseDependencyPropertyChanged(UIElement.IsKeyboardFocusedChangedKey, args);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00091D28 File Offset: 0x00090328
		internal bool ReadFlag(CoreFlags field)
		{
			return (this._flags & field) > CoreFlags.None;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00091D35 File Offset: 0x00090335
		internal void WriteFlag(CoreFlags field, bool value)
		{
			if (value)
			{
				this._flags |= field;
				return;
			}
			this._flags &= ~field;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00091D58 File Offset: 0x00090358
		static ContentElement()
		{
			ContentElement.PreviewMouseDownEvent = Mouse.PreviewMouseDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseDownEvent = Mouse.MouseDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseUpEvent = Mouse.PreviewMouseUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseUpEvent = Mouse.MouseUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseLeftButtonDownEvent = UIElement.PreviewMouseLeftButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseLeftButtonDownEvent = UIElement.MouseLeftButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseLeftButtonUpEvent = UIElement.PreviewMouseLeftButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseLeftButtonUpEvent = UIElement.MouseLeftButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseRightButtonDownEvent = UIElement.PreviewMouseRightButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseRightButtonDownEvent = UIElement.MouseRightButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseRightButtonUpEvent = UIElement.PreviewMouseRightButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseRightButtonUpEvent = UIElement.MouseRightButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseMoveEvent = Mouse.PreviewMouseMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseMoveEvent = Mouse.MouseMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewMouseWheelEvent = Mouse.PreviewMouseWheelEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseWheelEvent = Mouse.MouseWheelEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseEnterEvent = Mouse.MouseEnterEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.MouseLeaveEvent = Mouse.MouseLeaveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.GotMouseCaptureEvent = Mouse.GotMouseCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.LostMouseCaptureEvent = Mouse.LostMouseCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.QueryCursorEvent = Mouse.QueryCursorEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusDownEvent = Stylus.PreviewStylusDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusDownEvent = Stylus.StylusDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusUpEvent = Stylus.PreviewStylusUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusUpEvent = Stylus.StylusUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusMoveEvent = Stylus.PreviewStylusMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusMoveEvent = Stylus.StylusMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusInAirMoveEvent = Stylus.PreviewStylusInAirMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusInAirMoveEvent = Stylus.StylusInAirMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusEnterEvent = Stylus.StylusEnterEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusLeaveEvent = Stylus.StylusLeaveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusInRangeEvent = Stylus.PreviewStylusInRangeEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusInRangeEvent = Stylus.StylusInRangeEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusOutOfRangeEvent = Stylus.PreviewStylusOutOfRangeEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusOutOfRangeEvent = Stylus.StylusOutOfRangeEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusSystemGestureEvent = Stylus.PreviewStylusSystemGestureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusSystemGestureEvent = Stylus.StylusSystemGestureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.GotStylusCaptureEvent = Stylus.GotStylusCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.LostStylusCaptureEvent = Stylus.LostStylusCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusButtonDownEvent = Stylus.StylusButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.StylusButtonUpEvent = Stylus.StylusButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusButtonDownEvent = Stylus.PreviewStylusButtonDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewStylusButtonUpEvent = Stylus.PreviewStylusButtonUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewKeyDownEvent = Keyboard.PreviewKeyDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.KeyDownEvent = Keyboard.KeyDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewKeyUpEvent = Keyboard.PreviewKeyUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.KeyUpEvent = Keyboard.KeyUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewGotKeyboardFocusEvent = Keyboard.PreviewGotKeyboardFocusEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.GotKeyboardFocusEvent = Keyboard.GotKeyboardFocusEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewLostKeyboardFocusEvent = Keyboard.PreviewLostKeyboardFocusEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.LostKeyboardFocusEvent = Keyboard.LostKeyboardFocusEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewTextInputEvent = TextCompositionManager.PreviewTextInputEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TextInputEvent = TextCompositionManager.TextInputEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewQueryContinueDragEvent = DragDrop.PreviewQueryContinueDragEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.QueryContinueDragEvent = DragDrop.QueryContinueDragEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewGiveFeedbackEvent = DragDrop.PreviewGiveFeedbackEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.GiveFeedbackEvent = DragDrop.GiveFeedbackEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewDragEnterEvent = DragDrop.PreviewDragEnterEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.DragEnterEvent = DragDrop.DragEnterEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewDragOverEvent = DragDrop.PreviewDragOverEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.DragOverEvent = DragDrop.DragOverEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewDragLeaveEvent = DragDrop.PreviewDragLeaveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.DragLeaveEvent = DragDrop.DragLeaveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewDropEvent = DragDrop.PreviewDropEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.DropEvent = DragDrop.DropEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewTouchDownEvent = Touch.PreviewTouchDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TouchDownEvent = Touch.TouchDownEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewTouchMoveEvent = Touch.PreviewTouchMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TouchMoveEvent = Touch.TouchMoveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.PreviewTouchUpEvent = Touch.PreviewTouchUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TouchUpEvent = Touch.TouchUpEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.GotTouchCaptureEvent = Touch.GotTouchCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.LostTouchCaptureEvent = Touch.LostTouchCaptureEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TouchEnterEvent = Touch.TouchEnterEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.TouchLeaveEvent = Touch.TouchLeaveEvent.AddOwner(ContentElement._typeofThis);
			ContentElement.IsMouseDirectlyOverProperty = UIElement.IsMouseDirectlyOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsMouseOverProperty = UIElement.IsMouseOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsStylusOverProperty = UIElement.IsStylusOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsKeyboardFocusWithinProperty = UIElement.IsKeyboardFocusWithinProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsMouseCapturedProperty = UIElement.IsMouseCapturedProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsMouseCaptureWithinProperty = UIElement.IsMouseCaptureWithinProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsStylusDirectlyOverProperty = UIElement.IsStylusDirectlyOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsStylusCapturedProperty = UIElement.IsStylusCapturedProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsStylusCaptureWithinProperty = UIElement.IsStylusCaptureWithinProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.IsKeyboardFocusedProperty = UIElement.IsKeyboardFocusedProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.AreAnyTouchesDirectlyOverProperty = UIElement.AreAnyTouchesDirectlyOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.AreAnyTouchesOverProperty = UIElement.AreAnyTouchesOverProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.AreAnyTouchesCapturedProperty = UIElement.AreAnyTouchesCapturedProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.AreAnyTouchesCapturedWithinProperty = UIElement.AreAnyTouchesCapturedWithinProperty.AddOwner(ContentElement._typeofThis);
			ContentElement.GotFocusEvent = FocusManager.GotFocusEvent.AddOwner(typeof(ContentElement));
			ContentElement.LostFocusEvent = FocusManager.LostFocusEvent.AddOwner(typeof(ContentElement));
			ContentElement.IsFocusedProperty = UIElement.IsFocusedProperty.AddOwner(typeof(ContentElement));
			ContentElement.IsEnabledProperty = UIElement.IsEnabledProperty.AddOwner(typeof(ContentElement), new UIPropertyMetadata(BooleanBoxes.TrueBox, new PropertyChangedCallback(ContentElement.OnIsEnabledChanged), new CoerceValueCallback(ContentElement.CoerceIsEnabled)));
			ContentElement.FocusableProperty = UIElement.FocusableProperty.AddOwner(typeof(ContentElement), new UIPropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.OnFocusableChanged)));
			ContentElement.AllowDropProperty = UIElement.AllowDropProperty.AddOwner(typeof(ContentElement), new PropertyMetadata(BooleanBoxes.FalseBox));
			ContentElement.EventHandlersStoreField = UIElement.EventHandlersStoreField;
			ContentElement.InputBindingCollectionField = UIElement.InputBindingCollectionField;
			ContentElement.CommandBindingCollectionField = UIElement.CommandBindingCollectionField;
			ContentElement.AutomationPeerField = new UncommonField<AutomationPeer>();
			ContentElement.ContentElementType = DependencyObjectType.FromSystemTypeInternal(typeof(ContentElement));
			UIElement.RegisterEvents(typeof(ContentElement));
			ContentElement.RegisterProperties();
			UIElement.IsFocusedPropertyKey.OverrideMetadata(typeof(ContentElement), new PropertyMetadata(BooleanBoxes.FalseBox, new PropertyChangedCallback(ContentElement.IsFocused_Changed)));
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000925BA File Offset: 0x00090BBA
		internal DependencyObject GetUIParent()
		{
			return this.GetUIParent(false);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000925C4 File Offset: 0x00090BC4
		internal DependencyObject GetUIParent(bool continuePastVisualTree)
		{
			DependencyObject dependencyObject = InputElement.GetContainingInputElement(this._parent) as DependencyObject;
			if (dependencyObject == null && continuePastVisualTree)
			{
				dependencyObject = (InputElement.GetContainingInputElement(this.GetUIParentCore()) as DependencyObject);
			}
			return dependencyObject;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected internal virtual DependencyObject GetUIParentCore()
		{
			return null;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x000925FE File Offset: 0x00090BFE
		internal DependencyObject Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00092606 File Offset: 0x00090C06
		[FriendAccessAllowed]
		internal virtual void OnContentParentChanged(DependencyObject oldParent)
		{
			this.SynchronizeReverseInheritPropertyFlags(oldParent, true);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected virtual AutomationPeer OnCreateAutomationPeer()
		{
			return null;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00092610 File Offset: 0x00090C10
		internal AutomationPeer CreateAutomationPeer()
		{
			base.VerifyAccess();
			AutomationPeer automationPeer;
			if (this.HasAutomationPeer)
			{
				automationPeer = ContentElement.AutomationPeerField.GetValue(this);
			}
			else
			{
				automationPeer = this.OnCreateAutomationPeer();
				if (automationPeer != null)
				{
					ContentElement.AutomationPeerField.SetValue(this, automationPeer);
					this.HasAutomationPeer = true;
				}
			}
			return automationPeer;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00092659 File Offset: 0x00090C59
		internal AutomationPeer GetAutomationPeer()
		{
			base.VerifyAccess();
			if (this.HasAutomationPeer)
			{
				return ContentElement.AutomationPeerField.GetValue(this);
			}
			return null;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00092678 File Offset: 0x00090C78
		internal void AddSynchronizedInputPreOpportunityHandler(EventRoute route, RoutedEventArgs args)
		{
			if (InputManager.IsSynchronizedInput && SynchronizedInputHelper.IsListening(this, args))
			{
				RoutedEventHandler eventHandler = new RoutedEventHandler(this.SynchronizedInputPreOpportunityHandler);
				SynchronizedInputHelper.AddHandlerToRoute(this, route, eventHandler, false);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000926AC File Offset: 0x00090CAC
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

		// Token: 0x060005DA RID: 1498 RVA: 0x000926E8 File Offset: 0x00090CE8
		internal void SynchronizedInputPreOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (!args.Handled)
			{
				SynchronizedInputHelper.PreOpportunityHandler(sender, args);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000926F9 File Offset: 0x00090CF9
		internal void SynchronizedInputPostOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (args.Handled && InputManager.SynchronizedInputState == SynchronizedInputStates.HadOpportunity)
			{
				SynchronizedInputHelper.PostOpportunityHandler(sender, args);
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00092712 File Offset: 0x00090D12
		internal bool StartListeningSynchronizedInput(SynchronizedInputType inputType)
		{
			if (InputManager.IsSynchronizedInput)
			{
				return false;
			}
			InputManager.StartListeningSynchronizedInput(this, inputType);
			return true;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00092726 File Offset: 0x00090D26
		internal void CancelSynchronizedInput()
		{
			InputManager.CancelSynchronizedInput();
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0009272D File Offset: 0x00090D2D
		public bool IsMouseDirectlyOver
		{
			get
			{
				return this.IsMouseDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00092735 File Offset: 0x00090D35
		private bool IsMouseDirectlyOver_ComputeValue()
		{
			return Mouse.DirectlyOver == this;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00092740 File Offset: 0x00090D40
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

		// Token: 0x060005E1 RID: 1505 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool BlockReverseInheritance()
		{
			return false;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x000927CC File Offset: 0x00090DCC
		public bool IsMouseOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseOverCache);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x000927D9 File Offset: 0x00090DD9
		public bool IsStylusOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusOverCache);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x000927E6 File Offset: 0x00090DE6
		public bool IsKeyboardFocusWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsKeyboardFocusWithinCache);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x000927F3 File Offset: 0x00090DF3
		public bool IsMouseCaptured
		{
			get
			{
				return (bool)base.GetValue(ContentElement.IsMouseCapturedProperty);
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00092805 File Offset: 0x00090E05
		public bool CaptureMouse()
		{
			return Mouse.Capture(this);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0009280D File Offset: 0x00090E0D
		public void ReleaseMouseCapture()
		{
			Mouse.Capture(null);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00092816 File Offset: 0x00090E16
		public bool IsMouseCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsMouseCaptureWithinCache);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00092823 File Offset: 0x00090E23
		public bool IsStylusDirectlyOver
		{
			get
			{
				return this.IsStylusDirectlyOver_ComputeValue();
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0009282B File Offset: 0x00090E2B
		private bool IsStylusDirectlyOver_ComputeValue()
		{
			return Stylus.DirectlyOver == this;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00092835 File Offset: 0x00090E35
		public bool IsStylusCaptured
		{
			get
			{
				return (bool)base.GetValue(ContentElement.IsStylusCapturedProperty);
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00092847 File Offset: 0x00090E47
		public bool CaptureStylus()
		{
			return Stylus.Capture(this);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0009284F File Offset: 0x00090E4F
		public void ReleaseStylusCapture()
		{
			Stylus.Capture(null);
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00092858 File Offset: 0x00090E58
		public bool IsStylusCaptureWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.IsStylusCaptureWithinCache);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00092865 File Offset: 0x00090E65
		public bool IsKeyboardFocused
		{
			get
			{
				return this.IsKeyboardFocused_ComputeValue();
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0009286D File Offset: 0x00090E6D
		private bool IsKeyboardFocused_ComputeValue()
		{
			return Keyboard.FocusedElement == this;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00092877 File Offset: 0x00090E77
		public bool Focus()
		{
			if (Keyboard.Focus(this) == this)
			{
				TipTsfHelper.Show(this);
				return true;
			}
			return false;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000864F4 File Offset: 0x00084AF4
		public virtual bool MoveFocus(TraversalRequest request)
		{
			return false;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual DependencyObject PredictFocus(FocusNavigationDirection direction)
		{
			return null;
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x060005F4 RID: 1524 RVA: 0x0009288B File Offset: 0x00090E8B
		// (remove) Token: 0x060005F5 RID: 1525 RVA: 0x00092899 File Offset: 0x00090E99
		public event RoutedEventHandler GotFocus
		{
			add
			{
				this.AddHandler(ContentElement.GotFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(ContentElement.GotFocusEvent, value);
			}
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x060005F6 RID: 1526 RVA: 0x000928A7 File Offset: 0x00090EA7
		// (remove) Token: 0x060005F7 RID: 1527 RVA: 0x000928B5 File Offset: 0x00090EB5
		public event RoutedEventHandler LostFocus
		{
			add
			{
				this.AddHandler(ContentElement.LostFocusEvent, value);
			}
			remove
			{
				this.RemoveHandler(ContentElement.LostFocusEvent, value);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000928C4 File Offset: 0x00090EC4
		private static void IsFocused_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ContentElement contentElement = (ContentElement)d;
			if ((bool)e.NewValue)
			{
				contentElement.OnGotFocus(new RoutedEventArgs(ContentElement.GotFocusEvent, contentElement));
				return;
			}
			contentElement.OnLostFocus(new RoutedEventArgs(ContentElement.LostFocusEvent, contentElement));
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00092909 File Offset: 0x00090F09
		protected virtual void OnGotFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00092909 File Offset: 0x00090F09
		protected virtual void OnLostFocus(RoutedEventArgs e)
		{
			this.RaiseEvent(e);
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00092912 File Offset: 0x00090F12
		public bool IsFocused
		{
			get
			{
				return (bool)base.GetValue(ContentElement.IsFocusedProperty);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00092924 File Offset: 0x00090F24
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00092936 File Offset: 0x00090F36
		public bool IsEnabled
		{
			get
			{
				return (bool)base.GetValue(ContentElement.IsEnabledProperty);
			}
			set
			{
				base.SetValue(ContentElement.IsEnabledProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x060005FE RID: 1534 RVA: 0x00092949 File Offset: 0x00090F49
		// (remove) Token: 0x060005FF RID: 1535 RVA: 0x00092957 File Offset: 0x00090F57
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00087B3A File Offset: 0x0008613A
		protected virtual bool IsEnabledCore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00092968 File Offset: 0x00090F68
		private static object CoerceIsEnabled(DependencyObject d, object value)
		{
			ContentElement contentElement = (ContentElement)d;
			if (!(bool)value)
			{
				return BooleanBoxes.FalseBox;
			}
			DependencyObject uiparentCore = contentElement.GetUIParentCore();
			if (uiparentCore == null || (bool)uiparentCore.GetValue(ContentElement.IsEnabledProperty))
			{
				return BooleanBoxes.Box(contentElement.IsEnabledCore);
			}
			return BooleanBoxes.FalseBox;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000929B7 File Offset: 0x00090FB7
		private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ContentElement contentElement = (ContentElement)d;
			contentElement.RaiseDependencyPropertyChanged(UIElement.IsEnabledChangedKey, e);
			contentElement.InvalidateForceInheritPropertyOnChildren(e.Property);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x000929DC File Offset: 0x00090FDC
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x000929EE File Offset: 0x00090FEE
		public bool Focusable
		{
			get
			{
				return (bool)base.GetValue(ContentElement.FocusableProperty);
			}
			set
			{
				base.SetValue(ContentElement.FocusableProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06000605 RID: 1541 RVA: 0x00092A01 File Offset: 0x00091001
		// (remove) Token: 0x06000606 RID: 1542 RVA: 0x00092A0F File Offset: 0x0009100F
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

		// Token: 0x06000607 RID: 1543 RVA: 0x00092A1D File Offset: 0x0009101D
		private static void OnFocusableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ContentElement)d).RaiseDependencyPropertyChanged(UIElement.FocusableChangedKey, e);
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00092A30 File Offset: 0x00091030
		public bool IsInputMethodEnabled
		{
			get
			{
				return (bool)base.GetValue(InputMethod.IsInputMethodEnabledProperty);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00092A44 File Offset: 0x00091044
		private void RaiseMouseButtonEvent(EventPrivateKey key, MouseButtonEventArgs e)
		{
			EventHandlersStore eventHandlersStore = this.EventHandlersStore;
			if (eventHandlersStore != null)
			{
				Delegate @delegate = eventHandlersStore.Get(key);
				if (@delegate != null)
				{
					((MouseButtonEventHandler)@delegate)(this, e);
				}
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00092A74 File Offset: 0x00091074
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00092AA3 File Offset: 0x000910A3
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00092AB5 File Offset: 0x000910B5
		public bool AllowDrop
		{
			get
			{
				return (bool)base.GetValue(ContentElement.AllowDropProperty);
			}
			set
			{
				base.SetValue(ContentElement.AllowDropProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void InvalidateForceInheritPropertyOnChildren(DependencyProperty property)
		{
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00092AC8 File Offset: 0x000910C8
		public bool AreAnyTouchesOver
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesOverCache);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00092AD5 File Offset: 0x000910D5
		public bool AreAnyTouchesDirectlyOver
		{
			get
			{
				return (bool)base.GetValue(ContentElement.AreAnyTouchesDirectlyOverProperty);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00092AE7 File Offset: 0x000910E7
		public bool AreAnyTouchesCapturedWithin
		{
			get
			{
				return this.ReadFlag(CoreFlags.TouchesCapturedWithinCache);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00092AF4 File Offset: 0x000910F4
		public bool AreAnyTouchesCaptured
		{
			get
			{
				return (bool)base.GetValue(ContentElement.AreAnyTouchesCapturedProperty);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00092B06 File Offset: 0x00091106
		public bool CaptureTouch(TouchDevice touchDevice)
		{
			if (touchDevice == null)
			{
				throw new ArgumentNullException("touchDevice");
			}
			return touchDevice.Capture(this);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00092B1D File Offset: 0x0009111D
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

		// Token: 0x06000614 RID: 1556 RVA: 0x00092B41 File Offset: 0x00091141
		public void ReleaseAllTouchCaptures()
		{
			TouchDevice.ReleaseAllCaptures(this);
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00092B49 File Offset: 0x00091149
		public IEnumerable<TouchDevice> TouchesCaptured
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, false);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00092B52 File Offset: 0x00091152
		public IEnumerable<TouchDevice> TouchesCapturedWithin
		{
			get
			{
				return TouchDevice.GetCapturedTouches(this, true);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00092B5B File Offset: 0x0009115B
		public IEnumerable<TouchDevice> TouchesOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, true);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00092B64 File Offset: 0x00091164
		public IEnumerable<TouchDevice> TouchesDirectlyOver
		{
			get
			{
				return TouchDevice.GetTouchesOver(this, false);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00092B6D File Offset: 0x0009116D
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00092B7A File Offset: 0x0009117A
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

		// Token: 0x04000557 RID: 1367
		private static readonly Type _typeofThis = typeof(ContentElement);

		// Token: 0x040005A3 RID: 1443
		public static readonly DependencyProperty IsMouseDirectlyOverProperty;

		// Token: 0x040005A4 RID: 1444
		public static readonly DependencyProperty IsMouseOverProperty;

		// Token: 0x040005A5 RID: 1445
		public static readonly DependencyProperty IsStylusOverProperty;

		// Token: 0x040005A6 RID: 1446
		public static readonly DependencyProperty IsKeyboardFocusWithinProperty;

		// Token: 0x040005A7 RID: 1447
		public static readonly DependencyProperty IsMouseCapturedProperty;

		// Token: 0x040005A8 RID: 1448
		public static readonly DependencyProperty IsMouseCaptureWithinProperty;

		// Token: 0x040005A9 RID: 1449
		public static readonly DependencyProperty IsStylusDirectlyOverProperty;

		// Token: 0x040005AA RID: 1450
		public static readonly DependencyProperty IsStylusCapturedProperty;

		// Token: 0x040005AB RID: 1451
		public static readonly DependencyProperty IsStylusCaptureWithinProperty;

		// Token: 0x040005AC RID: 1452
		public static readonly DependencyProperty IsKeyboardFocusedProperty;

		// Token: 0x040005AD RID: 1453
		public static readonly DependencyProperty AreAnyTouchesDirectlyOverProperty;

		// Token: 0x040005AE RID: 1454
		public static readonly DependencyProperty AreAnyTouchesOverProperty;

		// Token: 0x040005AF RID: 1455
		public static readonly DependencyProperty AreAnyTouchesCapturedProperty;

		// Token: 0x040005B0 RID: 1456
		public static readonly DependencyProperty AreAnyTouchesCapturedWithinProperty;

		// Token: 0x040005B1 RID: 1457
		private CoreFlags _flags;

		// Token: 0x040005B4 RID: 1460
		public static readonly DependencyProperty IsFocusedProperty;

		// Token: 0x040005B5 RID: 1461
		public static readonly DependencyProperty IsEnabledProperty;

		// Token: 0x040005B6 RID: 1462
		[CommonDependencyProperty]
		public static readonly DependencyProperty FocusableProperty;

		// Token: 0x040005B7 RID: 1463
		public static readonly DependencyProperty AllowDropProperty;

		// Token: 0x040005B8 RID: 1464
		internal DependencyObject _parent;

		// Token: 0x040005B9 RID: 1465
		internal static readonly UncommonField<EventHandlersStore> EventHandlersStoreField;

		// Token: 0x040005BA RID: 1466
		internal static readonly UncommonField<InputBindingCollection> InputBindingCollectionField;

		// Token: 0x040005BB RID: 1467
		internal static readonly UncommonField<CommandBindingCollection> CommandBindingCollectionField;

		// Token: 0x040005BC RID: 1468
		private static readonly UncommonField<AutomationPeer> AutomationPeerField;

		// Token: 0x040005BD RID: 1469
		private static DependencyObjectType ContentElementType;
	}
}
