using System;
using System.ComponentModel;
using System.Windows.Automation.Peers;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003C9 RID: 969
	public abstract class KeyboardDevice : InputDevice
	{
		// Token: 0x060027D3 RID: 10195 RVA: 0x0010E16C File Offset: 0x0010C76C
		protected KeyboardDevice(InputManager inputManager)
		{
			this._inputManager = new SecurityCriticalDataClass<InputManager>(inputManager);
			this._inputManager.Value.PreProcessInput += this.PreProcessInput;
			this._inputManager.Value.PreNotifyInput += this.PreNotifyInput;
			this._inputManager.Value.PostProcessInput += this.PostProcessInput;
			this._isEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnIsEnabledChanged);
			this._isVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnIsVisibleChanged);
			this._focusableChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnFocusableChanged);
			this._reevaluateFocusCallback = new DispatcherOperationCallback(this.ReevaluateFocusCallback);
			this._reevaluateFocusOperation = null;
			this._TsfManager = new SecurityCriticalDataClass<TextServicesManager>(new TextServicesManager(inputManager));
			this._textcompositionManager = new SecurityCriticalData<TextCompositionManager>(new TextCompositionManager(inputManager));
		}

		// Token: 0x060027D4 RID: 10196
		protected abstract KeyStates GetKeyStatesFromSystem(Key key);

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x0010E271 File Offset: 0x0010C871
		public override IInputElement Target
		{
			get
			{
				if (this.ForceTarget != null)
				{
					return this.ForceTarget;
				}
				return this.FocusedElement;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x0010E288 File Offset: 0x0010C888
		// (set) Token: 0x060027D7 RID: 10199 RVA: 0x0010E295 File Offset: 0x0010C895
		internal IInputElement ForceTarget
		{
			get
			{
				return (IInputElement)this._forceTarget;
			}
			set
			{
				this._forceTarget = (value as DependencyObject);
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060027D8 RID: 10200 RVA: 0x0010E2A3 File Offset: 0x0010C8A3
		public override PresentationSource ActiveSource
		{
			get
			{
				if (this._activeSource != null)
				{
					return this._activeSource.Value;
				}
				return null;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060027D9 RID: 10201 RVA: 0x0010E2BA File Offset: 0x0010C8BA
		// (set) Token: 0x060027DA RID: 10202 RVA: 0x0010E2C2 File Offset: 0x0010C8C2
		public RestoreFocusMode DefaultRestoreFocusMode { get; set; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060027DB RID: 10203 RVA: 0x0010E2CB File Offset: 0x0010C8CB
		public IInputElement FocusedElement
		{
			get
			{
				return (IInputElement)this._focus;
			}
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x0010E2D8 File Offset: 0x0010C8D8
		public void ClearFocus()
		{
			this.Focus(null, false, false, false);
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x0010E2E4 File Offset: 0x0010C8E4
		public IInputElement Focus(IInputElement element)
		{
			DependencyObject dependencyObject = null;
			bool forceToNullIfFailed = false;
			if (element != null)
			{
				if (!InputElement.IsValid(element))
				{
					throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
					{
						element.GetType()
					}));
				}
				dependencyObject = (DependencyObject)element;
			}
			if (dependencyObject == null && this._activeSource != null)
			{
				dependencyObject = this._activeSource.Value.RootVisual;
				forceToNullIfFailed = true;
			}
			this.Focus(dependencyObject, true, true, forceToNullIfFailed);
			return (IInputElement)this._focus;
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x0010E35C File Offset: 0x0010C95C
		private void Focus(DependencyObject focus, bool askOld, bool askNew, bool forceToNullIfFailed)
		{
			bool flag = true;
			if (focus != null)
			{
				flag = Keyboard.IsFocusable(focus);
				if (!flag && forceToNullIfFailed)
				{
					focus = null;
					flag = true;
				}
			}
			if (flag)
			{
				IKeyboardInputProvider keyboardInputProvider = null;
				DependencyObject containingVisual = InputElement.GetContainingVisual(focus);
				if (containingVisual != null)
				{
					PresentationSource presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
					if (presentationSource != null)
					{
						keyboardInputProvider = (IKeyboardInputProvider)presentationSource.GetInputProvider(typeof(KeyboardDevice));
					}
				}
				this.TryChangeFocus(focus, keyboardInputProvider, askOld, askNew, forceToNullIfFailed);
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x0010E3C0 File Offset: 0x0010C9C0
		public ModifierKeys Modifiers
		{
			get
			{
				ModifierKeys modifierKeys = ModifierKeys.None;
				if (this.IsKeyDown_private(Key.LeftAlt) || this.IsKeyDown_private(Key.RightAlt))
				{
					modifierKeys |= ModifierKeys.Alt;
				}
				if (this.IsKeyDown_private(Key.LeftCtrl) || this.IsKeyDown_private(Key.RightCtrl))
				{
					modifierKeys |= ModifierKeys.Control;
				}
				if (this.IsKeyDown_private(Key.LeftShift) || this.IsKeyDown_private(Key.RightShift))
				{
					modifierKeys |= ModifierKeys.Shift;
				}
				return modifierKeys;
			}
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x0010E418 File Offset: 0x0010CA18
		private void Validate_Key(Key key)
		{
			if ((Key)256 <= key || key <= Key.None)
			{
				throw new InvalidEnumArgumentException("key", (int)key, typeof(Key));
			}
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x0010E43C File Offset: 0x0010CA3C
		private bool IsKeyDown_private(Key key)
		{
			return (this.GetKeyStatesFromSystem(key) & KeyStates.Down) == KeyStates.Down;
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x0010E44A File Offset: 0x0010CA4A
		public bool IsKeyDown(Key key)
		{
			this.Validate_Key(key);
			return this.IsKeyDown_private(key);
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x0010E45A File Offset: 0x0010CA5A
		public bool IsKeyUp(Key key)
		{
			this.Validate_Key(key);
			return !this.IsKeyDown_private(key);
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x0010E46D File Offset: 0x0010CA6D
		public bool IsKeyToggled(Key key)
		{
			this.Validate_Key(key);
			return (this.GetKeyStatesFromSystem(key) & KeyStates.Toggled) == KeyStates.Toggled;
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x0010E482 File Offset: 0x0010CA82
		public KeyStates GetKeyStates(Key key)
		{
			this.Validate_Key(key);
			return this.GetKeyStatesFromSystem(key);
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x0010E492 File Offset: 0x0010CA92
		internal TextServicesManager TextServicesManager
		{
			get
			{
				return this._TsfManager.Value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060027E7 RID: 10215 RVA: 0x0010E49F File Offset: 0x0010CA9F
		internal TextCompositionManager TextCompositionManager
		{
			get
			{
				return this._textcompositionManager.Value;
			}
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x0010E4AC File Offset: 0x0010CAAC
		private void TryChangeFocus(DependencyObject newFocus, IKeyboardInputProvider keyboardInputProvider, bool askOld, bool askNew, bool forceToNullIfFailed)
		{
			bool flag = true;
			int tickCount = Environment.TickCount;
			DependencyObject focus = this._focus;
			if (newFocus != this._focus)
			{
				if (askOld && this._focus != null)
				{
					KeyboardFocusChangedEventArgs keyboardFocusChangedEventArgs = new KeyboardFocusChangedEventArgs(this, tickCount, (IInputElement)this._focus, (IInputElement)newFocus);
					keyboardFocusChangedEventArgs.RoutedEvent = Keyboard.PreviewLostKeyboardFocusEvent;
					keyboardFocusChangedEventArgs.Source = this._focus;
					if (this._inputManager != null)
					{
						this._inputManager.Value.ProcessInput(keyboardFocusChangedEventArgs);
					}
					if (keyboardFocusChangedEventArgs.Handled)
					{
						flag = false;
					}
				}
				if (askNew && flag && newFocus != null)
				{
					KeyboardFocusChangedEventArgs keyboardFocusChangedEventArgs2 = new KeyboardFocusChangedEventArgs(this, tickCount, (IInputElement)this._focus, (IInputElement)newFocus);
					keyboardFocusChangedEventArgs2.RoutedEvent = Keyboard.PreviewGotKeyboardFocusEvent;
					keyboardFocusChangedEventArgs2.Source = newFocus;
					if (this._inputManager != null)
					{
						this._inputManager.Value.ProcessInput(keyboardFocusChangedEventArgs2);
					}
					if (keyboardFocusChangedEventArgs2.Handled)
					{
						flag = false;
					}
				}
				if (flag && newFocus != null)
				{
					if (keyboardInputProvider != null && Keyboard.IsFocusable(newFocus))
					{
						KeyboardInputProviderAcquireFocusEventArgs keyboardInputProviderAcquireFocusEventArgs = new KeyboardInputProviderAcquireFocusEventArgs(this, tickCount, flag);
						keyboardInputProviderAcquireFocusEventArgs.RoutedEvent = Keyboard.PreviewKeyboardInputProviderAcquireFocusEvent;
						keyboardInputProviderAcquireFocusEventArgs.Source = newFocus;
						if (this._inputManager != null)
						{
							this._inputManager.Value.ProcessInput(keyboardInputProviderAcquireFocusEventArgs);
						}
						flag = keyboardInputProvider.AcquireFocus(false);
						keyboardInputProviderAcquireFocusEventArgs = new KeyboardInputProviderAcquireFocusEventArgs(this, tickCount, flag);
						keyboardInputProviderAcquireFocusEventArgs.RoutedEvent = Keyboard.KeyboardInputProviderAcquireFocusEvent;
						keyboardInputProviderAcquireFocusEventArgs.Source = newFocus;
						if (this._inputManager != null)
						{
							this._inputManager.Value.ProcessInput(keyboardInputProviderAcquireFocusEventArgs);
						}
					}
					else
					{
						flag = false;
					}
				}
				if (!flag && forceToNullIfFailed && focus == this._focus)
				{
					IInputElement inputElement = newFocus as IInputElement;
					if (inputElement == null || !inputElement.IsKeyboardFocusWithin)
					{
						newFocus = null;
						flag = true;
					}
				}
				if (flag)
				{
					this.ChangeFocus(newFocus, tickCount);
				}
			}
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x0010E660 File Offset: 0x0010CC60
		private void ChangeFocus(DependencyObject focus, int timestamp)
		{
			if (focus != this._focus)
			{
				DependencyObject focus2 = this._focus;
				this._focus = focus;
				this._focusRootVisual = InputElement.GetRootVisual(focus);
				using (base.Dispatcher.DisableProcessing())
				{
					if (focus2 != null)
					{
						DependencyObject dependencyObject = focus2;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged -= this._isEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged -= this._isVisibleChangedEventHandler;
							((UIElement)dependencyObject).FocusableChanged -= this._focusableChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged -= this._isEnabledChangedEventHandler;
							((ContentElement)dependencyObject).FocusableChanged -= this._focusableChangedEventHandler;
						}
						else
						{
							((UIElement3D)dependencyObject).IsEnabledChanged -= this._isEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged -= this._isVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).FocusableChanged -= this._focusableChangedEventHandler;
						}
					}
					if (this._focus != null)
					{
						DependencyObject dependencyObject = this._focus;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged += this._isEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged += this._isVisibleChangedEventHandler;
							((UIElement)dependencyObject).FocusableChanged += this._focusableChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged += this._isEnabledChangedEventHandler;
							((ContentElement)dependencyObject).FocusableChanged += this._focusableChangedEventHandler;
						}
						else
						{
							((UIElement3D)dependencyObject).IsEnabledChanged += this._isEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged += this._isVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).FocusableChanged += this._focusableChangedEventHandler;
						}
					}
				}
				UIElement.FocusWithinProperty.OnOriginValueChanged(focus2, this._focus, ref this._focusTreeState);
				if (focus2 != null)
				{
					DependencyObject dependencyObject = focus2;
					dependencyObject.SetValue(UIElement.IsKeyboardFocusedPropertyKey, false);
				}
				if (this._focus != null)
				{
					DependencyObject dependencyObject = this._focus;
					dependencyObject.SetValue(UIElement.IsKeyboardFocusedPropertyKey, true);
				}
				if (this._TsfManager != null)
				{
					this._TsfManager.Value.Focus(this._focus);
				}
				InputLanguageManager.Current.Focus(this._focus, focus2);
				if (focus2 != null)
				{
					KeyboardFocusChangedEventArgs keyboardFocusChangedEventArgs = new KeyboardFocusChangedEventArgs(this, timestamp, (IInputElement)focus2, (IInputElement)focus);
					keyboardFocusChangedEventArgs.RoutedEvent = Keyboard.LostKeyboardFocusEvent;
					keyboardFocusChangedEventArgs.Source = focus2;
					if (this._inputManager != null)
					{
						this._inputManager.Value.ProcessInput(keyboardFocusChangedEventArgs);
					}
				}
				if (this._focus != null)
				{
					KeyboardFocusChangedEventArgs keyboardFocusChangedEventArgs2 = new KeyboardFocusChangedEventArgs(this, timestamp, (IInputElement)focus2, (IInputElement)this._focus);
					keyboardFocusChangedEventArgs2.RoutedEvent = Keyboard.GotKeyboardFocusEvent;
					keyboardFocusChangedEventArgs2.Source = this._focus;
					if (this._inputManager != null)
					{
						this._inputManager.Value.ProcessInput(keyboardFocusChangedEventArgs2);
					}
				}
				InputMethod.Current.GotKeyboardFocus(this._focus);
				AutomationPeer.RaiseFocusChangedEventHelper((IInputElement)this._focus);
			}
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x0010E94C File Offset: 0x0010CF4C
		private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateFocusAsync(null, null, false);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x0010E94C File Offset: 0x0010CF4C
		private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateFocusAsync(null, null, false);
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x0010E94C File Offset: 0x0010CF4C
		private void OnFocusableChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateFocusAsync(null, null, false);
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x0010E958 File Offset: 0x0010CF58
		internal void ReevaluateFocusAsync(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (isCoreParent)
				{
					this.FocusTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this.FocusTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateFocusOperation == null)
			{
				this._reevaluateFocusOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._reevaluateFocusCallback, null);
			}
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x0010E9A8 File Offset: 0x0010CFA8
		private object ReevaluateFocusCallback(object arg)
		{
			this._reevaluateFocusOperation = null;
			if (this._focus == null)
			{
				return null;
			}
			DependencyObject dependencyObject = this._focus;
			while (dependencyObject != null && !Keyboard.IsFocusable(dependencyObject))
			{
				dependencyObject = DeferredElementTreeState.GetCoreParent(dependencyObject, null);
			}
			PresentationSource presentationSource = null;
			DependencyObject containingVisual = InputElement.GetContainingVisual(dependencyObject);
			if (containingVisual != null)
			{
				presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
			}
			bool flag = true;
			DependencyObject dependencyObject2 = null;
			if (presentationSource != null)
			{
				IKeyboardInputProvider keyboardInputProvider = presentationSource.GetInputProvider(typeof(KeyboardDevice)) as IKeyboardInputProvider;
				if (keyboardInputProvider != null && keyboardInputProvider.AcquireFocus(true))
				{
					if (dependencyObject == this._focus)
					{
						flag = false;
					}
					else
					{
						flag = true;
						dependencyObject2 = dependencyObject;
					}
				}
			}
			if (flag)
			{
				if (dependencyObject2 == null && this._activeSource != null)
				{
					dependencyObject2 = this._activeSource.Value.RootVisual;
				}
				this.Focus(dependencyObject2, false, true, true);
			}
			else if (this._focusTreeState != null && !this._focusTreeState.IsEmpty)
			{
				UIElement.FocusWithinProperty.OnOriginValueChanged(this._focus, this._focus, ref this._focusTreeState);
			}
			return null;
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x0010EA94 File Offset: 0x0010D094
		private void PreProcessInput(object sender, PreProcessInputEventArgs e)
		{
			if (this.ExtractRawKeyboardInputReport(e, InputManager.PreviewInputReportEvent) != null)
			{
				e.StagingItem.Input.Device = this;
			}
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x0010EAB8 File Offset: 0x0010D0B8
		private void PreNotifyInput(object sender, NotifyInputEventArgs e)
		{
			RawKeyboardInputReport rawKeyboardInputReport = this.ExtractRawKeyboardInputReport(e, InputManager.PreviewInputReportEvent);
			if (rawKeyboardInputReport != null)
			{
				this.CheckForDisconnectedFocus();
				if ((rawKeyboardInputReport.Actions & RawKeyboardActions.Activate) == RawKeyboardActions.Activate)
				{
					if (this._activeSource == null)
					{
						this._activeSource = new SecurityCriticalDataClass<PresentationSource>(rawKeyboardInputReport.InputSource);
					}
					else if (this._activeSource.Value != rawKeyboardInputReport.InputSource)
					{
						IKeyboardInputProvider keyboardInputProvider = this._activeSource.Value.GetInputProvider(typeof(KeyboardDevice)) as IKeyboardInputProvider;
						this._activeSource = new SecurityCriticalDataClass<PresentationSource>(rawKeyboardInputReport.InputSource);
						if (keyboardInputProvider != null)
						{
							keyboardInputProvider.NotifyDeactivate();
						}
					}
				}
				if ((rawKeyboardInputReport.Actions & RawKeyboardActions.KeyDown) == RawKeyboardActions.KeyDown)
				{
					RawKeyboardActions rawKeyboardActions = this.GetNonRedundantActions(e);
					rawKeyboardActions |= RawKeyboardActions.KeyDown;
					e.StagingItem.SetData(this._tagNonRedundantActions, rawKeyboardActions);
					Key key = KeyInterop.KeyFromVirtualKey(rawKeyboardInputReport.VirtualKey);
					e.StagingItem.SetData(this._tagKey, key);
					e.StagingItem.SetData(this._tagScanCode, new KeyboardDevice.ScanCode(rawKeyboardInputReport.ScanCode, rawKeyboardInputReport.IsExtendedKey));
					if (this._inputManager != null)
					{
						this._inputManager.Value.MostRecentInputDevice = this;
					}
				}
				if ((rawKeyboardInputReport.Actions & RawKeyboardActions.KeyUp) == RawKeyboardActions.KeyUp)
				{
					RawKeyboardActions rawKeyboardActions2 = this.GetNonRedundantActions(e);
					rawKeyboardActions2 |= RawKeyboardActions.KeyUp;
					e.StagingItem.SetData(this._tagNonRedundantActions, rawKeyboardActions2);
					Key key2 = KeyInterop.KeyFromVirtualKey(rawKeyboardInputReport.VirtualKey);
					e.StagingItem.SetData(this._tagKey, key2);
					e.StagingItem.SetData(this._tagScanCode, new KeyboardDevice.ScanCode(rawKeyboardInputReport.ScanCode, rawKeyboardInputReport.IsExtendedKey));
					if (this._inputManager != null)
					{
						this._inputManager.Value.MostRecentInputDevice = this;
					}
				}
			}
			if (e.StagingItem.Input.RoutedEvent != Keyboard.PreviewKeyDownEvent)
			{
				if (e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyUpEvent)
				{
					this.CheckForDisconnectedFocus();
					((KeyEventArgs)e.StagingItem.Input).SetRepeat(false);
					this._previousKey = Key.None;
				}
				return;
			}
			this.CheckForDisconnectedFocus();
			KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
			if (this._previousKey == keyEventArgs.RealKey)
			{
				keyEventArgs.SetRepeat(true);
				return;
			}
			this._previousKey = keyEventArgs.RealKey;
			keyEventArgs.SetRepeat(false);
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x0010ED14 File Offset: 0x0010D314
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyDownEvent)
			{
				this.CheckForDisconnectedFocus();
				if (!e.StagingItem.Input.Handled)
				{
					KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					Key key = keyEventArgs.Key;
					if (key == Key.System)
					{
						flag = true;
						key = keyEventArgs.RealKey;
					}
					else if (key == Key.ImeProcessed)
					{
						flag2 = true;
						key = keyEventArgs.RealKey;
					}
					else if (key == Key.DeadCharProcessed)
					{
						flag3 = true;
						key = keyEventArgs.RealKey;
					}
					KeyEventArgs keyEventArgs2 = new KeyEventArgs(this, keyEventArgs.UnsafeInputSource, keyEventArgs.Timestamp, key);
					keyEventArgs2.SetRepeat(keyEventArgs.IsRepeat);
					if (flag)
					{
						keyEventArgs2.MarkSystem();
					}
					else if (flag2)
					{
						keyEventArgs2.MarkImeProcessed();
					}
					else if (flag3)
					{
						keyEventArgs2.MarkDeadCharProcessed();
					}
					keyEventArgs2.RoutedEvent = Keyboard.KeyDownEvent;
					keyEventArgs2.ScanCode = keyEventArgs.ScanCode;
					keyEventArgs2.IsExtendedKey = keyEventArgs.IsExtendedKey;
					e.PushInput(keyEventArgs2, e.StagingItem);
				}
			}
			if (e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyUpEvent)
			{
				this.CheckForDisconnectedFocus();
				if (!e.StagingItem.Input.Handled)
				{
					KeyEventArgs keyEventArgs3 = (KeyEventArgs)e.StagingItem.Input;
					bool flag4 = false;
					bool flag5 = false;
					bool flag6 = false;
					Key key2 = keyEventArgs3.Key;
					if (key2 == Key.System)
					{
						flag4 = true;
						key2 = keyEventArgs3.RealKey;
					}
					else if (key2 == Key.ImeProcessed)
					{
						flag5 = true;
						key2 = keyEventArgs3.RealKey;
					}
					else if (key2 == Key.DeadCharProcessed)
					{
						flag6 = true;
						key2 = keyEventArgs3.RealKey;
					}
					KeyEventArgs keyEventArgs4 = new KeyEventArgs(this, keyEventArgs3.UnsafeInputSource, keyEventArgs3.Timestamp, key2);
					if (flag4)
					{
						keyEventArgs4.MarkSystem();
					}
					else if (flag5)
					{
						keyEventArgs4.MarkImeProcessed();
					}
					else if (flag6)
					{
						keyEventArgs4.MarkDeadCharProcessed();
					}
					keyEventArgs4.RoutedEvent = Keyboard.KeyUpEvent;
					keyEventArgs4.ScanCode = keyEventArgs3.ScanCode;
					keyEventArgs4.IsExtendedKey = keyEventArgs3.IsExtendedKey;
					e.PushInput(keyEventArgs4, e.StagingItem);
				}
			}
			RawKeyboardInputReport rawKeyboardInputReport = this.ExtractRawKeyboardInputReport(e, InputManager.InputReportEvent);
			if (rawKeyboardInputReport != null)
			{
				this.CheckForDisconnectedFocus();
				if (!e.StagingItem.Input.Handled)
				{
					RawKeyboardActions nonRedundantActions = this.GetNonRedundantActions(e);
					if ((nonRedundantActions & RawKeyboardActions.KeyDown) == RawKeyboardActions.KeyDown)
					{
						Key key3 = (Key)e.StagingItem.GetData(this._tagKey);
						if (key3 != Key.None)
						{
							KeyEventArgs keyEventArgs5 = new KeyEventArgs(this, rawKeyboardInputReport.InputSource, rawKeyboardInputReport.Timestamp, key3);
							KeyboardDevice.ScanCode scanCode = (KeyboardDevice.ScanCode)e.StagingItem.GetData(this._tagScanCode);
							keyEventArgs5.ScanCode = scanCode.Code;
							keyEventArgs5.IsExtendedKey = scanCode.IsExtended;
							if (rawKeyboardInputReport.IsSystemKey)
							{
								keyEventArgs5.MarkSystem();
							}
							keyEventArgs5.RoutedEvent = Keyboard.PreviewKeyDownEvent;
							e.PushInput(keyEventArgs5, e.StagingItem);
						}
					}
					if ((nonRedundantActions & RawKeyboardActions.KeyUp) == RawKeyboardActions.KeyUp)
					{
						Key key4 = (Key)e.StagingItem.GetData(this._tagKey);
						if (key4 != Key.None)
						{
							KeyEventArgs keyEventArgs6 = new KeyEventArgs(this, rawKeyboardInputReport.InputSource, rawKeyboardInputReport.Timestamp, key4);
							KeyboardDevice.ScanCode scanCode2 = (KeyboardDevice.ScanCode)e.StagingItem.GetData(this._tagScanCode);
							keyEventArgs6.ScanCode = scanCode2.Code;
							keyEventArgs6.IsExtendedKey = scanCode2.IsExtended;
							if (rawKeyboardInputReport.IsSystemKey)
							{
								keyEventArgs6.MarkSystem();
							}
							keyEventArgs6.RoutedEvent = Keyboard.PreviewKeyUpEvent;
							e.PushInput(keyEventArgs6, e.StagingItem);
						}
					}
				}
				if ((rawKeyboardInputReport.Actions & RawKeyboardActions.Deactivate) == RawKeyboardActions.Deactivate && this.IsActive)
				{
					this._activeSource = null;
					this.ChangeFocus(null, e.StagingItem.Input.Timestamp);
				}
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x0010F0DC File Offset: 0x0010D6DC
		private RawKeyboardInputReport ExtractRawKeyboardInputReport(NotifyInputEventArgs e, RoutedEvent Event)
		{
			RawKeyboardInputReport result = null;
			InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
			if (inputReportEventArgs != null && inputReportEventArgs.Report.Type == InputType.Keyboard && inputReportEventArgs.RoutedEvent == Event)
			{
				result = (inputReportEventArgs.Report as RawKeyboardInputReport);
			}
			return result;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x0010F124 File Offset: 0x0010D724
		private RawKeyboardActions GetNonRedundantActions(NotifyInputEventArgs e)
		{
			object data = e.StagingItem.GetData(this._tagNonRedundantActions);
			RawKeyboardActions result;
			if (data != null)
			{
				result = (RawKeyboardActions)data;
			}
			else
			{
				result = RawKeyboardActions.None;
			}
			return result;
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x0010F154 File Offset: 0x0010D754
		private bool CheckForDisconnectedFocus()
		{
			bool result = false;
			if (InputElement.GetRootVisual(this._focus) != this._focusRootVisual)
			{
				result = true;
				this.Focus(null);
			}
			return result;
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060027F5 RID: 10229 RVA: 0x0010F181 File Offset: 0x0010D781
		internal bool IsActive
		{
			get
			{
				return this._activeSource != null && this._activeSource.Value != null;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x0010F19B File Offset: 0x0010D79B
		private DeferredElementTreeState FocusTreeState
		{
			get
			{
				if (this._focusTreeState == null)
				{
					this._focusTreeState = new DeferredElementTreeState();
				}
				return this._focusTreeState;
			}
		}

		// Token: 0x04001C7C RID: 7292
		private SecurityCriticalDataClass<InputManager> _inputManager;

		// Token: 0x04001C7D RID: 7293
		private SecurityCriticalDataClass<PresentationSource> _activeSource;

		// Token: 0x04001C7E RID: 7294
		private DependencyObject _focus;

		// Token: 0x04001C7F RID: 7295
		private DeferredElementTreeState _focusTreeState;

		// Token: 0x04001C80 RID: 7296
		private DependencyObject _forceTarget;

		// Token: 0x04001C81 RID: 7297
		private DependencyObject _focusRootVisual;

		// Token: 0x04001C82 RID: 7298
		private Key _previousKey;

		// Token: 0x04001C83 RID: 7299
		private DependencyPropertyChangedEventHandler _isEnabledChangedEventHandler;

		// Token: 0x04001C84 RID: 7300
		private DependencyPropertyChangedEventHandler _isVisibleChangedEventHandler;

		// Token: 0x04001C85 RID: 7301
		private DependencyPropertyChangedEventHandler _focusableChangedEventHandler;

		// Token: 0x04001C86 RID: 7302
		private DispatcherOperationCallback _reevaluateFocusCallback;

		// Token: 0x04001C87 RID: 7303
		private DispatcherOperation _reevaluateFocusOperation;

		// Token: 0x04001C88 RID: 7304
		private object _tagNonRedundantActions = new object();

		// Token: 0x04001C89 RID: 7305
		private object _tagKey = new object();

		// Token: 0x04001C8A RID: 7306
		private object _tagScanCode = new object();

		// Token: 0x04001C8B RID: 7307
		private SecurityCriticalData<TextCompositionManager> _textcompositionManager;

		// Token: 0x04001C8C RID: 7308
		private SecurityCriticalDataClass<TextServicesManager> _TsfManager;

		// Token: 0x020004B8 RID: 1208
		private class ScanCode
		{
			// Token: 0x060031AD RID: 12717 RVA: 0x001313E2 File Offset: 0x0012F9E2
			internal ScanCode(int code, bool isExtended)
			{
				this._code = code;
				this._isExtended = isExtended;
			}

			// Token: 0x17000995 RID: 2453
			// (get) Token: 0x060031AE RID: 12718 RVA: 0x001313F8 File Offset: 0x0012F9F8
			internal int Code
			{
				get
				{
					return this._code;
				}
			}

			// Token: 0x17000996 RID: 2454
			// (get) Token: 0x060031AF RID: 12719 RVA: 0x00131400 File Offset: 0x0012FA00
			internal bool IsExtended
			{
				get
				{
					return this._isExtended;
				}
			}

			// Token: 0x0400205F RID: 8287
			private readonly int _code;

			// Token: 0x04002060 RID: 8288
			private readonly bool _isExtended;
		}
	}
}
