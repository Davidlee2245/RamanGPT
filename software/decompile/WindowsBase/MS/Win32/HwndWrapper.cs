using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.WindowsBase;

namespace MS.Win32
{
	// Token: 0x0200000C RID: 12
	[FriendAccessAllowed]
	internal class HwndWrapper : DispatcherObject, IDisposable
	{
		// Token: 0x06000199 RID: 409 RVA: 0x000249A4 File Offset: 0x00022FA4
		public HwndWrapper(int classStyle, int style, int exStyle, int x, int y, int width, int height, string name, IntPtr parent, HwndWrapperHook[] hooks)
		{
			this._ownerThreadID = new SecurityCriticalDataForSet<int>(Thread.CurrentThread.ManagedThreadId);
			if (hooks != null)
			{
				int i = 0;
				int num = hooks.Length;
				while (i < num)
				{
					if (hooks[i] != null)
					{
						this.AddHook(hooks[i]);
					}
					i++;
				}
			}
			this._wndProc = new SecurityCriticalData<HwndWrapperHook>(new HwndWrapperHook(this.WndProc));
			HwndSubclass hwndSubclass = new HwndSubclass(this._wndProc.Value);
			NativeMethods.WNDCLASSEX_D wndclassex_D = new NativeMethods.WNDCLASSEX_D();
			IntPtr intPtr = UnsafeNativeMethods.CriticalGetStockObject(5);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle(null);
			NativeMethods.WndProc wndProc = new NativeMethods.WndProc(hwndSubclass.SubclassWndProc);
			string arg;
			if (AppDomain.CurrentDomain.FriendlyName != null && 128 <= AppDomain.CurrentDomain.FriendlyName.Length)
			{
				arg = AppDomain.CurrentDomain.FriendlyName.Substring(0, 128);
			}
			else
			{
				arg = AppDomain.CurrentDomain.FriendlyName;
			}
			string arg2;
			if (Thread.CurrentThread.Name != null && 64 <= Thread.CurrentThread.Name.Length)
			{
				arg2 = Thread.CurrentThread.Name.Substring(0, 64);
			}
			else
			{
				arg2 = Thread.CurrentThread.Name;
			}
			this._classAtom = 0;
			string arg3 = Guid.NewGuid().ToString();
			string lpszClassName = string.Format(CultureInfo.InvariantCulture, "HwndWrapper[{0};{1};{2}]", arg, arg2, arg3);
			wndclassex_D.cbSize = Marshal.SizeOf(typeof(NativeMethods.WNDCLASSEX_D));
			wndclassex_D.style = classStyle;
			wndclassex_D.lpfnWndProc = wndProc;
			wndclassex_D.cbClsExtra = 0;
			wndclassex_D.cbWndExtra = 0;
			wndclassex_D.hInstance = moduleHandle;
			wndclassex_D.hIcon = IntPtr.Zero;
			wndclassex_D.hCursor = IntPtr.Zero;
			wndclassex_D.hbrBackground = intPtr;
			wndclassex_D.lpszMenuName = "";
			wndclassex_D.lpszClassName = lpszClassName;
			wndclassex_D.hIconSm = IntPtr.Zero;
			this._classAtom = UnsafeNativeMethods.RegisterClassEx(wndclassex_D);
			this._isInCreateWindow = true;
			try
			{
				this._handle = new SecurityCriticalDataClass<IntPtr>(UnsafeNativeMethods.CreateWindowEx(exStyle, lpszClassName, name, style, x, y, width, height, new HandleRef(null, parent), new HandleRef(null, IntPtr.Zero), new HandleRef(null, IntPtr.Zero), null));
			}
			finally
			{
				this._isInCreateWindow = false;
				if (this._handle == null || this._handle.Value == IntPtr.Zero)
				{
					hwndSubclass.Dispose();
				}
			}
			GC.KeepAlive(wndProc);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00024C24 File Offset: 0x00023224
		~HwndWrapper()
		{
			this.Dispose(false, false);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00024C54 File Offset: 0x00023254
		public virtual void Dispose()
		{
			this.Dispose(true, false);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00024C64 File Offset: 0x00023264
		private void Dispose(bool disposing, bool isHwndBeingDestroyed)
		{
			if (this._isDisposed)
			{
				return;
			}
			if (disposing && this.Disposed != null)
			{
				this.Disposed(this, EventArgs.Empty);
			}
			this._isDisposed = true;
			if (isHwndBeingDestroyed)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(HwndWrapper.UnregisterClass), this._classAtom);
			}
			else if (this._handle != null && this._handle.Value != IntPtr.Zero)
			{
				if (Thread.CurrentThread.ManagedThreadId == this._ownerThreadID.Value)
				{
					HwndWrapper.DestroyWindow(new HwndWrapper.DestroyWindowArgs(this._handle, this._classAtom));
				}
				else
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(HwndWrapper.DestroyWindow), new HwndWrapper.DestroyWindowArgs(this._handle, this._classAtom));
				}
			}
			this._classAtom = 0;
			this._handle = null;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00024D50 File Offset: 0x00023350
		public IntPtr Handle
		{
			get
			{
				SecurityCriticalDataClass<IntPtr> handle = this._handle;
				if (handle != null)
				{
					return handle.Value;
				}
				return IntPtr.Zero;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600019E RID: 414 RVA: 0x00024D74 File Offset: 0x00023374
		// (remove) Token: 0x0600019F RID: 415 RVA: 0x00024DAC File Offset: 0x000233AC
		public event EventHandler Disposed;

		// Token: 0x060001A0 RID: 416 RVA: 0x00024DE1 File Offset: 0x000233E1
		public void AddHook(HwndWrapperHook hook)
		{
			if (this._hooks == null)
			{
				this._hooks = new SecurityCriticalDataClass<WeakReferenceList>(new WeakReferenceList());
			}
			this._hooks.Value.Insert(0, hook);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00024E0E File Offset: 0x0002340E
		internal void AddHookLast(HwndWrapperHook hook)
		{
			if (this._hooks == null)
			{
				this._hooks = new SecurityCriticalDataClass<WeakReferenceList>(new WeakReferenceList());
			}
			this._hooks.Value.Add(hook);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00024E3A File Offset: 0x0002343A
		public void RemoveHook(HwndWrapperHook hook)
		{
			if (this._hooks != null)
			{
				this._hooks.Value.Remove(hook);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00024E58 File Offset: 0x00023458
		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr result = IntPtr.Zero;
			if (this._hooks != null)
			{
				foreach (object obj in this._hooks.Value)
				{
					result = ((HwndWrapperHook)obj)(hwnd, msg, wParam, lParam, ref handled);
					this.CheckForCreateWindowFailure(result, handled);
					if (handled)
					{
						break;
					}
				}
			}
			if (msg == 130)
			{
				this.Dispose(true, true);
				GC.SuppressFinalize(this);
				handled = false;
			}
			else if (msg == (int)HwndWrapper.s_msgGCMemory)
			{
				result = (IntPtr)GC.GetTotalMemory(wParam == new IntPtr(1));
				handled = true;
			}
			this.CheckForCreateWindowFailure(result, true);
			return result;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00024F07 File Offset: 0x00023507
		private void CheckForCreateWindowFailure(IntPtr result, bool handled)
		{
			if (!this._isInCreateWindow)
			{
				return;
			}
			if (!(IntPtr.Zero != result) || !handled)
			{
				return;
			}
			if (Debugger.IsAttached)
			{
				Debugger.Break();
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00024F38 File Offset: 0x00023538
		internal static object DestroyWindow(object args)
		{
			SecurityCriticalDataClass<IntPtr> handle = ((HwndWrapper.DestroyWindowArgs)args).Handle;
			ushort classAtom = ((HwndWrapper.DestroyWindowArgs)args).ClassAtom;
			Invariant.Assert(handle != null && handle.Value != IntPtr.Zero, "Attempting to destroy an invalid hwnd");
			UnsafeNativeMethods.DestroyWindow(new HandleRef(null, handle.Value));
			HwndWrapper.UnregisterClass(classAtom);
			return null;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00024F9C File Offset: 0x0002359C
		internal static object UnregisterClass(object arg)
		{
			ushort num = (ushort)arg;
			if (num != 0)
			{
				IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle(null);
				UnsafeNativeMethods.UnregisterClass(new IntPtr((int)num), moduleHandle);
			}
			return null;
		}

		// Token: 0x040007A7 RID: 1959
		private SecurityCriticalDataClass<IntPtr> _handle;

		// Token: 0x040007A8 RID: 1960
		private ushort _classAtom;

		// Token: 0x040007A9 RID: 1961
		private SecurityCriticalDataClass<WeakReferenceList> _hooks;

		// Token: 0x040007AA RID: 1962
		private SecurityCriticalDataForSet<int> _ownerThreadID;

		// Token: 0x040007AB RID: 1963
		private SecurityCriticalData<HwndWrapperHook> _wndProc;

		// Token: 0x040007AC RID: 1964
		private bool _isDisposed;

		// Token: 0x040007AD RID: 1965
		private bool _isInCreateWindow;

		// Token: 0x040007AE RID: 1966
		private static WindowMessage s_msgGCMemory = UnsafeNativeMethods.RegisterWindowMessage("HwndWrapper.GetGCMemMessage");

		// Token: 0x020002BB RID: 699
		internal class DestroyWindowArgs
		{
			// Token: 0x06001500 RID: 5376 RVA: 0x0005F861 File Offset: 0x0005DE61
			public DestroyWindowArgs(SecurityCriticalDataClass<IntPtr> handle, ushort classAtom)
			{
				this._handle = handle;
				this._classAtom = classAtom;
			}

			// Token: 0x17000370 RID: 880
			// (get) Token: 0x06001501 RID: 5377 RVA: 0x0005F877 File Offset: 0x0005DE77
			public SecurityCriticalDataClass<IntPtr> Handle
			{
				get
				{
					return this._handle;
				}
			}

			// Token: 0x17000371 RID: 881
			// (get) Token: 0x06001502 RID: 5378 RVA: 0x0005F87F File Offset: 0x0005DE7F
			public ushort ClassAtom
			{
				get
				{
					return this._classAtom;
				}
			}

			// Token: 0x040017D2 RID: 6098
			private SecurityCriticalDataClass<IntPtr> _handle;

			// Token: 0x040017D3 RID: 6099
			private ushort _classAtom;
		}
	}
}
