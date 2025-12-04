using System;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Input.StylusPointer;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Win32;
using MS.Win32.Pointer;

namespace System.Windows.Interop
{
	// Token: 0x02000542 RID: 1346
	internal sealed class HwndPointerInputProvider : DispatcherObject, IStylusInputProvider, IInputProvider, IDisposable
	{
		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x00145D1E File Offset: 0x0014431E
		// (set) Token: 0x060036C8 RID: 14024 RVA: 0x00145D26 File Offset: 0x00144326
		internal bool IsWindowEnabled { get; private set; }

		// Token: 0x060036C9 RID: 14025 RVA: 0x00145D30 File Offset: 0x00144330
		internal HwndPointerInputProvider(HwndSource source)
		{
			this._site = new SecurityCriticalDataClass<InputProviderSite>(InputManager.Current.RegisterInputProvider(this));
			this._source = new SecurityCriticalDataClass<HwndSource>(source);
			this._pointerLogic = new SecurityCriticalDataClass<PointerLogic>(StylusLogic.GetCurrentStylusLogicAs<PointerLogic>());
			this._pointerLogic.Value.PlugInManagers[this._source.Value] = new PointerStylusPlugInManager(this._source.Value);
			int windowLong = UnsafeNativeMethods.GetWindowLong(new HandleRef(this, source.CriticalHandle), -16);
			this.IsWindowEnabled = ((windowLong & 134217728) == 0);
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x00145DCC File Offset: 0x001443CC
		~HwndPointerInputProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x00145DFC File Offset: 0x001443FC
		private void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				if (this._site != null)
				{
					this._site.Value.Dispose();
					this._site = null;
				}
				this._pointerLogic.Value.PlugInManagers.Remove(this._source.Value);
			}
			this._disposed = true;
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x00145E5B File Offset: 0x0014445B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x00145E6A File Offset: 0x0014446A
		private uint GetPointerId(IntPtr wParam)
		{
			return (uint)NativeMethods.SignedLOWORD(wParam);
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x00145E74 File Offset: 0x00144474
		private int[] GenerateRawStylusData(PointerData pointerData, PointerTabletDevice tabletDevice)
		{
			int num = tabletDevice.DeviceInfo.SupportedPointerProperties.Length;
			int[] array = new int[(long)num * (long)((ulong)pointerData.Info.historyCount)];
			int[] array2 = Array.Empty<int>();
			if (UnsafeNativeMethods.GetRawPointerDeviceData(pointerData.Info.pointerId, pointerData.Info.historyCount, (uint)num, tabletDevice.DeviceInfo.SupportedPointerProperties, array))
			{
				int num2;
				int num3;
				this.GetOriginOffsetsLogical(out num2, out num3);
				int num4 = tabletDevice.DeviceInfo.SupportedPointerProperties.Length - tabletDevice.DeviceInfo.SupportedButtonPropertyIndex;
				int num5 = (num4 > 0) ? (num - num4 + 1) : num;
				array2 = new int[(long)num5 * (long)((ulong)pointerData.Info.historyCount)];
				int i = 0;
				int num6 = array.Length - num;
				while (i < array2.Length)
				{
					Array.Copy(array, num6, array2, i, num5);
					array2[i + StylusPointDescription.RequiredXIndex] -= num2;
					array2[i + StylusPointDescription.RequiredYIndex] -= num3;
					if (num4 > 0)
					{
						int num7 = i + num5 - 1;
						array2[num7] = 0;
						for (int j = tabletDevice.DeviceInfo.SupportedButtonPropertyIndex; j < num; j++)
						{
							int num8 = array[num6 + j] << j - tabletDevice.DeviceInfo.SupportedButtonPropertyIndex;
							array2[num7] |= num8;
						}
					}
					i += num5;
					num6 -= num;
				}
			}
			return array2;
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x00145FD8 File Offset: 0x001445D8
		private bool ProcessMessage(uint pointerId, RawStylusActions action, int timestamp)
		{
			bool result = false;
			PointerData pointerData = new PointerData(pointerId);
			if (pointerData.IsValid && (pointerData.Info.pointerType == UnsafeNativeMethods.POINTER_INPUT_TYPE.PT_TOUCH || pointerData.Info.pointerType == UnsafeNativeMethods.POINTER_INPUT_TYPE.PT_PEN))
			{
				uint cursorId = 0U;
				if (UnsafeNativeMethods.GetPointerCursorId(pointerId, ref cursorId))
				{
					IntPtr sourceDevice = pointerData.Info.sourceDevice;
					if (!this.UpdateCurrentTabletAndStylus(sourceDevice, cursorId))
					{
						return false;
					}
					if (action == RawStylusActions.Move && !pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INCONTACT) && pointerData.Info.pointerFlags.HasFlag(UnsafeNativeMethods.POINTER_FLAGS.POINTER_FLAG_INRANGE))
					{
						action = RawStylusActions.InAirMove;
					}
					RawStylusInputReport rawStylusInputReport = new RawStylusInputReport(InputMode.Foreground, timestamp, this._source.Value, action, () => this._currentTabletDevice.StylusPointDescription, this._currentTabletDevice.Id, this._currentStylusDevice.Id, this.GenerateRawStylusData(pointerData, this._currentTabletDevice))
					{
						StylusDevice = this._currentStylusDevice.StylusDevice
					};
					PointerStylusPlugInManager pointerStylusPlugInManager;
					if (!this._pointerLogic.Value.InDragDrop && this.IsWindowEnabled && this._pointerLogic.Value.PlugInManagers.TryGetValue(this._source.Value, out pointerStylusPlugInManager))
					{
						pointerStylusPlugInManager.InvokeStylusPluginCollection(rawStylusInputReport);
					}
					this._currentStylusDevice.Update(this, this._source.Value, pointerData, rawStylusInputReport);
					this._currentStylusDevice.UpdateInteractions(rawStylusInputReport);
					InputReportEventArgs input = new InputReportEventArgs(this._currentStylusDevice.StylusDevice, rawStylusInputReport)
					{
						RoutedEvent = InputManager.PreviewInputReportEvent
					};
					InputManager.UnsecureCurrent.ProcessInput(input);
					result = !this._currentStylusDevice.IsPrimary;
				}
			}
			return result;
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x00146184 File Offset: 0x00144784
		private void GetOriginOffsetsLogical(out int originOffsetX, out int originOffsetY)
		{
			Point point = this._source.Value.RootVisual.PointToScreen(new Point(0.0, 0.0));
			MatrixTransform matrixTransform = new MatrixTransform(this._currentTabletDevice.TabletToScreen);
			matrixTransform = (MatrixTransform)matrixTransform.Inverse;
			Point point2 = point * matrixTransform.Matrix;
			originOffsetX = (int)Math.Round(point2.X);
			originOffsetY = (int)Math.Round(point2.Y);
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x00146204 File Offset: 0x00144804
		private bool UpdateCurrentTabletAndStylus(IntPtr deviceId, uint cursorId)
		{
			TabletDeviceCollection tabletDevices = Tablet.TabletDevices;
			PointerTabletDeviceCollection pointerTabletDeviceCollection = (tabletDevices != null) ? tabletDevices.As<PointerTabletDeviceCollection>() : null;
			if (!pointerTabletDeviceCollection.IsValid)
			{
				pointerTabletDeviceCollection.Refresh();
				if (!pointerTabletDeviceCollection.IsValid)
				{
					return false;
				}
			}
			this._currentTabletDevice = ((pointerTabletDeviceCollection != null) ? pointerTabletDeviceCollection.GetByDeviceId(deviceId) : null);
			PointerTabletDevice currentTabletDevice = this._currentTabletDevice;
			this._currentStylusDevice = ((currentTabletDevice != null) ? currentTabletDevice.GetStylusByCursorId(cursorId) : null);
			if (this._currentTabletDevice == null || this._currentStylusDevice == null)
			{
				pointerTabletDeviceCollection.Refresh();
				this._currentTabletDevice = ((pointerTabletDeviceCollection != null) ? pointerTabletDeviceCollection.GetByDeviceId(deviceId) : null);
				PointerTabletDevice currentTabletDevice2 = this._currentTabletDevice;
				this._currentStylusDevice = ((currentTabletDevice2 != null) ? currentTabletDevice2.GetStylusByCursorId(cursorId) : null);
				if (this._currentTabletDevice == null || this._currentStylusDevice == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x001462BC File Offset: 0x001448BC
		IntPtr IStylusInputProvider.FilterMessage(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			handled = false;
			if (PointerLogic.IsEnabled)
			{
				if (msg != WindowMessage.WM_ENABLE)
				{
					switch (msg)
					{
					case WindowMessage.WM_POINTERUPDATE:
						handled = this.ProcessMessage(this.GetPointerId(wParam), RawStylusActions.Move, Environment.TickCount);
						break;
					case WindowMessage.WM_POINTERDOWN:
						handled = this.ProcessMessage(this.GetPointerId(wParam), RawStylusActions.Down, Environment.TickCount);
						break;
					case WindowMessage.WM_POINTERUP:
						handled = this.ProcessMessage(this.GetPointerId(wParam), RawStylusActions.Up, Environment.TickCount);
						break;
					case WindowMessage.WM_POINTERENTER:
						handled = this.ProcessMessage(this.GetPointerId(wParam), RawStylusActions.InRange, Environment.TickCount);
						break;
					case WindowMessage.WM_POINTERLEAVE:
						handled = this.ProcessMessage(this.GetPointerId(wParam), RawStylusActions.OutOfRange, Environment.TickCount);
						break;
					}
				}
				else
				{
					this.IsWindowEnabled = (NativeMethods.IntPtrToInt32(wParam) == 1);
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool ProvidesInputForRootVisual(Visual v)
		{
			return false;
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x00087B63 File Offset: 0x00086163
		public void NotifyDeactivate()
		{
		}

		// Token: 0x040023D0 RID: 9168
		private bool _disposed;

		// Token: 0x040023D1 RID: 9169
		private SecurityCriticalDataClass<HwndSource> _source;

		// Token: 0x040023D2 RID: 9170
		private SecurityCriticalDataClass<InputProviderSite> _site;

		// Token: 0x040023D3 RID: 9171
		private SecurityCriticalDataClass<PointerLogic> _pointerLogic;

		// Token: 0x040023D4 RID: 9172
		private PointerStylusDevice _currentStylusDevice;

		// Token: 0x040023D5 RID: 9173
		private PointerTabletDevice _currentTabletDevice;
	}
}
