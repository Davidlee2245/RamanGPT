using System;
using System.Collections.Generic;
using System.Windows.Input.Tracing;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Input
{
	// Token: 0x020003CB RID: 971
	public abstract class TouchDevice : InputDevice, IManipulator
	{
		// Token: 0x06002839 RID: 10297 RVA: 0x001113D8 File Offset: 0x0010F9D8
		protected TouchDevice(int deviceId)
		{
			this._deviceId = deviceId;
			this._inputManager = InputManager.UnsecureCurrent;
			StylusLogic currentStylusLogic = StylusLogic.CurrentStylusLogic;
			if (currentStylusLogic != null && !(this is StylusTouchDeviceBase))
			{
				currentStylusLogic.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.CustomTouchDeviceUsed;
			}
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x00111421 File Offset: 0x0010FA21
		private void AttachTouchDevice()
		{
			this._inputManager.PostProcessInput += this.PostProcessInput;
			this._inputManager.HitTestInvalidatedAsync += this.OnHitTestInvalidatedAsync;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x00111451 File Offset: 0x0010FA51
		private void DetachTouchDevice()
		{
			this._inputManager.PostProcessInput -= this.PostProcessInput;
			this._inputManager.HitTestInvalidatedAsync -= this.OnHitTestInvalidatedAsync;
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x00111481 File Offset: 0x0010FA81
		public int Id
		{
			get
			{
				return this._deviceId;
			}
		}

		// Token: 0x1400016B RID: 363
		// (add) Token: 0x0600283D RID: 10301 RVA: 0x0011148C File Offset: 0x0010FA8C
		// (remove) Token: 0x0600283E RID: 10302 RVA: 0x001114C4 File Offset: 0x0010FAC4
		public event EventHandler Activated;

		// Token: 0x1400016C RID: 364
		// (add) Token: 0x0600283F RID: 10303 RVA: 0x001114FC File Offset: 0x0010FAFC
		// (remove) Token: 0x06002840 RID: 10304 RVA: 0x00111534 File Offset: 0x0010FB34
		public event EventHandler Deactivated;

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06002841 RID: 10305 RVA: 0x00111569 File Offset: 0x0010FB69
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x00111571 File Offset: 0x0010FB71
		public sealed override IInputElement Target
		{
			get
			{
				return this._directlyOver;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06002843 RID: 10307 RVA: 0x00111579 File Offset: 0x0010FB79
		public sealed override PresentationSource ActiveSource
		{
			get
			{
				return this._activeSource;
			}
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x00111581 File Offset: 0x0010FB81
		protected void SetActiveSource(PresentationSource activeSource)
		{
			this._activeSource = activeSource;
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06002845 RID: 10309 RVA: 0x00111571 File Offset: 0x0010FB71
		public IInputElement DirectlyOver
		{
			get
			{
				return this._directlyOver;
			}
		}

		// Token: 0x06002846 RID: 10310
		public abstract TouchPoint GetTouchPoint(IInputElement relativeTo);

		// Token: 0x06002847 RID: 10311
		public abstract TouchPointCollection GetIntermediateTouchPoints(IInputElement relativeTo);

		// Token: 0x06002848 RID: 10312 RVA: 0x0011158C File Offset: 0x0010FB8C
		private IInputElement CriticalHitTest(Point point, bool isSynchronize)
		{
			IInputElement inputElement = null;
			if (this._activeSource != null)
			{
				switch (this._captureMode)
				{
				case CaptureMode.None:
					if (this._isDown)
					{
						if (isSynchronize)
						{
							inputElement = TouchDevice.GlobalHitTest(point, this._activeSource);
						}
						else
						{
							inputElement = TouchDevice.LocalHitTest(point, this._activeSource);
						}
						TouchDevice.EnsureValid(ref inputElement);
					}
					break;
				case CaptureMode.Element:
					inputElement = this._captured;
					break;
				case CaptureMode.SubTree:
					if (InputElement.GetContainingInputElement(this._captured as DependencyObject) != null)
					{
						inputElement = TouchDevice.GlobalHitTest(point, this._activeSource);
					}
					TouchDevice.EnsureValid(ref inputElement);
					if (inputElement != null)
					{
						IInputElement inputElement2 = inputElement;
						while (inputElement2 != null && inputElement2 != this._captured)
						{
							UIElement uielement = inputElement2 as UIElement;
							if (uielement != null)
							{
								inputElement2 = InputElement.GetContainingInputElement(uielement.GetUIParent(true));
							}
							else
							{
								ContentElement contentElement = inputElement2 as ContentElement;
								if (contentElement != null)
								{
									inputElement2 = InputElement.GetContainingInputElement(contentElement.GetUIParent(true));
								}
								else
								{
									inputElement2 = InputElement.GetContainingInputElement(((UIElement3D)inputElement2).GetUIParent(true));
								}
							}
						}
						if (inputElement2 != this._captured)
						{
							inputElement = this._captured;
						}
					}
					else
					{
						inputElement = this._captured;
					}
					break;
				}
			}
			return inputElement;
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x001116A0 File Offset: 0x0010FCA0
		private static void EnsureValid(ref IInputElement element)
		{
			if (element != null && !InputElement.IsValid(element))
			{
				element = InputElement.GetContainingInputElement(element as DependencyObject);
			}
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x001116BD File Offset: 0x0010FCBD
		private static IInputElement GlobalHitTest(Point pt, PresentationSource inputSource)
		{
			return MouseDevice.GlobalHitTest(false, pt, inputSource);
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x001116C7 File Offset: 0x0010FCC7
		private static IInputElement LocalHitTest(Point pt, PresentationSource inputSource)
		{
			return MouseDevice.LocalHitTest(false, pt, inputSource);
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x001116D1 File Offset: 0x0010FCD1
		public IInputElement Captured
		{
			get
			{
				return this._captured;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x001116D9 File Offset: 0x0010FCD9
		public CaptureMode CaptureMode
		{
			get
			{
				return this._captureMode;
			}
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x001116E1 File Offset: 0x0010FCE1
		public bool Capture(IInputElement element)
		{
			return this.Capture(element, CaptureMode.Element);
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x001116EC File Offset: 0x0010FCEC
		public bool Capture(IInputElement element, CaptureMode captureMode)
		{
			base.VerifyAccess();
			if (element == null || captureMode == CaptureMode.None)
			{
				element = null;
				captureMode = CaptureMode.None;
			}
			UIElement uielement;
			ContentElement contentElement;
			UIElement3D uielement3D;
			TouchDevice.CastInputElement(element, out uielement, out contentElement, out uielement3D);
			if (element != null && uielement == null && contentElement == null && uielement3D == null)
			{
				throw new ArgumentException(SR.Get("Invalid_IInputElement", new object[]
				{
					element.GetType()
				}), "element");
			}
			if (this._captured == element)
			{
				return true;
			}
			if (element == null || (uielement != null && uielement.IsVisible && uielement.IsEnabled) || (contentElement != null && contentElement.IsEnabled) || (uielement3D != null && uielement3D.IsVisible && uielement3D.IsEnabled))
			{
				IInputElement captured = this._captured;
				this._captured = element;
				this._captureMode = captureMode;
				UIElement uielement2;
				ContentElement contentElement2;
				UIElement3D uielement3D2;
				TouchDevice.CastInputElement(captured, out uielement2, out contentElement2, out uielement3D2);
				if (uielement2 != null)
				{
					uielement2.IsEnabledChanged -= this.OnReevaluateCapture;
					uielement2.IsVisibleChanged -= this.OnReevaluateCapture;
					uielement2.IsHitTestVisibleChanged -= this.OnReevaluateCapture;
				}
				else if (contentElement2 != null)
				{
					contentElement2.IsEnabledChanged -= this.OnReevaluateCapture;
				}
				else if (uielement3D2 != null)
				{
					uielement3D2.IsEnabledChanged -= this.OnReevaluateCapture;
					uielement3D2.IsVisibleChanged -= this.OnReevaluateCapture;
					uielement3D2.IsHitTestVisibleChanged -= this.OnReevaluateCapture;
				}
				if (uielement != null)
				{
					uielement.IsEnabledChanged += this.OnReevaluateCapture;
					uielement.IsVisibleChanged += this.OnReevaluateCapture;
					uielement.IsHitTestVisibleChanged += this.OnReevaluateCapture;
				}
				else if (contentElement != null)
				{
					contentElement.IsEnabledChanged += this.OnReevaluateCapture;
				}
				else if (uielement3D != null)
				{
					uielement3D.IsEnabledChanged += this.OnReevaluateCapture;
					uielement3D.IsVisibleChanged += this.OnReevaluateCapture;
					uielement3D.IsHitTestVisibleChanged += this.OnReevaluateCapture;
				}
				this.UpdateReverseInheritedProperty(true, captured, this._captured);
				if (captured != null)
				{
					(captured as DependencyObject).SetValue(UIElement.AreAnyTouchesCapturedPropertyKey, BooleanBoxes.Box(TouchDevice.AreAnyTouchesCapturedOrDirectlyOver(captured, true)));
				}
				if (this._captured != null)
				{
					(this._captured as DependencyObject).SetValue(UIElement.AreAnyTouchesCapturedPropertyKey, BooleanBoxes.TrueBox);
				}
				if (captured != null)
				{
					this.RaiseLostCapture(captured);
				}
				if (this._captured != null)
				{
					this.RaiseGotCapture(this._captured);
				}
				this.OnCapture(element, captureMode);
				this.Synchronize();
				return true;
			}
			return false;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x00111954 File Offset: 0x0010FF54
		private void UpdateReverseInheritedProperty(bool capture, IInputElement oldElement, IInputElement newElement)
		{
			List<DependencyObject> list = null;
			int num = (TouchDevice._activeDevices != null) ? TouchDevice._activeDevices.Count : 0;
			if (num > 0)
			{
				list = new List<DependencyObject>(num);
			}
			for (int i = 0; i < num; i++)
			{
				TouchDevice touchDevice = TouchDevice._activeDevices[i];
				if (touchDevice != this)
				{
					DependencyObject dependencyObject = capture ? (touchDevice._captured as DependencyObject) : (touchDevice._directlyOver as DependencyObject);
					if (dependencyObject != null)
					{
						list.Add(dependencyObject);
					}
				}
			}
			ReverseInheritProperty reverseInheritProperty = capture ? UIElement.TouchesCapturedWithinProperty : UIElement.TouchesOverProperty;
			DeferredElementTreeState deferredElementTreeState = capture ? this._capturedWithinTreeState : this._directlyOverTreeState;
			Action<DependencyObject, bool> originChangedAction = capture ? null : this.RaiseTouchEnterOrLeaveAction;
			reverseInheritProperty.OnOriginValueChanged(oldElement as DependencyObject, newElement as DependencyObject, list, ref deferredElementTreeState, originChangedAction);
			if (capture)
			{
				this._capturedWithinTreeState = deferredElementTreeState;
				return;
			}
			this._directlyOverTreeState = deferredElementTreeState;
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x00111A28 File Offset: 0x00110028
		internal static void ReevaluateCapturedWithin(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			int num = (TouchDevice._activeDevices != null) ? TouchDevice._activeDevices.Count : 0;
			for (int i = 0; i < num; i++)
			{
				TouchDevice._activeDevices[i].ReevaluateCapturedWithinAsync(element, oldParent, isCoreParent);
			}
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x00111A6C File Offset: 0x0011006C
		private void ReevaluateCapturedWithinAsync(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (this._capturedWithinTreeState == null)
				{
					this._capturedWithinTreeState = new DeferredElementTreeState();
				}
				if (isCoreParent)
				{
					this._capturedWithinTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this._capturedWithinTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateCapture == null)
			{
				this._reevaluateCapture = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(delegate(object args)
				{
					this._reevaluateCapture = null;
					this.OnReevaluateCapturedWithinAsync();
					return null;
				}), null);
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x00111AD8 File Offset: 0x001100D8
		private void OnReevaluateCapturedWithinAsync()
		{
			if (this._captured == null)
			{
				return;
			}
			UIElement uielement;
			ContentElement contentElement;
			UIElement3D uielement3D;
			TouchDevice.CastInputElement(this._captured, out uielement, out contentElement, out uielement3D);
			bool flag;
			if (uielement != null)
			{
				flag = (!uielement.IsEnabled || !uielement.IsVisible || !uielement.IsHitTestVisible);
			}
			else if (contentElement != null)
			{
				flag = !contentElement.IsEnabled;
			}
			else
			{
				flag = (uielement3D == null || !uielement3D.IsEnabled || !uielement3D.IsVisible || !uielement3D.IsHitTestVisible);
			}
			if (!flag)
			{
				DependencyObject containingVisual = InputElement.GetContainingVisual(this._captured as DependencyObject);
				flag = !this.ValidateVisualForCapture(containingVisual);
			}
			if (flag)
			{
				this.Capture(null);
			}
			if (this._capturedWithinTreeState != null && !this._capturedWithinTreeState.IsEmpty)
			{
				this.UpdateReverseInheritedProperty(true, this._captured, this._captured);
			}
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x00111BAC File Offset: 0x001101AC
		private bool ValidateVisualForCapture(DependencyObject visual)
		{
			if (visual == null)
			{
				return false;
			}
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(visual);
			return presentationSource != null && presentationSource == this._activeSource;
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x00111BD3 File Offset: 0x001101D3
		private void OnReevaluateCapture(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (!(bool)e.NewValue && this._reevaluateCapture == null)
			{
				this._reevaluateCapture = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(delegate(object args)
				{
					this._reevaluateCapture = null;
					this.Capture(null);
					return null;
				}), null);
			}
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x00111C0A File Offset: 0x0011020A
		private static void CastInputElement(IInputElement element, out UIElement uiElement, out ContentElement contentElement, out UIElement3D uiElement3D)
		{
			uiElement = (element as UIElement);
			contentElement = ((uiElement == null) ? (element as ContentElement) : null);
			uiElement3D = ((uiElement == null && contentElement == null) ? (element as UIElement3D) : null);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x00111C38 File Offset: 0x00110238
		private void RaiseLostCapture(IInputElement oldCapture)
		{
			TouchEventArgs touchEventArgs = this.CreateEventArgs(Touch.LostTouchCaptureEvent);
			touchEventArgs.Source = oldCapture;
			this._inputManager.ProcessInput(touchEventArgs);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x00111C68 File Offset: 0x00110268
		private void RaiseGotCapture(IInputElement captured)
		{
			TouchEventArgs touchEventArgs = this.CreateEventArgs(Touch.GotTouchCaptureEvent);
			touchEventArgs.Source = captured;
			this._inputManager.ProcessInput(touchEventArgs);
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnCapture(IInputElement element, CaptureMode captureMode)
		{
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x00111C95 File Offset: 0x00110295
		protected bool ReportDown()
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, EventTrace.Event.TouchDownReported, this._deviceId);
			this._isDown = true;
			this.UpdateDirectlyOver(false);
			bool result = this.RaiseTouchDown();
			this.OnUpdated();
			Touch.ReportFrame();
			return result;
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x00111CCF File Offset: 0x001102CF
		protected bool ReportMove()
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, EventTrace.Event.TouchMoveReported, this._deviceId);
			this.UpdateDirectlyOver(false);
			bool result = this.RaiseTouchMove();
			this.OnUpdated();
			Touch.ReportFrame();
			return result;
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x00111D04 File Offset: 0x00110304
		protected bool ReportUp()
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, EventTrace.Event.TouchUpReported, this._deviceId);
			if (this._reevaluateOver != null)
			{
				this._reevaluateOver = null;
				this.OnHitTestInvalidatedAsync(this, EventArgs.Empty);
			}
			bool result = this.RaiseTouchUp();
			this._isDown = false;
			this.UpdateDirectlyOver(false);
			this.OnUpdated();
			Touch.ReportFrame();
			return result;
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x00111D64 File Offset: 0x00110364
		protected void Activate()
		{
			if (this._isActive)
			{
				throw new InvalidOperationException(SR.Get("Touch_DeviceAlreadyActivated"));
			}
			this.PromotingToManipulation = false;
			TouchDevice.AddActiveDevice(this);
			this.AttachTouchDevice();
			this.Synchronize();
			if (TouchDevice._activeDevices.Count == 1)
			{
				this._isPrimary = true;
			}
			this._isActive = true;
			if (this.Activated != null)
			{
				this.Activated(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x00111DD8 File Offset: 0x001103D8
		protected void Deactivate()
		{
			if (!this._isActive)
			{
				throw new InvalidOperationException(SR.Get("Touch_DeviceNotActivated"));
			}
			this.Capture(null);
			this.DetachTouchDevice();
			TouchDevice.RemoveActiveDevice(this);
			this._isActive = false;
			this._manipulatingElement = null;
			if (this.Deactivated != null)
			{
				this.Deactivated(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x00111E38 File Offset: 0x00110438
		public void Synchronize()
		{
			if (this._activeSource != null && this._activeSource.CompositionTarget != null && !this._activeSource.CompositionTarget.IsDisposed && this.UpdateDirectlyOver(true))
			{
				this.OnUpdated();
				Touch.ReportFrame();
			}
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x00111E75 File Offset: 0x00110475
		protected virtual void OnManipulationEnded(bool cancel)
		{
			if (this.GetManipulatableElement() != null && this.PromotingToManipulation)
			{
				this.Capture(null);
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnManipulationStarted()
		{
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x00111E8F File Offset: 0x0011048F
		private void OnHitTestInvalidatedAsync(object sender, EventArgs e)
		{
			this.Synchronize();
			if (this._directlyOverTreeState != null && !this._directlyOverTreeState.IsEmpty)
			{
				this.UpdateReverseInheritedProperty(false, this._directlyOver, this._directlyOver);
			}
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x00111EC0 File Offset: 0x001104C0
		private bool UpdateDirectlyOver(bool isSynchronize)
		{
			IInputElement inputElement = null;
			TouchPoint touchPoint = this.GetTouchPoint(null);
			if (touchPoint != null)
			{
				Point position = touchPoint.Position;
				inputElement = this.CriticalHitTest(position, isSynchronize);
			}
			if (inputElement != this._directlyOver)
			{
				this.ChangeDirectlyOver(inputElement);
				return true;
			}
			return false;
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x00111EFD File Offset: 0x001104FD
		private void OnReevaluateDirectlyOver(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateDirectlyOverAsync(null, null, true);
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x00111F08 File Offset: 0x00110508
		internal static void ReevaluateDirectlyOver(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			int num = (TouchDevice._activeDevices != null) ? TouchDevice._activeDevices.Count : 0;
			for (int i = 0; i < num; i++)
			{
				TouchDevice._activeDevices[i].ReevaluateDirectlyOverAsync(element, oldParent, isCoreParent);
			}
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x00111F4C File Offset: 0x0011054C
		private void ReevaluateDirectlyOverAsync(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (this._directlyOverTreeState == null)
				{
					this._directlyOverTreeState = new DeferredElementTreeState();
				}
				if (isCoreParent)
				{
					this._directlyOverTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this._directlyOverTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateOver == null)
			{
				this._reevaluateOver = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(delegate(object args)
				{
					this._reevaluateOver = null;
					this.OnHitTestInvalidatedAsync(this, EventArgs.Empty);
					return null;
				}), null);
			}
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x00111FB8 File Offset: 0x001105B8
		private void ChangeDirectlyOver(IInputElement newDirectlyOver)
		{
			IInputElement directlyOver = this._directlyOver;
			this._directlyOver = newDirectlyOver;
			UIElement uielement;
			ContentElement contentElement;
			UIElement3D uielement3D;
			TouchDevice.CastInputElement(directlyOver, out uielement, out contentElement, out uielement3D);
			UIElement uielement2;
			ContentElement contentElement2;
			UIElement3D uielement3D2;
			TouchDevice.CastInputElement(newDirectlyOver, out uielement2, out contentElement2, out uielement3D2);
			if (uielement != null)
			{
				uielement.IsEnabledChanged -= this.OnReevaluateDirectlyOver;
				uielement.IsVisibleChanged -= this.OnReevaluateDirectlyOver;
				uielement.IsHitTestVisibleChanged -= this.OnReevaluateDirectlyOver;
			}
			else if (contentElement != null)
			{
				contentElement.IsEnabledChanged -= this.OnReevaluateDirectlyOver;
			}
			else if (uielement3D != null)
			{
				uielement3D.IsEnabledChanged -= this.OnReevaluateDirectlyOver;
				uielement3D.IsVisibleChanged -= this.OnReevaluateDirectlyOver;
				uielement3D.IsHitTestVisibleChanged -= this.OnReevaluateDirectlyOver;
			}
			if (uielement2 != null)
			{
				uielement2.IsEnabledChanged += this.OnReevaluateDirectlyOver;
				uielement2.IsVisibleChanged += this.OnReevaluateDirectlyOver;
				uielement2.IsHitTestVisibleChanged += this.OnReevaluateDirectlyOver;
			}
			else if (contentElement2 != null)
			{
				contentElement2.IsEnabledChanged += this.OnReevaluateDirectlyOver;
			}
			else if (uielement3D2 != null)
			{
				uielement3D2.IsEnabledChanged += this.OnReevaluateDirectlyOver;
				uielement3D2.IsVisibleChanged += this.OnReevaluateDirectlyOver;
				uielement3D2.IsHitTestVisibleChanged += this.OnReevaluateDirectlyOver;
			}
			this.UpdateReverseInheritedProperty(false, directlyOver, newDirectlyOver);
			if (directlyOver != null)
			{
				(directlyOver as DependencyObject).SetValue(UIElement.AreAnyTouchesDirectlyOverPropertyKey, BooleanBoxes.Box(TouchDevice.AreAnyTouchesCapturedOrDirectlyOver(directlyOver, false)));
			}
			if (newDirectlyOver != null)
			{
				(newDirectlyOver as DependencyObject).SetValue(UIElement.AreAnyTouchesDirectlyOverPropertyKey, BooleanBoxes.TrueBox);
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x0011214B File Offset: 0x0011074B
		private Action<DependencyObject, bool> RaiseTouchEnterOrLeaveAction
		{
			get
			{
				if (this._raiseTouchEnterOrLeaveAction == null)
				{
					this._raiseTouchEnterOrLeaveAction = new Action<DependencyObject, bool>(this.RaiseTouchEnterOrLeave);
				}
				return this._raiseTouchEnterOrLeaveAction;
			}
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x00112170 File Offset: 0x00110770
		private void RaiseTouchEnterOrLeave(DependencyObject element, bool isLeave)
		{
			TouchEventArgs touchEventArgs = this.CreateEventArgs(isLeave ? Touch.TouchLeaveEvent : Touch.TouchEnterEvent);
			touchEventArgs.Source = element;
			this._inputManager.ProcessInput(touchEventArgs);
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x001121A7 File Offset: 0x001107A7
		private TouchEventArgs CreateEventArgs(RoutedEvent routedEvent)
		{
			return new TouchEventArgs(this, Environment.TickCount)
			{
				RoutedEvent = routedEvent
			};
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x001121BC File Offset: 0x001107BC
		private bool RaiseTouchDown()
		{
			TouchEventArgs input = this.CreateEventArgs(Touch.PreviewTouchDownEvent);
			this._lastDownHandled = false;
			this._inputManager.ProcessInput(input);
			return this._lastDownHandled;
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x001121F0 File Offset: 0x001107F0
		private bool RaiseTouchMove()
		{
			TouchEventArgs input = this.CreateEventArgs(Touch.PreviewTouchMoveEvent);
			this._lastMoveHandled = false;
			this._inputManager.ProcessInput(input);
			return this._lastMoveHandled;
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x00112224 File Offset: 0x00110824
		private bool RaiseTouchUp()
		{
			TouchEventArgs input = this.CreateEventArgs(Touch.PreviewTouchUpEvent);
			this._lastUpHandled = false;
			this._inputManager.ProcessInput(input);
			return this._lastUpHandled;
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x00112258 File Offset: 0x00110858
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			InputEventArgs input = e.StagingItem.Input;
			if (input != null && input.Device == this)
			{
				if (input.Handled)
				{
					RoutedEvent routedEvent = input.RoutedEvent;
					if (routedEvent == Touch.PreviewTouchMoveEvent || routedEvent == Touch.TouchMoveEvent)
					{
						this._lastMoveHandled = true;
						return;
					}
					if (routedEvent == Touch.PreviewTouchDownEvent || routedEvent == Touch.TouchDownEvent)
					{
						this._lastDownHandled = true;
						return;
					}
					if (routedEvent == Touch.PreviewTouchUpEvent || routedEvent == Touch.TouchUpEvent)
					{
						this._lastUpHandled = true;
						return;
					}
				}
				else
				{
					bool flag;
					RoutedEvent routedEvent2 = this.PromotePreviewToMain(input.RoutedEvent, out flag);
					if (routedEvent2 != null)
					{
						TouchEventArgs input2 = this.CreateEventArgs(routedEvent2);
						e.PushInput(input2, e.StagingItem);
						return;
					}
					if (flag)
					{
						UIElement manipulatableElement = this.GetManipulatableElement();
						if (manipulatableElement != null)
						{
							this.PromoteMainToManipulation(manipulatableElement, (TouchEventArgs)input);
						}
					}
				}
			}
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x00112324 File Offset: 0x00110924
		private RoutedEvent PromotePreviewToMain(RoutedEvent routedEvent, out bool forManipulation)
		{
			forManipulation = false;
			if (routedEvent == Touch.PreviewTouchMoveEvent)
			{
				return Touch.TouchMoveEvent;
			}
			if (routedEvent == Touch.PreviewTouchDownEvent)
			{
				return Touch.TouchDownEvent;
			}
			if (routedEvent == Touch.PreviewTouchUpEvent)
			{
				return Touch.TouchUpEvent;
			}
			forManipulation = (routedEvent == Touch.TouchMoveEvent || routedEvent == Touch.TouchDownEvent || routedEvent == Touch.TouchUpEvent || routedEvent == Touch.GotTouchCaptureEvent || routedEvent == Touch.LostTouchCaptureEvent);
			return null;
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x0011238C File Offset: 0x0011098C
		private UIElement GetManipulatableElement()
		{
			UIElement uielement = InputElement.GetContainingUIElement(this._directlyOver as DependencyObject) as UIElement;
			if (uielement != null)
			{
				uielement = Manipulation.FindManipulationParent(uielement);
			}
			return uielement;
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x001123BC File Offset: 0x001109BC
		private void PromoteMainToManipulation(UIElement manipulatableElement, TouchEventArgs touchEventArgs)
		{
			RoutedEvent routedEvent = touchEventArgs.RoutedEvent;
			if (routedEvent == Touch.TouchDownEvent)
			{
				this.Capture(manipulatableElement);
				return;
			}
			if (routedEvent == Touch.TouchUpEvent && this.PromotingToManipulation)
			{
				this.Capture(null);
				return;
			}
			if (routedEvent == Touch.GotTouchCaptureEvent && !this.PromotingToManipulation)
			{
				UIElement uielement = this._captured as UIElement;
				if (uielement != null && uielement.IsManipulationEnabled)
				{
					this._manipulatingElement = new WeakReference(uielement);
					Manipulation.AddManipulator(uielement, this);
					this.PromotingToManipulation = true;
					this.OnManipulationStarted();
					return;
				}
			}
			else if (routedEvent == Touch.LostTouchCaptureEvent && this.PromotingToManipulation && this._manipulatingElement != null)
			{
				UIElement uielement2 = this._manipulatingElement.Target as UIElement;
				this._manipulatingElement = null;
				if (uielement2 != null)
				{
					Manipulation.TryRemoveManipulator(uielement2, this);
					this.PromotingToManipulation = false;
				}
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x00112484 File Offset: 0x00110A84
		// (set) Token: 0x06002873 RID: 10355 RVA: 0x0011248C File Offset: 0x00110A8C
		internal bool PromotingToManipulation { get; private set; }

		// Token: 0x06002874 RID: 10356 RVA: 0x00112495 File Offset: 0x00110A95
		private static void AddActiveDevice(TouchDevice device)
		{
			if (TouchDevice._activeDevices == null)
			{
				TouchDevice._activeDevices = new List<TouchDevice>(2);
			}
			TouchDevice._activeDevices.Add(device);
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x001124B4 File Offset: 0x00110AB4
		private static void RemoveActiveDevice(TouchDevice device)
		{
			if (TouchDevice._activeDevices != null)
			{
				TouchDevice._activeDevices.Remove(device);
			}
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x001124CC File Offset: 0x00110ACC
		internal static TouchPointCollection GetTouchPoints(IInputElement relativeTo)
		{
			TouchPointCollection touchPointCollection = new TouchPointCollection();
			if (TouchDevice._activeDevices != null)
			{
				int count = TouchDevice._activeDevices.Count;
				for (int i = 0; i < count; i++)
				{
					TouchDevice touchDevice = TouchDevice._activeDevices[i];
					touchPointCollection.Add(touchDevice.GetTouchPoint(relativeTo));
				}
			}
			return touchPointCollection;
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x00112518 File Offset: 0x00110B18
		internal static TouchPoint GetPrimaryTouchPoint(IInputElement relativeTo)
		{
			if (TouchDevice._activeDevices != null && TouchDevice._activeDevices.Count > 0)
			{
				TouchDevice touchDevice = TouchDevice._activeDevices[0];
				if (touchDevice._isPrimary)
				{
					return touchDevice.GetTouchPoint(relativeTo);
				}
			}
			return null;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x00112558 File Offset: 0x00110B58
		internal static void ReleaseAllCaptures(IInputElement element)
		{
			if (TouchDevice._activeDevices != null)
			{
				int count = TouchDevice._activeDevices.Count;
				for (int i = 0; i < count; i++)
				{
					TouchDevice touchDevice = TouchDevice._activeDevices[i];
					if (touchDevice.Captured == element)
					{
						touchDevice.Capture(null);
					}
				}
			}
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x001125A0 File Offset: 0x00110BA0
		internal static IEnumerable<TouchDevice> GetCapturedTouches(IInputElement element, bool includeWithin)
		{
			return TouchDevice.GetCapturedOrOverTouches(element, includeWithin, true);
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x001125AA File Offset: 0x00110BAA
		internal static IEnumerable<TouchDevice> GetTouchesOver(IInputElement element, bool includeWithin)
		{
			return TouchDevice.GetCapturedOrOverTouches(element, includeWithin, false);
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x001125B4 File Offset: 0x00110BB4
		private static bool IsWithin(IInputElement parent, IInputElement child)
		{
			DependencyObject dependencyObject = child as DependencyObject;
			while (dependencyObject != null && dependencyObject != parent)
			{
				if (dependencyObject is Visual || dependencyObject is Visual3D)
				{
					dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				}
				else
				{
					dependencyObject = ((ContentElement)dependencyObject).Parent;
				}
			}
			return dependencyObject == parent;
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x001125FC File Offset: 0x00110BFC
		private static IEnumerable<TouchDevice> GetCapturedOrOverTouches(IInputElement element, bool includeWithin, bool isCapture)
		{
			List<TouchDevice> list = new List<TouchDevice>();
			if (TouchDevice._activeDevices != null)
			{
				int count = TouchDevice._activeDevices.Count;
				for (int i = 0; i < count; i++)
				{
					TouchDevice touchDevice = TouchDevice._activeDevices[i];
					IInputElement inputElement = isCapture ? touchDevice.Captured : touchDevice.DirectlyOver;
					if (inputElement != null && (inputElement == element || (includeWithin && TouchDevice.IsWithin(element, inputElement))))
					{
						list.Add(touchDevice);
					}
				}
			}
			return list;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x0011266C File Offset: 0x00110C6C
		private static bool AreAnyTouchesCapturedOrDirectlyOver(IInputElement element, bool isCapture)
		{
			if (TouchDevice._activeDevices != null)
			{
				int count = TouchDevice._activeDevices.Count;
				for (int i = 0; i < count; i++)
				{
					TouchDevice touchDevice = TouchDevice._activeDevices[i];
					IInputElement inputElement = isCapture ? touchDevice.Captured : touchDevice.DirectlyOver;
					if (inputElement != null && inputElement == element)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x001126BF File Offset: 0x00110CBF
		int IManipulator.Id
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x001126C7 File Offset: 0x00110CC7
		Point IManipulator.GetPosition(IInputElement relativeTo)
		{
			return this.GetTouchPoint(relativeTo).Position;
		}

		// Token: 0x1400016D RID: 365
		// (add) Token: 0x06002880 RID: 10368 RVA: 0x001126D8 File Offset: 0x00110CD8
		// (remove) Token: 0x06002881 RID: 10369 RVA: 0x00112710 File Offset: 0x00110D10
		public event EventHandler Updated;

		// Token: 0x06002882 RID: 10370 RVA: 0x00112745 File Offset: 0x00110D45
		private void OnUpdated()
		{
			if (this.Updated != null)
			{
				this.Updated(this, EventArgs.Empty);
			}
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x00112760 File Offset: 0x00110D60
		void IManipulator.ManipulationEnded(bool cancel)
		{
			this.OnManipulationEnded(cancel);
		}

		// Token: 0x04001CB5 RID: 7349
		private int _deviceId;

		// Token: 0x04001CB6 RID: 7350
		private IInputElement _directlyOver;

		// Token: 0x04001CB7 RID: 7351
		private IInputElement _captured;

		// Token: 0x04001CB8 RID: 7352
		private CaptureMode _captureMode;

		// Token: 0x04001CB9 RID: 7353
		private bool _isDown;

		// Token: 0x04001CBA RID: 7354
		private DispatcherOperation _reevaluateCapture;

		// Token: 0x04001CBB RID: 7355
		private DispatcherOperation _reevaluateOver;

		// Token: 0x04001CBC RID: 7356
		private DeferredElementTreeState _directlyOverTreeState;

		// Token: 0x04001CBD RID: 7357
		private DeferredElementTreeState _capturedWithinTreeState;

		// Token: 0x04001CBE RID: 7358
		private bool _isPrimary;

		// Token: 0x04001CBF RID: 7359
		private bool _isActive;

		// Token: 0x04001CC0 RID: 7360
		private Action<DependencyObject, bool> _raiseTouchEnterOrLeaveAction;

		// Token: 0x04001CC1 RID: 7361
		private bool _lastDownHandled;

		// Token: 0x04001CC2 RID: 7362
		private bool _lastUpHandled;

		// Token: 0x04001CC3 RID: 7363
		private bool _lastMoveHandled;

		// Token: 0x04001CC4 RID: 7364
		private PresentationSource _activeSource;

		// Token: 0x04001CC5 RID: 7365
		private InputManager _inputManager;

		// Token: 0x04001CC6 RID: 7366
		private WeakReference _manipulatingElement;

		// Token: 0x04001CC7 RID: 7367
		[ThreadStatic]
		private static List<TouchDevice> _activeDevices;
	}
}
