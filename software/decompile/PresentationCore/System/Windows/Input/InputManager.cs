using System;
using System.Collections;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020000F9 RID: 249
	public sealed class InputManager : DispatcherObject
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x000A05A1 File Offset: 0x0009EBA1
		public static InputManager Current
		{
			get
			{
				return InputManager.GetCurrentInputManagerImpl();
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x000A05A1 File Offset: 0x0009EBA1
		internal static InputManager UnsecureCurrent
		{
			[FriendAccessAllowed]
			get
			{
				return InputManager.GetCurrentInputManagerImpl();
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x000A05A8 File Offset: 0x0009EBA8
		internal static bool IsSynchronizedInput
		{
			get
			{
				return InputManager._isSynchronizedInput;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x000A05AF File Offset: 0x0009EBAF
		internal static RoutedEvent[] SynchronizedInputEvents
		{
			get
			{
				return InputManager._synchronizedInputEvents;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000A05B6 File Offset: 0x0009EBB6
		internal static RoutedEvent[] PairedSynchronizedInputEvents
		{
			get
			{
				return InputManager._pairedSynchronizedInputEvents;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000A05BD File Offset: 0x0009EBBD
		internal static SynchronizedInputType SynchronizeInputType
		{
			get
			{
				return InputManager._synchronizedInputType;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000A05C4 File Offset: 0x0009EBC4
		internal static DependencyObject ListeningElement
		{
			get
			{
				return InputManager._listeningElement;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x000A05CB File Offset: 0x0009EBCB
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x000A05D2 File Offset: 0x0009EBD2
		internal static SynchronizedInputStates SynchronizedInputState
		{
			get
			{
				return InputManager._synchronizedInputState;
			}
			set
			{
				InputManager._synchronizedInputState = value;
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000A05DC File Offset: 0x0009EBDC
		private static InputManager GetCurrentInputManagerImpl()
		{
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			InputManager inputManager = currentDispatcher.InputManager as InputManager;
			if (inputManager == null)
			{
				inputManager = new InputManager();
				currentDispatcher.InputManager = inputManager;
			}
			return inputManager;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000A0610 File Offset: 0x0009EC10
		private InputManager()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new InvalidOperationException(SR.Get("RequiresSTA"));
			}
			this._stagingArea = new Stack();
			this._primaryKeyboardDevice = new Win32KeyboardDevice(this);
			this._primaryMouseDevice = new Win32MouseDevice(this);
			this._primaryCommandDevice = new CommandDevice(this);
			this._continueProcessingStagingAreaCallback = new DispatcherOperationCallback(this.ContinueProcessingStagingArea);
			this._hitTestInvalidatedAsyncOperation = null;
			this._hitTestInvalidatedAsyncCallback = new DispatcherOperationCallback(this.HitTestInvalidatedAsyncCallback);
			this._layoutUpdatedCallback = new EventHandler(this.OnLayoutUpdated);
			ContextLayoutManager.From(base.Dispatcher).LayoutEvents.Add(this._layoutUpdatedCallback);
			this._inputTimer = new DispatcherTimer(DispatcherPriority.Background);
			this._inputTimer.Tick += this.ValidateInputDevices;
			this._inputTimer.Interval = TimeSpan.FromMilliseconds(125.0);
		}

		// Token: 0x1400011B RID: 283
		// (add) Token: 0x06000BF5 RID: 3061 RVA: 0x000A070E File Offset: 0x0009ED0E
		// (remove) Token: 0x06000BF6 RID: 3062 RVA: 0x000A0717 File Offset: 0x0009ED17
		public event PreProcessInputEventHandler PreProcessInput
		{
			add
			{
				this._preProcessInput += value;
			}
			remove
			{
				this._preProcessInput -= value;
			}
		}

		// Token: 0x1400011C RID: 284
		// (add) Token: 0x06000BF7 RID: 3063 RVA: 0x000A0720 File Offset: 0x0009ED20
		// (remove) Token: 0x06000BF8 RID: 3064 RVA: 0x000A0729 File Offset: 0x0009ED29
		public event NotifyInputEventHandler PreNotifyInput
		{
			add
			{
				this._preNotifyInput += value;
			}
			remove
			{
				this._preNotifyInput -= value;
			}
		}

		// Token: 0x1400011D RID: 285
		// (add) Token: 0x06000BF9 RID: 3065 RVA: 0x000A0732 File Offset: 0x0009ED32
		// (remove) Token: 0x06000BFA RID: 3066 RVA: 0x000A073B File Offset: 0x0009ED3B
		public event NotifyInputEventHandler PostNotifyInput
		{
			add
			{
				this._postNotifyInput += value;
			}
			remove
			{
				this._postNotifyInput -= value;
			}
		}

		// Token: 0x1400011E RID: 286
		// (add) Token: 0x06000BFB RID: 3067 RVA: 0x000A0744 File Offset: 0x0009ED44
		// (remove) Token: 0x06000BFC RID: 3068 RVA: 0x000A074D File Offset: 0x0009ED4D
		public event ProcessInputEventHandler PostProcessInput
		{
			add
			{
				this._postProcessInput += value;
			}
			remove
			{
				this._postProcessInput -= value;
			}
		}

		// Token: 0x1400011F RID: 287
		// (add) Token: 0x06000BFD RID: 3069 RVA: 0x000A0756 File Offset: 0x0009ED56
		// (remove) Token: 0x06000BFE RID: 3070 RVA: 0x000A075F File Offset: 0x0009ED5F
		internal event KeyEventHandler TranslateAccelerator
		{
			[FriendAccessAllowed]
			add
			{
				this._translateAccelerator += value;
			}
			[FriendAccessAllowed]
			remove
			{
				this._translateAccelerator -= value;
			}
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x000A0768 File Offset: 0x0009ED68
		internal void RaiseTranslateAccelerator(KeyEventArgs e)
		{
			if (this._translateAccelerator != null)
			{
				this._translateAccelerator(this, e);
			}
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x000A0780 File Offset: 0x0009ED80
		internal InputProviderSite RegisterInputProvider(IInputProvider inputProvider)
		{
			InputProviderSite inputProviderSite = new InputProviderSite(this, inputProvider);
			this._inputProviders[inputProvider] = inputProviderSite;
			return inputProviderSite;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000A07A3 File Offset: 0x0009EDA3
		internal void UnregisterInputProvider(IInputProvider inputProvider)
		{
			this._inputProviders.Remove(inputProvider);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x000A07B1 File Offset: 0x0009EDB1
		public ICollection InputProviders
		{
			get
			{
				return this.UnsecureInputProviders;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x000A07B9 File Offset: 0x0009EDB9
		internal ICollection UnsecureInputProviders
		{
			get
			{
				return this._inputProviders.Keys;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000A07C6 File Offset: 0x0009EDC6
		public KeyboardDevice PrimaryKeyboardDevice
		{
			get
			{
				return this._primaryKeyboardDevice;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x000A07CE File Offset: 0x0009EDCE
		public MouseDevice PrimaryMouseDevice
		{
			get
			{
				return this._primaryMouseDevice;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x000A07D6 File Offset: 0x0009EDD6
		internal StylusLogic StylusLogic
		{
			get
			{
				return StylusLogic.CurrentStylusLogic;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x000A07DD File Offset: 0x0009EDDD
		internal CommandDevice PrimaryCommandDevice
		{
			get
			{
				return this._primaryCommandDevice;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x000A07E5 File Offset: 0x0009EDE5
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x000A07ED File Offset: 0x0009EDED
		internal bool InDragDrop
		{
			get
			{
				return this._inDragDrop;
			}
			set
			{
				this._inDragDrop = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x000A07F6 File Offset: 0x0009EDF6
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x000A07FE File Offset: 0x0009EDFE
		public InputDevice MostRecentInputDevice
		{
			get
			{
				return this._mostRecentInputDevice;
			}
			internal set
			{
				this._mostRecentInputDevice = value;
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000A0808 File Offset: 0x0009EE08
		public void PushMenuMode(PresentationSource menuSite)
		{
			if (menuSite == null)
			{
				throw new ArgumentNullException("menuSite");
			}
			menuSite.VerifyAccess();
			menuSite.PushMenuMode();
			this._menuModeCount++;
			if (1 == this._menuModeCount)
			{
				EventHandler enterMenuMode = this.EnterMenuMode;
				if (enterMenuMode != null)
				{
					enterMenuMode(null, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000A085C File Offset: 0x0009EE5C
		public void PopMenuMode(PresentationSource menuSite)
		{
			if (menuSite == null)
			{
				throw new ArgumentNullException("menuSite");
			}
			menuSite.VerifyAccess();
			if (this._menuModeCount <= 0)
			{
				throw new InvalidOperationException();
			}
			menuSite.PopMenuMode();
			this._menuModeCount--;
			if (this._menuModeCount == 0)
			{
				EventHandler leaveMenuMode = this.LeaveMenuMode;
				if (leaveMenuMode != null)
				{
					leaveMenuMode(null, EventArgs.Empty);
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x000A08BE File Offset: 0x0009EEBE
		public bool IsInMenuMode
		{
			get
			{
				return this._menuModeCount > 0;
			}
		}

		// Token: 0x14000120 RID: 288
		// (add) Token: 0x06000C0F RID: 3087 RVA: 0x000A08CC File Offset: 0x0009EECC
		// (remove) Token: 0x06000C10 RID: 3088 RVA: 0x000A0904 File Offset: 0x0009EF04
		public event EventHandler EnterMenuMode;

		// Token: 0x14000121 RID: 289
		// (add) Token: 0x06000C11 RID: 3089 RVA: 0x000A093C File Offset: 0x0009EF3C
		// (remove) Token: 0x06000C12 RID: 3090 RVA: 0x000A0974 File Offset: 0x0009EF74
		public event EventHandler LeaveMenuMode;

		// Token: 0x14000122 RID: 290
		// (add) Token: 0x06000C13 RID: 3091 RVA: 0x000A09AC File Offset: 0x0009EFAC
		// (remove) Token: 0x06000C14 RID: 3092 RVA: 0x000A09E4 File Offset: 0x0009EFE4
		public event EventHandler HitTestInvalidatedAsync;

		// Token: 0x06000C15 RID: 3093 RVA: 0x000A0A19 File Offset: 0x0009F019
		internal void NotifyHitTestInvalidated()
		{
			if (this._hitTestInvalidatedAsyncOperation == null)
			{
				this._hitTestInvalidatedAsyncOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._hitTestInvalidatedAsyncCallback, null);
				return;
			}
			if (this._hitTestInvalidatedAsyncOperation.Priority == DispatcherPriority.Inactive)
			{
				this.ValidateInputDevices(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000A0A56 File Offset: 0x0009F056
		internal static void SafeCurrentNotifyHitTestInvalidated()
		{
			InputManager.UnsecureCurrent.NotifyHitTestInvalidated();
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000A0A62 File Offset: 0x0009F062
		private object HitTestInvalidatedAsyncCallback(object arg)
		{
			this._hitTestInvalidatedAsyncOperation = null;
			if (this.HitTestInvalidatedAsync != null)
			{
				this.HitTestInvalidatedAsync(this, EventArgs.Empty);
			}
			return null;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000A0A85 File Offset: 0x0009F085
		private void OnLayoutUpdated(object sender, EventArgs e)
		{
			this.NotifyHitTestInvalidated();
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000A0A8D File Offset: 0x0009F08D
		internal void InvalidateInputDevices()
		{
			if (this._hitTestInvalidatedAsyncOperation == null)
			{
				this._hitTestInvalidatedAsyncOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Inactive, this._hitTestInvalidatedAsyncCallback, null);
				this._inputTimer.IsEnabled = true;
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x000A0ABC File Offset: 0x0009F0BC
		private void ValidateInputDevices(object sender, EventArgs e)
		{
			if (this._hitTestInvalidatedAsyncOperation != null)
			{
				this._hitTestInvalidatedAsyncOperation.Priority = DispatcherPriority.Input;
			}
			this._inputTimer.IsEnabled = false;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000A0ADE File Offset: 0x0009F0DE
		public bool ProcessInput(InputEventArgs input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			this.PushMarker();
			this.PushInput(input, null);
			this.RequestContinueProcessingStagingArea();
			return this.ProcessStagingArea();
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000A0B0A File Offset: 0x0009F10A
		internal StagingAreaInputItem PushInput(StagingAreaInputItem inputItem)
		{
			this._stagingArea.Push(inputItem);
			return inputItem;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000A0B1C File Offset: 0x0009F11C
		internal StagingAreaInputItem PushInput(InputEventArgs input, StagingAreaInputItem promote)
		{
			StagingAreaInputItem stagingAreaInputItem = new StagingAreaInputItem(false);
			stagingAreaInputItem.Reset(input, promote);
			return this.PushInput(stagingAreaInputItem);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000A0B40 File Offset: 0x0009F140
		internal StagingAreaInputItem PushMarker()
		{
			StagingAreaInputItem inputItem = new StagingAreaInputItem(true);
			return this.PushInput(inputItem);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x000A0B5C File Offset: 0x0009F15C
		internal StagingAreaInputItem PopInput()
		{
			object obj = null;
			if (this._stagingArea.Count > 0)
			{
				obj = this._stagingArea.Pop();
			}
			return obj as StagingAreaInputItem;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x000A0B8C File Offset: 0x0009F18C
		internal StagingAreaInputItem PeekInput()
		{
			object obj = null;
			if (this._stagingArea.Count > 0)
			{
				obj = this._stagingArea.Peek();
			}
			return obj as StagingAreaInputItem;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x000A0BBB File Offset: 0x0009F1BB
		internal object ContinueProcessingStagingArea(object unused)
		{
			this._continueProcessingStagingArea = false;
			if (this._stagingArea.Count > 0)
			{
				this.RequestContinueProcessingStagingArea();
				this.ProcessStagingArea();
			}
			return null;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000A0BE0 File Offset: 0x0009F1E0
		internal static bool StartListeningSynchronizedInput(DependencyObject d, SynchronizedInputType inputType)
		{
			object synchronizedInputLock = InputManager._synchronizedInputLock;
			bool result;
			lock (synchronizedInputLock)
			{
				if (InputManager._isSynchronizedInput)
				{
					result = false;
				}
				else
				{
					InputManager._isSynchronizedInput = true;
					InputManager._synchronizedInputState = SynchronizedInputStates.NoOpportunity;
					InputManager._listeningElement = d;
					InputManager._synchronizedInputType = inputType;
					InputManager._synchronizedInputEvents = SynchronizedInputHelper.MapInputTypeToRoutedEvents(inputType);
					InputManager._pairedSynchronizedInputEvents = SynchronizedInputHelper.MapInputTypeToRoutedEvents(SynchronizedInputHelper.GetPairedInputType(inputType));
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x000A0C5C File Offset: 0x0009F25C
		internal static void CancelSynchronizedInput()
		{
			object synchronizedInputLock = InputManager._synchronizedInputLock;
			lock (synchronizedInputLock)
			{
				InputManager._isSynchronizedInput = false;
				InputManager._synchronizedInputState = SynchronizedInputStates.NoOpportunity;
				InputManager._listeningElement = null;
				InputManager._synchronizedInputEvents = null;
				InputManager._pairedSynchronizedInputEvents = null;
				if (InputManager._synchronizedInputAsyncClearOperation != null)
				{
					InputManager._synchronizedInputAsyncClearOperation.Abort();
					InputManager._synchronizedInputAsyncClearOperation = null;
				}
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000A0CCC File Offset: 0x0009F2CC
		private bool ProcessStagingArea()
		{
			bool result = false;
			NotifyInputEventArgs notifyInputEventArgs = (this._notifyInputEventArgs != null) ? this._notifyInputEventArgs : new NotifyInputEventArgs();
			ProcessInputEventArgs processInputEventArgs = (this._processInputEventArgs != null) ? this._processInputEventArgs : new ProcessInputEventArgs();
			PreProcessInputEventArgs preProcessInputEventArgs = (this._preProcessInputEventArgs != null) ? this._preProcessInputEventArgs : new PreProcessInputEventArgs();
			this._notifyInputEventArgs = null;
			this._processInputEventArgs = null;
			this._preProcessInputEventArgs = null;
			StagingAreaInputItem stagingAreaInputItem;
			while ((stagingAreaInputItem = this.PopInput()) != null && !stagingAreaInputItem.IsMarker)
			{
				if (this._preProcessInput != null)
				{
					preProcessInputEventArgs.Reset(stagingAreaInputItem, this);
					Delegate[] invocationList = this._preProcessInput.GetInvocationList();
					for (int i = invocationList.Length - 1; i >= 0; i--)
					{
						((PreProcessInputEventHandler)invocationList[i])(this, preProcessInputEventArgs);
					}
				}
				if (!preProcessInputEventArgs.Canceled)
				{
					if (this._preNotifyInput != null)
					{
						notifyInputEventArgs.Reset(stagingAreaInputItem, this);
						Delegate[] invocationList2 = this._preNotifyInput.GetInvocationList();
						for (int j = invocationList2.Length - 1; j >= 0; j--)
						{
							((NotifyInputEventHandler)invocationList2[j])(this, notifyInputEventArgs);
						}
					}
					InputEventArgs input = stagingAreaInputItem.Input;
					DependencyObject dependencyObject = input.Source as DependencyObject;
					if ((dependencyObject == null || !InputElement.IsValid(dependencyObject as IInputElement)) && input.Device != null)
					{
						dependencyObject = (input.Device.Target as DependencyObject);
					}
					if (InputManager._isSynchronizedInput && SynchronizedInputHelper.IsMappedEvent(input) && Array.IndexOf<RoutedEvent>(InputManager.SynchronizedInputEvents, input.RoutedEvent) < 0 && Array.IndexOf<RoutedEvent>(InputManager.PairedSynchronizedInputEvents, input.RoutedEvent) < 0)
					{
						if (!SynchronizedInputHelper.ShouldContinueListening(input))
						{
							InputManager._synchronizedInputState = SynchronizedInputStates.Discarded;
							SynchronizedInputHelper.RaiseAutomationEvents();
							InputManager.CancelSynchronizedInput();
						}
						else
						{
							InputManager._synchronizedInputAsyncClearOperation = base.Dispatcher.BeginInvoke(new Action(delegate()
							{
								InputManager._synchronizedInputState = SynchronizedInputStates.Discarded;
								SynchronizedInputHelper.RaiseAutomationEvents();
								InputManager.CancelSynchronizedInput();
							}), DispatcherPriority.Background, Array.Empty<object>());
						}
					}
					else if (dependencyObject != null)
					{
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).RaiseEvent(input, true);
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).RaiseEvent(input, true);
						}
						else if (InputElement.IsUIElement3D(dependencyObject))
						{
							((UIElement3D)dependencyObject).RaiseEvent(input, true);
						}
						if (InputManager._isSynchronizedInput && SynchronizedInputHelper.IsListening(InputManager._listeningElement, input))
						{
							if (!SynchronizedInputHelper.ShouldContinueListening(input))
							{
								SynchronizedInputHelper.RaiseAutomationEvents();
								InputManager.CancelSynchronizedInput();
							}
							else
							{
								InputManager._synchronizedInputAsyncClearOperation = base.Dispatcher.BeginInvoke(new Action(delegate()
								{
									SynchronizedInputHelper.RaiseAutomationEvents();
									InputManager.CancelSynchronizedInput();
								}), DispatcherPriority.Background, Array.Empty<object>());
							}
						}
					}
					if (this._postNotifyInput != null)
					{
						notifyInputEventArgs.Reset(stagingAreaInputItem, this);
						Delegate[] invocationList3 = this._postNotifyInput.GetInvocationList();
						for (int k = invocationList3.Length - 1; k >= 0; k--)
						{
							((NotifyInputEventHandler)invocationList3[k])(this, notifyInputEventArgs);
						}
					}
					if (this._postProcessInput != null)
					{
						processInputEventArgs.Reset(stagingAreaInputItem, this);
						this.RaiseProcessInputEventHandlers(this._postProcessInput, processInputEventArgs);
						if (stagingAreaInputItem.Input.RoutedEvent == InputManager.PreviewInputReportEvent && !stagingAreaInputItem.Input.Handled)
						{
							InputReportEventArgs inputReportEventArgs = (InputReportEventArgs)stagingAreaInputItem.Input;
							this.PushInput(new InputReportEventArgs(inputReportEventArgs.Device, inputReportEventArgs.Report)
							{
								RoutedEvent = InputManager.InputReportEvent
							}, stagingAreaInputItem);
						}
					}
					if (input.Handled)
					{
						result = true;
					}
				}
			}
			this._notifyInputEventArgs = notifyInputEventArgs;
			this._processInputEventArgs = processInputEventArgs;
			this._preProcessInputEventArgs = preProcessInputEventArgs;
			this._notifyInputEventArgs.Reset(null, null);
			this._processInputEventArgs.Reset(null, null);
			this._preProcessInputEventArgs.Reset(null, null);
			return result;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000A107C File Offset: 0x0009F67C
		private void RaiseProcessInputEventHandlers(ProcessInputEventHandler postProcessInput, ProcessInputEventArgs processInputEventArgs)
		{
			processInputEventArgs.StagingItem.Input.MarkAsUserInitiated();
			try
			{
				Delegate[] invocationList = postProcessInput.GetInvocationList();
				for (int i = invocationList.Length - 1; i >= 0; i--)
				{
					((ProcessInputEventHandler)invocationList[i])(this, processInputEventArgs);
				}
			}
			finally
			{
				processInputEventArgs.StagingItem.Input.ClearUserInitiated();
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000A10E4 File Offset: 0x0009F6E4
		private void RequestContinueProcessingStagingArea()
		{
			if (!this._continueProcessingStagingArea)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._continueProcessingStagingAreaCallback, null);
				this._continueProcessingStagingArea = true;
			}
		}

		// Token: 0x14000123 RID: 291
		// (add) Token: 0x06000C27 RID: 3111 RVA: 0x000A110C File Offset: 0x0009F70C
		// (remove) Token: 0x06000C28 RID: 3112 RVA: 0x000A1144 File Offset: 0x0009F744
		private event PreProcessInputEventHandler _preProcessInput;

		// Token: 0x14000124 RID: 292
		// (add) Token: 0x06000C29 RID: 3113 RVA: 0x000A117C File Offset: 0x0009F77C
		// (remove) Token: 0x06000C2A RID: 3114 RVA: 0x000A11B4 File Offset: 0x0009F7B4
		private event NotifyInputEventHandler _preNotifyInput;

		// Token: 0x14000125 RID: 293
		// (add) Token: 0x06000C2B RID: 3115 RVA: 0x000A11EC File Offset: 0x0009F7EC
		// (remove) Token: 0x06000C2C RID: 3116 RVA: 0x000A1224 File Offset: 0x0009F824
		private event NotifyInputEventHandler _postNotifyInput;

		// Token: 0x14000126 RID: 294
		// (add) Token: 0x06000C2D RID: 3117 RVA: 0x000A125C File Offset: 0x0009F85C
		// (remove) Token: 0x06000C2E RID: 3118 RVA: 0x000A1294 File Offset: 0x0009F894
		private event ProcessInputEventHandler _postProcessInput;

		// Token: 0x14000127 RID: 295
		// (add) Token: 0x06000C2F RID: 3119 RVA: 0x000A12CC File Offset: 0x0009F8CC
		// (remove) Token: 0x06000C30 RID: 3120 RVA: 0x000A1304 File Offset: 0x0009F904
		private event KeyEventHandler _translateAccelerator;

		// Token: 0x0400074A RID: 1866
		internal static readonly RoutedEvent PreviewInputReportEvent = GlobalEventManager.RegisterRoutedEvent("PreviewInputReport", RoutingStrategy.Tunnel, typeof(InputReportEventHandler), typeof(InputManager));

		// Token: 0x0400074B RID: 1867
		[FriendAccessAllowed]
		internal static readonly RoutedEvent InputReportEvent = GlobalEventManager.RegisterRoutedEvent("InputReport", RoutingStrategy.Bubble, typeof(InputReportEventHandler), typeof(InputManager));

		// Token: 0x0400074E RID: 1870
		private int _menuModeCount;

		// Token: 0x04000750 RID: 1872
		private DispatcherOperationCallback _continueProcessingStagingAreaCallback;

		// Token: 0x04000751 RID: 1873
		private bool _continueProcessingStagingArea;

		// Token: 0x04000752 RID: 1874
		private NotifyInputEventArgs _notifyInputEventArgs;

		// Token: 0x04000753 RID: 1875
		private ProcessInputEventArgs _processInputEventArgs;

		// Token: 0x04000754 RID: 1876
		private PreProcessInputEventArgs _preProcessInputEventArgs;

		// Token: 0x0400075A RID: 1882
		private Hashtable _inputProviders = new Hashtable();

		// Token: 0x0400075B RID: 1883
		private KeyboardDevice _primaryKeyboardDevice;

		// Token: 0x0400075C RID: 1884
		private MouseDevice _primaryMouseDevice;

		// Token: 0x0400075D RID: 1885
		private CommandDevice _primaryCommandDevice;

		// Token: 0x0400075E RID: 1886
		private bool _inDragDrop;

		// Token: 0x0400075F RID: 1887
		private DispatcherOperationCallback _hitTestInvalidatedAsyncCallback;

		// Token: 0x04000760 RID: 1888
		private DispatcherOperation _hitTestInvalidatedAsyncOperation;

		// Token: 0x04000761 RID: 1889
		private EventHandler _layoutUpdatedCallback;

		// Token: 0x04000762 RID: 1890
		private Stack _stagingArea;

		// Token: 0x04000763 RID: 1891
		private InputDevice _mostRecentInputDevice;

		// Token: 0x04000764 RID: 1892
		private DispatcherTimer _inputTimer;

		// Token: 0x04000765 RID: 1893
		private static bool _isSynchronizedInput;

		// Token: 0x04000766 RID: 1894
		private static DependencyObject _listeningElement;

		// Token: 0x04000767 RID: 1895
		private static RoutedEvent[] _synchronizedInputEvents;

		// Token: 0x04000768 RID: 1896
		private static RoutedEvent[] _pairedSynchronizedInputEvents;

		// Token: 0x04000769 RID: 1897
		private static SynchronizedInputType _synchronizedInputType;

		// Token: 0x0400076A RID: 1898
		private static SynchronizedInputStates _synchronizedInputState = SynchronizedInputStates.NoOpportunity;

		// Token: 0x0400076B RID: 1899
		private static DispatcherOperation _synchronizedInputAsyncClearOperation;

		// Token: 0x0400076C RID: 1900
		private static object _synchronizedInputLock = new object();
	}
}
