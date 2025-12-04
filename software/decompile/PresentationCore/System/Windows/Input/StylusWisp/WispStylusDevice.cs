using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input.StylusPlugIns;
using System.Windows.Interop;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input.StylusWisp
{
	// Token: 0x02000525 RID: 1317
	internal class WispStylusDevice : StylusDeviceBase
	{
		// Token: 0x060035AC RID: 13740 RVA: 0x0014087C File Offset: 0x0013EE7C
		internal WispStylusDevice(WispTabletDevice tabletDevice, string sName, int id, bool fInverted, StylusButtonCollection stylusButtonCollection)
		{
			this._tabletDevice = tabletDevice;
			this._sName = sName;
			this._id = id;
			this._fInverted = fInverted;
			this._fInRange = false;
			this._stylusButtonCollection = stylusButtonCollection;
			if (this._stylusButtonCollection != null)
			{
				foreach (StylusButton stylusButton in this._stylusButtonCollection)
				{
					stylusButton.SetOwner(this);
				}
			}
			this._stylusLogic = StylusLogic.GetCurrentStylusLogicAs<WispLogic>();
			this._stylusLogic.RegisterStylusDeviceCore(base.StylusDevice);
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x001409D0 File Offset: 0x0013EFD0
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (disposing)
				{
					this._stylusLogic.UnregisterStylusDeviceCore(base.StylusDevice);
					WispStylusTouchDevice touchDevice = this._touchDevice;
					if (touchDevice != null && touchDevice.IsActive)
					{
						this._touchDevice.OnDeactivate();
					}
					this._inputSource = null;
					this._stylusCapture = null;
					this._stylusOver = null;
					this._nonVerifiedTarget = null;
					this._verifiedTarget = null;
					this._rtiCaptureChanged = null;
					this._stylusCapturePlugInCollection = null;
					this._fBlockMouseMoveChanges = false;
					this._tabletDevice = null;
					this._stylusLogic = null;
					this._fInRange = false;
					this._touchDevice = null;
				}
				this._disposed = true;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x00140A79 File Offset: 0x0013F079
		internal override IInputElement Target
		{
			get
			{
				base.VerifyAccess();
				return this._stylusOver;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x00140A87 File Offset: 0x0013F087
		internal override bool IsValid
		{
			get
			{
				return this._tabletDevice != null;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x00140A92 File Offset: 0x0013F092
		internal override PresentationSource ActiveSource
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

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x00140A92 File Offset: 0x0013F092
		internal override PresentationSource CriticalActiveSource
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

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x00140AA9 File Offset: 0x0013F0A9
		internal PenContext ActivePenContext
		{
			get
			{
				if (this._activePenContext != null)
				{
					return this._activePenContext.Value;
				}
				return null;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060035B3 RID: 13747 RVA: 0x00140AC0 File Offset: 0x0013F0C0
		// (set) Token: 0x060035B4 RID: 13748 RVA: 0x00140AC8 File Offset: 0x0013F0C8
		internal StylusPlugInCollection CurrentNonVerifiedTarget
		{
			get
			{
				return this._nonVerifiedTarget;
			}
			set
			{
				this._nonVerifiedTarget = value;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060035B5 RID: 13749 RVA: 0x00140AD1 File Offset: 0x0013F0D1
		// (set) Token: 0x060035B6 RID: 13750 RVA: 0x00140AD9 File Offset: 0x0013F0D9
		internal override StylusPlugInCollection CurrentVerifiedTarget
		{
			get
			{
				return this._verifiedTarget;
			}
			set
			{
				this._verifiedTarget = value;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x00140A79 File Offset: 0x0013F079
		internal override IInputElement DirectlyOver
		{
			get
			{
				base.VerifyAccess();
				return this._stylusOver;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060035B8 RID: 13752 RVA: 0x00140AE2 File Offset: 0x0013F0E2
		internal override IInputElement Captured
		{
			get
			{
				base.VerifyAccess();
				return this._stylusCapture;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060035B9 RID: 13753 RVA: 0x00140AF0 File Offset: 0x0013F0F0
		internal override CaptureMode CapturedMode
		{
			get
			{
				return this._captureMode;
			}
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00140AF8 File Offset: 0x0013F0F8
		internal override bool Capture(IInputElement element, CaptureMode captureMode)
		{
			int tickCount = Environment.TickCount;
			base.VerifyAccess();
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
			if (dependencyObject != null)
			{
				dependencyObject.VerifyAccess();
			}
			bool flag = false;
			UIElement uielement = element as UIElement;
			if (uielement != null)
			{
				if (uielement.IsVisible || uielement.IsEnabled)
				{
					flag = true;
				}
			}
			else
			{
				ContentElement contentElement = element as ContentElement;
				if (contentElement != null)
				{
					if (contentElement.IsEnabled)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.ChangeStylusCapture(element, captureMode, tickCount);
			}
			return flag;
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00133742 File Offset: 0x00131D42
		internal override bool Capture(IInputElement element)
		{
			return this.Capture(element, CaptureMode.Element);
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x00140BC0 File Offset: 0x0013F1C0
		internal override StylusPlugInCollection GetCapturedPlugInCollection(ref bool elementHasCapture)
		{
			object rtiCaptureChanged = this._rtiCaptureChanged;
			StylusPlugInCollection stylusCapturePlugInCollection;
			lock (rtiCaptureChanged)
			{
				elementHasCapture = (this._stylusCapture != null);
				stylusCapturePlugInCollection = this._stylusCapturePlugInCollection;
			}
			return stylusCapturePlugInCollection;
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x00140C10 File Offset: 0x0013F210
		internal override void Synchronize()
		{
			if (this.InRange && this._inputSource != null && this._inputSource.Value != null && this._inputSource.Value.CompositionTarget != null && !this._inputSource.Value.CompositionTarget.IsDisposed)
			{
				Point point = PointUtil.ScreenToClient(this._lastScreenLocation, this._inputSource.Value);
				IInputElement inputElement = StylusDevice.GlobalHitTest(this._inputSource.Value, point);
				bool flag = false;
				if (this._stylusOver == inputElement)
				{
					Point position = this.GetPosition(inputElement);
					flag = (!DoubleUtil.AreClose(position.X, this._rawElementRelativePosition.X) || !DoubleUtil.AreClose(position.Y, this._rawElementRelativePosition.Y));
				}
				if (flag || this._stylusOver != inputElement)
				{
					int tickCount = Environment.TickCount;
					PenContext stylusPenContextForHwnd = this._stylusLogic.GetStylusPenContextForHwnd(this._inputSource.Value, this.TabletDevice.Id);
					if (this._eventStylusPoints != null && this._eventStylusPoints.Count > 0 && StylusPointDescription.AreCompatible(stylusPenContextForHwnd.StylusPointDescription, this._eventStylusPoints.Description))
					{
						int[] packetData = this._eventStylusPoints[this._eventStylusPoints.Count - 1].GetPacketData();
						Matrix tabletToScreen = this._tabletDevice.TabletToScreen;
						tabletToScreen.Invert();
						Point point2 = point * tabletToScreen;
						packetData[0] = (int)point2.X;
						packetData[1] = (int)point2.Y;
						RawStylusInputReport rawStylusInputReport = new RawStylusInputReport(InputMode.Foreground, tickCount, this._inputSource.Value, stylusPenContextForHwnd, this.InAir ? RawStylusActions.InAirMove : RawStylusActions.Move, this.TabletDevice.Id, this.Id, packetData);
						rawStylusInputReport.Synchronized = true;
						InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(base.StylusDevice, rawStylusInputReport);
						inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
						this._stylusLogic.InputManagerProcessInputEventArgs(inputReportEventArgs);
					}
				}
			}
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x00140E18 File Offset: 0x0013F418
		internal void ChangeStylusCapture(IInputElement stylusCapture, CaptureMode captureMode, int timestamp)
		{
			if (stylusCapture != this._stylusCapture)
			{
				IInputElement stylusCapture2 = this._stylusCapture;
				using (base.Dispatcher.DisableProcessing())
				{
					object rtiCaptureChanged = this._rtiCaptureChanged;
					lock (rtiCaptureChanged)
					{
						this._stylusCapture = stylusCapture;
						this._captureMode = captureMode;
						this._stylusCapturePlugInCollection = null;
						if (stylusCapture != null)
						{
							UIElement uielement = InputElement.GetContainingUIElement(stylusCapture as DependencyObject) as UIElement;
							if (uielement != null)
							{
								PresentationSource presentationSource = PresentationSource.CriticalFromVisual(uielement);
								if (presentationSource != null)
								{
									PenContexts penContextsFromHwnd = this._stylusLogic.GetPenContextsFromHwnd(presentationSource);
									this._stylusCapturePlugInCollection = penContextsFromHwnd.FindPlugInCollection(uielement);
								}
							}
						}
					}
				}
				this._stylusLogic.UpdateStylusCapture(this, stylusCapture2, this._stylusCapture, timestamp);
				if (stylusCapture2 != null)
				{
					StylusEventArgs stylusEventArgs = new StylusEventArgs(base.StylusDevice, timestamp);
					stylusEventArgs.RoutedEvent = Stylus.LostStylusCaptureEvent;
					stylusEventArgs.Source = stylusCapture2;
					this._stylusLogic.InputManagerProcessInputEventArgs(stylusEventArgs);
				}
				if (this._stylusCapture != null)
				{
					StylusEventArgs stylusEventArgs2 = new StylusEventArgs(base.StylusDevice, timestamp);
					stylusEventArgs2.RoutedEvent = Stylus.GotStylusCaptureEvent;
					stylusEventArgs2.Source = this._stylusCapture;
					this._stylusLogic.InputManagerProcessInputEventArgs(stylusEventArgs2);
				}
				if (this._stylusLogic.CurrentStylusDevice == this || this.InRange)
				{
					if (this._stylusCapture != null)
					{
						IInputElement stylusOver = this._stylusCapture;
						if (this.CapturedMode == CaptureMode.SubTree && this._inputSource != null && this._inputSource.Value != null)
						{
							Point position = this._stylusLogic.DeviceUnitsFromMeasureUnits(this.GetPosition(null));
							stylusOver = this.FindTarget(this._inputSource.Value, position);
						}
						this.ChangeStylusOver(stylusOver);
					}
					else if (this._inputSource != null && this._inputSource.Value != null)
					{
						Point point = this.GetPosition(null);
						point = this._stylusLogic.DeviceUnitsFromMeasureUnits(point);
						IInputElement stylusOver2 = StylusDevice.GlobalHitTest(this._inputSource.Value, point);
						this.ChangeStylusOver(stylusOver2);
					}
				}
				if (Mouse.Captured != this._stylusCapture || Mouse.CapturedMode != this._captureMode)
				{
					Mouse.Capture(this._stylusCapture, this._captureMode);
				}
			}
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x00141058 File Offset: 0x0013F658
		internal void ChangeStylusOver(IInputElement stylusOver)
		{
			if (this._stylusOver != stylusOver)
			{
				this._stylusOver = stylusOver;
				this._rawElementRelativePosition = this.GetPosition(this._stylusOver);
			}
			else if (this.InRange)
			{
				this._rawElementRelativePosition = this.GetPosition(this._stylusOver);
			}
			this._stylusLogic.UpdateOverProperty(this, this._stylusOver);
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x001410B8 File Offset: 0x0013F6B8
		internal IInputElement FindTarget(PresentationSource inputSource, Point position)
		{
			IInputElement inputElement = null;
			switch (this._captureMode)
			{
			case CaptureMode.None:
				inputElement = StylusDevice.GlobalHitTest(inputSource, position);
				if (!InputElement.IsValid(inputElement))
				{
					inputElement = InputElement.GetContainingInputElement(inputElement as DependencyObject);
				}
				break;
			case CaptureMode.Element:
				inputElement = this._stylusCapture;
				break;
			case CaptureMode.SubTree:
			{
				IInputElement containingInputElement = InputElement.GetContainingInputElement(this._stylusCapture as DependencyObject);
				if (containingInputElement != null && inputSource != null)
				{
					inputElement = StylusDevice.GlobalHitTest(inputSource, position);
				}
				if (inputElement != null && !InputElement.IsValid(inputElement))
				{
					inputElement = InputElement.GetContainingInputElement(inputElement as DependencyObject);
				}
				if (inputElement != null)
				{
					IInputElement inputElement2 = inputElement;
					while (inputElement2 != null && inputElement2 != containingInputElement)
					{
						UIElement uielement = inputElement2 as UIElement;
						if (uielement != null)
						{
							inputElement2 = InputElement.GetContainingInputElement(uielement.GetUIParent(true));
						}
						else
						{
							inputElement2 = InputElement.GetContainingInputElement((inputElement2 as ContentElement).GetUIParent(true));
						}
					}
					if (inputElement2 != containingInputElement)
					{
						inputElement = this._stylusCapture;
					}
				}
				else
				{
					inputElement = this._stylusCapture;
				}
				break;
			}
			}
			return inputElement;
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x0014119F File Offset: 0x0013F79F
		internal override TabletDevice TabletDevice
		{
			get
			{
				return this._tabletDevice.TabletDevice;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060035C2 RID: 13762 RVA: 0x001411AC File Offset: 0x0013F7AC
		internal override string Name
		{
			get
			{
				base.VerifyAccess();
				return this._sName;
			}
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x001411BA File Offset: 0x0013F7BA
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", base.ToString(), this.Name);
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x001411D7 File Offset: 0x0013F7D7
		internal override int Id
		{
			get
			{
				base.VerifyAccess();
				return this._id;
			}
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x001411E5 File Offset: 0x0013F7E5
		internal override StylusPointCollection GetStylusPoints(IInputElement relativeTo)
		{
			base.VerifyAccess();
			if (this._eventStylusPoints == null)
			{
				return new StylusPointCollection(this._tabletDevice.StylusPointDescription);
			}
			return this._eventStylusPoints.Clone(StylusDevice.GetElementTransform(relativeTo), this._eventStylusPoints.Description);
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x00141222 File Offset: 0x0013F822
		internal override StylusPointCollection GetStylusPoints(IInputElement relativeTo, StylusPointDescription subsetToReformatTo)
		{
			if (subsetToReformatTo == null)
			{
				throw new ArgumentNullException("subsetToReformatTo");
			}
			if (this._eventStylusPoints == null)
			{
				return new StylusPointCollection(subsetToReformatTo);
			}
			return this._eventStylusPoints.Reformat(subsetToReformatTo, StylusDevice.GetElementTransform(relativeTo));
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x00141253 File Offset: 0x0013F853
		internal override StylusButtonCollection StylusButtons
		{
			get
			{
				base.VerifyAccess();
				return this._stylusButtonCollection;
			}
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x00141264 File Offset: 0x0013F864
		internal override Point GetPosition(IInputElement relativeTo)
		{
			base.VerifyAccess();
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
			return InputElement.TranslatePoint(PointUtil.ClientToRoot(PointUtil.ScreenToClient(this._lastScreenLocation, presentationSource), presentationSource), presentationSource.RootVisual, (DependencyObject)relativeTo);
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x00141318 File Offset: 0x0013F918
		internal Point GetRawPosition(IInputElement relativeTo)
		{
			Point result;
			StylusDevice.GetElementTransform(relativeTo).TryTransform((Point)this._rawPosition, out result);
			return result;
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x0014133F File Offset: 0x0013F93F
		internal override StylusPoint RawStylusPoint
		{
			get
			{
				return this._rawPosition;
			}
		}

		// Token: 0x060035CB RID: 13771 RVA: 0x00141347 File Offset: 0x0013F947
		internal override MouseButtonState GetMouseButtonState(MouseButton mouseButton, MouseDevice mouseDevice)
		{
			if (mouseButton == MouseButton.Left)
			{
				return this._stylusLogic.GetMouseLeftOrRightButtonState(true);
			}
			if (mouseButton == MouseButton.Right)
			{
				return this._stylusLogic.GetMouseLeftOrRightButtonState(false);
			}
			return mouseDevice.GetButtonStateFromSystem(mouseButton);
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x00141371 File Offset: 0x0013F971
		internal override Point GetMouseScreenPosition(MouseDevice mouseDevice)
		{
			if (mouseDevice == null)
			{
				return this._lastMouseScreenLocation;
			}
			return mouseDevice.GetScreenPositionFromSystem();
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x00141383 File Offset: 0x0013F983
		private GeneralTransform GetTabletToElementTransform(IInputElement relativeTo)
		{
			return new GeneralTransformGroup
			{
				Children = 
				{
					new MatrixTransform(this._stylusLogic.GetTabletToViewTransform(this._tabletDevice.TabletDevice)),
					StylusDevice.GetElementTransform(relativeTo)
				}
			};
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x001413C1 File Offset: 0x0013F9C1
		internal override bool InAir
		{
			get
			{
				base.VerifyAccess();
				return this._fInAir;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x001413CF File Offset: 0x0013F9CF
		internal override bool Inverted
		{
			get
			{
				base.VerifyAccess();
				return this._fInverted;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060035D0 RID: 13776 RVA: 0x001413DD File Offset: 0x0013F9DD
		internal override bool InRange
		{
			get
			{
				base.VerifyAccess();
				return this._fInRange;
			}
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x001413EC File Offset: 0x0013F9EC
		internal override void UpdateEventStylusPoints(RawStylusInputReport report, bool resetIfNoOverride)
		{
			if (report.RawStylusInput != null && report.RawStylusInput.StylusPointsModified)
			{
				GeneralTransform inverse = report.RawStylusInput.Target.ViewToElement.Inverse;
				this._eventStylusPoints = report.RawStylusInput.GetStylusPoints(inverse);
				return;
			}
			if (resetIfNoOverride)
			{
				this._eventStylusPoints = new StylusPointCollection(report.StylusPointDescription, report.GetRawPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x0014145D File Offset: 0x0013FA5D
		// (set) Token: 0x060035D3 RID: 13779 RVA: 0x00141465 File Offset: 0x0013FA65
		internal override int TapCount
		{
			get
			{
				return this._tapCount;
			}
			set
			{
				this._tapCount = value;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x0014146E File Offset: 0x0013FA6E
		// (set) Token: 0x060035D5 RID: 13781 RVA: 0x00141476 File Offset: 0x0013FA76
		internal int LastTapTime
		{
			get
			{
				return this._lastTapTime;
			}
			set
			{
				this._lastTapTime = value;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060035D6 RID: 13782 RVA: 0x0014147F File Offset: 0x0013FA7F
		// (set) Token: 0x060035D7 RID: 13783 RVA: 0x00141487 File Offset: 0x0013FA87
		internal Point LastTapPoint
		{
			get
			{
				return this._lastTapXY;
			}
			set
			{
				this._lastTapXY = value;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060035D8 RID: 13784 RVA: 0x00141490 File Offset: 0x0013FA90
		// (set) Token: 0x060035D9 RID: 13785 RVA: 0x00141498 File Offset: 0x0013FA98
		internal bool LastTapBarrelDown
		{
			get
			{
				return this._lastTapBarrelDown;
			}
			set
			{
				this._lastTapBarrelDown = value;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x001414A4 File Offset: 0x0013FAA4
		internal override int DoubleTapDeltaX
		{
			get
			{
				return (int)this._tabletDevice.DoubleTapSize.Width;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x001414C8 File Offset: 0x0013FAC8
		internal override int DoubleTapDeltaY
		{
			get
			{
				return (int)this._tabletDevice.DoubleTapSize.Height;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060035DC RID: 13788 RVA: 0x001414E9 File Offset: 0x0013FAE9
		internal override int DoubleTapDeltaTime
		{
			get
			{
				return this._stylusLogic.DoubleTapDeltaTime;
			}
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x001414F8 File Offset: 0x0013FAF8
		internal void UpdateState(RawStylusInputReport report)
		{
			this._eventStylusPoints = new StylusPointCollection(report.StylusPointDescription, report.GetRawPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
			PresentationSource presentationSource = this.DetermineValidSource(report.InputSource, this._eventStylusPoints, report.PenContext.Contexts);
			if (presentationSource != null && presentationSource != report.InputSource)
			{
				Point measurePoint = PointUtil.ClientToScreen(new Point(0.0, 0.0), presentationSource);
				measurePoint = this._stylusLogic.MeasureUnitsFromDeviceUnits(measurePoint);
				Point point = this._stylusLogic.MeasureUnitsFromDeviceUnits(report.PenContext.Contexts.DestroyedLocation);
				MatrixTransform transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, point.X - measurePoint.X, point.Y - measurePoint.Y));
				this._eventStylusPoints = this._eventStylusPoints.Reformat(report.StylusPointDescription, transform);
			}
			this._rawPosition = this._eventStylusPoints[this._eventStylusPoints.Count - 1];
			this._inputSource = new SecurityCriticalDataClass<PresentationSource>(presentationSource);
			if (presentationSource != null)
			{
				Point pointClient = this._stylusLogic.DeviceUnitsFromMeasureUnits((Point)this._rawPosition);
				this._lastScreenLocation = PointUtil.ClientToScreen(pointClient, presentationSource);
			}
			if (!this._fBlockMouseMoveChanges)
			{
				this._lastMouseScreenLocation = this._lastScreenLocation;
			}
			if ((report.Actions & RawStylusActions.Down) != RawStylusActions.None || (report.Actions & RawStylusActions.Move) != RawStylusActions.None)
			{
				this._fInAir = false;
				if ((report.Actions & RawStylusActions.Down) != RawStylusActions.None)
				{
					this._needToSendMouseDown = true;
					this._fGestureWasFired = false;
					this._fDetectedDrag = false;
					this._seenHoldEnterGesture = false;
					this._tabletDevice.UpdateSizeDeltas(report.StylusPointDescription, this._stylusLogic);
				}
				else if (presentationSource != null && this._fBlockMouseMoveChanges && this._seenDoubleTapGesture && !this._fGestureWasFired && !this._fDetectedDrag)
				{
					Size cancelSize = this._tabletDevice.CancelSize;
					Point point2 = (Point)this._eventStylusPoints[0];
					point2 = this._stylusLogic.DeviceUnitsFromMeasureUnits(point2);
					point2 = PointUtil.ClientToScreen(point2, presentationSource);
					if (Math.Abs(this._lastMouseScreenLocation.X - point2.X) > cancelSize.Width || Math.Abs(this._lastMouseScreenLocation.Y - point2.Y) > cancelSize.Height)
					{
						this._fDetectedDrag = true;
					}
				}
			}
			this.UpdateEventStylusPoints(report, false);
			if ((report.Actions & RawStylusActions.Up) != RawStylusActions.None || (report.Actions & RawStylusActions.InAirMove) != RawStylusActions.None)
			{
				this._fInAir = true;
				if ((report.Actions & RawStylusActions.Up) != RawStylusActions.None)
				{
					this._sawMouseButton1Down = false;
				}
			}
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x001417B8 File Offset: 0x0013FDB8
		private PresentationSource DetermineValidSource(PresentationSource inputSource, StylusPointCollection stylusPoints, PenContexts penContextsOfPoints)
		{
			HwndSource hwndSource = (HwndSource)inputSource;
			if (inputSource.CompositionTarget == null || inputSource.CompositionTarget.IsDisposed || hwndSource == null || hwndSource.IsHandleNull)
			{
				PresentationSource presentationSource = null;
				if (this._stylusCapture != null)
				{
					PresentationSource presentationSource2 = PresentationSource.CriticalFromVisual(InputElement.GetContainingVisual(this._stylusCapture as DependencyObject));
					if (presentationSource2 != null && presentationSource2.CompositionTarget != null && !presentationSource2.CompositionTarget.IsDisposed)
					{
						presentationSource = presentationSource2;
					}
				}
				if (presentationSource == null && stylusPoints != null)
				{
					Point point;
					if (penContextsOfPoints != null)
					{
						point = this._stylusLogic.DeviceUnitsFromMeasureUnits((Point)stylusPoints[0]);
						point.Offset(penContextsOfPoints.DestroyedLocation.X, penContextsOfPoints.DestroyedLocation.Y);
					}
					else
					{
						point = this._lastMouseScreenLocation;
					}
					IntPtr intPtr = UnsafeNativeMethods.WindowFromPoint((int)point.X, (int)point.Y);
					if (intPtr != IntPtr.Zero)
					{
						HwndSource hwndSource2 = HwndSource.CriticalFromHwnd(intPtr);
						if (hwndSource2 != null && hwndSource2.Dispatcher == base.Dispatcher)
						{
							presentationSource = hwndSource2;
						}
					}
				}
				return presentationSource;
			}
			return inputSource;
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x001418C5 File Offset: 0x0013FEC5
		internal void UpdateInRange(bool inRange, PenContext penContext)
		{
			this._fInRange = inRange;
			if (inRange)
			{
				this._activePenContext = new SecurityCriticalDataClass<PenContext>(penContext);
				return;
			}
			this._activePenContext = null;
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x001418E5 File Offset: 0x0013FEE5
		internal void UpdateStateForSystemGesture(RawStylusSystemGestureInputReport report)
		{
			this.UpdateStateForSystemGesture(report.SystemGesture, report);
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x001418F4 File Offset: 0x0013FEF4
		private void UpdateStateForSystemGesture(SystemGesture gesture, RawStylusSystemGestureInputReport report)
		{
			switch (gesture)
			{
			case SystemGesture.Tap:
			case SystemGesture.Drag:
				this._fLeftButtonDownTrigger = true;
				this._fGestureWasFired = true;
				return;
			case (SystemGesture)17:
				break;
			case SystemGesture.RightTap:
			case SystemGesture.RightDrag:
				this._fLeftButtonDownTrigger = false;
				this._fGestureWasFired = true;
				return;
			case SystemGesture.HoldEnter:
				this._seenHoldEnterGesture = true;
				return;
			default:
				if (gesture != SystemGesture.Flick)
				{
					return;
				}
				this._fGestureWasFired = true;
				if (report != null && report.InputSource != null && this._eventStylusPoints != null && this._eventStylusPoints.Count > 0)
				{
					StylusPoint stylusPoint = this._eventStylusPoints[this._eventStylusPoints.Count - 1];
					stylusPoint.X = (double)report.GestureX;
					stylusPoint.Y = (double)report.GestureY;
					this._eventStylusPoints = new StylusPointCollection(stylusPoint.Description, stylusPoint.GetPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
					PresentationSource presentationSource = this.DetermineValidSource(report.InputSource, this._eventStylusPoints, report.PenContext.Contexts);
					if (presentationSource != null)
					{
						if (presentationSource != report.InputSource)
						{
							Point measurePoint = PointUtil.ClientToScreen(new Point(0.0, 0.0), presentationSource);
							measurePoint = this._stylusLogic.MeasureUnitsFromDeviceUnits(measurePoint);
							Point point = this._stylusLogic.MeasureUnitsFromDeviceUnits(report.PenContext.Contexts.DestroyedLocation);
							MatrixTransform transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, point.X - measurePoint.X, point.Y - measurePoint.Y));
							this._eventStylusPoints = this._eventStylusPoints.Reformat(report.StylusPointDescription, transform);
						}
						this._rawPosition = this._eventStylusPoints[this._eventStylusPoints.Count - 1];
						this._inputSource = new SecurityCriticalDataClass<PresentationSource>(presentationSource);
						Point pointClient = this._stylusLogic.DeviceUnitsFromMeasureUnits((Point)this._rawPosition);
						this._lastScreenLocation = PointUtil.ClientToScreen(pointClient, presentationSource);
					}
				}
				break;
			}
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x00141B0C File Offset: 0x0014010C
		internal void PlayBackCachedDownInputReport(int timestamp)
		{
			if (this._needToSendMouseDown)
			{
				PresentationSource mousePresentationSource = this.GetMousePresentationSource();
				if (mousePresentationSource != null)
				{
					Point point = PointUtil.ScreenToClient(this._lastMouseScreenLocation, mousePresentationSource);
					this._needToSendMouseDown = false;
					this._promotedMouseState = MouseButtonState.Pressed;
					RawMouseActions rawMouseActions = this._fLeftButtonDownTrigger ? RawMouseActions.Button1Press : RawMouseActions.Button2Press;
					if (this._stylusLogic.UpdateMouseButtonState(rawMouseActions))
					{
						InputManager inputManager = (InputManager)base.Dispatcher.InputManager;
						if (inputManager != null && inputManager.PrimaryMouseDevice.CriticalActiveSource != mousePresentationSource)
						{
							rawMouseActions |= RawMouseActions.Activate;
						}
						RawMouseInputReport report = new RawMouseInputReport(InputMode.Foreground, timestamp, mousePresentationSource, rawMouseActions, (int)point.X, (int)point.Y, 0, IntPtr.Zero);
						InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(base.StylusDevice, report);
						inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
						this._stylusLogic.InputManagerProcessInputEventArgs(inputReportEventArgs);
					}
				}
				this._needToSendMouseDown = false;
			}
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x00141BE4 File Offset: 0x001401E4
		internal PresentationSource GetMousePresentationSource()
		{
			InputManager inputManager = (InputManager)base.Dispatcher.InputManager;
			PresentationSource result = null;
			if (inputManager != null)
			{
				IInputElement captured = inputManager.PrimaryMouseDevice.Captured;
				if (captured != null)
				{
					DependencyObject containingVisual = InputElement.GetContainingVisual((DependencyObject)captured);
					if (containingVisual != null)
					{
						result = PresentationSource.CriticalFromVisual(containingVisual);
					}
				}
				else if (this._stylusOver != null)
				{
					result = ((this._inputSource != null && this._inputSource.Value != null) ? this.DetermineValidSource(this._inputSource.Value, this._eventStylusPoints, null) : null);
				}
			}
			return result;
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x00141C68 File Offset: 0x00140268
		internal RawMouseActions GetMouseActionsFromStylusEventAndPlaybackCachedDown(RoutedEvent stylusEvent, StylusEventArgs stylusArgs)
		{
			if (stylusEvent == Stylus.StylusSystemGestureEvent)
			{
				StylusSystemGestureEventArgs stylusSystemGestureEventArgs = (StylusSystemGestureEventArgs)stylusArgs;
				if (stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Tap || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.RightTap || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Drag || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.RightDrag || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Flick)
				{
					this.UpdateStateForSystemGesture(stylusSystemGestureEventArgs.SystemGesture, null);
					if (stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Drag || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.RightDrag || stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Flick)
					{
						this._fBlockMouseMoveChanges = false;
						this.TapCount = 1;
						if (stylusSystemGestureEventArgs.SystemGesture == SystemGesture.Flick)
						{
							this._needToSendMouseDown = false;
						}
						else
						{
							this.PlayBackCachedDownInputReport(stylusSystemGestureEventArgs.Timestamp);
						}
					}
					else
					{
						this.PlayBackCachedDownInputReport(stylusSystemGestureEventArgs.Timestamp);
					}
				}
			}
			else
			{
				if (stylusEvent == Stylus.StylusInAirMoveEvent)
				{
					return RawMouseActions.AbsoluteMove;
				}
				if (stylusEvent == Stylus.StylusDownEvent)
				{
					this._fLeftButtonDownTrigger = true;
					this._fBlockMouseMoveChanges = true;
					if (this._seenDoubleTapGesture || this._sawMouseButton1Down)
					{
						this.PlayBackCachedDownInputReport(stylusArgs.Timestamp);
					}
				}
				else if (stylusEvent == Stylus.StylusMoveEvent)
				{
					if (!this._fBlockMouseMoveChanges)
					{
						return RawMouseActions.AbsoluteMove;
					}
				}
				else if (stylusEvent == Stylus.StylusUpEvent)
				{
					int promotedMouseState = (int)this._promotedMouseState;
					this.ResetStateForStylusUp();
					if (promotedMouseState == 1)
					{
						RawMouseActions rawMouseActions = this._fLeftButtonDownTrigger ? RawMouseActions.Button1Release : RawMouseActions.Button2Release;
						if (this._stylusLogic.UpdateMouseButtonState(rawMouseActions))
						{
							return rawMouseActions;
						}
					}
				}
			}
			return RawMouseActions.None;
		}

		// Token: 0x060035E5 RID: 13797 RVA: 0x00141DBC File Offset: 0x001403BC
		internal void ResetStateForStylusUp()
		{
			this._fBlockMouseMoveChanges = false;
			this._seenDoubleTapGesture = false;
			this._sawMouseButton1Down = false;
			if (this._promotedMouseState == MouseButtonState.Pressed)
			{
				this._promotedMouseState = MouseButtonState.Released;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x00141DE3 File Offset: 0x001403E3
		// (set) Token: 0x060035E7 RID: 13799 RVA: 0x00141DEB File Offset: 0x001403EB
		internal Point LastMouseScreenPoint
		{
			get
			{
				return this._lastMouseScreenLocation;
			}
			set
			{
				this._lastMouseScreenLocation = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060035E8 RID: 13800 RVA: 0x00141DF4 File Offset: 0x001403F4
		// (set) Token: 0x060035E9 RID: 13801 RVA: 0x00141DFC File Offset: 0x001403FC
		internal bool SeenDoubleTapGesture
		{
			get
			{
				return this._seenDoubleTapGesture;
			}
			set
			{
				this._seenDoubleTapGesture = value;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x00141E05 File Offset: 0x00140405
		internal bool SeenHoldEnterGesture
		{
			get
			{
				return this._seenHoldEnterGesture;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x00141E0D File Offset: 0x0014040D
		internal bool GestureWasFired
		{
			get
			{
				return this._fGestureWasFired;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060035EC RID: 13804 RVA: 0x00141E15 File Offset: 0x00140415
		internal bool SentMouseDown
		{
			get
			{
				return this._promotedMouseState == MouseButtonState.Pressed;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x00141E20 File Offset: 0x00140420
		internal bool DetectedDrag
		{
			get
			{
				return this._fDetectedDrag;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060035EE RID: 13806 RVA: 0x00141E28 File Offset: 0x00140428
		internal bool LeftIsActiveMouseButton
		{
			get
			{
				return this._fLeftButtonDownTrigger;
			}
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x00141E30 File Offset: 0x00140430
		internal void SetSawMouseButton1Down(bool sawMouseButton1Down)
		{
			this._sawMouseButton1Down = sawMouseButton1Down;
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060035F0 RID: 13808 RVA: 0x00141E39 File Offset: 0x00140439
		// (set) Token: 0x060035F1 RID: 13809 RVA: 0x00141E41 File Offset: 0x00140441
		internal bool IgnoreStroke
		{
			get
			{
				return this._ignoreStroke;
			}
			set
			{
				this._ignoreStroke = value;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x00141E4A File Offset: 0x0014044A
		internal WispStylusTouchDevice TouchDevice
		{
			get
			{
				if (this._touchDevice == null)
				{
					this._touchDevice = new WispStylusTouchDevice(this);
				}
				return this._touchDevice;
			}
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x00141E68 File Offset: 0x00140468
		internal void UpdateTouchActiveSource()
		{
			if (this._touchDevice != null)
			{
				PresentationSource criticalActiveSource = this.CriticalActiveSource;
				if (criticalActiveSource != null)
				{
					this._touchDevice.ChangeActiveSource(criticalActiveSource);
				}
			}
		}

		// Token: 0x04002309 RID: 8969
		private WispTabletDevice _tabletDevice;

		// Token: 0x0400230A RID: 8970
		private string _sName;

		// Token: 0x0400230B RID: 8971
		private int _id;

		// Token: 0x0400230C RID: 8972
		private bool _fInverted;

		// Token: 0x0400230D RID: 8973
		private bool _fInRange;

		// Token: 0x0400230E RID: 8974
		private StylusButtonCollection _stylusButtonCollection;

		// Token: 0x0400230F RID: 8975
		private IInputElement _stylusOver;

		// Token: 0x04002310 RID: 8976
		private IInputElement _stylusCapture;

		// Token: 0x04002311 RID: 8977
		private CaptureMode _captureMode;

		// Token: 0x04002312 RID: 8978
		private StylusPoint _rawPosition = new StylusPoint(0.0, 0.0);

		// Token: 0x04002313 RID: 8979
		private Point _rawElementRelativePosition = new Point(0.0, 0.0);

		// Token: 0x04002314 RID: 8980
		private StylusPointCollection _eventStylusPoints;

		// Token: 0x04002315 RID: 8981
		private SecurityCriticalDataClass<PresentationSource> _inputSource;

		// Token: 0x04002316 RID: 8982
		private SecurityCriticalDataClass<PenContext> _activePenContext;

		// Token: 0x04002317 RID: 8983
		private bool _needToSendMouseDown;

		// Token: 0x04002318 RID: 8984
		private Point _lastMouseScreenLocation = new Point(0.0, 0.0);

		// Token: 0x04002319 RID: 8985
		private Point _lastScreenLocation = new Point(0.0, 0.0);

		// Token: 0x0400231A RID: 8986
		private bool _fInAir = true;

		// Token: 0x0400231B RID: 8987
		private bool _fLeftButtonDownTrigger = true;

		// Token: 0x0400231C RID: 8988
		private bool _fGestureWasFired = true;

		// Token: 0x0400231D RID: 8989
		private bool _fBlockMouseMoveChanges;

		// Token: 0x0400231E RID: 8990
		private bool _fDetectedDrag;

		// Token: 0x0400231F RID: 8991
		private MouseButtonState _promotedMouseState;

		// Token: 0x04002320 RID: 8992
		private StylusPlugInCollection _nonVerifiedTarget;

		// Token: 0x04002321 RID: 8993
		private StylusPlugInCollection _verifiedTarget;

		// Token: 0x04002322 RID: 8994
		private object _rtiCaptureChanged = new object();

		// Token: 0x04002323 RID: 8995
		private StylusPlugInCollection _stylusCapturePlugInCollection;

		// Token: 0x04002324 RID: 8996
		private Point _lastTapXY = new Point(0.0, 0.0);

		// Token: 0x04002325 RID: 8997
		private int _tapCount;

		// Token: 0x04002326 RID: 8998
		private int _lastTapTime;

		// Token: 0x04002327 RID: 8999
		private bool _lastTapBarrelDown;

		// Token: 0x04002328 RID: 9000
		private bool _seenDoubleTapGesture;

		// Token: 0x04002329 RID: 9001
		private bool _seenHoldEnterGesture;

		// Token: 0x0400232A RID: 9002
		private bool _sawMouseButton1Down;

		// Token: 0x0400232B RID: 9003
		private bool _ignoreStroke;

		// Token: 0x0400232C RID: 9004
		private WispLogic _stylusLogic;

		// Token: 0x0400232D RID: 9005
		private WispStylusTouchDevice _touchDevice;
	}
}
