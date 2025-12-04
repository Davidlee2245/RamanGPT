using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Input.Tracing;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x02000512 RID: 1298
	internal class PointerLogic : StylusLogic
	{
		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x0013981B File Offset: 0x00137E1B
		// (set) Token: 0x0600349E RID: 13470 RVA: 0x00139823 File Offset: 0x00137E23
		internal Dictionary<PresentationSource, PointerStylusPlugInManager> PlugInManagers { get; private set; } = new Dictionary<PresentationSource, PointerStylusPlugInManager>();

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x0600349F RID: 13471 RVA: 0x0013982C File Offset: 0x00137E2C
		internal bool InDragDrop
		{
			get
			{
				return this._inDragDrop;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x00139834 File Offset: 0x00137E34
		// (set) Token: 0x060034A1 RID: 13473 RVA: 0x0013983B File Offset: 0x00137E3B
		internal static bool IsEnabled { get; private set; } = true;

		// Token: 0x060034A2 RID: 13474 RVA: 0x00139844 File Offset: 0x00137E44
		internal PointerLogic(InputManager inputManager)
		{
			base.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.PointerStackEnabled;
			this._inputManager = new SecurityCriticalData<InputManager>(inputManager);
			this._inputManager.Value.PreProcessInput += this.PreProcessInput;
			this._inputManager.Value.PreNotifyInput += this.PreNotifyInput;
			this._inputManager.Value.PostProcessInput += this.PostProcessInput;
			this._overIsEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsEnabledChanged);
			this._overIsVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsVisibleChanged);
			this._overIsHitTestVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnOverIsHitTestVisibleChanged);
			this._reevaluateStylusOverDelegate = new DispatcherOperationCallback(this.ReevaluateStylusOverAsync);
			this._reevaluateStylusOverOperation = null;
			this._captureIsEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsEnabledChanged);
			this._captureIsVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsVisibleChanged);
			this._captureIsHitTestVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnCaptureIsHitTestVisibleChanged);
			this._reevaluateCaptureDelegate = new DispatcherOperationCallback(this.ReevaluateCaptureAsync);
			this._reevaluateCaptureOperation = null;
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x001399B8 File Offset: 0x00137FB8
		private void PreNotifyInput(object sender, NotifyInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == InputManager.PreviewInputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (!inputReportEventArgs.Handled && inputReportEventArgs.Report.Type == InputType.Stylus)
				{
					RawStylusInputReport rawStylusInputReport = (RawStylusInputReport)inputReportEventArgs.Report;
					PointerStylusDevice pointerStylusDevice = rawStylusInputReport.StylusDevice.As<PointerStylusDevice>();
					if (!this._inDragDrop && pointerStylusDevice.CurrentPointerProvider.IsWindowEnabled)
					{
						Point position = pointerStylusDevice.GetPosition(null);
						IInputElement newOver = pointerStylusDevice.FindTarget(pointerStylusDevice.CriticalActiveSource, position);
						this.SelectStylusDevice(pointerStylusDevice, newOver, true);
					}
					else
					{
						this.SelectStylusDevice(pointerStylusDevice, null, false);
					}
					this._inputManager.Value.MostRecentInputDevice = pointerStylusDevice.StylusDevice;
					PointerStylusPlugInManager managerForSource = this.GetManagerForSource(pointerStylusDevice.ActiveSource);
					if (managerForSource != null)
					{
						managerForSource.VerifyStylusPlugInCollectionTarget(rawStylusInputReport);
					}
				}
			}
			this.UpdateTapCount(e);
		}

		// Token: 0x060034A4 RID: 13476 RVA: 0x00139A9C File Offset: 0x0013809C
		private void PreProcessMouseInput(PreProcessInputEventArgs e, InputReportEventArgs input)
		{
			RawMouseInputReport rawMouseInputReport = (RawMouseInputReport)input.Report;
			bool flag = StylusLogic.IsPromotedMouseEvent(rawMouseInputReport);
			StylusDevice stylusDevice = input.Device as StylusDevice;
			PointerStylusDevice pointerStylusDevice;
			if (stylusDevice == null)
			{
				pointerStylusDevice = null;
			}
			else
			{
				StylusDeviceBase stylusDeviceImpl = stylusDevice.StylusDeviceImpl;
				pointerStylusDevice = ((stylusDeviceImpl != null) ? stylusDeviceImpl.As<PointerStylusDevice>() : null);
			}
			PointerStylusDevice pointerStylusDevice2 = pointerStylusDevice;
			if (flag)
			{
				StylusDeviceBase currentStylusDevice = this.CurrentStylusDevice;
				bool? flag2;
				if (currentStylusDevice == null)
				{
					flag2 = null;
				}
				else
				{
					PointerStylusDevice pointerStylusDevice3 = currentStylusDevice.As<PointerStylusDevice>();
					if (pointerStylusDevice3 == null)
					{
						flag2 = null;
					}
					else
					{
						PointerTouchDevice touchDevice = pointerStylusDevice3.TouchDevice;
						flag2 = ((touchDevice != null) ? new bool?(touchDevice.PromotingToOther) : null);
					}
				}
				bool? flag3 = flag2;
				if (!flag3.GetValueOrDefault())
				{
					StylusDeviceBase currentStylusDevice2 = this.CurrentStylusDevice;
					bool? flag4;
					if (currentStylusDevice2 == null)
					{
						flag4 = null;
					}
					else
					{
						PointerStylusDevice pointerStylusDevice4 = currentStylusDevice2.As<PointerStylusDevice>();
						if (pointerStylusDevice4 == null)
						{
							flag4 = null;
						}
						else
						{
							PointerTouchDevice touchDevice2 = pointerStylusDevice4.TouchDevice;
							flag4 = ((touchDevice2 != null) ? new bool?(touchDevice2.PromotingToManipulation) : null);
						}
					}
					flag3 = flag4;
					if (flag3.GetValueOrDefault())
					{
						input.Handled = true;
						e.Cancel();
						return;
					}
				}
			}
			if (!flag && pointerStylusDevice2 == null)
			{
				RawMouseActions actions = rawMouseInputReport.Actions;
				if (actions != RawMouseActions.AbsoluteMove)
				{
					if (actions != RawMouseActions.CancelCapture)
					{
						return;
					}
					StylusDeviceBase currentStylusDevice3 = this.CurrentStylusDevice;
					if (currentStylusDevice3 != null && currentStylusDevice3.InRange)
					{
						RawMouseInputReport report = new RawMouseInputReport(rawMouseInputReport.Mode, rawMouseInputReport.Timestamp, rawMouseInputReport.InputSource, rawMouseInputReport.Actions, 0, 0, 0, IntPtr.Zero);
						InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(this.CurrentStylusDevice.StylusDevice, report);
						inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
						this._inputManager.Value.ProcessInput(inputReportEventArgs);
						e.Cancel();
					}
				}
				else
				{
					StylusDeviceBase currentStylusDevice4 = this.CurrentStylusDevice;
					if (currentStylusDevice4 != null && currentStylusDevice4.InRange)
					{
						e.Cancel();
						input.Handled = true;
						return;
					}
				}
			}
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x00139C54 File Offset: 0x00138254
		private void PreProcessInput(object sender, PreProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == InputManager.PreviewInputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (inputReportEventArgs != null && !inputReportEventArgs.Handled)
				{
					if (this._inDragDrop != this._inputManager.Value.InDragDrop)
					{
						this._inDragDrop = this._inputManager.Value.InDragDrop;
					}
					if (inputReportEventArgs.Report.Type == InputType.Mouse)
					{
						this.PreProcessMouseInput(e, inputReportEventArgs);
						return;
					}
					if (inputReportEventArgs.Report.Type == InputType.Stylus)
					{
						RawStylusInputReport rawStylusInputReport = (RawStylusInputReport)inputReportEventArgs.Report;
						SystemGesture? systemGesture = rawStylusInputReport.StylusDevice.TabletDevice.TabletDeviceImpl.GenerateStaticGesture(rawStylusInputReport);
						if (systemGesture != null)
						{
							this.GenerateGesture(rawStylusInputReport, systemGesture.Value);
						}
					}
				}
			}
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x00139D2C File Offset: 0x0013832C
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == Mouse.LostMouseCaptureEvent || e.StagingItem.Input.RoutedEvent == Mouse.GotMouseCaptureEvent)
			{
				foreach (object obj in ((IEnumerable)this.TabletDevices))
				{
					foreach (StylusDevice stylusDevice in ((TabletDevice)obj).StylusDevices)
					{
						stylusDevice.Capture(Mouse.Captured, Mouse.CapturedMode);
					}
				}
			}
			if (e.StagingItem.Input.RoutedEvent == InputManager.InputReportEvent)
			{
				InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
				if (!inputReportEventArgs.Handled && inputReportEventArgs.Report.Type == InputType.Stylus)
				{
					RawStylusInputReport rawStylusInputReport = (RawStylusInputReport)inputReportEventArgs.Report;
					PointerStylusDevice pointerStylusDevice = rawStylusInputReport.StylusDevice.As<PointerStylusDevice>();
					if (!this._inDragDrop)
					{
						if (pointerStylusDevice.CurrentPointerProvider.IsWindowEnabled)
						{
							this.PromoteRawToPreview(rawStylusInputReport, e);
						}
						else if ((rawStylusInputReport.Actions & RawStylusActions.Up) != RawStylusActions.None && pointerStylusDevice != null)
						{
							PointerTouchDevice touchDevice = pointerStylusDevice.TouchDevice;
							if (touchDevice.IsActive)
							{
								touchDevice.OnDeactivate();
							}
						}
					}
					else if ((pointerStylusDevice == null || !pointerStylusDevice.IsPrimary) && (rawStylusInputReport.Actions & RawStylusActions.Up) != RawStylusActions.None)
					{
						PointerTouchDevice touchDevice2 = pointerStylusDevice.TouchDevice;
						if (touchDevice2.IsActive)
						{
							touchDevice2.OnDeactivate();
						}
					}
				}
			}
			PointerStylusPlugInManager.InvokePlugInsForMouse(e);
			this.PromotePreviewToMain(e);
			this.PromoteMainToOther(e);
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x00139EE0 File Offset: 0x001384E0
		internal override StylusDeviceBase CurrentStylusDevice
		{
			get
			{
				return this._currentStylusDevice;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060034A8 RID: 13480 RVA: 0x00139EE8 File Offset: 0x001384E8
		internal override TabletDeviceCollection TabletDevices
		{
			get
			{
				if (!this._initialDeviceRefreshDone)
				{
					this._pointerDevices.Refresh();
					this._initialDeviceRefreshDone = true;
					StylusTraceLogger.LogStartup();
					base.ShutdownListener = new StylusLogic.StylusLogicShutDownListener(this, ShutDownEvents.DispatcherShutdown);
				}
				return this._pointerDevices;
			}
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x00139F1C File Offset: 0x0013851C
		internal override Point DeviceUnitsFromMeasureUnits(Point measurePoint)
		{
			PointerStylusDevice currentStylusDevice = this._currentStylusDevice;
			Matrix? matrix;
			if (currentStylusDevice == null)
			{
				matrix = null;
			}
			else
			{
				PresentationSource activeSource = currentStylusDevice.ActiveSource;
				if (activeSource == null)
				{
					matrix = null;
				}
				else
				{
					CompositionTarget compositionTarget = activeSource.CompositionTarget;
					matrix = ((compositionTarget != null) ? new Matrix?(compositionTarget.TransformToDevice) : null);
				}
			}
			Point point = measurePoint * (matrix ?? Matrix.Identity);
			return new Point(Math.Round(point.X), Math.Round(point.Y));
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x00139FAC File Offset: 0x001385AC
		internal override Point MeasureUnitsFromDeviceUnits(Point devicePoint)
		{
			PointerStylusDevice currentStylusDevice = this._currentStylusDevice;
			Matrix? matrix;
			if (currentStylusDevice == null)
			{
				matrix = null;
			}
			else
			{
				PresentationSource activeSource = currentStylusDevice.ActiveSource;
				if (activeSource == null)
				{
					matrix = null;
				}
				else
				{
					CompositionTarget compositionTarget = activeSource.CompositionTarget;
					matrix = ((compositionTarget != null) ? new Matrix?(compositionTarget.TransformFromDevice) : null);
				}
			}
			Point point = devicePoint * (matrix ?? Matrix.Identity);
			return new Point(Math.Round(point.X), Math.Round(point.Y));
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x0013A03C File Offset: 0x0013863C
		internal override void UpdateStylusCapture(StylusDeviceBase stylusDevice, IInputElement oldStylusDeviceCapture, IInputElement newStylusDeviceCapture, int timestamp)
		{
			if (newStylusDeviceCapture != this._stylusCapture)
			{
				IInputElement stylusCapture = this._stylusCapture;
				this._stylusCapture = newStylusDeviceCapture;
				if (stylusCapture != null)
				{
					DependencyObject dependencyObject = stylusCapture as DependencyObject;
					if (InputElement.IsUIElement(dependencyObject))
					{
						UIElement uielement = dependencyObject as UIElement;
						uielement.IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
						uielement.IsVisibleChanged -= this._captureIsVisibleChangedEventHandler;
						uielement.IsHitTestVisibleChanged -= this._captureIsHitTestVisibleChangedEventHandler;
					}
					else if (InputElement.IsContentElement(dependencyObject))
					{
						((ContentElement)dependencyObject).IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
					}
					else
					{
						UIElement3D uielement3D = dependencyObject as UIElement3D;
						uielement3D.IsEnabledChanged -= this._captureIsEnabledChangedEventHandler;
						uielement3D.IsVisibleChanged -= this._captureIsVisibleChangedEventHandler;
						uielement3D.IsHitTestVisibleChanged -= this._captureIsHitTestVisibleChangedEventHandler;
					}
				}
				if (this._stylusCapture != null)
				{
					DependencyObject dependencyObject = this._stylusCapture as DependencyObject;
					if (InputElement.IsUIElement(dependencyObject))
					{
						UIElement uielement2 = dependencyObject as UIElement;
						uielement2.IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
						uielement2.IsVisibleChanged += this._captureIsVisibleChangedEventHandler;
						uielement2.IsHitTestVisibleChanged += this._captureIsHitTestVisibleChangedEventHandler;
					}
					else if (InputElement.IsContentElement(dependencyObject))
					{
						((ContentElement)dependencyObject).IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
					}
					else
					{
						UIElement3D uielement3D2 = dependencyObject as UIElement3D;
						uielement3D2.IsEnabledChanged += this._captureIsEnabledChangedEventHandler;
						uielement3D2.IsVisibleChanged += this._captureIsVisibleChangedEventHandler;
						uielement3D2.IsHitTestVisibleChanged += this._captureIsHitTestVisibleChangedEventHandler;
					}
				}
				UIElement.StylusCaptureWithinProperty.OnOriginValueChanged(stylusCapture as DependencyObject, this._stylusCapture as DependencyObject, ref this._stylusCaptureWithinTreeState);
				if (stylusCapture != null)
				{
					DependencyObject dependencyObject = stylusCapture as DependencyObject;
					dependencyObject.SetValue(UIElement.IsStylusCapturedPropertyKey, false);
				}
				if (this._stylusCapture != null)
				{
					DependencyObject dependencyObject = this._stylusCapture as DependencyObject;
					dependencyObject.SetValue(UIElement.IsStylusCapturedPropertyKey, true);
				}
			}
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x0013A1CC File Offset: 0x001387CC
		internal override void UpdateOverProperty(StylusDeviceBase stylusDevice, IInputElement newOver)
		{
			if (stylusDevice == this._currentStylusDevice && newOver != this._stylusOver)
			{
				IInputElement stylusOver = this._stylusOver;
				this._stylusOver = newOver;
				if (stylusOver != null)
				{
					DependencyObject dependencyObject = stylusOver as DependencyObject;
					if (InputElement.IsUIElement(dependencyObject))
					{
						UIElement uielement = dependencyObject as UIElement;
						uielement.IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
						uielement.IsVisibleChanged -= this._overIsVisibleChangedEventHandler;
						uielement.IsHitTestVisibleChanged -= this._overIsHitTestVisibleChangedEventHandler;
					}
					else if (InputElement.IsContentElement(dependencyObject))
					{
						((ContentElement)dependencyObject).IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
					}
					else
					{
						UIElement3D uielement3D = dependencyObject as UIElement3D;
						uielement3D.IsEnabledChanged -= this._overIsEnabledChangedEventHandler;
						uielement3D.IsVisibleChanged -= this._overIsVisibleChangedEventHandler;
						uielement3D.IsHitTestVisibleChanged -= this._overIsHitTestVisibleChangedEventHandler;
					}
				}
				if (this._stylusOver != null)
				{
					DependencyObject dependencyObject = this._stylusOver as DependencyObject;
					if (InputElement.IsUIElement(dependencyObject))
					{
						UIElement uielement2 = dependencyObject as UIElement;
						uielement2.IsEnabledChanged += this._overIsEnabledChangedEventHandler;
						uielement2.IsVisibleChanged += this._overIsVisibleChangedEventHandler;
						uielement2.IsHitTestVisibleChanged += this._overIsHitTestVisibleChangedEventHandler;
					}
					else if (InputElement.IsContentElement(dependencyObject))
					{
						((ContentElement)dependencyObject).IsEnabledChanged += this._overIsEnabledChangedEventHandler;
					}
					else
					{
						UIElement3D uielement3D2 = dependencyObject as UIElement3D;
						uielement3D2.IsEnabledChanged += this._overIsEnabledChangedEventHandler;
						uielement3D2.IsVisibleChanged += this._overIsVisibleChangedEventHandler;
						uielement3D2.IsHitTestVisibleChanged += this._overIsHitTestVisibleChangedEventHandler;
					}
				}
				UIElement.StylusOverProperty.OnOriginValueChanged(stylusOver as DependencyObject, this._stylusOver as DependencyObject, ref this._stylusOverTreeState);
				if (stylusOver != null)
				{
					DependencyObject dependencyObject = stylusOver as DependencyObject;
					dependencyObject.SetValue(UIElement.IsStylusDirectlyOverPropertyKey, false);
				}
				if (this._stylusOver != null)
				{
					DependencyObject dependencyObject = this._stylusOver as DependencyObject;
					dependencyObject.SetValue(UIElement.IsStylusDirectlyOverPropertyKey, true);
				}
			}
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x0013A367 File Offset: 0x00138967
		private void OnOverIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateStylusOver(null, null, true);
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x0013A367 File Offset: 0x00138967
		private void OnOverIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateStylusOver(null, null, true);
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x0013A367 File Offset: 0x00138967
		private void OnOverIsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateStylusOver(null, null, true);
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x0013A372 File Offset: 0x00138972
		private void OnCaptureIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x0013A372 File Offset: 0x00138972
		private void OnCaptureIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x0013A372 File Offset: 0x00138972
		private void OnCaptureIsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.ReevaluateCapture(null, null, true);
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x0013A380 File Offset: 0x00138980
		internal override void ReevaluateCapture(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (isCoreParent)
				{
					this._stylusCaptureWithinTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this._stylusCaptureWithinTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateCaptureOperation == null)
			{
				this._reevaluateCaptureOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._reevaluateCaptureDelegate, null);
			}
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x0013A3D0 File Offset: 0x001389D0
		private object ReevaluateCaptureAsync(object arg)
		{
			this._reevaluateCaptureOperation = null;
			if (this._stylusCapture == null)
			{
				return null;
			}
			DependencyObject o = this._stylusCapture as DependencyObject;
			bool flag;
			if (InputElement.IsUIElement(o))
			{
				flag = !base.ValidateUIElementForCapture((UIElement)this._stylusCapture);
			}
			else if (InputElement.IsContentElement(o))
			{
				flag = !base.ValidateContentElementForCapture((ContentElement)this._stylusCapture);
			}
			else
			{
				flag = !base.ValidateUIElement3DForCapture((UIElement3D)this._stylusCapture);
			}
			if (!flag)
			{
				DependencyObject containingVisual = InputElement.GetContainingVisual(o);
				flag = !base.ValidateVisualForCapture(containingVisual, this.CurrentStylusDevice);
			}
			if (flag)
			{
				Stylus.Capture(null);
			}
			if (this._stylusCaptureWithinTreeState != null && !this._stylusCaptureWithinTreeState.IsEmpty)
			{
				UIElement.StylusCaptureWithinProperty.OnOriginValueChanged(this._stylusCapture as DependencyObject, this._stylusCapture as DependencyObject, ref this._stylusCaptureWithinTreeState);
			}
			return null;
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x0013A4B0 File Offset: 0x00138AB0
		internal override void ReevaluateStylusOver(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			if (element != null)
			{
				if (isCoreParent)
				{
					this._stylusOverTreeState.SetCoreParent(element, oldParent);
				}
				else
				{
					this._stylusOverTreeState.SetLogicalParent(element, oldParent);
				}
			}
			if (this._reevaluateStylusOverOperation == null)
			{
				this._reevaluateStylusOverOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._reevaluateStylusOverDelegate, null);
			}
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x0013A500 File Offset: 0x00138B00
		private object ReevaluateStylusOverAsync(object arg)
		{
			this._reevaluateStylusOverOperation = null;
			if (this._stylusOverTreeState != null && !this._stylusOverTreeState.IsEmpty)
			{
				UIElement.StylusOverProperty.OnOriginValueChanged(this._stylusOver as DependencyObject, this._stylusOver as DependencyObject, ref this._stylusOverTreeState);
			}
			return null;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x0013A550 File Offset: 0x00138B50
		protected override void OnTabletRemoved(uint wisptisIndex)
		{
			PointerLogic.IsEnabled = false;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x0013A558 File Offset: 0x00138B58
		internal override void HandleMessage(WindowMessage msg, IntPtr wParam, IntPtr lParam)
		{
			if (msg <= WindowMessage.WM_DISPLAYCHANGE)
			{
				if (msg == WindowMessage.WM_WININICHANGE)
				{
					base.ReadSystemConfig();
					this._pointerDevices.Refresh();
					return;
				}
				if (msg != WindowMessage.WM_DISPLAYCHANGE)
				{
					return;
				}
				this._pointerDevices.Refresh();
				return;
			}
			else
			{
				if (msg == WindowMessage.WM_DEVICECHANGE)
				{
					this._pointerDevices.Refresh();
					return;
				}
				if (msg == WindowMessage.WM_TABLET_ADDED)
				{
					this._pointerDevices.Refresh();
					return;
				}
				if (msg != WindowMessage.WM_TABLET_DELETED)
				{
					return;
				}
				this._pointerDevices.Refresh();
				return;
			}
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x0013A5D0 File Offset: 0x00138BD0
		private bool IsTouchPromotionEvent(StylusEventArgs stylusEventArgs)
		{
			if (stylusEventArgs != null)
			{
				RoutedEvent routedEvent = stylusEventArgs.RoutedEvent;
				if (stylusEventArgs != null)
				{
					StylusDevice stylusDevice = stylusEventArgs.StylusDevice;
					TabletDeviceType? tabletDeviceType;
					if (stylusDevice == null)
					{
						tabletDeviceType = null;
					}
					else
					{
						TabletDevice tabletDevice = stylusDevice.TabletDevice;
						tabletDeviceType = ((tabletDevice != null) ? new TabletDeviceType?(tabletDevice.Type) : null);
					}
					TabletDeviceType? tabletDeviceType2 = tabletDeviceType;
					TabletDeviceType tabletDeviceType3 = TabletDeviceType.Touch;
					if (tabletDeviceType2.GetValueOrDefault() == tabletDeviceType3 & tabletDeviceType2 != null)
					{
						return routedEvent == Stylus.StylusMoveEvent || routedEvent == Stylus.StylusDownEvent || routedEvent == Stylus.StylusUpEvent;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x0013A654 File Offset: 0x00138C54
		private void PromoteRawToPreview(RawStylusInputReport report, ProcessInputEventArgs e)
		{
			RoutedEvent previewEventFromRawStylusActions = StylusLogic.GetPreviewEventFromRawStylusActions(report.Actions);
			if (previewEventFromRawStylusActions != null && report.StylusDevice != null)
			{
				StylusEventArgs stylusEventArgs;
				if (previewEventFromRawStylusActions != Stylus.PreviewStylusSystemGestureEvent)
				{
					if (previewEventFromRawStylusActions == Stylus.PreviewStylusDownEvent)
					{
						stylusEventArgs = new StylusDownEventArgs(report.StylusDevice, report.Timestamp);
					}
					else
					{
						stylusEventArgs = new StylusEventArgs(report.StylusDevice, report.Timestamp);
					}
				}
				else
				{
					RawStylusSystemGestureInputReport rawStylusSystemGestureInputReport = (RawStylusSystemGestureInputReport)report;
					stylusEventArgs = new StylusSystemGestureEventArgs(report.StylusDevice, report.Timestamp, rawStylusSystemGestureInputReport.SystemGesture, rawStylusSystemGestureInputReport.GestureX, rawStylusSystemGestureInputReport.GestureY, rawStylusSystemGestureInputReport.ButtonState);
				}
				stylusEventArgs.InputReport = report;
				stylusEventArgs.RoutedEvent = previewEventFromRawStylusActions;
				e.PushInput(stylusEventArgs, e.StagingItem);
			}
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x0013A704 File Offset: 0x00138D04
		private void PromotePreviewToMain(ProcessInputEventArgs e)
		{
			if (!e.StagingItem.Input.Handled)
			{
				RoutedEvent mainEventFromPreviewEvent = StylusLogic.GetMainEventFromPreviewEvent(e.StagingItem.Input.RoutedEvent);
				if (mainEventFromPreviewEvent != null)
				{
					StylusEventArgs stylusEventArgs = (StylusEventArgs)e.StagingItem.Input;
					StylusDevice stylusDevice = stylusEventArgs.InputReport.StylusDevice;
					StylusEventArgs stylusEventArgs2;
					if (mainEventFromPreviewEvent == Stylus.StylusDownEvent || mainEventFromPreviewEvent == Stylus.PreviewStylusDownEvent)
					{
						StylusDownEventArgs stylusDownEventArgs = (StylusDownEventArgs)stylusEventArgs;
						stylusEventArgs2 = new StylusDownEventArgs(stylusDevice, stylusEventArgs.Timestamp);
					}
					else if (mainEventFromPreviewEvent == Stylus.StylusButtonDownEvent || mainEventFromPreviewEvent == Stylus.StylusButtonUpEvent)
					{
						StylusButtonEventArgs stylusButtonEventArgs = (StylusButtonEventArgs)stylusEventArgs;
						stylusEventArgs2 = new StylusButtonEventArgs(stylusDevice, stylusEventArgs.Timestamp, stylusButtonEventArgs.StylusButton);
					}
					else if (mainEventFromPreviewEvent != Stylus.StylusSystemGestureEvent)
					{
						stylusEventArgs2 = new StylusEventArgs(stylusDevice, stylusEventArgs.Timestamp);
					}
					else
					{
						StylusSystemGestureEventArgs stylusSystemGestureEventArgs = (StylusSystemGestureEventArgs)stylusEventArgs;
						stylusEventArgs2 = new StylusSystemGestureEventArgs(stylusDevice, stylusSystemGestureEventArgs.Timestamp, stylusSystemGestureEventArgs.SystemGesture, stylusSystemGestureEventArgs.GestureX, stylusSystemGestureEventArgs.GestureY, stylusSystemGestureEventArgs.ButtonState);
					}
					stylusEventArgs2.InputReport = stylusEventArgs.InputReport;
					stylusEventArgs2.RoutedEvent = mainEventFromPreviewEvent;
					e.PushInput(stylusEventArgs2, e.StagingItem);
					return;
				}
			}
			else
			{
				StylusEventArgs stylusEventArgs3 = e.StagingItem.Input as StylusEventArgs;
				if (stylusEventArgs3 != null && stylusEventArgs3.RoutedEvent == Stylus.PreviewStylusUpEvent && stylusEventArgs3.StylusDeviceImpl.As<PointerStylusDevice>().TouchDevice.IsActive)
				{
					stylusEventArgs3.StylusDeviceImpl.As<PointerStylusDevice>().TouchDevice.OnDeactivate();
				}
			}
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x0013A870 File Offset: 0x00138E70
		private void PromoteMainToOther(ProcessInputEventArgs e)
		{
			StylusEventArgs stylusEventArgs = e.StagingItem.Input as StylusEventArgs;
			if (stylusEventArgs == null)
			{
				return;
			}
			PointerTouchDevice touchDevice = stylusEventArgs.StylusDeviceImpl.As<PointerStylusDevice>().TouchDevice;
			if (this.IsTouchPromotionEvent(stylusEventArgs))
			{
				if (e.StagingItem.Input.Handled)
				{
					if (stylusEventArgs.RoutedEvent == Stylus.StylusUpEvent && touchDevice.IsActive)
					{
						touchDevice.OnDeactivate();
						return;
					}
				}
				else
				{
					this.PromoteMainToTouch(e, stylusEventArgs);
				}
			}
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x0013A8E4 File Offset: 0x00138EE4
		private void PromoteMainToTouch(ProcessInputEventArgs e, StylusEventArgs stylusEventArgs)
		{
			PointerStylusDevice stylusDevice = stylusEventArgs.StylusDeviceImpl.As<PointerStylusDevice>();
			if (stylusEventArgs.RoutedEvent == Stylus.StylusMoveEvent)
			{
				this.PromoteMainMoveToTouch(stylusDevice, e.StagingItem);
				return;
			}
			if (stylusEventArgs.RoutedEvent == Stylus.StylusDownEvent)
			{
				this.PromoteMainDownToTouch(stylusDevice, e.StagingItem);
				return;
			}
			if (stylusEventArgs.RoutedEvent == Stylus.StylusUpEvent)
			{
				this.PromoteMainUpToTouch(stylusDevice, e.StagingItem);
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x0013A950 File Offset: 0x00138F50
		private void PromoteMainDownToTouch(PointerStylusDevice stylusDevice, StagingAreaInputItem stagingItem)
		{
			PointerTouchDevice touchDevice = stylusDevice.TouchDevice;
			if (touchDevice.IsActive)
			{
				touchDevice.OnDeactivate();
			}
			touchDevice.OnActivate();
			touchDevice.OnDown();
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x0013A980 File Offset: 0x00138F80
		private void PromoteMainMoveToTouch(PointerStylusDevice stylusDevice, StagingAreaInputItem stagingItem)
		{
			PointerTouchDevice touchDevice = stylusDevice.TouchDevice;
			if (touchDevice.IsActive)
			{
				touchDevice.OnMove();
			}
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x0013A9A4 File Offset: 0x00138FA4
		private void PromoteMainUpToTouch(PointerStylusDevice stylusDevice, StagingAreaInputItem stagingItem)
		{
			PointerTouchDevice touchDevice = stylusDevice.TouchDevice;
			if (touchDevice.IsActive)
			{
				touchDevice.OnUp();
			}
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x0013A9C8 File Offset: 0x00138FC8
		internal void SelectStylusDevice(PointerStylusDevice pointerStylusDevice, IInputElement newOver, bool updateOver)
		{
			bool flag = this._currentStylusDevice != pointerStylusDevice;
			PointerStylusDevice currentStylusDevice = this._currentStylusDevice;
			if (updateOver && pointerStylusDevice == null && flag && newOver == null)
			{
				this._currentStylusDevice.ChangeStylusOver(newOver);
			}
			this._currentStylusDevice = pointerStylusDevice;
			if (updateOver && pointerStylusDevice != null)
			{
				pointerStylusDevice.ChangeStylusOver(newOver);
				if (flag && currentStylusDevice != null && !currentStylusDevice.InRange)
				{
					currentStylusDevice.ChangeStylusOver(null);
				}
			}
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x0013AA30 File Offset: 0x00139030
		internal PointerStylusPlugInManager GetManagerForSource(PresentationSource source)
		{
			if (source == null)
			{
				return null;
			}
			PointerStylusPlugInManager result = null;
			this.PlugInManagers.TryGetValue(source, out result);
			return result;
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x0013AA54 File Offset: 0x00139054
		private void UpdateTapCount(NotifyInputEventArgs args)
		{
			if (args.StagingItem.Input.RoutedEvent != Stylus.PreviewStylusDownEvent)
			{
				if (args.StagingItem.Input.RoutedEvent == Stylus.PreviewStylusSystemGestureEvent)
				{
					StylusSystemGestureEventArgs stylusSystemGestureEventArgs = args.StagingItem.Input as StylusSystemGestureEventArgs;
					PointerStylusDevice pointerStylusDevice = stylusSystemGestureEventArgs.StylusDevice.As<PointerStylusDevice>();
					if (stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Drag || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.RightDrag)
					{
						pointerStylusDevice.TapCount = 1;
					}
				}
				return;
			}
			StylusEventArgs stylusEventArgs = args.StagingItem.Input as StylusDownEventArgs;
			PointerStylusDevice pointerStylusDevice2 = stylusEventArgs.StylusDevice.As<PointerStylusDevice>();
			Point position = pointerStylusDevice2.GetPosition(null);
			StylusButton stylusButtonByGuid = pointerStylusDevice2.StylusButtons.GetStylusButtonByGuid(StylusPointPropertyIds.BarrelButton);
			bool flag = ((stylusButtonByGuid != null) ? stylusButtonByGuid.StylusButtonState : StylusButtonState.Up) == StylusButtonState.Down;
			int num = Math.Abs(stylusEventArgs.Timestamp - this._lastTapTimeTicks);
			Point lastTapPoint = this.DeviceUnitsFromMeasureUnits(position);
			Size doubleTapSize = pointerStylusDevice2.PointerTabletDevice.DoubleTapSize;
			bool flag2 = Math.Abs(lastTapPoint.X - this._lastTapPoint.X) < doubleTapSize.Width && Math.Abs(lastTapPoint.Y - this._lastTapPoint.Y) < doubleTapSize.Height;
			if (num < pointerStylusDevice2.PointerTabletDevice.DoubleTapDeltaTime && flag2 && flag == this._lastTapBarrelDown)
			{
				PointerStylusDevice pointerStylusDevice3 = pointerStylusDevice2;
				int tapCount = pointerStylusDevice3.TapCount;
				pointerStylusDevice3.TapCount = tapCount + 1;
				return;
			}
			pointerStylusDevice2.TapCount = 1;
			this._lastTapPoint = lastTapPoint;
			this._lastTapTimeTicks = stylusEventArgs.Timestamp;
			this._lastTapBarrelDown = flag;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x0013ABD8 File Offset: 0x001391D8
		private void GenerateGesture(RawStylusInputReport rawStylusInputReport, SystemGesture gesture)
		{
			PointerStylusDevice stylusDevice = rawStylusInputReport.StylusDevice.As<PointerStylusDevice>();
			RawStylusSystemGestureInputReport report = new RawStylusSystemGestureInputReport(InputMode.Foreground, rawStylusInputReport.Timestamp, rawStylusInputReport.InputSource, () => stylusDevice.PointerTabletDevice.StylusPointDescription, rawStylusInputReport.TabletDeviceId, rawStylusInputReport.StylusDeviceId, gesture, 0, 0, 0)
			{
				StylusDevice = stylusDevice.StylusDevice
			};
			InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(stylusDevice.StylusDevice, report);
			inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
			this._inputManager.Value.ProcessInput(inputReportEventArgs);
		}

		// Token: 0x04002256 RID: 8790
		private bool _lastTapBarrelDown;

		// Token: 0x04002257 RID: 8791
		private Point _lastTapPoint = new Point(0.0, 0.0);

		// Token: 0x04002258 RID: 8792
		private int _lastTapTimeTicks;

		// Token: 0x04002259 RID: 8793
		private IInputElement _stylusCapture;

		// Token: 0x0400225A RID: 8794
		private IInputElement _stylusOver;

		// Token: 0x0400225B RID: 8795
		private DeferredElementTreeState _stylusOverTreeState = new DeferredElementTreeState();

		// Token: 0x0400225C RID: 8796
		private DeferredElementTreeState _stylusCaptureWithinTreeState = new DeferredElementTreeState();

		// Token: 0x0400225D RID: 8797
		private DependencyPropertyChangedEventHandler _overIsEnabledChangedEventHandler;

		// Token: 0x0400225E RID: 8798
		private DependencyPropertyChangedEventHandler _overIsVisibleChangedEventHandler;

		// Token: 0x0400225F RID: 8799
		private DependencyPropertyChangedEventHandler _overIsHitTestVisibleChangedEventHandler;

		// Token: 0x04002260 RID: 8800
		private DispatcherOperationCallback _reevaluateStylusOverDelegate;

		// Token: 0x04002261 RID: 8801
		private DispatcherOperation _reevaluateStylusOverOperation;

		// Token: 0x04002262 RID: 8802
		private DependencyPropertyChangedEventHandler _captureIsEnabledChangedEventHandler;

		// Token: 0x04002263 RID: 8803
		private DependencyPropertyChangedEventHandler _captureIsVisibleChangedEventHandler;

		// Token: 0x04002264 RID: 8804
		private DependencyPropertyChangedEventHandler _captureIsHitTestVisibleChangedEventHandler;

		// Token: 0x04002265 RID: 8805
		private DispatcherOperationCallback _reevaluateCaptureDelegate;

		// Token: 0x04002266 RID: 8806
		private DispatcherOperation _reevaluateCaptureOperation;

		// Token: 0x04002267 RID: 8807
		private bool _initialDeviceRefreshDone;

		// Token: 0x04002268 RID: 8808
		private PointerTabletDeviceCollection _pointerDevices = new PointerTabletDeviceCollection();

		// Token: 0x04002269 RID: 8809
		private PointerStylusDevice _currentStylusDevice;

		// Token: 0x0400226A RID: 8810
		private SecurityCriticalData<InputManager> _inputManager;

		// Token: 0x0400226B RID: 8811
		private bool _inDragDrop;
	}
}
