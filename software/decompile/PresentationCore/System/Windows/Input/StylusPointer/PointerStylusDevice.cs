using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input.StylusPlugIns;
using System.Windows.Interop;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x020004CC RID: 1228
	internal class PointerStylusDevice : StylusDeviceBase
	{
		// Token: 0x06003248 RID: 12872 RVA: 0x001330F8 File Offset: 0x001316F8
		internal PointerStylusDevice(PointerTabletDevice tabletDevice, UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO cursorInfo)
		{
			this._cursorInfo = cursorInfo;
			this._tabletDevice = tabletDevice;
			this._pointerLogic = StylusLogic.GetCurrentStylusLogicAs<PointerLogic>();
			if (tabletDevice.Type == TabletDeviceType.Touch)
			{
				this.TouchDevice = new PointerTouchDevice(this);
			}
			this._interactionEngine = new PointerInteractionEngine(this, null);
			this._interactionEngine.InteractionDetected += this.HandleInteraction;
			List<StylusButton> list = new List<StylusButton>();
			foreach (StylusPointProperty stylusPointProperty in this._tabletDevice.DeviceInfo.StylusPointProperties)
			{
				if (stylusPointProperty.IsButton)
				{
					StylusButton stylusButton = new StylusButton(StylusPointPropertyIds.GetStringRepresentation(stylusPointProperty.Id), stylusPointProperty.Id);
					stylusButton.SetOwner(this);
					list.Add(stylusButton);
				}
			}
			this._stylusButtons = new StylusButtonCollection(list);
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x00133204 File Offset: 0x00131804
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				this._interactionEngine.Dispose();
			}
			this._disposed = true;
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x00133223 File Offset: 0x00131823
		internal override IInputElement Target
		{
			get
			{
				return this.DirectlyOver;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x0013322B File Offset: 0x0013182B
		internal override PresentationSource ActiveSource
		{
			get
			{
				return this._inputSource.Value;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x00133238 File Offset: 0x00131838
		internal UnsafeNativeMethods.POINTER_INFO CurrentPointerInfo
		{
			get
			{
				return this._pointerData.Info;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x00133245 File Offset: 0x00131845
		// (set) Token: 0x0600324E RID: 12878 RVA: 0x0013324D File Offset: 0x0013184D
		internal HwndPointerInputProvider CurrentPointerProvider { get; private set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600324F RID: 12879 RVA: 0x00133256 File Offset: 0x00131856
		internal uint CursorId
		{
			get
			{
				return this._cursorInfo.cursorId;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x00133263 File Offset: 0x00131863
		internal bool IsNew
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_NEW);
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06003251 RID: 12881 RVA: 0x0013328B File Offset: 0x0013188B
		internal bool IsInContact
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INCONTACT);
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x001332B3 File Offset: 0x001318B3
		internal bool IsPrimary
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_PRIMARY);
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x001332DF File Offset: 0x001318DF
		internal bool IsFirstButton
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_FIRSTBUTTON);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x00133308 File Offset: 0x00131908
		internal bool IsSecondButton
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_SECONDBUTTON);
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x00133331 File Offset: 0x00131931
		internal bool IsThirdButton
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_THIRDBUTTON);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x0013335A File Offset: 0x0013195A
		internal bool IsFourthButton
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_FOURTHBUTTON);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06003257 RID: 12887 RVA: 0x00133386 File Offset: 0x00131986
		internal bool IsFifthButton
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_FIFTHBUTTON);
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x001333B2 File Offset: 0x001319B2
		internal uint TimeStamp
		{
			get
			{
				PointerData pointerData = this._pointerData;
				if (pointerData == null)
				{
					return 0U;
				}
				return pointerData.Info.dwTime;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x001333CA File Offset: 0x001319CA
		internal bool IsDown
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_DOWN);
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x001333F6 File Offset: 0x001319F6
		internal bool IsUpdate
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_UPDATE);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x0600325B RID: 12891 RVA: 0x00133422 File Offset: 0x00131A22
		internal bool IsUp
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_UP);
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x0013344E File Offset: 0x00131A4E
		internal bool HasCaptureChanged
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_CAPTURECHANGED);
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x0013347A File Offset: 0x00131A7A
		internal bool HasTransform
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_HASTRANSFORM);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x001334A6 File Offset: 0x00131AA6
		// (set) Token: 0x0600325F RID: 12895 RVA: 0x001334AE File Offset: 0x00131AAE
		internal PointerTouchDevice TouchDevice { get; private set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x001334B7 File Offset: 0x00131AB7
		// (set) Token: 0x06003261 RID: 12897 RVA: 0x001334BF File Offset: 0x00131ABF
		internal override StylusPlugInCollection CurrentVerifiedTarget { get; set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x001334C8 File Offset: 0x00131AC8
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

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06003263 RID: 12899 RVA: 0x001334DF File Offset: 0x00131ADF
		internal override StylusButtonCollection StylusButtons
		{
			get
			{
				return this._stylusButtons;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x001334E7 File Offset: 0x00131AE7
		internal override StylusPoint RawStylusPoint
		{
			get
			{
				return this._currentStylusPoints[this._currentStylusPoints.Count - 1];
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x00133501 File Offset: 0x00131B01
		internal override IInputElement DirectlyOver
		{
			get
			{
				return this._stylusOver;
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06003267 RID: 12903 RVA: 0x00133509 File Offset: 0x00131B09
		internal override IInputElement Captured
		{
			get
			{
				return this._stylusCapture;
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x00133511 File Offset: 0x00131B11
		internal override TabletDevice TabletDevice
		{
			get
			{
				return this._tabletDevice.TabletDevice;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x0013351E File Offset: 0x00131B1E
		internal PointerTabletDevice PointerTabletDevice
		{
			get
			{
				return this._tabletDevice;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x00133526 File Offset: 0x00131B26
		internal override string Name
		{
			get
			{
				if (this._cursorInfo.cursor != UnsafeNativeMethods.POINTER_DEVICE_CURSOR_TYPE.POINTER_DEVICE_CURSOR_TYPE_ERASER)
				{
					return "Stylus";
				}
				return "Eraser";
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x00133541 File Offset: 0x00131B41
		internal override int Id
		{
			get
			{
				return (int)this.CursorId;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x0013354C File Offset: 0x00131B4C
		internal override bool InAir
		{
			get
			{
				PointerData pointerData = this._pointerData;
				if (pointerData == null || !pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INCONTACT))
				{
					PointerData pointerData2 = this._pointerData;
					return pointerData2 != null && pointerData2.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INRANGE);
				}
				return false;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x001335AA File Offset: 0x00131BAA
		internal override bool Inverted
		{
			get
			{
				if (this._tabletDevice.Type == TabletDeviceType.Stylus)
				{
					PointerData pointerData = this._pointerData;
					return pointerData != null && pointerData.PenInfo.penFlags.HasFlag(UnsafeNativeMethods.PEN_FLAGS.PEN_FLAG_INVERTED);
				}
				return false;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x001335E1 File Offset: 0x00131BE1
		internal override bool InRange
		{
			get
			{
				PointerData pointerData = this._pointerData;
				return pointerData != null && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INRANGE);
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600326F RID: 12911 RVA: 0x0013360C File Offset: 0x00131C0C
		internal override int DoubleTapDeltaX
		{
			get
			{
				return (int)this.PointerTabletDevice.DoubleTapSize.Width;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x00133630 File Offset: 0x00131C30
		internal override int DoubleTapDeltaY
		{
			get
			{
				return (int)this.PointerTabletDevice.DoubleTapSize.Height;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x00133651 File Offset: 0x00131C51
		internal override int DoubleTapDeltaTime
		{
			get
			{
				return this.PointerTabletDevice.DoubleTapDeltaTime;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x0013365E File Offset: 0x00131C5E
		// (set) Token: 0x06003273 RID: 12915 RVA: 0x00133666 File Offset: 0x00131C66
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

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x0013366F File Offset: 0x00131C6F
		internal override CaptureMode CapturedMode
		{
			get
			{
				return this._captureMode;
			}
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x00133678 File Offset: 0x00131C78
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
			UIElement uielement = element as UIElement;
			bool flag;
			if ((uielement != null && uielement.IsVisible) || (uielement != null && uielement.IsEnabled))
			{
				flag = true;
			}
			else
			{
				ContentElement contentElement = element as ContentElement;
				flag = (contentElement == null || !contentElement.IsEnabled || true);
			}
			if (flag)
			{
				this.ChangeStylusCapture(element, captureMode, tickCount);
			}
			return flag;
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x00133742 File Offset: 0x00131D42
		internal override bool Capture(IInputElement element)
		{
			return this.Capture(element, CaptureMode.Element);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x0013374C File Offset: 0x00131D4C
		internal override void Synchronize()
		{
			if (this.InRange && this._inputSource != null && this._inputSource.Value != null && this._inputSource.Value.CompositionTarget != null && !this._inputSource.Value.CompositionTarget.IsDisposed)
			{
				Point point = PointUtil.ScreenToClient(new Point((double)this._pointerData.Info.ptPixelLocationRaw.X, (double)this._pointerData.Info.ptPixelLocationRaw.Y), this._inputSource.Value);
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
					if (this._currentStylusPoints != null && this._currentStylusPoints.Count > 0 && StylusPointDescription.AreCompatible(this.PointerTabletDevice.StylusPointDescription, this._currentStylusPoints.Description))
					{
						int[] packetData = this._currentStylusPoints[this._currentStylusPoints.Count - 1].GetPacketData();
						Matrix tabletToScreen = this._tabletDevice.TabletToScreen;
						tabletToScreen.Invert();
						Point point2 = point * tabletToScreen;
						packetData[0] = (int)point2.X;
						packetData[1] = (int)point2.Y;
						RawStylusInputReport rawStylusInputReport = new RawStylusInputReport(InputMode.Foreground, tickCount, this._inputSource.Value, this.InAir ? RawStylusActions.InAirMove : RawStylusActions.Move, () => this.PointerTabletDevice.StylusPointDescription, this.TabletDevice.Id, this.Id, packetData);
						rawStylusInputReport.Synchronized = true;
						InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(base.StylusDevice, rawStylusInputReport);
						inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
						InputManager.Current.ProcessInput(inputReportEventArgs);
					}
				}
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x00133969 File Offset: 0x00131F69
		internal override StylusPointCollection GetStylusPoints(IInputElement relativeTo)
		{
			base.VerifyAccess();
			if (this._currentStylusPoints == null)
			{
				return new StylusPointCollection(this._tabletDevice.StylusPointDescription);
			}
			return this._currentStylusPoints.Clone(StylusDevice.GetElementTransform(relativeTo), this._currentStylusPoints.Description);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x001339A6 File Offset: 0x00131FA6
		internal override StylusPointCollection GetStylusPoints(IInputElement relativeTo, StylusPointDescription subsetToReformatTo)
		{
			if (subsetToReformatTo == null)
			{
				throw new ArgumentNullException("subsetToReformatTo");
			}
			if (this._currentStylusPoints == null)
			{
				return new StylusPointCollection(subsetToReformatTo);
			}
			return this._currentStylusPoints.Reformat(subsetToReformatTo, StylusDevice.GetElementTransform(relativeTo));
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x001339D8 File Offset: 0x00131FD8
		internal override Point GetPosition(IInputElement relativeTo)
		{
			base.VerifyAccess();
			if (relativeTo != null && !InputElement.IsValid(relativeTo))
			{
				throw new InvalidOperationException();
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
			return InputElement.TranslatePoint(PointUtil.ClientToRoot(PointUtil.ScreenToClient(new Point((double)this._pointerData.Info.ptPixelLocationRaw.X, (double)this._pointerData.Info.ptPixelLocationRaw.Y), presentationSource), presentationSource), presentationSource.RootVisual, (DependencyObject)relativeTo);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x00133A9E File Offset: 0x0013209E
		internal override Point GetMouseScreenPosition(MouseDevice mouseDevice)
		{
			return mouseDevice.GetScreenPositionFromSystem();
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x00133AA6 File Offset: 0x001320A6
		internal override MouseButtonState GetMouseButtonState(MouseButton mouseButton, MouseDevice mouseDevice)
		{
			return mouseDevice.GetButtonStateFromSystem(mouseButton);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x00133AB0 File Offset: 0x001320B0
		internal void Update(HwndPointerInputProvider provider, PresentationSource inputSource, PointerData pointerData, RawStylusInputReport rsir)
		{
			this._lastEventTimeTicks = Environment.TickCount;
			this._inputSource = new SecurityCriticalDataClass<PresentationSource>(inputSource);
			this._pointerData = pointerData;
			this._currentStylusPoints = new StylusPointCollection(rsir.StylusPointDescription, rsir.GetRawPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
			bool? flag;
			if (rsir == null)
			{
				flag = null;
			}
			else
			{
				RawStylusInput rawStylusInput = rsir.RawStylusInput;
				flag = ((rawStylusInput != null) ? new bool?(rawStylusInput.StylusPointsModified) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				GeneralTransform inverse = rsir.RawStylusInput.Target.ViewToElement.Inverse;
				this._currentStylusPoints = rsir.RawStylusInput.GetStylusPoints(inverse);
			}
			this.CurrentPointerProvider = provider;
			if (this.PointerTabletDevice.Type == TabletDeviceType.Touch)
			{
				this.TouchDevice.ChangeActiveSource(this._inputSource.Value);
			}
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x00133B8E File Offset: 0x0013218E
		internal void UpdateInteractions(RawStylusInputReport rsir)
		{
			this._interactionEngine.Update(rsir);
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x00133B9C File Offset: 0x0013219C
		private void HandleInteraction(object clientData, RawStylusSystemGestureInputReport originalReport)
		{
			RawStylusSystemGestureInputReport rawStylusSystemGestureInputReport = new RawStylusSystemGestureInputReport(InputMode.Foreground, Environment.TickCount, this.CriticalActiveSource, () => this.PointerTabletDevice.StylusPointDescription, this.TabletDevice.Id, this.Id, originalReport.SystemGesture, originalReport.GestureX, originalReport.GestureY, originalReport.ButtonState)
			{
				StylusDevice = base.StylusDevice
			};
			if (rawStylusSystemGestureInputReport.SystemGesture == SystemGesture.Flick)
			{
				StylusPoint stylusPoint = this._currentStylusPoints[this._currentStylusPoints.Count - 1];
				stylusPoint.X = (double)rawStylusSystemGestureInputReport.GestureX;
				stylusPoint.Y = (double)rawStylusSystemGestureInputReport.GestureY;
				this._currentStylusPoints = new StylusPointCollection(stylusPoint.Description, stylusPoint.GetPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
			}
			InputReportEventArgs input = new InputReportEventArgs(base.StylusDevice, rawStylusSystemGestureInputReport)
			{
				RoutedEvent = InputManager.PreviewInputReportEvent
			};
			InputManager.UnsecureCurrent.ProcessInput(input);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x00133C84 File Offset: 0x00132284
		internal override StylusPlugInCollection GetCapturedPlugInCollection(ref bool elementHasCapture)
		{
			elementHasCapture = (this._stylusCapture != null);
			return this._stylusCapturePlugInCollection;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x00133C98 File Offset: 0x00132298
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

		// Token: 0x06003282 RID: 12930 RVA: 0x00133D80 File Offset: 0x00132380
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
			this._pointerLogic.UpdateOverProperty(this, this._stylusOver);
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x00133DE0 File Offset: 0x001323E0
		internal void ChangeStylusCapture(IInputElement stylusCapture, CaptureMode captureMode, int timestamp)
		{
			if (stylusCapture != this._stylusCapture)
			{
				IInputElement stylusCapture2 = this._stylusCapture;
				this._stylusCapture = stylusCapture;
				this._captureMode = captureMode;
				this._stylusCapturePlugInCollection = null;
				if (stylusCapture != null)
				{
					UIElement uielement = InputElement.GetContainingUIElement(stylusCapture as DependencyObject) as UIElement;
					if (uielement != null)
					{
						PresentationSource presentationSource = PresentationSource.CriticalFromVisual(uielement);
						PointerStylusPlugInManager pointerStylusPlugInManager;
						if (presentationSource != null && this._pointerLogic.PlugInManagers.TryGetValue(presentationSource, out pointerStylusPlugInManager))
						{
							this._stylusCapturePlugInCollection = pointerStylusPlugInManager.FindPlugInCollection(uielement);
						}
					}
				}
				this._pointerLogic.UpdateStylusCapture(this, stylusCapture2, this._stylusCapture, timestamp);
				if (stylusCapture2 != null)
				{
					StylusEventArgs stylusEventArgs = new StylusEventArgs(base.StylusDevice, timestamp);
					stylusEventArgs.RoutedEvent = Stylus.LostStylusCaptureEvent;
					stylusEventArgs.Source = stylusCapture2;
					InputManager.UnsecureCurrent.ProcessInput(stylusEventArgs);
				}
				if (this._stylusCapture != null)
				{
					StylusEventArgs stylusEventArgs2 = new StylusEventArgs(base.StylusDevice, timestamp);
					stylusEventArgs2.RoutedEvent = Stylus.GotStylusCaptureEvent;
					stylusEventArgs2.Source = this._stylusCapture;
					InputManager.UnsecureCurrent.ProcessInput(stylusEventArgs2);
				}
				if (this._pointerLogic.CurrentStylusDevice == this || this.InRange)
				{
					if (this._stylusCapture != null)
					{
						IInputElement stylusOver = this._stylusCapture;
						if (this.CapturedMode == CaptureMode.SubTree && this._inputSource != null && this._inputSource.Value != null)
						{
							Point position = this._pointerLogic.DeviceUnitsFromMeasureUnits(this.GetPosition(null));
							stylusOver = this.FindTarget(this._inputSource.Value, position);
						}
						this.ChangeStylusOver(stylusOver);
					}
					else if (this._inputSource != null && this._inputSource.Value != null)
					{
						Point point = this.GetPosition(null);
						point = this._pointerLogic.DeviceUnitsFromMeasureUnits(point);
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

		// Token: 0x06003284 RID: 12932 RVA: 0x00133FCC File Offset: 0x001325CC
		internal override void UpdateEventStylusPoints(RawStylusInputReport report, bool resetIfNoOverride)
		{
			if (report.RawStylusInput != null && report.RawStylusInput.StylusPointsModified)
			{
				GeneralTransform inverse = report.RawStylusInput.Target.ViewToElement.Inverse;
				this._currentStylusPoints = report.RawStylusInput.GetStylusPoints(inverse);
				return;
			}
			if (resetIfNoOverride)
			{
				this._currentStylusPoints = new StylusPointCollection(report.StylusPointDescription, report.GetRawPacketData(), this.GetTabletToElementTransform(null), Matrix.Identity);
			}
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x00134040 File Offset: 0x00132640
		internal GeneralTransform GetTabletToElementTransform(IInputElement relativeTo)
		{
			GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
			Matrix transformToDevice = this._inputSource.Value.CompositionTarget.TransformToDevice;
			transformToDevice.Invert();
			generalTransformGroup.Children.Add(new MatrixTransform(this.PointerTabletDevice.TabletToScreen * transformToDevice));
			generalTransformGroup.Children.Add(StylusDevice.GetElementTransform(relativeTo));
			return generalTransformGroup;
		}

		// Token: 0x040020CA RID: 8394
		private int _tapCount = 1;

		// Token: 0x040020CB RID: 8395
		private StylusButtonCollection _stylusButtons;

		// Token: 0x040020CC RID: 8396
		private PointerInteractionEngine _interactionEngine;

		// Token: 0x040020CD RID: 8397
		private StylusPlugInCollection _stylusCapturePlugInCollection;

		// Token: 0x040020CE RID: 8398
		private PointerLogic _pointerLogic;

		// Token: 0x040020CF RID: 8399
		private IInputElement _stylusCapture;

		// Token: 0x040020D0 RID: 8400
		private CaptureMode _captureMode;

		// Token: 0x040020D1 RID: 8401
		private IInputElement _stylusOver;

		// Token: 0x040020D2 RID: 8402
		private Point _rawElementRelativePosition = new Point(0.0, 0.0);

		// Token: 0x040020D3 RID: 8403
		private SecurityCriticalDataClass<PresentationSource> _inputSource;

		// Token: 0x040020D4 RID: 8404
		private int _lastEventTimeTicks;

		// Token: 0x040020D5 RID: 8405
		private PointerData _pointerData;

		// Token: 0x040020D6 RID: 8406
		private UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO _cursorInfo;

		// Token: 0x040020D7 RID: 8407
		private PointerTabletDevice _tabletDevice;

		// Token: 0x040020D8 RID: 8408
		private StylusPointCollection _currentStylusPoints;
	}
}
