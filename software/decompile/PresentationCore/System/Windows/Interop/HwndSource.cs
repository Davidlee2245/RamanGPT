using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Automation;
using MS.Internal.Interop;
using MS.Internal.PresentationCore;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x020000B9 RID: 185
	public class HwndSource : PresentationSource, IDisposable, IWin32Window, IKeyboardInputSink
	{
		// Token: 0x0600035D RID: 861 RVA: 0x0008C644 File Offset: 0x0008AC44
		public HwndSource(int classStyle, int style, int exStyle, int x, int y, string name, IntPtr parent)
		{
			HwndSourceParameters parameters = new HwndSourceParameters(name);
			parameters.WindowClassStyle = classStyle;
			parameters.WindowStyle = style;
			parameters.ExtendedWindowStyle = exStyle;
			parameters.SetPosition(x, y);
			parameters.ParentWindow = parent;
			this.Initialize(parameters);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0008C694 File Offset: 0x0008AC94
		public HwndSource(int classStyle, int style, int exStyle, int x, int y, int width, int height, string name, IntPtr parent, bool adjustSizingForNonClientArea)
		{
			HwndSourceParameters parameters = new HwndSourceParameters(name, width, height);
			parameters.WindowClassStyle = classStyle;
			parameters.WindowStyle = style;
			parameters.ExtendedWindowStyle = exStyle;
			parameters.SetPosition(x, y);
			parameters.ParentWindow = parent;
			parameters.AdjustSizingForNonClientArea = adjustSizingForNonClientArea;
			this.Initialize(parameters);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0008C6F0 File Offset: 0x0008ACF0
		public HwndSource(int classStyle, int style, int exStyle, int x, int y, int width, int height, string name, IntPtr parent)
		{
			HwndSourceParameters parameters = new HwndSourceParameters(name, width, height);
			parameters.WindowClassStyle = classStyle;
			parameters.WindowStyle = style;
			parameters.ExtendedWindowStyle = exStyle;
			parameters.SetPosition(x, y);
			parameters.ParentWindow = parent;
			this.Initialize(parameters);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0008C743 File Offset: 0x0008AD43
		public HwndSource(HwndSourceParameters parameters)
		{
			this.Initialize(parameters);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0008C754 File Offset: 0x0008AD54
		private void Initialize(HwndSourceParameters parameters)
		{
			this._mouse = new SecurityCriticalDataClass<HwndMouseInputProvider>(new HwndMouseInputProvider(this));
			this._keyboard = new SecurityCriticalDataClass<HwndKeyboardInputProvider>(new HwndKeyboardInputProvider(this));
			this._layoutHook = new HwndWrapperHook(this.LayoutFilterMessage);
			this._inputHook = new HwndWrapperHook(this.InputFilterMessage);
			this._hwndTargetHook = new HwndWrapperHook(this.HwndTargetFilterMessage);
			this._publicHook = new HwndWrapperHook(this.PublicHooksFilterMessage);
			HwndWrapperHook[] array = new HwndWrapperHook[4];
			array[0] = this._hwndTargetHook;
			array[1] = this._layoutHook;
			array[2] = this._inputHook;
			HwndWrapperHook[] array2 = array;
			if (parameters.HwndSourceHook != null)
			{
				Delegate[] invocationList = parameters.HwndSourceHook.GetInvocationList();
				for (int i = invocationList.Length - 1; i >= 0; i--)
				{
					this._hooks += (HwndSourceHook)invocationList[i];
				}
				array2[3] = this._publicHook;
			}
			this._restoreFocusMode = parameters.RestoreFocusMode;
			this._acquireHwndFocusInMenuMode = parameters.AcquireHwndFocusInMenuMode;
			if (parameters.EffectivePerPixelOpacity)
			{
				parameters.ExtendedWindowStyle |= 524288;
			}
			else
			{
				parameters.ExtendedWindowStyle &= -524289;
			}
			this._constructionParameters = parameters;
			this._hwndWrapper = new HwndWrapper(parameters.WindowClassStyle, parameters.WindowStyle, parameters.ExtendedWindowStyle, parameters.PositionX, parameters.PositionY, parameters.Width, parameters.Height, parameters.WindowName, parameters.ParentWindow, array2);
			this._hwndTarget = new HwndTarget(this._hwndWrapper.Handle);
			this._hwndTarget.UsesPerPixelOpacity = parameters.EffectivePerPixelOpacity;
			if (this._hwndTarget.UsesPerPixelOpacity)
			{
				this._hwndTarget.BackgroundColor = Colors.Transparent;
				UnsafeNativeMethods.CriticalSetWindowTheme(new HandleRef(this, this._hwndWrapper.Handle), "", "");
			}
			this._constructionParameters = null;
			if (!parameters.HasAssignedSize)
			{
				this._sizeToContent = SizeToContent.WidthAndHeight;
			}
			this._adjustSizingForNonClientArea = parameters.AdjustSizingForNonClientArea;
			this._treatAncestorsAsNonClientArea = parameters.TreatAncestorsAsNonClientArea;
			this._weakShutdownHandler = new HwndSource.WeakEventDispatcherShutdown(this, base.Dispatcher);
			this._hwndWrapper.Disposed += this.OnHwndDisposed;
			if (StylusLogic.IsStylusAndTouchSupportEnabled)
			{
				if (StylusLogic.IsPointerStackEnabled)
				{
					this._stylus = new SecurityCriticalDataClass<IStylusInputProvider>(new HwndPointerInputProvider(this));
				}
				else
				{
					this._stylus = new SecurityCriticalDataClass<IStylusInputProvider>(new HwndStylusInputProvider(this));
				}
			}
			this._appCommand = new SecurityCriticalDataClass<HwndAppCommandInputProvider>(new HwndAppCommandInputProvider(this));
			if (parameters.TreatAsInputRoot)
			{
				this._weakPreprocessMessageHandler = new HwndSource.WeakEventPreprocessMessage(this, false);
			}
			base.AddSource();
			if (this._hwndWrapper.Handle != IntPtr.Zero)
			{
				DragDrop.RegisterDropTarget(this._hwndWrapper.Handle);
				this._registeredDropTargetCount++;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0008CA20 File Offset: 0x0008B020
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0008CA2F File Offset: 0x0008B02F
		public void AddHook(HwndSourceHook hook)
		{
			Verify.IsNotNull<HwndSourceHook>(hook, "hook");
			this.CheckDisposed(true);
			if (this._hooks == null)
			{
				this._hwndWrapper.AddHook(this._publicHook);
			}
			this._hooks += hook;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0008CA63 File Offset: 0x0008B063
		public void RemoveHook(HwndSourceHook hook)
		{
			this._hooks -= hook;
			if (this._hooks == null)
			{
				this._hwndWrapper.RemoveHook(this._publicHook);
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0008CA88 File Offset: 0x0008B088
		internal override IInputProvider GetInputProvider(Type inputDevice)
		{
			if (inputDevice == typeof(MouseDevice))
			{
				if (this._mouse == null)
				{
					return null;
				}
				return this._mouse.Value;
			}
			else if (inputDevice == typeof(KeyboardDevice))
			{
				if (this._keyboard == null)
				{
					return null;
				}
				return this._keyboard.Value;
			}
			else
			{
				if (!(inputDevice == typeof(StylusDevice)))
				{
					return null;
				}
				if (this._stylus == null)
				{
					return null;
				}
				return this._stylus.Value;
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0008CB0E File Offset: 0x0008B10E
		internal void ChangeDpi(HwndDpiChangedEventArgs e)
		{
			this.OnDpiChanged(e);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0008CB17 File Offset: 0x0008B117
		internal void ChangeDpi(HwndDpiChangedAfterParentEventArgs e)
		{
			this.OnDpiChangedAfterParent(e);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0008CB20 File Offset: 0x0008B120
		protected virtual void OnDpiChanged(HwndDpiChangedEventArgs e)
		{
			HwndDpiChangedEventHandler dpiChanged = this.DpiChanged;
			if (dpiChanged != null)
			{
				dpiChanged(this, e);
			}
			if (!e.Handled)
			{
				HwndTarget hwndTarget = this._hwndTarget;
				if (hwndTarget != null)
				{
					hwndTarget.OnDpiChanged(e);
				}
				if (this.IsLayoutActive())
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(this.SetLayoutSize));
					base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new DispatcherOperationCallback(PresentationSource.FireContentRendered), this);
					return;
				}
				InputManager.SafeCurrentNotifyHitTestInvalidated();
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0008CB9C File Offset: 0x0008B19C
		private void OnDpiChangedAfterParent(HwndDpiChangedAfterParentEventArgs e)
		{
			if (this._hwndTarget != null)
			{
				HwndDpiChangedEventArgs hwndDpiChangedEventArgs = (HwndDpiChangedEventArgs)e;
				HwndDpiChangedEventHandler dpiChanged = this.DpiChanged;
				if (dpiChanged != null)
				{
					dpiChanged(this, hwndDpiChangedEventArgs);
				}
				if (!hwndDpiChangedEventArgs.Handled)
				{
					HwndTarget hwndTarget = this._hwndTarget;
					if (hwndTarget != null)
					{
						hwndTarget.OnDpiChangedAfterParent(e);
					}
				}
				if (this.IsLayoutActive())
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(this.SetLayoutSize));
					base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new DispatcherOperationCallback(PresentationSource.FireContentRendered), this);
					return;
				}
				InputManager.SafeCurrentNotifyHitTestInvalidated();
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600036A RID: 874 RVA: 0x0008CC28 File Offset: 0x0008B228
		// (remove) Token: 0x0600036B RID: 875 RVA: 0x0008CC60 File Offset: 0x0008B260
		public event EventHandler Disposed;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600036C RID: 876 RVA: 0x0008CC98 File Offset: 0x0008B298
		// (remove) Token: 0x0600036D RID: 877 RVA: 0x0008CCD0 File Offset: 0x0008B2D0
		public event EventHandler SizeToContentChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600036E RID: 878 RVA: 0x0008CD08 File Offset: 0x0008B308
		// (remove) Token: 0x0600036F RID: 879 RVA: 0x0008CD40 File Offset: 0x0008B340
		public event HwndDpiChangedEventHandler DpiChanged;

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0008CD75 File Offset: 0x0008B375
		public override bool IsDisposed
		{
			get
			{
				return this._isDisposed;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0008CD7D File Offset: 0x0008B37D
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0008CD94 File Offset: 0x0008B394
		public override Visual RootVisual
		{
			get
			{
				if (this._isDisposed)
				{
					return null;
				}
				return this._rootVisual.Value;
			}
			set
			{
				this.CheckDisposed(true);
				this.RootVisualInternal = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0008CDA4 File Offset: 0x0008B3A4
		private Visual RootVisualInternal
		{
			set
			{
				if (this._rootVisual.Value != value)
				{
					Visual value2 = this._rootVisual.Value;
					if (value != null)
					{
						this._rootVisual.Value = value;
						if (this._rootVisual.Value is UIElement)
						{
							((UIElement)this._rootVisual.Value).LayoutUpdated += this.OnLayoutUpdated;
						}
						if (this._hwndTarget != null && !this._hwndTarget.IsDisposed)
						{
							this._hwndTarget.RootVisual = this._rootVisual.Value;
						}
						UIElement.PropagateResumeLayout(null, value);
					}
					else
					{
						this._rootVisual.Value = null;
						if (this._hwndTarget != null && !this._hwndTarget.IsDisposed)
						{
							this._hwndTarget.RootVisual = null;
						}
					}
					if (value2 != null)
					{
						if (value2 is UIElement)
						{
							((UIElement)value2).LayoutUpdated -= this.OnLayoutUpdated;
						}
						UIElement.PropagateSuspendLayout(value2);
					}
					base.RootChanged(value2, this._rootVisual.Value);
					if (this.IsLayoutActive())
					{
						this.SetLayoutSize();
						base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new DispatcherOperationCallback(PresentationSource.FireContentRendered), this);
					}
					else
					{
						InputManager.SafeCurrentNotifyHitTestInvalidated();
					}
					if (this._keyboard != null)
					{
						this._keyboard.Value.OnRootChanged(value2, this._rootVisual.Value);
					}
				}
				if (value != null && this._hwndTarget != null && !this._hwndTarget.IsDisposed && EventMap.HasListeners)
				{
					this._hwndTarget.EnsureAutomationPeer(value);
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0008CF2A File Offset: 0x0008B52A
		public IEnumerable<IKeyboardInputSink> ChildKeyboardInputSinks
		{
			get
			{
				if (this._keyboardInputSinkChildren != null)
				{
					foreach (IKeyboardInputSite keyboardInputSite in this._keyboardInputSinkChildren)
					{
						yield return keyboardInputSite.Sink;
					}
					List<HwndSourceKeyboardInputSite>.Enumerator enumerator = default(List<HwndSourceKeyboardInputSite>.Enumerator);
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0008CF3A File Offset: 0x0008B53A
		public static HwndSource FromHwnd(IntPtr hwnd)
		{
			return HwndSource.CriticalFromHwnd(hwnd);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0008CF44 File Offset: 0x0008B544
		internal static HwndSource CriticalFromHwnd(IntPtr hwnd)
		{
			if (hwnd == IntPtr.Zero)
			{
				throw new ArgumentException(SR.Get("NullHwnd"));
			}
			HwndSource result = null;
			foreach (object obj in PresentationSource.CriticalCurrentSources)
			{
				HwndSource hwndSource = ((PresentationSource)obj) as HwndSource;
				if (hwndSource != null && hwndSource.CriticalHandle == hwnd)
				{
					if (!hwndSource.IsDisposed)
					{
						result = hwndSource;
						break;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0008CFD8 File Offset: 0x0008B5D8
		public new HwndTarget CompositionTarget
		{
			get
			{
				if (this._isDisposed)
				{
					return null;
				}
				if (this._hwndTarget != null && this._hwndTarget.IsDisposed)
				{
					return null;
				}
				return this._hwndTarget;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0008D001 File Offset: 0x0008B601
		protected override CompositionTarget GetCompositionTargetCore()
		{
			return this.CompositionTarget;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0008D009 File Offset: 0x0008B609
		internal override void OnEnterMenuMode()
		{
			this.IsInExclusiveMenuMode = !this._acquireHwndFocusInMenuMode;
			if (this.IsInExclusiveMenuMode)
			{
				this._weakMenuModeMessageHandler = new HwndSource.WeakEventPreprocessMessage(this, true);
				UnsafeNativeMethods.HideCaret(new HandleRef(this, IntPtr.Zero));
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0008D040 File Offset: 0x0008B640
		internal override void OnLeaveMenuMode()
		{
			if (this.IsInExclusiveMenuMode)
			{
				this._weakMenuModeMessageHandler.Dispose();
				this._weakMenuModeMessageHandler = null;
				UnsafeNativeMethods.ShowCaret(new HandleRef(this, IntPtr.Zero));
			}
			this.IsInExclusiveMenuMode = false;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0008D074 File Offset: 0x0008B674
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0008D07C File Offset: 0x0008B67C
		internal bool IsInExclusiveMenuMode { get; private set; }

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600037D RID: 893 RVA: 0x0008D088 File Offset: 0x0008B688
		// (remove) Token: 0x0600037E RID: 894 RVA: 0x0008D0C0 File Offset: 0x0008B6C0
		public event AutoResizedEventHandler AutoResized;

		// Token: 0x0600037F RID: 895 RVA: 0x0008D0F8 File Offset: 0x0008B6F8
		private void OnLayoutUpdated(object obj, EventArgs args)
		{
			UIElement uielement = this._rootVisual.Value as UIElement;
			if (uielement != null)
			{
				Size renderSize = uielement.RenderSize;
				if (this._previousSize == null || !DoubleUtil.AreClose(this._previousSize.Value.Width, renderSize.Width) || !DoubleUtil.AreClose(this._previousSize.Value.Height, renderSize.Height))
				{
					this._previousSize = new Size?(renderSize);
					if (this._sizeToContent != SizeToContent.Manual && !this._isWindowInMinimizeState)
					{
						this.Resize(renderSize);
					}
				}
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0008D194 File Offset: 0x0008B794
		private void Resize(Size newSize)
		{
			try
			{
				this._myOwnUpdate = true;
				if (this.IsUsable)
				{
					NativeMethods.RECT rect = this.AdjustWindowSize(newSize);
					int cx = rect.right - rect.left;
					int cy = rect.bottom - rect.top;
					UnsafeNativeMethods.SetWindowPos(new HandleRef(this, this._hwndWrapper.Handle), new HandleRef(null, IntPtr.Zero), 0, 0, cx, cy, 22);
					if (this.AutoResized != null)
					{
						this.AutoResized(this, new AutoResizedEventArgs(newSize));
					}
				}
			}
			finally
			{
				this._myOwnUpdate = false;
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0008D230 File Offset: 0x0008B830
		internal void ShowSystemMenu()
		{
			IntPtr ancestor = UnsafeNativeMethods.GetAncestor(new HandleRef(this, this.CriticalHandle), 2);
			UnsafeNativeMethods.PostMessage(new HandleRef(this, ancestor), WindowMessage.WM_SYSCOMMAND, new IntPtr(61696), new IntPtr(32));
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0008D274 File Offset: 0x0008B874
		internal Point TransformToDevice(Point pt)
		{
			return this._hwndTarget.TransformToDevice.Transform(pt);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0008D298 File Offset: 0x0008B898
		internal Point TransformFromDevice(Point pt)
		{
			return this._hwndTarget.TransformFromDevice.Transform(pt);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0008D2BC File Offset: 0x0008B8BC
		private NativeMethods.RECT AdjustWindowSize(Size newSize)
		{
			Point point = this.TransformToDevice(new Point(newSize.Width, newSize.Height));
			this.RoundDeviceSize(ref point);
			NativeMethods.RECT result = new NativeMethods.RECT(0, 0, (int)point.X, (int)point.Y);
			if (!this._adjustSizingForNonClientArea && !this.UsesPerPixelOpacity)
			{
				int dwStyle = NativeMethods.IntPtrToInt32((IntPtr)SafeNativeMethods.GetWindowStyle(new HandleRef(this, this._hwndWrapper.Handle), false));
				int dwExStyle = NativeMethods.IntPtrToInt32((IntPtr)SafeNativeMethods.GetWindowStyle(new HandleRef(this, this._hwndWrapper.Handle), true));
				SafeNativeMethods.AdjustWindowRectEx(ref result, dwStyle, false, dwExStyle);
			}
			return result;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0008D364 File Offset: 0x0008B964
		private void RoundDeviceSize(ref Point size)
		{
			UIElement uielement = this._rootVisual.Value as UIElement;
			if (uielement != null && uielement.SnapsToDevicePixels)
			{
				size = new Point((double)DoubleUtil.DoubleToInt(size.X), (double)DoubleUtil.DoubleToInt(size.Y));
				return;
			}
			size = new Point(Math.Ceiling(size.X), Math.Ceiling(size.Y));
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0008D3D2 File Offset: 0x0008B9D2
		public IntPtr Handle
		{
			get
			{
				return this.CriticalHandle;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0008D3DA File Offset: 0x0008B9DA
		internal IntPtr CriticalHandle
		{
			[FriendAccessAllowed]
			get
			{
				if (this._hwndWrapper != null)
				{
					return this._hwndWrapper.Handle;
				}
				return IntPtr.Zero;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0008D3F5 File Offset: 0x0008B9F5
		internal HwndWrapper HwndWrapper
		{
			get
			{
				return this._hwndWrapper;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0008D3FD File Offset: 0x0008B9FD
		internal bool HasCapture
		{
			get
			{
				return SafeNativeMethods.GetCapture() == this.CriticalHandle;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0008D40F File Offset: 0x0008BA0F
		internal bool IsHandleNull
		{
			get
			{
				return this._hwndWrapper.Handle == IntPtr.Zero;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0008D426 File Offset: 0x0008BA26
		public HandleRef CreateHandleRef()
		{
			return new HandleRef(this, this.Handle);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0008D434 File Offset: 0x0008BA34
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0008D444 File Offset: 0x0008BA44
		public SizeToContent SizeToContent
		{
			get
			{
				this.CheckDisposed(true);
				return this._sizeToContent;
			}
			set
			{
				this.CheckDisposed(true);
				if (!HwndSource.IsValidSizeToContent(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(SizeToContent));
				}
				if (this._sizeToContent == value)
				{
					return;
				}
				this._sizeToContent = value;
				if (this.IsLayoutActive())
				{
					this.SetLayoutSize();
				}
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0008D495 File Offset: 0x0008BA95
		private bool IsLayoutActive()
		{
			return this._rootVisual.Value is UIElement && this._hwndTarget != null && !this._hwndTarget.IsDisposed;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0008D4C4 File Offset: 0x0008BAC4
		private void SetLayoutSize()
		{
			UIElement uielement = this._rootVisual.Value as UIElement;
			if (uielement == null)
			{
				return;
			}
			uielement.InvalidateMeasure();
			bool flag = EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
			long num = 0L;
			if (this._sizeToContent == SizeToContent.WidthAndHeight)
			{
				Size availableSize = new Size(double.PositiveInfinity, double.PositiveInfinity);
				if (flag)
				{
					num = this._hwndWrapper.Handle.ToInt64();
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
					{
						num,
						EventTrace.LayoutSource.HwndSource_SetLayoutSize
					});
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
				}
				uielement.Measure(availableSize);
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
				}
				uielement.Arrange(new Rect(default(Point), uielement.DesiredSize));
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
				}
			}
			else
			{
				Size sizeFromHwnd = this.GetSizeFromHwnd();
				Size size = new Size((this._sizeToContent == SizeToContent.Width) ? double.PositiveInfinity : sizeFromHwnd.Width, (this._sizeToContent == SizeToContent.Height) ? double.PositiveInfinity : sizeFromHwnd.Height);
				if (flag)
				{
					num = this._hwndWrapper.Handle.ToInt64();
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
					{
						num,
						EventTrace.LayoutSource.HwndSource_SetLayoutSize
					});
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
				}
				uielement.Measure(size);
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num);
				}
				if (this._sizeToContent == SizeToContent.Width)
				{
					size = new Size(uielement.DesiredSize.Width, sizeFromHwnd.Height);
				}
				else if (this._sizeToContent == SizeToContent.Height)
				{
					size = new Size(sizeFromHwnd.Width, uielement.DesiredSize.Height);
				}
				else
				{
					size = sizeFromHwnd;
				}
				uielement.Arrange(new Rect(default(Point), size));
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
				}
			}
			uielement.UpdateLayout();
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0008D7AE File Offset: 0x0008BDAE
		public bool UsesPerPixelOpacity
		{
			get
			{
				this.CheckDisposed(true);
				HwndTarget compositionTarget = this.CompositionTarget;
				return this._hwndTarget != null && this._hwndTarget.UsesPerPixelOpacity;
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0008D7D4 File Offset: 0x0008BDD4
		private Size GetSizeFromHwnd()
		{
			NativeMethods.RECT rect = new NativeMethods.RECT(0, 0, 0, 0);
			if (this._adjustSizingForNonClientArea)
			{
				this.GetNonClientRect(ref rect);
			}
			else
			{
				SafeNativeMethods.GetClientRect(new HandleRef(this, this._hwndWrapper.Handle), ref rect);
			}
			Point point = this.TransformFromDevice(new Point((double)(rect.right - rect.left), (double)(rect.bottom - rect.top)));
			return new Size(point.X, point.Y);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0008D854 File Offset: 0x0008BE54
		private IntPtr HwndTargetFilterMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (this.IsUsable)
			{
				HwndTarget hwndTarget = this._hwndTarget;
				if (hwndTarget != null)
				{
					intPtr = hwndTarget.HandleMessage((WindowMessage)msg, wParam, lParam);
					if (intPtr != IntPtr.Zero)
					{
						handled = true;
					}
				}
			}
			return intPtr;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0008D898 File Offset: 0x0008BE98
		private IntPtr LayoutFilterMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr zero = IntPtr.Zero;
			UIElement uielement = this._rootVisual.Value as UIElement;
			if (this.IsUsable && uielement != null)
			{
				if (msg <= 70)
				{
					if (msg != 5)
					{
						if (msg == 70)
						{
							this.Process_WM_WINDOWPOSCHANGING(uielement, hwnd, (WindowMessage)msg, wParam, lParam);
						}
					}
					else
					{
						this.Process_WM_SIZE(uielement, hwnd, (WindowMessage)msg, wParam, lParam);
					}
				}
				else if (msg != 274)
				{
					if (msg == 532)
					{
						this.DisableSizeToContent(uielement, hwnd);
					}
				}
				else
				{
					int num = NativeMethods.IntPtrToInt32(wParam) & 65520;
					if (num == 61488 || num == 61440)
					{
						this.DisableSizeToContent(uielement, hwnd);
					}
				}
			}
			if (!handled && (this._constructionParameters != null || this.IsUsable))
			{
				bool flag = (this._constructionParameters != null) ? ((HwndSourceParameters)this._constructionParameters).EffectivePerPixelOpacity : this._hwndTarget.UsesPerPixelOpacity;
				if (msg == 131 && flag)
				{
					if (wParam == IntPtr.Zero)
					{
						zero = IntPtr.Zero;
						handled = true;
					}
					else
					{
						zero = IntPtr.Zero;
						handled = true;
					}
				}
			}
			return zero;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0008D9A8 File Offset: 0x0008BFA8
		private void Process_WM_WINDOWPOSCHANGING(UIElement rootUIElement, IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam)
		{
			if (!this._myOwnUpdate && this.SizeToContent != SizeToContent.Manual)
			{
				NativeMethods.RECT rect = this.AdjustWindowSize(rootUIElement.RenderSize);
				int num = rect.right - rect.left;
				int num2 = rect.bottom - rect.top;
				NativeMethods.WINDOWPOS windowpos = (NativeMethods.WINDOWPOS)UnsafeNativeMethods.PtrToStructure(lParam, typeof(NativeMethods.WINDOWPOS));
				bool flag = false;
				if ((windowpos.flags & 1) == 1)
				{
					NativeMethods.RECT rect2 = new NativeMethods.RECT(0, 0, 0, 0);
					SafeNativeMethods.GetWindowRect(new HandleRef(this, this._hwndWrapper.Handle), ref rect2);
					if (num != rect2.right - rect2.left || num2 != rect2.bottom - rect2.top)
					{
						windowpos.flags &= -2;
						windowpos.cx = num;
						windowpos.cy = num2;
						flag = true;
					}
				}
				else
				{
					bool flag2 = this.SizeToContent != SizeToContent.Height;
					bool flag3 = this.SizeToContent != SizeToContent.Width;
					if (flag2 && windowpos.cx != num)
					{
						windowpos.cx = num;
						flag = true;
					}
					if (flag3 && windowpos.cy != num2)
					{
						windowpos.cy = num2;
						flag = true;
					}
				}
				if (flag)
				{
					Marshal.StructureToPtr<NativeMethods.WINDOWPOS>(windowpos, lParam, true);
				}
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0008DADC File Offset: 0x0008C0DC
		private void Process_WM_SIZE(UIElement rootUIElement, IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam)
		{
			int num = NativeMethods.SignedLOWORD(lParam);
			int num2 = NativeMethods.SignedHIWORD(lParam);
			Point point = new Point((double)num, (double)num2);
			bool flag = EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
			long num3 = 0L;
			this._isWindowInMinimizeState = (NativeMethods.IntPtrToInt32(wParam) == 1);
			if (!this._myOwnUpdate && this._sizeToContent != SizeToContent.WidthAndHeight && !this._isWindowInMinimizeState)
			{
				Point pt = new Point(point.X, point.Y);
				if (this._adjustSizingForNonClientArea)
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(0, 0, (int)point.X, (int)point.Y);
					this.GetNonClientRect(ref rect);
					pt.X = (double)rect.Width;
					pt.Y = (double)rect.Height;
				}
				pt = this.TransformFromDevice(pt);
				Size size = new Size((this._sizeToContent == SizeToContent.Width) ? double.PositiveInfinity : pt.X, (this._sizeToContent == SizeToContent.Height) ? double.PositiveInfinity : pt.Y);
				if (this._adjustSizingForNonClientArea)
				{
					rootUIElement.InvalidateMeasure();
				}
				if (flag)
				{
					num3 = this._hwndWrapper.Handle.ToInt64();
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, new object[]
					{
						num3,
						EventTrace.LayoutSource.HwndSource_WMSIZE
					});
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num3);
				}
				rootUIElement.Measure(size);
				if (this._sizeToContent == SizeToContent.Width)
				{
					size = new Size(rootUIElement.DesiredSize.Width, pt.Y);
				}
				else if (this._sizeToContent == SizeToContent.Height)
				{
					size = new Size(pt.X, rootUIElement.DesiredSize.Height);
				}
				else
				{
					size = new Size(pt.X, pt.Y);
				}
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMeasureEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, num3);
				}
				rootUIElement.Arrange(new Rect(default(Point), size));
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientArrangeEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info, 1);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientLayoutEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordLayout, EventTrace.Level.Info);
				}
				rootUIElement.UpdateLayout();
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0008DD5C File Offset: 0x0008C35C
		private void DisableSizeToContent(UIElement rootUIElement, IntPtr hwnd)
		{
			if (this._sizeToContent != SizeToContent.Manual)
			{
				this._sizeToContent = SizeToContent.Manual;
				Size sizeFromHwnd = this.GetSizeFromHwnd();
				rootUIElement.Measure(sizeFromHwnd);
				rootUIElement.Arrange(new Rect(default(Point), sizeFromHwnd));
				rootUIElement.UpdateLayout();
				if (this.SizeToContentChanged != null)
				{
					this.SizeToContentChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0008DDBC File Offset: 0x0008C3BC
		private void GetNonClientRect(ref NativeMethods.RECT rc)
		{
			IntPtr handle = IntPtr.Zero;
			if (this._treatAncestorsAsNonClientArea)
			{
				handle = UnsafeNativeMethods.GetAncestor(new HandleRef(this, this.CriticalHandle), 2);
			}
			else
			{
				handle = this.CriticalHandle;
			}
			SafeNativeMethods.GetWindowRect(new HandleRef(this, handle), ref rc);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0008DE00 File Offset: 0x0008C400
		private IntPtr InputFilterMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr result = IntPtr.Zero;
			if (!this._isDisposed && this._stylus != null && !handled)
			{
				result = this._stylus.Value.FilterMessage(hwnd, (WindowMessage)msg, wParam, lParam, ref handled);
			}
			if (!this._isDisposed && this._mouse != null && !handled)
			{
				result = this._mouse.Value.FilterMessage(hwnd, (WindowMessage)msg, wParam, lParam, ref handled);
			}
			if (!this._isDisposed && this._keyboard != null && !handled)
			{
				result = this._keyboard.Value.FilterMessage(hwnd, (WindowMessage)msg, wParam, lParam, ref handled);
				if (msg - 256 <= 7)
				{
					this._lastKeyboardMessage = default(MSG);
				}
			}
			if (!this._isDisposed && this._appCommand != null && !handled)
			{
				result = this._appCommand.Value.FilterMessage(hwnd, (WindowMessage)msg, wParam, lParam, ref handled);
			}
			return result;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0008DEE0 File Offset: 0x0008C4E0
		private IntPtr PublicHooksFilterMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr result = IntPtr.Zero;
			if (this._hooks != null)
			{
				Delegate[] invocationList = this._hooks.GetInvocationList();
				for (int i = invocationList.Length - 1; i >= 0; i--)
				{
					result = ((HwndSourceHook)invocationList[i])(hwnd, msg, wParam, lParam, ref handled);
					if (handled)
					{
						break;
					}
				}
			}
			if (msg != 2)
			{
				if (msg == 130)
				{
					this.OnNoMoreWindowMessages();
				}
			}
			else
			{
				this.DisposeStylusInputProvider();
			}
			return result;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0008DF4E File Offset: 0x0008C54E
		private void DisposeStylusInputProvider()
		{
			if (this._stylus != null)
			{
				SecurityCriticalDataClass<IStylusInputProvider> stylus = this._stylus;
				this._stylus = null;
				stylus.Value.Dispose();
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0008DF70 File Offset: 0x0008C570
		private void OnPreprocessMessageThunk(ref MSG msg, ref bool handled)
		{
			if (handled)
			{
				return;
			}
			WindowMessage message = (WindowMessage)msg.message;
			if (message - WindowMessage.WM_KEYFIRST <= 7)
			{
				HwndSource.MSGDATA msgdata = new HwndSource.MSGDATA();
				msgdata.msg = msg;
				msgdata.handled = handled;
				object obj = Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Send, new DispatcherOperationCallback(this.OnPreprocessMessage), msgdata);
				if (obj != null)
				{
					handled = (bool)obj;
				}
				msg = msgdata.msg;
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0008DFE0 File Offset: 0x0008C5E0
		private object OnPreprocessMessage(object param)
		{
			HwndSource.MSGDATA msgdata = (HwndSource.MSGDATA)param;
			if (!((IKeyboardInputSink)this).HasFocusWithin() && !this.IsInExclusiveMenuMode)
			{
				return msgdata.handled;
			}
			ModifierKeys systemModifierKeys = HwndKeyboardInputProvider.GetSystemModifierKeys();
			switch (msgdata.msg.message)
			{
			case 256:
			case 260:
			{
				HwndSource._eatCharMessages = true;
				DispatcherOperation dispatcherOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(HwndSource.RestoreCharMessages), null);
				base.Dispatcher.CriticalRequestProcessing(true);
				msgdata.handled = this.CriticalTranslateAccelerator(ref msgdata.msg, systemModifierKeys);
				if (!msgdata.handled)
				{
					HwndSource._eatCharMessages = false;
					dispatcherOperation.Abort();
				}
				if (this.IsInExclusiveMenuMode)
				{
					if (!msgdata.handled)
					{
						UnsafeNativeMethods.TranslateMessage(ref msgdata.msg);
					}
					msgdata.handled = true;
				}
				break;
			}
			case 257:
			case 261:
				msgdata.handled = this.CriticalTranslateAccelerator(ref msgdata.msg, systemModifierKeys);
				if (this.IsInExclusiveMenuMode)
				{
					msgdata.handled = true;
				}
				break;
			case 258:
			case 259:
			case 262:
			case 263:
				if (!HwndSource._eatCharMessages)
				{
					msgdata.handled = ((IKeyboardInputSink)this).TranslateChar(ref msgdata.msg, systemModifierKeys);
					if (!msgdata.handled)
					{
						msgdata.handled = ((IKeyboardInputSink)this).OnMnemonic(ref msgdata.msg, systemModifierKeys);
					}
					if (!msgdata.handled)
					{
						this._keyboard.Value.ProcessTextInputAction(msgdata.msg.hwnd, (WindowMessage)msgdata.msg.message, msgdata.msg.wParam, msgdata.msg.lParam, ref msgdata.handled);
					}
				}
				if (this.IsInExclusiveMenuMode)
				{
					if (!msgdata.handled)
					{
						SafeNativeMethods.MessageBeep(0);
					}
					msgdata.handled = true;
				}
				break;
			}
			return msgdata.handled;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0008E1A8 File Offset: 0x0008C7A8
		protected IKeyboardInputSite RegisterKeyboardInputSinkCore(IKeyboardInputSink sink)
		{
			this.CheckDisposed(true);
			if (sink == null)
			{
				throw new ArgumentNullException("sink");
			}
			if (sink.KeyboardInputSite != null)
			{
				throw new ArgumentException(SR.Get("KeyboardSinkAlreadyOwned"));
			}
			HwndSourceKeyboardInputSite hwndSourceKeyboardInputSite = new HwndSourceKeyboardInputSite(this, sink);
			if (this._keyboardInputSinkChildren == null)
			{
				this._keyboardInputSinkChildren = new List<HwndSourceKeyboardInputSite>();
			}
			this._keyboardInputSinkChildren.Add(hwndSourceKeyboardInputSite);
			return hwndSourceKeyboardInputSite;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0008E20A File Offset: 0x0008C80A
		IKeyboardInputSite IKeyboardInputSink.RegisterKeyboardInputSink(IKeyboardInputSink sink)
		{
			return this.RegisterKeyboardInputSinkCore(sink);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0008E213 File Offset: 0x0008C813
		protected virtual bool TranslateAcceleratorCore(ref MSG msg, ModifierKeys modifiers)
		{
			return this.CriticalTranslateAccelerator(ref msg, modifiers);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0008E21D File Offset: 0x0008C81D
		bool IKeyboardInputSink.TranslateAccelerator(ref MSG msg, ModifierKeys modifiers)
		{
			return this.TranslateAcceleratorCore(ref msg, modifiers);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0008E228 File Offset: 0x0008C828
		protected virtual bool TabIntoCore(TraversalRequest request)
		{
			bool result = false;
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			UIElement uielement = this._rootVisual.Value as UIElement;
			if (uielement != null)
			{
				result = uielement.MoveFocus(request);
			}
			return result;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0008E262 File Offset: 0x0008C862
		bool IKeyboardInputSink.TabInto(TraversalRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.TabIntoCore(request);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0008E279 File Offset: 0x0008C879
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0008E281 File Offset: 0x0008C881
		protected IKeyboardInputSite KeyboardInputSiteCore
		{
			get
			{
				return this._keyboardInputSite;
			}
			set
			{
				this._keyboardInputSite = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0008E28A File Offset: 0x0008C88A
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0008E292 File Offset: 0x0008C892
		IKeyboardInputSite IKeyboardInputSink.KeyboardInputSite
		{
			get
			{
				return this.KeyboardInputSiteCore;
			}
			set
			{
				this.KeyboardInputSiteCore = value;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0008E29C File Offset: 0x0008C89C
		protected virtual bool OnMnemonicCore(ref MSG msg, ModifierKeys modifiers)
		{
			WindowMessage message = (WindowMessage)msg.message;
			if (message - WindowMessage.WM_CHAR > 1)
			{
				if (message - WindowMessage.WM_SYSCHAR > 1)
				{
					throw new ArgumentException(SR.Get("OnlyAcceptsKeyMessages"));
				}
				string text = new string((char)((int)msg.wParam), 1);
				if (text != null && text.Length > 0)
				{
					DependencyObject dependencyObject = Keyboard.FocusedElement as DependencyObject;
					HwndSource hwndSource = (dependencyObject == null) ? null : (PresentationSource.CriticalFromVisual(dependencyObject) as HwndSource);
					if (hwndSource != null && hwndSource != this && this.IsInExclusiveMenuMode)
					{
						return ((IKeyboardInputSink)hwndSource).OnMnemonic(ref msg, modifiers);
					}
					if (AccessKeyManager.IsKeyRegistered(this, text))
					{
						AccessKeyManager.ProcessKey(this, text, false);
						return true;
					}
				}
			}
			this._lastKeyboardMessage = msg;
			if (this._keyboardInputSinkChildren != null && !this.IsInExclusiveMenuMode)
			{
				using (List<HwndSourceKeyboardInputSite>.Enumerator enumerator = this._keyboardInputSinkChildren.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((IKeyboardInputSite)enumerator.Current).Sink.OnMnemonic(ref msg, modifiers))
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0008E3B4 File Offset: 0x0008C9B4
		bool IKeyboardInputSink.OnMnemonic(ref MSG msg, ModifierKeys modifiers)
		{
			return this.OnMnemonicCore(ref msg, modifiers);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0008E3C0 File Offset: 0x0008C9C0
		protected virtual bool TranslateCharCore(ref MSG msg, ModifierKeys modifiers)
		{
			if (this.HasFocus || this.IsInExclusiveMenuMode)
			{
				return false;
			}
			IKeyboardInputSink childSinkWithFocus = this.ChildSinkWithFocus;
			return childSinkWithFocus != null && childSinkWithFocus.TranslateChar(ref msg, modifiers);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0008E3F3 File Offset: 0x0008C9F3
		bool IKeyboardInputSink.TranslateChar(ref MSG msg, ModifierKeys modifiers)
		{
			return this.TranslateCharCore(ref msg, modifiers);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0008E400 File Offset: 0x0008CA00
		protected virtual bool HasFocusWithinCore()
		{
			if (this.HasFocus)
			{
				return true;
			}
			if (this._keyboardInputSinkChildren == null)
			{
				return false;
			}
			using (List<HwndSourceKeyboardInputSite>.Enumerator enumerator = this._keyboardInputSinkChildren.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((IKeyboardInputSite)enumerator.Current).Sink.HasFocusWithin())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0008E474 File Offset: 0x0008CA74
		bool IKeyboardInputSink.HasFocusWithin()
		{
			return this.HasFocusWithinCore();
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0008E47C File Offset: 0x0008CA7C
		public RestoreFocusMode RestoreFocusMode
		{
			get
			{
				return this._restoreFocusMode;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0008E484 File Offset: 0x0008CA84
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0008E4A7 File Offset: 0x0008CAA7
		public static bool DefaultAcquireHwndFocusInMenuMode
		{
			get
			{
				if (HwndSource._defaultAcquireHwndFocusInMenuMode == null)
				{
					HwndSource._defaultAcquireHwndFocusInMenuMode = new bool?(true);
				}
				return HwndSource._defaultAcquireHwndFocusInMenuMode.Value;
			}
			set
			{
				HwndSource._defaultAcquireHwndFocusInMenuMode = new bool?(value);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0008E4B4 File Offset: 0x0008CAB4
		public bool AcquireHwndFocusInMenuMode
		{
			get
			{
				return this._acquireHwndFocusInMenuMode;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0008E4BC File Offset: 0x0008CABC
		internal void CriticalUnregisterKeyboardInputSink(HwndSourceKeyboardInputSite site)
		{
			if (this._isDisposed)
			{
				return;
			}
			if (this._keyboardInputSinkChildren != null && !this._keyboardInputSinkChildren.Remove(site))
			{
				throw new InvalidOperationException(SR.Get("KeyboardSinkNotAChild"));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0008E4F0 File Offset: 0x0008CAF0
		private IKeyboardInputSink ChildSinkWithFocus
		{
			get
			{
				IKeyboardInputSink result = null;
				if (this._keyboardInputSinkChildren == null)
				{
					return null;
				}
				foreach (IKeyboardInputSite keyboardInputSite in this._keyboardInputSinkChildren)
				{
					if (keyboardInputSite.Sink.HasFocusWithin())
					{
						result = keyboardInputSite.Sink;
						break;
					}
				}
				return result;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0008E560 File Offset: 0x0008CB60
		internal bool CriticalTranslateAccelerator(ref MSG msg, ModifierKeys modifiers)
		{
			WindowMessage message = (WindowMessage)msg.message;
			if (message - WindowMessage.WM_KEYFIRST > 1 && message - WindowMessage.WM_SYSKEYDOWN > 1)
			{
				throw new ArgumentException(SR.Get("OnlyAcceptsKeyMessages"));
			}
			if (this._keyboard == null)
			{
				return false;
			}
			bool flag = false;
			if (HwndSource.PerThreadData.TranslateAcceleratorCallDepth == 0)
			{
				this._lastKeyboardMessage = msg;
				if (this.HasFocus || this.IsInExclusiveMenuMode)
				{
					this._keyboard.Value.ProcessKeyAction(ref msg, ref flag);
					return flag;
				}
				IInputElement forceTarget = (IInputElement)this.ChildSinkWithFocus;
				try
				{
					HwndSource.PerThreadData.TranslateAcceleratorCallDepth++;
					Keyboard.PrimaryDevice.ForceTarget = forceTarget;
					this._keyboard.Value.ProcessKeyAction(ref msg, ref flag);
					return flag;
				}
				finally
				{
					Keyboard.PrimaryDevice.ForceTarget = null;
					HwndSource.PerThreadData.TranslateAcceleratorCallDepth--;
				}
			}
			int virtualKey = HwndKeyboardInputProvider.GetVirtualKey(msg.wParam, msg.lParam);
			int scanCode = HwndKeyboardInputProvider.GetScanCode(msg.wParam, msg.lParam);
			bool isExtendedKey = HwndKeyboardInputProvider.IsExtendedKey(msg.lParam);
			Key key = KeyInterop.KeyFromVirtualKey(virtualKey);
			RoutedEvent routedEvent = null;
			RoutedEvent routedEvent2 = null;
			switch (msg.message)
			{
			case 256:
			case 260:
				routedEvent = Keyboard.PreviewKeyDownEvent;
				routedEvent2 = Keyboard.KeyDownEvent;
				break;
			case 257:
			case 261:
				routedEvent = Keyboard.PreviewKeyUpEvent;
				routedEvent2 = Keyboard.KeyUpEvent;
				break;
			}
			bool hasFocus = this.HasFocus;
			IKeyboardInputSink keyboardInputSink = (hasFocus || this.IsInExclusiveMenuMode) ? null : this.ChildSinkWithFocus;
			IInputElement inputElement = keyboardInputSink as IInputElement;
			if (inputElement == null && hasFocus)
			{
				inputElement = Keyboard.PrimaryDevice.FocusedElement;
				if (inputElement != null && PresentationSource.CriticalFromVisual((DependencyObject)inputElement) != this)
				{
					inputElement = null;
				}
			}
			try
			{
				Keyboard.PrimaryDevice.ForceTarget = (keyboardInputSink as IInputElement);
				if (inputElement != null)
				{
					KeyEventArgs keyEventArgs = new KeyEventArgs(Keyboard.PrimaryDevice, this, msg.time, key);
					keyEventArgs.ScanCode = scanCode;
					keyEventArgs.IsExtendedKey = isExtendedKey;
					keyEventArgs.RoutedEvent = routedEvent;
					inputElement.RaiseEvent(keyEventArgs);
					flag = keyEventArgs.Handled;
				}
				if (!flag)
				{
					KeyEventArgs keyEventArgs2 = new KeyEventArgs(Keyboard.PrimaryDevice, this, msg.time, key);
					keyEventArgs2.ScanCode = scanCode;
					keyEventArgs2.IsExtendedKey = isExtendedKey;
					keyEventArgs2.RoutedEvent = routedEvent2;
					if (inputElement != null)
					{
						inputElement.RaiseEvent(keyEventArgs2);
						flag = keyEventArgs2.Handled;
					}
					if (!flag)
					{
						InputManager.UnsecureCurrent.RaiseTranslateAccelerator(keyEventArgs2);
						flag = keyEventArgs2.Handled;
					}
				}
			}
			finally
			{
				Keyboard.PrimaryDevice.ForceTarget = null;
			}
			return flag;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0008E804 File Offset: 0x0008CE04
		internal static object RestoreCharMessages(object unused)
		{
			HwndSource._eatCharMessages = false;
			return null;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0008E810 File Offset: 0x0008CE10
		internal bool IsRepeatedKeyboardMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam)
		{
			return msg == this._lastKeyboardMessage.message && !(hwnd != this._lastKeyboardMessage.hwnd) && !(wParam != this._lastKeyboardMessage.wParam) && !(lParam != this._lastKeyboardMessage.lParam);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0008E86E File Offset: 0x0008CE6E
		private void OnHwndDisposed(object sender, EventArgs args)
		{
			this._inRealHwndDispose = true;
			this.Dispose();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0008E87D File Offset: 0x0008CE7D
		private void OnNoMoreWindowMessages()
		{
			this._hooks = null;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0008E886 File Offset: 0x0008CE86
		private void OnShutdownFinished(object sender, EventArgs args)
		{
			this.Dispose();
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0008E890 File Offset: 0x0008CE90
		private void Dispose(bool disposing)
		{
			if (disposing && !this._isDisposing)
			{
				this._isDisposing = true;
				if (this.Disposed != null)
				{
					try
					{
						this.Disposed(this, EventArgs.Empty);
					}
					catch
					{
					}
					this.Disposed = null;
				}
				base.ClearContentRenderedListeners();
				this.RootVisualInternal = null;
				base.RemoveSource();
				IKeyboardInputSite keyboardInputSite = ((IKeyboardInputSink)this).KeyboardInputSite;
				if (keyboardInputSite != null)
				{
					keyboardInputSite.Unregister();
					((IKeyboardInputSink)this).KeyboardInputSite = null;
				}
				this._keyboardInputSinkChildren = null;
				if (!this._inRealHwndDispose)
				{
					this.DisposeStylusInputProvider();
				}
				if (this._hwndTarget != null)
				{
					this._hwndTarget.Dispose();
					this._hwndTarget = null;
				}
				if (this._hwndWrapper != null)
				{
					if (this._hwndWrapper.Handle != IntPtr.Zero && this._registeredDropTargetCount > 0)
					{
						DragDrop.RevokeDropTarget(this._hwndWrapper.Handle);
						this._registeredDropTargetCount--;
					}
					this._hwndWrapper.Disposed -= this.OnHwndDisposed;
					if (!this._inRealHwndDispose)
					{
						this._hwndWrapper.Dispose();
					}
				}
				if (this._mouse != null)
				{
					this._mouse.Value.Dispose();
					this._mouse = null;
				}
				if (this._keyboard != null)
				{
					this._keyboard.Value.Dispose();
					this._keyboard = null;
				}
				if (this._appCommand != null)
				{
					this._appCommand.Value.Dispose();
					this._appCommand = null;
				}
				if (this._weakShutdownHandler != null)
				{
					this._weakShutdownHandler.Dispose();
					this._weakShutdownHandler = null;
				}
				if (this._weakPreprocessMessageHandler != null)
				{
					this._weakPreprocessMessageHandler.Dispose();
					this._weakPreprocessMessageHandler = null;
				}
				this._isDisposed = true;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0008EA4C File Offset: 0x0008D04C
		private void CheckDisposed(bool verifyAccess)
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException(null, SR.Get("HwndSourceDisposed"));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0008EA69 File Offset: 0x0008D069
		private bool IsUsable
		{
			get
			{
				return !this._isDisposed && this._hwndTarget != null && !this._hwndTarget.IsDisposed;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0008EA8B File Offset: 0x0008D08B
		private bool HasFocus
		{
			get
			{
				return UnsafeNativeMethods.GetFocus() == this.CriticalHandle;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0008EA9D File Offset: 0x0008D09D
		private static bool IsValidSizeToContent(SizeToContent value)
		{
			return value == SizeToContent.Manual || value == SizeToContent.Width || value == SizeToContent.Height || value == SizeToContent.WidthAndHeight;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0008EAB0 File Offset: 0x0008D0B0
		private static HwndSource.ThreadDataBlob PerThreadData
		{
			get
			{
				object data = Thread.GetData(HwndSource._threadSlot);
				HwndSource.ThreadDataBlob threadDataBlob;
				if (data == null)
				{
					threadDataBlob = new HwndSource.ThreadDataBlob();
					Thread.SetData(HwndSource._threadSlot, threadDataBlob);
				}
				else
				{
					threadDataBlob = (HwndSource.ThreadDataBlob)data;
				}
				return threadDataBlob;
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060003BF RID: 959 RVA: 0x0008EAE8 File Offset: 0x0008D0E8
		// (remove) Token: 0x060003C0 RID: 960 RVA: 0x0008EB20 File Offset: 0x0008D120
		private event HwndSourceHook _hooks;

		// Token: 0x0400046D RID: 1133
		private object _constructionParameters;

		// Token: 0x0400046E RID: 1134
		private bool _isDisposed;

		// Token: 0x0400046F RID: 1135
		private bool _isDisposing;

		// Token: 0x04000470 RID: 1136
		private bool _inRealHwndDispose;

		// Token: 0x04000471 RID: 1137
		private bool _adjustSizingForNonClientArea;

		// Token: 0x04000472 RID: 1138
		private bool _treatAncestorsAsNonClientArea;

		// Token: 0x04000473 RID: 1139
		private bool _myOwnUpdate;

		// Token: 0x04000474 RID: 1140
		private bool _isWindowInMinimizeState;

		// Token: 0x04000475 RID: 1141
		private int _registeredDropTargetCount;

		// Token: 0x04000476 RID: 1142
		private SizeToContent _sizeToContent;

		// Token: 0x04000477 RID: 1143
		private Size? _previousSize;

		// Token: 0x04000478 RID: 1144
		private HwndWrapper _hwndWrapper;

		// Token: 0x04000479 RID: 1145
		private HwndTarget _hwndTarget;

		// Token: 0x0400047A RID: 1146
		private SecurityCriticalDataForSet<Visual> _rootVisual;

		// Token: 0x0400047C RID: 1148
		private SecurityCriticalDataClass<HwndMouseInputProvider> _mouse;

		// Token: 0x0400047D RID: 1149
		private SecurityCriticalDataClass<HwndKeyboardInputProvider> _keyboard;

		// Token: 0x0400047E RID: 1150
		private SecurityCriticalDataClass<IStylusInputProvider> _stylus;

		// Token: 0x0400047F RID: 1151
		private SecurityCriticalDataClass<HwndAppCommandInputProvider> _appCommand;

		// Token: 0x04000480 RID: 1152
		private HwndSource.WeakEventDispatcherShutdown _weakShutdownHandler;

		// Token: 0x04000481 RID: 1153
		private HwndSource.WeakEventPreprocessMessage _weakPreprocessMessageHandler;

		// Token: 0x04000482 RID: 1154
		private HwndSource.WeakEventPreprocessMessage _weakMenuModeMessageHandler;

		// Token: 0x04000483 RID: 1155
		private static LocalDataStoreSlot _threadSlot = Thread.AllocateDataSlot();

		// Token: 0x04000484 RID: 1156
		private RestoreFocusMode _restoreFocusMode;

		// Token: 0x04000485 RID: 1157
		[ThreadStatic]
		private static bool? _defaultAcquireHwndFocusInMenuMode;

		// Token: 0x04000486 RID: 1158
		private bool _acquireHwndFocusInMenuMode;

		// Token: 0x04000487 RID: 1159
		private MSG _lastKeyboardMessage;

		// Token: 0x04000488 RID: 1160
		private List<HwndSourceKeyboardInputSite> _keyboardInputSinkChildren;

		// Token: 0x04000489 RID: 1161
		private IKeyboardInputSite _keyboardInputSite;

		// Token: 0x0400048A RID: 1162
		private HwndWrapperHook _layoutHook;

		// Token: 0x0400048B RID: 1163
		private HwndWrapperHook _inputHook;

		// Token: 0x0400048C RID: 1164
		private HwndWrapperHook _hwndTargetHook;

		// Token: 0x0400048D RID: 1165
		private HwndWrapperHook _publicHook;

		// Token: 0x0400048E RID: 1166
		[ThreadStatic]
		internal static bool _eatCharMessages;

		// Token: 0x02000596 RID: 1430
		private class MSGDATA
		{
			// Token: 0x040025EC RID: 9708
			public MSG msg;

			// Token: 0x040025ED RID: 9709
			public bool handled;
		}

		// Token: 0x02000597 RID: 1431
		private class ThreadDataBlob
		{
			// Token: 0x040025EE RID: 9710
			public int TranslateAcceleratorCallDepth;
		}

		// Token: 0x02000598 RID: 1432
		private class WeakEventDispatcherShutdown : WeakReference
		{
			// Token: 0x06003927 RID: 14631 RVA: 0x0014DAA7 File Offset: 0x0014C0A7
			public WeakEventDispatcherShutdown(HwndSource source, Dispatcher that) : base(source)
			{
				this._that = that;
				this._that.ShutdownFinished += this.OnShutdownFinished;
			}

			// Token: 0x06003928 RID: 14632 RVA: 0x0014DAD0 File Offset: 0x0014C0D0
			public void OnShutdownFinished(object sender, EventArgs e)
			{
				HwndSource hwndSource = this.Target as HwndSource;
				if (hwndSource != null)
				{
					hwndSource.OnShutdownFinished(sender, e);
					return;
				}
				this.Dispose();
			}

			// Token: 0x06003929 RID: 14633 RVA: 0x0014DAFB File Offset: 0x0014C0FB
			public void Dispose()
			{
				if (this._that != null)
				{
					this._that.ShutdownFinished -= this.OnShutdownFinished;
				}
			}

			// Token: 0x040025EF RID: 9711
			private Dispatcher _that;
		}

		// Token: 0x02000599 RID: 1433
		private class WeakEventPreprocessMessage : WeakReference
		{
			// Token: 0x0600392A RID: 14634 RVA: 0x0014DB1C File Offset: 0x0014C11C
			public WeakEventPreprocessMessage(HwndSource source, bool addToFront) : base(source)
			{
				this._addToFront = addToFront;
				this._handler = new ThreadMessageEventHandler(this.OnPreprocessMessage);
				if (addToFront)
				{
					ComponentDispatcher.CriticalAddThreadPreprocessMessageHandlerFirst(this._handler);
					return;
				}
				ComponentDispatcher.ThreadPreprocessMessage += this._handler;
			}

			// Token: 0x0600392B RID: 14635 RVA: 0x0014DB58 File Offset: 0x0014C158
			public void OnPreprocessMessage(ref MSG msg, ref bool handled)
			{
				HwndSource hwndSource = this.Target as HwndSource;
				if (hwndSource != null)
				{
					hwndSource.OnPreprocessMessageThunk(ref msg, ref handled);
					return;
				}
				this.Dispose();
			}

			// Token: 0x0600392C RID: 14636 RVA: 0x0014DB83 File Offset: 0x0014C183
			public void Dispose()
			{
				if (this._addToFront)
				{
					ComponentDispatcher.CriticalRemoveThreadPreprocessMessageHandlerFirst(this._handler);
				}
				else
				{
					ComponentDispatcher.ThreadPreprocessMessage -= this._handler;
				}
				this._handler = null;
			}

			// Token: 0x040025F0 RID: 9712
			private bool _addToFront;

			// Token: 0x040025F1 RID: 9713
			private ThreadMessageEventHandler _handler;
		}
	}
}
