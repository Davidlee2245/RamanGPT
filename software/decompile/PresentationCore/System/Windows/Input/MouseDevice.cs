using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Input.StylusPointer;
using System.Windows.Interop;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020003CA RID: 970
	public abstract class MouseDevice : InputDevice
	{
		// Token: 0x060027F7 RID: 10231 RVA: 0x0010F1B8 File Offset: 0x0010D7B8
		internal MouseDevice(InputManager inputManager)
		{
			this._inputManager = new SecurityCriticalData<InputManager>(inputManager);
			this._inputManager.Value.PreProcessInput += this.PreProcessInput;
			this._inputManager.Value.PreNotifyInput += this.PreNotifyInput;
			this._inputManager.Value.PostProcessInput += this.PostProcessInput;
			this._doubleClickDeltaX = SafeSystemMetrics.DoubleClickDeltaX;
			this._doubleClickDeltaY = SafeSystemMetrics.DoubleClickDeltaY;
			this._doubleClickDeltaTime = SafeNativeMethods.GetDoubleClickTime();
			this._overIsEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsEnabledChanged);
			this._overIsVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsVisibleChanged);
			this._overIsHitTestVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsHitTestVisibleChanged);
			this._reevaluateMouseOverDelegate = new DispatcherOperationCallback(this.ReevaluateMouseOverAsync);
			this._reevaluateMouseOverOperation = null;
			this._captureIsEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsEnabledChanged);
			this._captureIsVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsVisibleChanged);
			this._captureIsHitTestVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsHitTestVisibleChanged);
			this._reevaluateCaptureDelegate = new DispatcherOperationCallback(this.ReevaluateCaptureAsync);
			this._reevaluateCaptureOperation = null;
			this._inputManager.Value.HitTestInvalidatedAsync += this.OnHitTestInvalidatedAsync;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x0010F327 File Offset: 0x0010D927
		protected MouseButtonState GetButtonState(MouseButton mouseButton)
		{
			if (this._stylusDevice != null && this._stylusDevice.IsValid)
			{
				return this._stylusDevice.GetMouseButtonState(mouseButton, this);
			}
			return this.GetButtonStateFromSystem(mouseButton);
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x0010F353 File Offset: 0x0010D953
		protected Point GetScreenPosition()
		{
			if (this._stylusDevice != null)
			{
				return this._stylusDevice.GetMouseScreenPosition(this);
			}
			return this.GetScreenPositionFromSystem();
		}

		// Token: 0x060027FA RID: 10234
		internal abstract MouseButtonState GetButtonStateFromSystem(MouseButton mouseButton);

		// Token: 0x060027FB RID: 10235 RVA: 0x0010F370 File Offset: 0x0010D970
		internal Point GetScreenPositionFromSystem()
		{
			Point result = new Point(0.0, 0.0);
			if (this.IsActive)
			{
				try
				{
					PresentationSource criticalActiveSource = this.CriticalActiveSource;
					if (criticalActiveSource != null)
					{
						result = PointUtil.ClientToScreen(this._lastPosition, criticalActiveSource);
					}
				}
				catch (Win32Exception)
				{
					result = new Point(0.0, 0.0);
				}
			}
			return result;
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x0010F3E4 File Offset: 0x0010D9E4
		protected Point GetClientPosition()
		{
			Point clientPosition = new Point(0.0, 0.0);
			try
			{
				PresentationSource criticalActiveSource = this.CriticalActiveSource;
				if (criticalActiveSource != null)
				{
					clientPosition = this.GetClientPosition(criticalActiveSource);
				}
			}
			catch (Win32Exception)
			{
				clientPosition = new Point(0.0, 0.0);
			}
			return clientPosition;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x0010F44C File Offset: 0x0010DA4C
		protected Point GetClientPosition(PresentationSource presentationSource)
		{
			return PointUtil.ScreenToClient(this.GetScreenPosition(), presentationSource);
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x0010F45A File Offset: 0x0010DA5A
		public override IInputElement Target
		{
			get
			{
				return this._mouseOver;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x0010F462 File Offset: 0x0010DA62
		public override PresentationSource ActiveSource
		{
			get
			{
				if (this._inputSource != null)
				{
					return this._inputSource.Value;
				}
				return null;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0010F462 File Offset: 0x0010DA62
		internal PresentationSource CriticalActiveSource
		{
			get
			{
				if (this._inputSource != null)
				{
					return this._inputSource.Value;
				}
				return null;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x0010F45A File Offset: 0x0010DA5A
		public IInputElement DirectlyOver
		{
			get
			{
				return this._mouseOver;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x0010F47C File Offset: 0x0010DA7C
		[FriendAccessAllowed]
		internal IInputElement RawDirectlyOver
		{
			get
			{
				if (this._rawMouseOver != null)
				{
					IInputElement inputElement = (IInputElement)this._rawMouseOver.Target;
					if (inputElement != null)
					{
						return inputElement;
					}
				}
				return this.DirectlyOver;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x0010F4AD File Offset: 0x0010DAAD
		public IInputElement Captured
		{
			get
			{
				if (this._isCaptureMouseInProgress)
				{
					return null;
				}
				return this._mouseCapture;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002804 RID: 10244 RVA: 0x0010F4BF File Offset: 0x0010DABF
		internal CaptureMode CapturedMode
		{
			get
			{
				return this._captureMode;
			}
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x0010F4C7 File Offset: 0x0010DAC7
		public bool Capture(IInputElement element)
		{
			return this.Capture(element, CaptureMode.Element);
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x0010F4D4 File Offset: 0x0010DAD4
		public bool Capture(IInputElement element, CaptureMode captureMode)
		{
			int tickCount = Environment.TickCount;
			if (captureMode != CaptureMode.None && captureMode != CaptureMode.Element && captureMode != CaptureMode.SubTree)
			{
				throw new InvalidEnumArgumentException("captureMode", (int)captureMode, typeof(CaptureMode));
			}
			if (element == null)
			{
				captureMode = CaptureMode.None;
			}
			if (captureMode == CaptureMode.None)
			{
				element = null;
			}
			DependencyObject dependencyObject = element as DependencyObject;
			if (dependencyObject != null && !InputElement.IsValid(element))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					dependencyObject.GetType()
				}));
			}
			bool flag = false;
			if (element is UIElement)
			{
				UIElement uielement = element as UIElement;
				if (uielement.IsVisible && uielement.IsEnabled)
				{
					flag = true;
				}
			}
			else if (element is ContentElement)
			{
				if ((element as ContentElement).IsEnabled)
				{
					flag = true;
				}
			}
			else if (element is UIElement3D)
			{
				UIElement3D uielement3D = element as UIElement3D;
				if (uielement3D.IsVisible && uielement3D.IsEnabled)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				flag = false;
				IMouseInputProvider mouseInputProvider = null;
				if (element != null)
				{
					DependencyObject containingVisual = InputElement.GetContainingVisual(dependencyObject);
					if (containingVisual != null)
					{
						PresentationSource presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
						if (presentationSource != null)
						{
							mouseInputProvider = (presentationSource.GetInputProvider(typeof(MouseDevice)) as IMouseInputProvider);
						}
					}
				}
				else if (this._mouseCapture != null)
				{
					mouseInputProvider = this._providerCapture.Value;
				}
				if (mouseInputProvider != null)
				{
					if (element != null)
					{
						bool isCaptureMouseInProgress = this._isCaptureMouseInProgress;
						this._isCaptureMouseInProgress = true;
						flag = mouseInputProvider.CaptureMouse();
						this._isCaptureMouseInProgress = isCaptureMouseInProgress;
						if (flag)
						{
							this.ChangeMouseCapture(element, mouseInputProvider, captureMode, tickCount);
						}
					}
					else
					{
						mouseInputProvider.ReleaseMouseCapture();
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0010F644 File Offset: 0x0010DC44
		private IMouseInputProvider FindMouseInputProviderForCursor()
		{
			IMouseInputProvider result = null;
			foreach (object obj in this._inputManager.Value.UnsecureInputProviders)
			{
				IMouseInputProvider mouseInputProvider = obj as IMouseInputProvider;
				if (mouseInputProvider != null)
				{
					result = mouseInputProvider;
					break;
				}
			}
			return result;
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x0010F687 File Offset: 0x0010DC87
		// (set) Token: 0x06002809 RID: 10249 RVA: 0x0010F68F File Offset: 0x0010DC8F
		public Cursor OverrideCursor
		{
			get
			{
				return this._overrideCursor;
			}
			set
			{
				this._overrideCursor = value;
				this.UpdateCursorPrivate();
			}
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x0010F6A0 File Offset: 0x0010DCA0
		public bool SetCursor(Cursor cursor)
		{
			if (this._overrideCursor != null)
			{
				cursor = this._overrideCursor;
			}
			if (cursor == null)
			{
				cursor = Cursors.None;
			}
			IMouseInputProvider mouseInputProvider = this.FindMouseInputProviderForCursor();
			return mouseInputProvider != null && mouseInputProvider.SetCursor(cursor);
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x0010F6DA File Offset: 0x0010DCDA
		public MouseButtonState LeftButton
		{
			get
			{
				return this.GetButtonState(MouseButton.Left);
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0010F6E3 File Offset: 0x0010DCE3
		public MouseButtonState RightButton
		{
			get
			{
				return this.GetButtonState(MouseButton.Right);
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x0010F6EC File Offset: 0x0010DCEC
		public MouseButtonState MiddleButton
		{
			get
			{
				return this.GetButtonState(MouseButton.Middle);
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0010F6F5 File Offset: 0x0010DCF5
		public MouseButtonState XButton1
		{
			get
			{
				return this.GetButtonState(MouseButton.XButton1);
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x0010F6FE File Offset: 0x0010DCFE
		public MouseButtonState XButton2
		{
			get
			{
				return this.GetButtonState(MouseButton.XButton2);
			}
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0010F708 File Offset: 0x0010DD08
		public Point GetPosition(IInputElement relativeTo)
		{
			if (relativeTo != null && !InputElement.IsValid(relativeTo))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					relativeTo.GetType()
				}));
			}
			PresentationSource presentationSource = null;
			if (relativeTo != null)
			{
				DependencyObject containingVisual = InputElement.GetContainingVisual(relativeTo as DependencyObject);
				if (containingVisual != null)
				{
					presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
				}
			}
			else if (this._inputSource != null)
			{
				presentationSource = this._inputSource.Value;
			}
			if (presentationSource == null || presentationSource.RootVisual == null)
			{
				return new Point(0.0, 0.0);
			}
			bool flag;
			Point pt = PointUtil.TryClientToRoot(this.GetClientPosition(presentationSource), presentationSource, false, out flag);
			if (!flag)
			{
				return new Point(0.0, 0.0);
			}
			return InputElement.TranslatePoint(pt, presentationSource.RootVisual, (DependencyObject)relativeTo);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0010F7D4 File Offset: 0x0010DDD4
		internal void ReevaluateMouseOver(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (isCoreParent)
				{
					this.MouseOverTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this.MouseOverTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateMouseOverOperation == null)
			{
				this._reevaluateMouseOverOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._reevaluateMouseOverDelegate, null);
			}
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0010F824 File Offset: 0x0010DE24
		private object ReevaluateMouseOverAsync(object arg)
		{
			this._reevaluateMouseOverOperation = null;
			this.Synchronize();
			if (this._mouseOverTreeState != null && !this._mouseOverTreeState.IsEmpty)
			{
				UIElement.MouseOverProperty.OnOriginValueChanged(this._mouseOver as DependencyObject, this._mouseOver as DependencyObject, ref this._mouseOverTreeState);
			}
			return null;
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x0010F87C File Offset: 0x0010DE7C
		internal void ReevaluateCapture(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (isCoreParent)
				{
					this.MouseCaptureWithinTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this.MouseCaptureWithinTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateCaptureOperation == null)
			{
				this._reevaluateCaptureOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._reevaluateCaptureDelegate, null);
			}
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0010F8CC File Offset: 0x0010DECC
		private object ReevaluateCaptureAsync(object arg)
		{
			this._reevaluateCaptureOperation = null;
			if (this._mouseCapture == null)
			{
				return null;
			}
			bool flag = false;
			DependencyObject o = this._mouseCapture as DependencyObject;
			if (InputElement.IsUIElement(o))
			{
				flag = !this.ValidateUIElementForCapture((UIElement)this._mouseCapture);
			}
			else if (InputElement.IsContentElement(o))
			{
				flag = !this.ValidateContentElementForCapture((ContentElement)this._mouseCapture);
			}
			else if (InputElement.IsUIElement3D(o))
			{
				flag = !this.ValidateUIElement3DForCapture((UIElement3D)this._mouseCapture);
			}
			if (!flag)
			{
				DependencyObject containingVisual = InputElement.GetContainingVisual(o);
				flag = !this.ValidateVisualForCapture(containingVisual);
			}
			if (flag)
			{
				this.Capture(null);
			}
			if (this._mouseCaptureWithinTreeState != null && !this._mouseCaptureWithinTreeState.IsEmpty)
			{
				UIElement.MouseCaptureWithinProperty.OnOriginValueChanged(this._mouseCapture as DependencyObject, this._mouseCapture as DependencyObject, ref this._mouseCaptureWithinTreeState);
			}
			return null;
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0010F9AF File Offset: 0x0010DFAF
		private bool ValidateUIElementForCapture(UIElement element)
		{
			return element.IsEnabled && element.IsVisible && element.IsHitTestVisible;
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x0010F9D0 File Offset: 0x0010DFD0
		private bool ValidateUIElement3DForCapture(UIElement3D element)
		{
			return element.IsEnabled && element.IsVisible && element.IsHitTestVisible;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x0010F9F1 File Offset: 0x0010DFF1
		private bool ValidateContentElementForCapture(ContentElement element)
		{
			return element.IsEnabled;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x0010FA00 File Offset: 0x0010E000
		private bool ValidateVisualForCapture(DependencyObject visual)
		{
			if (visual == null)
			{
				return false;
			}
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(visual);
			return presentationSource != null && presentationSource == this.CriticalActiveSource;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x0010FA2A File Offset: 0x0010E02A
		private void OnOverIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateMouseOver(null, null, true);
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x0010FA2A File Offset: 0x0010E02A
		private void OnOverIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateMouseOver(null, null, true);
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x0010FA2A File Offset: 0x0010E02A
		private void OnOverIsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateMouseOver(null, null, true);
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x0010FA35 File Offset: 0x0010E035
		private void OnCaptureIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x0010FA35 File Offset: 0x0010E035
		private void OnCaptureIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0010FA35 File Offset: 0x0010E035
		private void OnCaptureIsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0010FA40 File Offset: 0x0010E040
		private void OnHitTestInvalidatedAsync(object sender, EventArgs e)
		{
			this.Synchronize();
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0010FA48 File Offset: 0x0010E048
		public void Synchronize()
		{
			PresentationSource criticalActiveSource = this.CriticalActiveSource;
			if (criticalActiveSource != null && criticalActiveSource.CompositionTarget != null && !criticalActiveSource.CompositionTarget.IsDisposed)
			{
				int tickCount = Environment.TickCount;
				Point clientPosition = this.GetClientPosition();
				RawMouseInputReport rawMouseInputReport = new RawMouseInputReport(InputMode.Foreground, tickCount, criticalActiveSource, RawMouseActions.AbsoluteMove, (int)clientPosition.X, (int)clientPosition.Y, 0, IntPtr.Zero);
				rawMouseInputReport._isSynchronize = true;
				InputReportEventArgs inputReportEventArgs;
				if (this._stylusDevice != null)
				{
					inputReportEventArgs = new InputReportEventArgs(this._stylusDevice, rawMouseInputReport);
				}
				else
				{
					inputReportEventArgs = new InputReportEventArgs(this, rawMouseInputReport);
				}
				inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
				this._inputManager.Value.ProcessInput(inputReportEventArgs);
			}
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0010FAEF File Offset: 0x0010E0EF
		public void UpdateCursor()
		{
			this.UpdateCursorPrivate();
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x0010FAF8 File Offset: 0x0010E0F8
		private bool UpdateCursorPrivate()
		{
			int tickCount = Environment.TickCount;
			QueryCursorEventArgs queryCursorEventArgs = new QueryCursorEventArgs(this, tickCount);
			queryCursorEventArgs.Cursor = Cursors.Arrow;
			queryCursorEventArgs.RoutedEvent = Mouse.QueryCursorEvent;
			this._inputManager.Value.ProcessInput(queryCursorEventArgs);
			return queryCursorEventArgs.Handled;
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x0010FB44 File Offset: 0x0010E144
		private void ChangeMouseOver(IInputElement mouseOver, int timestamp)
		{
			if (this._mouseOver != mouseOver)
			{
				IInputElement mouseOver2 = this._mouseOver;
				this._mouseOver = mouseOver;
				using (base.Dispatcher.DisableProcessing())
				{
					if (mouseOver2 != null)
					{
						DependencyObject dependencyObject = mouseOver2 as DependencyObject;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged -= this._overIsVisibleChangedEventHandler;
							((UIElement)dependencyObject).IsHitTestVisibleChanged -= this._overIsHitTestVisibleChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
						}
						else if (InputElement.IsUIElement3D(dependencyObject))
						{
							((UIElement3D)dependencyObject).IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged -= this._overIsVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).IsHitTestVisibleChanged -= this._overIsHitTestVisibleChangedEventHandler;
						}
					}
					if (this._mouseOver != null)
					{
						DependencyObject dependencyObject = this._mouseOver as DependencyObject;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged += this._overIsEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged += this._overIsVisibleChangedEventHandler;
							((UIElement)dependencyObject).IsHitTestVisibleChanged += this._overIsHitTestVisibleChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged += this._overIsEnabledChangedEventHandler;
						}
						else if (InputElement.IsUIElement3D(dependencyObject))
						{
							((UIElement3D)dependencyObject).IsEnabledChanged += this._overIsEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged += this._overIsVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).IsHitTestVisibleChanged += this._overIsHitTestVisibleChangedEventHandler;
						}
					}
				}
				UIElement.MouseOverProperty.OnOriginValueChanged(mouseOver2 as DependencyObject, this._mouseOver as DependencyObject, ref this._mouseOverTreeState);
				if (mouseOver2 != null)
				{
					DependencyObject dependencyObject = mouseOver2 as DependencyObject;
					dependencyObject.SetValue(UIElement.IsMouseDirectlyOverPropertyKey, false);
				}
				if (this._mouseOver != null)
				{
					DependencyObject dependencyObject = this._mouseOver as DependencyObject;
					dependencyObject.SetValue(UIElement.IsMouseDirectlyOverPropertyKey, true);
				}
			}
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x0010FD48 File Offset: 0x0010E348
		private void ChangeMouseCapture(IInputElement mouseCapture, IMouseInputProvider providerCapture, CaptureMode captureMode, int timestamp)
		{
			if (mouseCapture != this._mouseCapture)
			{
				IInputElement mouseCapture2 = this._mouseCapture;
				this._mouseCapture = mouseCapture;
				if (this._mouseCapture != null)
				{
					this._providerCapture = new SecurityCriticalDataClass<IMouseInputProvider>(providerCapture);
				}
				else
				{
					this._providerCapture = null;
				}
				this._captureMode = captureMode;
				using (base.Dispatcher.DisableProcessing())
				{
					if (mouseCapture2 != null)
					{
						DependencyObject dependencyObject = mouseCapture2 as DependencyObject;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged -= this._captureIsVisibleChangedEventHandler;
							((UIElement)dependencyObject).IsHitTestVisibleChanged -= this._captureIsHitTestVisibleChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
						}
						else if (InputElement.IsUIElement3D(dependencyObject))
						{
							((UIElement3D)dependencyObject).IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged -= this._captureIsVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).IsHitTestVisibleChanged -= this._captureIsHitTestVisibleChangedEventHandler;
						}
					}
					if (this._mouseCapture != null)
					{
						DependencyObject dependencyObject = this._mouseCapture as DependencyObject;
						if (InputElement.IsUIElement(dependencyObject))
						{
							((UIElement)dependencyObject).IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
							((UIElement)dependencyObject).IsVisibleChanged += this._captureIsVisibleChangedEventHandler;
							((UIElement)dependencyObject).IsHitTestVisibleChanged += this._captureIsHitTestVisibleChangedEventHandler;
						}
						else if (InputElement.IsContentElement(dependencyObject))
						{
							((ContentElement)dependencyObject).IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
						}
						else if (InputElement.IsUIElement3D(dependencyObject))
						{
							((UIElement3D)dependencyObject).IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
							((UIElement3D)dependencyObject).IsVisibleChanged += this._captureIsVisibleChangedEventHandler;
							((UIElement3D)dependencyObject).IsHitTestVisibleChanged += this._captureIsHitTestVisibleChangedEventHandler;
						}
					}
				}
				UIElement.MouseCaptureWithinProperty.OnOriginValueChanged(mouseCapture2 as DependencyObject, this._mouseCapture as DependencyObject, ref this._mouseCaptureWithinTreeState);
				if (mouseCapture2 != null)
				{
					DependencyObject dependencyObject = mouseCapture2 as DependencyObject;
					dependencyObject.SetValue(UIElement.IsMouseCapturedPropertyKey, false);
				}
				if (this._mouseCapture != null)
				{
					DependencyObject dependencyObject = this._mouseCapture as DependencyObject;
					dependencyObject.SetValue(UIElement.IsMouseCapturedPropertyKey, true);
				}
				if (mouseCapture2 != null)
				{
					MouseEventArgs mouseEventArgs = new MouseEventArgs(this, timestamp, this._stylusDevice);
					mouseEventArgs.RoutedEvent = Mouse.LostMouseCaptureEvent;
					mouseEventArgs.Source = mouseCapture2;
					this._inputManager.Value.ProcessInput(mouseEventArgs);
				}
				if (this._mouseCapture != null)
				{
					MouseEventArgs mouseEventArgs2 = new MouseEventArgs(this, timestamp, this._stylusDevice);
					mouseEventArgs2.RoutedEvent = Mouse.GotMouseCaptureEvent;
					mouseEventArgs2.Source = this._mouseCapture;
					this._inputManager.Value.ProcessInput(mouseEventArgs2);
				}
				this.Synchronize();
			}
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x0010FFF0 File Offset: 0x0010E5F0
		private void PreProcessInput(object sender, PreProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == InputManager.PreviewInputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (!inputReportEventArgs.Handled && inputReportEventArgs.Report.Type == InputType.Mouse)
				{
					RawMouseInputReport rawMouseInputReport = (RawMouseInputReport)inputReportEventArgs.Report;
					if ((rawMouseInputReport.Actions & RawMouseActions.Activate) == RawMouseActions.Activate)
					{
						if ((rawMouseInputReport.Actions & ~RawMouseActions.Activate) != RawMouseActions.None)
						{
							e.Cancel();
							RawMouseInputReport report = new RawMouseInputReport(rawMouseInputReport.Mode, rawMouseInputReport.Timestamp, rawMouseInputReport.InputSource, rawMouseInputReport.Actions & ~RawMouseActions.Activate, rawMouseInputReport.X, rawMouseInputReport.Y, rawMouseInputReport.Wheel, rawMouseInputReport.ExtraInformation);
							e.PushInput(new InputReportEventArgs(inputReportEventArgs.Device, report)
							{
								RoutedEvent = InputManager.PreviewInputReportEvent
							}, null);
							RawMouseInputReport report2 = new RawMouseInputReport(rawMouseInputReport.Mode, rawMouseInputReport.Timestamp, rawMouseInputReport.InputSource, RawMouseActions.Activate, rawMouseInputReport.X, rawMouseInputReport.Y, rawMouseInputReport.Wheel, rawMouseInputReport.ExtraInformation);
							e.PushInput(new InputReportEventArgs(inputReportEventArgs.Device, report2)
							{
								RoutedEvent = InputManager.PreviewInputReportEvent
							}, null);
							return;
						}
					}
					else if (this._inputSource != null && rawMouseInputReport.InputSource == this._inputSource.Value)
					{
						InputDevice inputDevice = e.StagingItem.GetData(this._tagStylusDevice) as StylusDevice;
						if (inputDevice == null)
						{
							if (StylusLogic.IsPointerStackEnabled && StylusLogic.IsPromotedMouseEvent(rawMouseInputReport))
							{
								uint cursorIdFromMouseEvent = StylusLogic.GetCursorIdFromMouseEvent(rawMouseInputReport);
								PointerStylusDevice stylusDeviceByCursorId = Tablet.TabletDevices.As<PointerTabletDeviceCollection>().GetStylusDeviceByCursorId(cursorIdFromMouseEvent);
								inputDevice = ((stylusDeviceByCursorId != null) ? stylusDeviceByCursorId.StylusDevice : null);
							}
							else
							{
								inputDevice = (inputReportEventArgs.Device as StylusDevice);
							}
							if (inputDevice != null)
							{
								e.StagingItem.SetData(this._tagStylusDevice, inputDevice);
							}
						}
						inputReportEventArgs.Device = this;
						if ((rawMouseInputReport.Actions & RawMouseActions.Deactivate) == RawMouseActions.Deactivate && this._mouseOver != null)
						{
							e.PushInput(e.StagingItem);
							e.Cancel();
							this._isPhysicallyOver = false;
							this.ChangeMouseOver(null, e.StagingItem.Input.Timestamp);
						}
						if ((rawMouseInputReport.Actions & RawMouseActions.AbsoluteMove) == RawMouseActions.AbsoluteMove)
						{
							if ((rawMouseInputReport.Actions & ~(RawMouseActions.AbsoluteMove | RawMouseActions.QueryCursor)) != RawMouseActions.None)
							{
								e.Cancel();
								RawMouseInputReport report3 = new RawMouseInputReport(rawMouseInputReport.Mode, rawMouseInputReport.Timestamp, rawMouseInputReport.InputSource, rawMouseInputReport.Actions & ~(RawMouseActions.AbsoluteMove | RawMouseActions.QueryCursor), 0, 0, rawMouseInputReport.Wheel, rawMouseInputReport.ExtraInformation);
								e.PushInput(new InputReportEventArgs(inputDevice, report3)
								{
									RoutedEvent = InputManager.PreviewInputReportEvent
								}, null);
								RawMouseInputReport report4 = new RawMouseInputReport(rawMouseInputReport.Mode, rawMouseInputReport.Timestamp, rawMouseInputReport.InputSource, rawMouseInputReport.Actions & (RawMouseActions.AbsoluteMove | RawMouseActions.QueryCursor), rawMouseInputReport.X, rawMouseInputReport.Y, 0, IntPtr.Zero);
								e.PushInput(new InputReportEventArgs(inputDevice, report4)
								{
									RoutedEvent = InputManager.PreviewInputReportEvent
								}, null);
								return;
							}
							bool flag = true;
							Point point = PointUtil.TryClientToRoot(new Point((double)rawMouseInputReport.X, (double)rawMouseInputReport.Y), rawMouseInputReport.InputSource, false, out flag);
							if (flag)
							{
								e.StagingItem.SetData(this._tagRootPoint, point);
								return;
							}
							e.Cancel();
							return;
						}
					}
				}
			}
			else if (this._inputSource != null)
			{
				if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseDownEvent)
				{
					MouseButtonEventArgs mouseButtonEventArgs = e.StagingItem.Input as MouseButtonEventArgs;
					if (this._mouseCapture != null && !this._isPhysicallyOver)
					{
						MouseButtonEventArgs mouseButtonEventArgs2 = new MouseButtonEventArgs(this, mouseButtonEventArgs.Timestamp, mouseButtonEventArgs.ChangedButton, this.GetStylusDevice(e.StagingItem));
						mouseButtonEventArgs2.RoutedEvent = Mouse.PreviewMouseDownOutsideCapturedElementEvent;
						this._inputManager.Value.ProcessInput(mouseButtonEventArgs2);
						return;
					}
				}
				else if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseUpEvent)
				{
					MouseButtonEventArgs mouseButtonEventArgs3 = e.StagingItem.Input as MouseButtonEventArgs;
					if (this._mouseCapture != null && !this._isPhysicallyOver)
					{
						MouseButtonEventArgs mouseButtonEventArgs4 = new MouseButtonEventArgs(this, mouseButtonEventArgs3.Timestamp, mouseButtonEventArgs3.ChangedButton, this.GetStylusDevice(e.StagingItem));
						mouseButtonEventArgs4.RoutedEvent = Mouse.PreviewMouseUpOutsideCapturedElementEvent;
						this._inputManager.Value.ProcessInput(mouseButtonEventArgs4);
					}
				}
			}
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0011042C File Offset: 0x0010EA2C
		private void PreNotifyInput(object sender, NotifyInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == InputManager.PreviewInputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (!inputReportEventArgs.Handled && inputReportEventArgs.Report.Type == InputType.Mouse)
				{
					RawMouseInputReport rawMouseInputReport = (RawMouseInputReport)inputReportEventArgs.Report;
					RawMouseActions rawMouseActions = this.GetNonRedundantActions(e);
					RawMouseActions rawMouseActions2 = rawMouseActions;
					this._stylusDevice = this.GetStylusDevice(e.StagingItem);
					if ((rawMouseInputReport.Actions & RawMouseActions.Activate) == RawMouseActions.Activate)
					{
						rawMouseActions |= RawMouseActions.Activate;
						this._positionRelativeToOver.X = 0.0;
						this._positionRelativeToOver.Y = 0.0;
						this._lastPosition.X = (double)rawMouseInputReport.X;
						this._lastPosition.Y = (double)rawMouseInputReport.Y;
						this._forceUpdateLastPosition = true;
						this._stylusDevice = (inputReportEventArgs.Device as StylusDevice);
						if (this._inputSource == null)
						{
							this._inputSource = new SecurityCriticalDataClass<PresentationSource>(rawMouseInputReport.InputSource);
						}
						else if (this._inputSource.Value != rawMouseInputReport.InputSource)
						{
							IMouseInputProvider mouseInputProvider = this._inputSource.Value.GetInputProvider(typeof(MouseDevice)) as IMouseInputProvider;
							this._inputSource = new SecurityCriticalDataClass<PresentationSource>(rawMouseInputReport.InputSource);
							if (mouseInputProvider != null)
							{
								mouseInputProvider.NotifyDeactivate();
							}
						}
					}
					if (this._inputSource != null && rawMouseInputReport.InputSource == this._inputSource.Value)
					{
						if ((rawMouseInputReport.Actions & RawMouseActions.Deactivate) == RawMouseActions.Deactivate)
						{
							this._inputSource = null;
							this.ChangeMouseCapture(null, null, CaptureMode.None, e.StagingItem.Input.Timestamp);
						}
						if ((rawMouseInputReport.Actions & RawMouseActions.CancelCapture) == RawMouseActions.CancelCapture)
						{
							this.ChangeMouseCapture(null, null, CaptureMode.None, e.StagingItem.Input.Timestamp);
						}
						if ((rawMouseInputReport.Actions & RawMouseActions.AbsoluteMove) == RawMouseActions.AbsoluteMove)
						{
							bool flag = false;
							Point point = new Point((double)rawMouseInputReport.X, (double)rawMouseInputReport.Y);
							Point pt = (Point)e.StagingItem.GetData(this._tagRootPoint);
							Point point2 = InputElement.TranslatePoint(pt, rawMouseInputReport.InputSource.RootVisual, (DependencyObject)this._mouseOver, out flag);
							IInputElement inputElement = this._mouseOver;
							IInputElement inputElement2 = (this._rawMouseOver != null) ? ((IInputElement)this._rawMouseOver.Target) : null;
							bool flag2 = this._isPhysicallyOver;
							bool flag3 = !this.ArePointsClose(point, this._lastPosition);
							if (flag3 || rawMouseInputReport._isSynchronize || !flag)
							{
								flag2 = true;
								switch (this._captureMode)
								{
								case CaptureMode.None:
									if (rawMouseInputReport._isSynchronize)
									{
										MouseDevice.GlobalHitTest(true, point, this._inputSource.Value, out inputElement, out inputElement2);
									}
									else
									{
										MouseDevice.LocalHitTest(true, point, this._inputSource.Value, out inputElement, out inputElement2);
									}
									if (inputElement == inputElement2)
									{
										inputElement2 = null;
									}
									if (!InputElement.IsValid(inputElement))
									{
										inputElement = InputElement.GetContainingInputElement(inputElement as DependencyObject);
									}
									if (inputElement2 != null && !InputElement.IsValid(inputElement2))
									{
										inputElement2 = InputElement.GetContainingInputElement(inputElement2 as DependencyObject);
									}
									break;
								case CaptureMode.Element:
									if (rawMouseInputReport._isSynchronize)
									{
										inputElement = MouseDevice.GlobalHitTest(true, point, this._inputSource.Value);
									}
									else
									{
										inputElement = MouseDevice.LocalHitTest(true, point, this._inputSource.Value);
									}
									inputElement2 = null;
									if (inputElement != this._mouseCapture)
									{
										inputElement = this._mouseCapture;
										flag2 = false;
									}
									break;
								case CaptureMode.SubTree:
								{
									IInputElement containingInputElement = InputElement.GetContainingInputElement(this._mouseCapture as DependencyObject);
									if (containingInputElement != null)
									{
										MouseDevice.GlobalHitTest(true, point, this._inputSource.Value, out inputElement, out inputElement2);
									}
									if (inputElement != null && !InputElement.IsValid(inputElement))
									{
										inputElement = InputElement.GetContainingInputElement(inputElement as DependencyObject);
									}
									if (inputElement != null)
									{
										IInputElement inputElement3 = inputElement;
										while (inputElement3 != null && inputElement3 != containingInputElement)
										{
											UIElement uielement = inputElement3 as UIElement;
											if (uielement != null)
											{
												inputElement3 = InputElement.GetContainingInputElement(uielement.GetUIParent(true));
											}
											else
											{
												ContentElement contentElement = inputElement3 as ContentElement;
												if (contentElement != null)
												{
													inputElement3 = InputElement.GetContainingInputElement(contentElement.GetUIParent(true));
												}
												else
												{
													inputElement3 = InputElement.GetContainingInputElement((inputElement3 as UIElement3D).GetUIParent(true));
												}
											}
										}
										if (inputElement3 != containingInputElement)
										{
											inputElement = this._mouseCapture;
											flag2 = false;
											inputElement2 = null;
										}
									}
									else
									{
										inputElement = this._mouseCapture;
										flag2 = false;
										inputElement2 = null;
									}
									if (inputElement2 != null)
									{
										if (inputElement == inputElement2)
										{
											inputElement2 = null;
										}
										else if (!InputElement.IsValid(inputElement2))
										{
											inputElement2 = InputElement.GetContainingInputElement(inputElement2 as DependencyObject);
										}
									}
									break;
								}
								}
							}
							this._isPhysicallyOver = (inputElement != null && flag2);
							bool flag4 = inputElement != this._mouseOver;
							if (flag4)
							{
								point2 = InputElement.TranslatePoint(pt, rawMouseInputReport.InputSource.RootVisual, (DependencyObject)inputElement);
							}
							bool flag5 = flag4 || !this.ArePointsClose(point2, this._positionRelativeToOver);
							if (flag3 || flag5 || this._forceUpdateLastPosition)
							{
								this._forceUpdateLastPosition = false;
								this._lastPosition = point;
								this._positionRelativeToOver = point2;
								if (flag4)
								{
									this.ChangeMouseOver(inputElement, e.StagingItem.Input.Timestamp);
								}
								if (this._rawMouseOver == null && inputElement2 != null)
								{
									this._rawMouseOver = new WeakReference(inputElement2);
								}
								else if (this._rawMouseOver != null)
								{
									this._rawMouseOver.Target = inputElement2;
								}
								rawMouseActions |= RawMouseActions.AbsoluteMove;
								rawMouseActions |= RawMouseActions.QueryCursor;
							}
						}
						if ((rawMouseInputReport.Actions & RawMouseActions.VerticalWheelRotate) == RawMouseActions.VerticalWheelRotate)
						{
							rawMouseActions |= RawMouseActions.VerticalWheelRotate;
							this._inputManager.Value.MostRecentInputDevice = this;
						}
						if ((rawMouseInputReport.Actions & RawMouseActions.QueryCursor) == RawMouseActions.QueryCursor)
						{
							rawMouseActions |= RawMouseActions.QueryCursor;
						}
						RawMouseActions[] array = new RawMouseActions[]
						{
							RawMouseActions.Button1Press,
							RawMouseActions.Button2Press,
							RawMouseActions.Button3Press,
							RawMouseActions.Button4Press,
							RawMouseActions.Button5Press
						};
						RawMouseActions[] array2 = new RawMouseActions[]
						{
							RawMouseActions.Button1Release,
							RawMouseActions.Button2Release,
							RawMouseActions.Button3Release,
							RawMouseActions.Button4Release,
							RawMouseActions.Button5Release
						};
						for (int i = 0; i < 5; i++)
						{
							if ((rawMouseInputReport.Actions & array[i]) == array[i])
							{
								rawMouseActions |= array[i];
								this._inputManager.Value.MostRecentInputDevice = this;
							}
							if ((rawMouseInputReport.Actions & array2[i]) == array2[i])
							{
								rawMouseActions |= array2[i];
								this._inputManager.Value.MostRecentInputDevice = this;
							}
						}
					}
					if (rawMouseActions != rawMouseActions2)
					{
						e.StagingItem.SetData(this._tagNonRedundantActions, rawMouseActions);
						return;
					}
				}
			}
			else if (this._inputSource != null && e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseDownEvent)
			{
				MouseButtonEventArgs mouseButtonEventArgs = e.StagingItem.Input as MouseButtonEventArgs;
				StylusDevice stylusDevice = this.GetStylusDevice(e.StagingItem);
				Point clientPosition = this.GetClientPosition();
				this._clickCount = this.CalculateClickCount(mouseButtonEventArgs.ChangedButton, mouseButtonEventArgs.Timestamp, stylusDevice, clientPosition);
				if (this._clickCount == 1)
				{
					this._lastClick = clientPosition;
					this._lastButton = mouseButtonEventArgs.ChangedButton;
					this._lastClickTime = mouseButtonEventArgs.Timestamp;
				}
				mouseButtonEventArgs.ClickCount = this._clickCount;
			}
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x00110B10 File Offset: 0x0010F110
		private bool ArePointsClose(Point A, Point B)
		{
			return DoubleUtil.AreClose(A.X, B.X) && DoubleUtil.AreClose(A.Y, B.Y);
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x00110B3C File Offset: 0x0010F13C
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseWheelEvent && !e.StagingItem.Input.Handled)
			{
				MouseWheelEventArgs mouseWheelEventArgs = (MouseWheelEventArgs)e.StagingItem.Input;
				e.PushInput(new MouseWheelEventArgs(this, mouseWheelEventArgs.Timestamp, mouseWheelEventArgs.Delta)
				{
					RoutedEvent = Mouse.MouseWheelEvent
				}, e.StagingItem);
			}
			if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseDownEvent && !e.StagingItem.Input.Handled)
			{
				MouseButtonEventArgs mouseButtonEventArgs = (MouseButtonEventArgs)e.StagingItem.Input;
				e.PushInput(new MouseButtonEventArgs(this, mouseButtonEventArgs.Timestamp, mouseButtonEventArgs.ChangedButton, this.GetStylusDevice(e.StagingItem))
				{
					ClickCount = mouseButtonEventArgs.ClickCount,
					RoutedEvent = Mouse.MouseDownEvent
				}, e.StagingItem);
			}
			if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseUpEvent && !e.StagingItem.Input.Handled)
			{
				MouseButtonEventArgs mouseButtonEventArgs2 = (MouseButtonEventArgs)e.StagingItem.Input;
				e.PushInput(new MouseButtonEventArgs(this, mouseButtonEventArgs2.Timestamp, mouseButtonEventArgs2.ChangedButton, this.GetStylusDevice(e.StagingItem))
				{
					RoutedEvent = Mouse.MouseUpEvent
				}, e.StagingItem);
			}
			if (e.StagingItem.Input.RoutedEvent == Mouse.PreviewMouseMoveEvent && !e.StagingItem.Input.Handled)
			{
				MouseEventArgs mouseEventArgs = (MouseEventArgs)e.StagingItem.Input;
				e.PushInput(new MouseEventArgs(this, mouseEventArgs.Timestamp, this.GetStylusDevice(e.StagingItem))
				{
					RoutedEvent = Mouse.MouseMoveEvent
				}, e.StagingItem);
			}
			if (e.StagingItem.Input.RoutedEvent == Mouse.QueryCursorEvent)
			{
				QueryCursorEventArgs queryCursorEventArgs = (QueryCursorEventArgs)e.StagingItem.Input;
				this.SetCursor(queryCursorEventArgs.Cursor);
			}
			if (e.StagingItem.Input.RoutedEvent == InputManager.InputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (!inputReportEventArgs.Handled && inputReportEventArgs.Report.Type == InputType.Mouse)
				{
					RawMouseInputReport rawMouseInputReport = (RawMouseInputReport)inputReportEventArgs.Report;
					if (this._inputSource != null && rawMouseInputReport.InputSource == this._inputSource.Value)
					{
						RawMouseActions nonRedundantActions = this.GetNonRedundantActions(e);
						if ((nonRedundantActions & RawMouseActions.Activate) == RawMouseActions.Activate)
						{
							this.Synchronize();
						}
						if ((nonRedundantActions & RawMouseActions.VerticalWheelRotate) == RawMouseActions.VerticalWheelRotate)
						{
							e.PushInput(new MouseWheelEventArgs(this, rawMouseInputReport.Timestamp, rawMouseInputReport.Wheel)
							{
								RoutedEvent = Mouse.PreviewMouseWheelEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button1Press) == RawMouseActions.Button1Press)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Left, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseDownEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button1Release) == RawMouseActions.Button1Release)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Left, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseUpEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button2Press) == RawMouseActions.Button2Press)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Right, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseDownEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button2Release) == RawMouseActions.Button2Release)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Right, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseUpEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button3Press) == RawMouseActions.Button3Press)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Middle, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseDownEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button3Release) == RawMouseActions.Button3Release)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.Middle, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseUpEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button4Press) == RawMouseActions.Button4Press)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.XButton1, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseDownEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button4Release) == RawMouseActions.Button4Release)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.XButton1, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseUpEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button5Press) == RawMouseActions.Button5Press)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.XButton2, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseDownEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.Button5Release) == RawMouseActions.Button5Release)
						{
							e.PushInput(new MouseButtonEventArgs(this, rawMouseInputReport.Timestamp, MouseButton.XButton2, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseUpEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.AbsoluteMove) == RawMouseActions.AbsoluteMove)
						{
							e.PushInput(new MouseEventArgs(this, rawMouseInputReport.Timestamp, this.GetStylusDevice(e.StagingItem))
							{
								RoutedEvent = Mouse.PreviewMouseMoveEvent
							}, e.StagingItem);
						}
						if ((nonRedundantActions & RawMouseActions.QueryCursor) == RawMouseActions.QueryCursor)
						{
							inputReportEventArgs.Handled = this.UpdateCursorPrivate();
						}
					}
				}
			}
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x00111120 File Offset: 0x0010F720
		private RawMouseActions GetNonRedundantActions(NotifyInputEventArgs e)
		{
			RawMouseActions result = RawMouseActions.None;
			object data = e.StagingItem.GetData(this._tagNonRedundantActions);
			if (data != null)
			{
				result = (RawMouseActions)data;
			}
			return result;
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0011114C File Offset: 0x0010F74C
		internal static IInputElement GlobalHitTest(bool clientUnits, Point pt, PresentationSource inputSource)
		{
			IInputElement result;
			IInputElement inputElement;
			MouseDevice.GlobalHitTest(clientUnits, pt, inputSource, out result, out inputElement);
			return result;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x00111166 File Offset: 0x0010F766
		internal static IInputElement GlobalHitTest(Point ptClient, PresentationSource inputSource)
		{
			return MouseDevice.GlobalHitTest(true, ptClient, inputSource);
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00111170 File Offset: 0x0010F770
		private static void GlobalHitTest(bool clientUnits, Point pt, PresentationSource inputSource, out IInputElement enabledHit, out IInputElement originalHit)
		{
			IInputElement inputElement;
			originalHit = (inputElement = null);
			enabledHit = inputElement;
			Point pointClient = clientUnits ? pt : PointUtil.RootToClient(pt, inputSource);
			HwndSource hwndSource = inputSource as HwndSource;
			if (hwndSource != null && hwndSource.CompositionTarget != null && !hwndSource.IsHandleNull)
			{
				Point pointScreen = PointUtil.ClientToScreen(pointClient, hwndSource);
				IntPtr intPtr = IntPtr.Zero;
				HwndSource hwndSource2 = null;
				intPtr = UnsafeNativeMethods.WindowFromPoint((int)pointScreen.X, (int)pointScreen.Y);
				if (!SafeNativeMethods.IsWindowEnabled(new HandleRef(null, intPtr)))
				{
					intPtr = IntPtr.Zero;
				}
				if (intPtr != IntPtr.Zero)
				{
					hwndSource2 = HwndSource.CriticalFromHwnd(intPtr);
				}
				if (hwndSource2 != null && hwndSource2.Dispatcher == inputSource.CompositionTarget.Dispatcher)
				{
					Point pt2 = PointUtil.ScreenToClient(pointScreen, hwndSource2);
					MouseDevice.LocalHitTest(true, pt2, hwndSource2, out enabledHit, out originalHit);
				}
			}
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0011123C File Offset: 0x0010F83C
		internal static IInputElement LocalHitTest(bool clientUnits, Point pt, PresentationSource inputSource)
		{
			IInputElement result;
			IInputElement inputElement;
			MouseDevice.LocalHitTest(clientUnits, pt, inputSource, out result, out inputElement);
			return result;
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x00111256 File Offset: 0x0010F856
		internal static IInputElement LocalHitTest(Point ptClient, PresentationSource inputSource)
		{
			return MouseDevice.LocalHitTest(true, ptClient, inputSource);
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x00111260 File Offset: 0x0010F860
		private static void LocalHitTest(bool clientUnits, Point pt, PresentationSource inputSource, out IInputElement enabledHit, out IInputElement originalHit)
		{
			IInputElement inputElement;
			originalHit = (inputElement = null);
			enabledHit = inputElement;
			if (inputSource != null)
			{
				UIElement uielement = inputSource.RootVisual as UIElement;
				if (uielement != null)
				{
					Point pt2 = clientUnits ? PointUtil.ClientToRoot(pt, inputSource) : pt;
					uielement.InputHitTest(pt2, out enabledHit, out originalHit);
				}
			}
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x001112A0 File Offset: 0x0010F8A0
		internal bool IsSameSpot(Point newPosition, StylusDevice stylusDevice)
		{
			int num = (stylusDevice != null) ? stylusDevice.DoubleTapDeltaX : this._doubleClickDeltaX;
			int num2 = (stylusDevice != null) ? stylusDevice.DoubleTapDeltaY : this._doubleClickDeltaY;
			return Math.Abs(newPosition.X - this._lastClick.X) < (double)num && Math.Abs(newPosition.Y - this._lastClick.Y) < (double)num2;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0011130C File Offset: 0x0010F90C
		internal int CalculateClickCount(MouseButton button, int timeStamp, StylusDevice stylusDevice, Point downPt)
		{
			int num = timeStamp - this._lastClickTime;
			int num2 = (stylusDevice != null) ? stylusDevice.DoubleTapDeltaTime : this._doubleClickDeltaTime;
			bool flag = this.IsSameSpot(downPt, stylusDevice);
			bool flag2 = this._lastButton == button;
			if (num < num2 && flag && flag2)
			{
				return this._clickCount + 1;
			}
			return 1;
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x0011135A File Offset: 0x0010F95A
		internal Point PositionRelativeToOver
		{
			get
			{
				return this._positionRelativeToOver;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x00111362 File Offset: 0x0010F962
		internal Point NonRelativePosition
		{
			get
			{
				return this._lastPosition;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x0011136A File Offset: 0x0010F96A
		internal bool IsActive
		{
			get
			{
				return this._inputSource != null && this._inputSource.Value != null;
			}
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x00111384 File Offset: 0x0010F984
		private StylusDevice GetStylusDevice(StagingAreaInputItem stagingItem)
		{
			return stagingItem.GetData(this._tagStylusDevice) as StylusDevice;
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x00111397 File Offset: 0x0010F997
		internal StylusDevice StylusDevice
		{
			get
			{
				return this._stylusDevice;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x0011139F File Offset: 0x0010F99F
		private DeferredElementTreeState MouseOverTreeState
		{
			get
			{
				if (this._mouseOverTreeState == null)
				{
					this._mouseOverTreeState = new DeferredElementTreeState();
				}
				return this._mouseOverTreeState;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002838 RID: 10296 RVA: 0x001113BA File Offset: 0x0010F9BA
		private DeferredElementTreeState MouseCaptureWithinTreeState
		{
			get
			{
				if (this._mouseCaptureWithinTreeState == null)
				{
					this._mouseCaptureWithinTreeState = new DeferredElementTreeState();
				}
				return this._mouseCaptureWithinTreeState;
			}
		}

		// Token: 0x04001C8D RID: 7309
		private SecurityCriticalDataClass<PresentationSource> _inputSource;

		// Token: 0x04001C8E RID: 7310
		private SecurityCriticalData<InputManager> _inputManager;

		// Token: 0x04001C8F RID: 7311
		private IInputElement _mouseOver;

		// Token: 0x04001C90 RID: 7312
		private DeferredElementTreeState _mouseOverTreeState;

		// Token: 0x04001C91 RID: 7313
		private bool _isPhysicallyOver;

		// Token: 0x04001C92 RID: 7314
		private WeakReference _rawMouseOver;

		// Token: 0x04001C93 RID: 7315
		private IInputElement _mouseCapture;

		// Token: 0x04001C94 RID: 7316
		private DeferredElementTreeState _mouseCaptureWithinTreeState;

		// Token: 0x04001C95 RID: 7317
		private SecurityCriticalDataClass<IMouseInputProvider> _providerCapture;

		// Token: 0x04001C96 RID: 7318
		private CaptureMode _captureMode;

		// Token: 0x04001C97 RID: 7319
		private bool _isCaptureMouseInProgress;

		// Token: 0x04001C98 RID: 7320
		private DependencyPropertyChangedEventHandler _overIsEnabledChangedEventHandler;

		// Token: 0x04001C99 RID: 7321
		private DependencyPropertyChangedEventHandler _overIsVisibleChangedEventHandler;

		// Token: 0x04001C9A RID: 7322
		private DependencyPropertyChangedEventHandler _overIsHitTestVisibleChangedEventHandler;

		// Token: 0x04001C9B RID: 7323
		private DispatcherOperationCallback _reevaluateMouseOverDelegate;

		// Token: 0x04001C9C RID: 7324
		private DispatcherOperation _reevaluateMouseOverOperation;

		// Token: 0x04001C9D RID: 7325
		private DependencyPropertyChangedEventHandler _captureIsEnabledChangedEventHandler;

		// Token: 0x04001C9E RID: 7326
		private DependencyPropertyChangedEventHandler _captureIsVisibleChangedEventHandler;

		// Token: 0x04001C9F RID: 7327
		private DependencyPropertyChangedEventHandler _captureIsHitTestVisibleChangedEventHandler;

		// Token: 0x04001CA0 RID: 7328
		private DispatcherOperationCallback _reevaluateCaptureDelegate;

		// Token: 0x04001CA1 RID: 7329
		private DispatcherOperation _reevaluateCaptureOperation;

		// Token: 0x04001CA2 RID: 7330
		private Point _positionRelativeToOver;

		// Token: 0x04001CA3 RID: 7331
		private Point _lastPosition;

		// Token: 0x04001CA4 RID: 7332
		private bool _forceUpdateLastPosition;

		// Token: 0x04001CA5 RID: 7333
		private object _tagNonRedundantActions = new object();

		// Token: 0x04001CA6 RID: 7334
		private object _tagStylusDevice = new object();

		// Token: 0x04001CA7 RID: 7335
		private object _tagRootPoint = new object();

		// Token: 0x04001CA8 RID: 7336
		private Point _lastClick;

		// Token: 0x04001CA9 RID: 7337
		private MouseButton _lastButton;

		// Token: 0x04001CAA RID: 7338
		private int _clickCount;

		// Token: 0x04001CAB RID: 7339
		private int _lastClickTime;

		// Token: 0x04001CAC RID: 7340
		private int _doubleClickDeltaTime;

		// Token: 0x04001CAD RID: 7341
		private int _doubleClickDeltaX;

		// Token: 0x04001CAE RID: 7342
		private int _doubleClickDeltaY;

		// Token: 0x04001CAF RID: 7343
		private Cursor _overrideCursor;

		// Token: 0x04001CB0 RID: 7344
		private StylusDevice _stylusDevice;
	}
}
