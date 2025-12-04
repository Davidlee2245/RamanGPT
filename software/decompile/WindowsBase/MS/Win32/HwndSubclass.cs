using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;
using MS.Internal.Interop;
using MS.Internal.WindowsBase;

namespace MS.Win32
{
	// Token: 0x0200000B RID: 11
	[FriendAccessAllowed]
	internal class HwndSubclass : IDisposable
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00024478 File Offset: 0x00022A78
		static HwndSubclass()
		{
			HwndSubclass.DetachMessage = UnsafeNativeMethods.RegisterWindowMessage("HwndSubclass.DetachMessage");
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle("user32.dll");
			HwndSubclass.DefWndProc = UnsafeNativeMethods.GetProcAddress(new HandleRef(null, moduleHandle), "DefWindowProcW");
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000244C6 File Offset: 0x00022AC6
		internal HwndSubclass(HwndWrapperHook hook)
		{
			if (hook == null)
			{
				throw new ArgumentNullException("hook");
			}
			this._bond = HwndSubclass.Bond.Unattached;
			this._hook = new WeakReference(hook);
			this._gcHandle = GCHandle.Alloc(this);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000244FB File Offset: 0x00022AFB
		public virtual void Dispose()
		{
			this.DisposeImpl(false);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00024505 File Offset: 0x00022B05
		private bool DisposeImpl(bool forceUnhook)
		{
			this._hook = null;
			return this.UnhookWindowProc(forceUnhook);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00024515 File Offset: 0x00022B15
		internal IntPtr Attach(IntPtr hwnd)
		{
			if (this._bond != HwndSubclass.Bond.Unattached)
			{
				throw new InvalidOperationException(SR.Get("HwndSubclassMultipleAttach"));
			}
			return this.CriticalAttach(hwnd);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00024536 File Offset: 0x00022B36
		internal bool Detach(bool force)
		{
			return this.CriticalDetach(force);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00024540 File Offset: 0x00022B40
		internal bool CriticalDetach(bool force)
		{
			bool result;
			if (this._bond == HwndSubclass.Bond.Detached || this._bond == HwndSubclass.Bond.Unattached)
			{
				result = true;
			}
			else
			{
				this._bond = HwndSubclass.Bond.Orphaned;
				result = this.DisposeImpl(force);
			}
			return result;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00024572 File Offset: 0x00022B72
		internal void RequestDetach(bool force)
		{
			if (this._hwndAttached != IntPtr.Zero)
			{
				HwndSubclass.RequestDetach(this._hwndAttached, (IntPtr)this._gcHandle, force);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000245A0 File Offset: 0x00022BA0
		internal static void RequestDetach(IntPtr hwnd, IntPtr subclass, bool force)
		{
			if (hwnd == IntPtr.Zero)
			{
				throw new ArgumentNullException("hwnd");
			}
			if (subclass == IntPtr.Zero)
			{
				throw new ArgumentNullException("subclass");
			}
			int value = force ? 1 : 0;
			UnsafeNativeMethods.UnsafeSendMessage(hwnd, HwndSubclass.DetachMessage, subclass, (IntPtr)value);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000245F8 File Offset: 0x00022BF8
		internal IntPtr SubclassWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam)
		{
			IntPtr result = IntPtr.Zero;
			bool flag = false;
			if (this._bond == HwndSubclass.Bond.Unattached)
			{
				this.HookWindowProc(hwnd, new NativeMethods.WndProc(this.SubclassWndProc), Marshal.GetFunctionPointerForDelegate<NativeMethods.WndProc>(HwndSubclass.DefWndProcStub));
			}
			else if (this._bond == HwndSubclass.Bond.Detached)
			{
				throw new InvalidOperationException();
			}
			IntPtr oldWndProc = this._oldWndProc;
			if (msg == (int)HwndSubclass.DetachMessage)
			{
				if (wParam == IntPtr.Zero || wParam == (IntPtr)this._gcHandle)
				{
					int num = (int)lParam;
					bool force = num > 0;
					result = (this.CriticalDetach(force) ? new IntPtr(1) : IntPtr.Zero);
					flag = (num < 2);
				}
			}
			else
			{
				Dispatcher dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
				if (dispatcher != null && !dispatcher.HasShutdownFinished)
				{
					if (this._dispatcherOperationCallback == null)
					{
						this._dispatcherOperationCallback = new DispatcherOperationCallback(this.DispatcherCallbackOperation);
					}
					if (HwndSubclass._paramDispatcherCallbackOperation == null)
					{
						HwndSubclass._paramDispatcherCallbackOperation = new HwndSubclass.DispatcherOperationCallbackParameter();
					}
					HwndSubclass.DispatcherOperationCallbackParameter paramDispatcherCallbackOperation = HwndSubclass._paramDispatcherCallbackOperation;
					HwndSubclass._paramDispatcherCallbackOperation = null;
					paramDispatcherCallbackOperation.hwnd = hwnd;
					paramDispatcherCallbackOperation.msg = msg;
					paramDispatcherCallbackOperation.wParam = wParam;
					paramDispatcherCallbackOperation.lParam = lParam;
					if (dispatcher.Invoke(DispatcherPriority.Send, this._dispatcherOperationCallback, paramDispatcherCallbackOperation) != null)
					{
						flag = paramDispatcherCallbackOperation.handled;
						result = paramDispatcherCallbackOperation.retVal;
					}
					HwndSubclass._paramDispatcherCallbackOperation = paramDispatcherCallbackOperation;
				}
				if (msg == 130)
				{
					this.CriticalDetach(true);
					flag = false;
				}
			}
			if (!flag)
			{
				result = this.CallOldWindowProc(oldWndProc, hwnd, (WindowMessage)msg, wParam, lParam);
			}
			return result;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0002476C File Offset: 0x00022D6C
		internal IntPtr CriticalAttach(IntPtr hwnd)
		{
			if (hwnd == IntPtr.Zero)
			{
				throw new ArgumentNullException("hwnd");
			}
			if (this._bond != HwndSubclass.Bond.Unattached)
			{
				throw new InvalidOperationException();
			}
			NativeMethods.WndProc newWndProc = new NativeMethods.WndProc(this.SubclassWndProc);
			IntPtr windowLongPtr = UnsafeNativeMethods.GetWindowLongPtr(new HandleRef(this, hwnd), -4);
			this.HookWindowProc(hwnd, newWndProc, windowLongPtr);
			return (IntPtr)this._gcHandle;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000247D0 File Offset: 0x00022DD0
		private object DispatcherCallbackOperation(object o)
		{
			HwndSubclass.DispatcherOperationCallbackParameter dispatcherOperationCallbackParameter = (HwndSubclass.DispatcherOperationCallbackParameter)o;
			dispatcherOperationCallbackParameter.handled = false;
			dispatcherOperationCallbackParameter.retVal = IntPtr.Zero;
			if (this._bond == HwndSubclass.Bond.Attached)
			{
				HwndWrapperHook hwndWrapperHook = this._hook.Target as HwndWrapperHook;
				if (hwndWrapperHook != null)
				{
					dispatcherOperationCallbackParameter.retVal = hwndWrapperHook(dispatcherOperationCallbackParameter.hwnd, dispatcherOperationCallbackParameter.msg, dispatcherOperationCallbackParameter.wParam, dispatcherOperationCallbackParameter.lParam, ref dispatcherOperationCallbackParameter.handled);
				}
			}
			return dispatcherOperationCallbackParameter;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0002483E File Offset: 0x00022E3E
		private IntPtr CallOldWindowProc(IntPtr oldWndProc, IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam)
		{
			return UnsafeNativeMethods.CallWindowProc(oldWndProc, hwnd, (int)msg, wParam, lParam);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0002484C File Offset: 0x00022E4C
		private void HookWindowProc(IntPtr hwnd, NativeMethods.WndProc newWndProc, IntPtr oldWndProc)
		{
			this._hwndAttached = hwnd;
			this._hwndHandleRef = new HandleRef(null, this._hwndAttached);
			this._bond = HwndSubclass.Bond.Attached;
			this._attachedWndProc = newWndProc;
			this._oldWndProc = oldWndProc;
			UnsafeNativeMethods.CriticalSetWindowLong(this._hwndHandleRef, -4, this._attachedWndProc);
			ManagedWndProcTracker.TrackHwndSubclass(this, this._hwndAttached);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000248A8 File Offset: 0x00022EA8
		private bool UnhookWindowProc(bool force)
		{
			if (this._bond == HwndSubclass.Bond.Unattached || this._bond == HwndSubclass.Bond.Detached)
			{
				return true;
			}
			if (!force)
			{
				force = (UnsafeNativeMethods.GetWindowLongWndProc(new HandleRef(this, this._hwndAttached)) == this._attachedWndProc);
			}
			if (!force)
			{
				return false;
			}
			this._bond = HwndSubclass.Bond.Orphaned;
			ManagedWndProcTracker.UnhookHwndSubclass(this);
			try
			{
				UnsafeNativeMethods.CriticalSetWindowLong(this._hwndHandleRef, -4, this._oldWndProc);
			}
			catch (Win32Exception ex)
			{
				if (ex.NativeErrorCode != 1400)
				{
					throw;
				}
			}
			this._bond = HwndSubclass.Bond.Detached;
			this._oldWndProc = IntPtr.Zero;
			this._attachedWndProc = null;
			this._hwndAttached = IntPtr.Zero;
			this._hwndHandleRef = new HandleRef(null, IntPtr.Zero);
			if (this._gcHandle.IsAllocated)
			{
				this._gcHandle.Free();
			}
			return true;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00024980 File Offset: 0x00022F80
		private static IntPtr DefWndProcWrapper(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam)
		{
			return UnsafeNativeMethods.CallWindowProc(HwndSubclass.DefWndProc, hwnd, msg, wParam, lParam);
		}

		// Token: 0x0400079A RID: 1946
		[ThreadStatic]
		private static HwndSubclass.DispatcherOperationCallbackParameter _paramDispatcherCallbackOperation;

		// Token: 0x0400079B RID: 1947
		private DispatcherOperationCallback _dispatcherOperationCallback;

		// Token: 0x0400079C RID: 1948
		internal static readonly WindowMessage DetachMessage;

		// Token: 0x0400079D RID: 1949
		private static NativeMethods.WndProc DefWndProcStub = new NativeMethods.WndProc(HwndSubclass.DefWndProcWrapper);

		// Token: 0x0400079E RID: 1950
		private static IntPtr DefWndProc;

		// Token: 0x0400079F RID: 1951
		private IntPtr _hwndAttached;

		// Token: 0x040007A0 RID: 1952
		private HandleRef _hwndHandleRef;

		// Token: 0x040007A1 RID: 1953
		private NativeMethods.WndProc _attachedWndProc;

		// Token: 0x040007A2 RID: 1954
		private IntPtr _oldWndProc;

		// Token: 0x040007A3 RID: 1955
		private HwndSubclass.Bond _bond;

		// Token: 0x040007A4 RID: 1956
		private GCHandle _gcHandle;

		// Token: 0x040007A5 RID: 1957
		private WeakReference _hook;

		// Token: 0x020002B9 RID: 697
		private class DispatcherOperationCallbackParameter
		{
			// Token: 0x040017C7 RID: 6087
			internal IntPtr hwnd;

			// Token: 0x040017C8 RID: 6088
			internal IntPtr wParam;

			// Token: 0x040017C9 RID: 6089
			internal IntPtr lParam;

			// Token: 0x040017CA RID: 6090
			internal IntPtr retVal;

			// Token: 0x040017CB RID: 6091
			internal int msg;

			// Token: 0x040017CC RID: 6092
			internal bool handled;
		}

		// Token: 0x020002BA RID: 698
		private enum Bond
		{
			// Token: 0x040017CE RID: 6094
			Unattached,
			// Token: 0x040017CF RID: 6095
			Attached,
			// Token: 0x040017D0 RID: 6096
			Detached,
			// Token: 0x040017D1 RID: 6097
			Orphaned
		}
	}
}
