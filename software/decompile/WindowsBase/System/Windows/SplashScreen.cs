using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.KnownBoxes;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x0200016C RID: 364
	public class SplashScreen
	{
		// Token: 0x06000DFC RID: 3580 RVA: 0x00052DAB File Offset: 0x000513AB
		public SplashScreen(string resourceName) : this(Assembly.GetEntryAssembly(), resourceName)
		{
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00052DBC File Offset: 0x000513BC
		public SplashScreen(Assembly resourceAssembly, string resourceName)
		{
			if (resourceAssembly == null)
			{
				throw new ArgumentNullException("resourceAssembly");
			}
			if (string.IsNullOrEmpty(resourceName))
			{
				throw new ArgumentNullException("resourceName");
			}
			this._resourceName = resourceName.ToLowerInvariant();
			this._hInstance = Marshal.GetHINSTANCE(resourceAssembly.ManifestModule);
			AssemblyName assemblyName = new AssemblyName(resourceAssembly.FullName);
			this._resourceManager = new ResourceManager(assemblyName.Name + ".g", resourceAssembly);
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00052E46 File Offset: 0x00051446
		public void Show(bool autoClose)
		{
			this.Show(autoClose, false);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00052E50 File Offset: 0x00051450
		public unsafe void Show(bool autoClose, bool topMost)
		{
			if (this._hwnd == IntPtr.Zero)
			{
				UnmanagedMemoryStream resourceStream;
				UnmanagedMemoryStream unmanagedMemoryStream = resourceStream = this.GetResourceStream();
				try
				{
					if (unmanagedMemoryStream == null)
					{
						throw new IOException(SR.Get("UnableToLocateResource", new object[]
						{
							this._resourceName
						}));
					}
					unmanagedMemoryStream.Seek(0L, SeekOrigin.Begin);
					IntPtr pImgBuffer = new IntPtr((void*)unmanagedMemoryStream.PositionPointer);
					if (this.CreateLayeredWindowFromImgBuffer(pImgBuffer, unmanagedMemoryStream.Length, topMost) && autoClose)
					{
						Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Loaded, new DispatcherOperationCallback(SplashScreen.ShowCallback), this);
					}
					this._dispatcher = Dispatcher.CurrentDispatcher;
				}
				finally
				{
					if (resourceStream != null)
					{
						((IDisposable)resourceStream).Dispose();
					}
				}
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00052F08 File Offset: 0x00051508
		private static object ShowCallback(object arg)
		{
			((SplashScreen)arg).Close(TimeSpan.FromSeconds(0.3));
			return null;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00052F24 File Offset: 0x00051524
		private UnmanagedMemoryStream GetResourceStream()
		{
			UnmanagedMemoryStream stream = this._resourceManager.GetStream(this._resourceName, CultureInfo.CurrentUICulture);
			if (stream != null)
			{
				return stream;
			}
			string resourceIDFromRelativePath = ResourceIDHelper.GetResourceIDFromRelativePath(this._resourceName);
			return this._resourceManager.GetStream(resourceIDFromRelativePath, CultureInfo.CurrentUICulture);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00052F6C File Offset: 0x0005156C
		private IntPtr CreateWindow(NativeMethods.BitmapHandle hBitmap, int width, int height, bool topMost)
		{
			if (SplashScreen._defWndProc == null)
			{
				SplashScreen._defWndProc = new NativeMethods.WndProc(UnsafeNativeMethods.DefWindowProc);
			}
			this._wndClass = UnsafeNativeMethods.IntRegisterClassEx(new NativeMethods.WNDCLASSEX_D
			{
				cbSize = Marshal.SizeOf(typeof(NativeMethods.WNDCLASSEX_D)),
				style = 3,
				lpfnWndProc = null,
				hInstance = this._hInstance,
				hCursor = IntPtr.Zero,
				lpszClassName = "SplashScreen",
				lpszMenuName = string.Empty,
				lpfnWndProc = SplashScreen._defWndProc
			});
			if (this._wndClass == 0 && Marshal.GetLastWin32Error() != 1410)
			{
				throw new Win32Exception();
			}
			int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(SM.CXSCREEN);
			int systemMetrics2 = UnsafeNativeMethods.GetSystemMetrics(SM.CYSCREEN);
			int x = (systemMetrics - width) / 2;
			int y = (systemMetrics2 - height) / 2;
			HandleRef handleRef = new HandleRef(null, IntPtr.Zero);
			IntPtr intPtr = UnsafeNativeMethods.CreateWindowEx(524672 | (topMost ? 8 : 0), "SplashScreen", SR.Get("SplashScreenIsLoading"), -1879048192, x, y, width, height, handleRef, handleRef, new HandleRef(null, this._hInstance), IntPtr.Zero);
			IntPtr dc = UnsafeNativeMethods.GetDC(default(HandleRef));
			IntPtr intPtr2 = UnsafeNativeMethods.CreateCompatibleDC(new HandleRef(null, dc));
			IntPtr obj = UnsafeNativeMethods.SelectObject(new HandleRef(null, intPtr2), hBitmap.MakeHandleRef(null).Handle);
			NativeMethods.POINT pSizeDst = new NativeMethods.POINT(width, height);
			NativeMethods.POINT pptDst = new NativeMethods.POINT(x, y);
			NativeMethods.POINT pptSrc = new NativeMethods.POINT(0, 0);
			this._blendFunc = default(NativeMethods.BLENDFUNCTION);
			this._blendFunc.BlendOp = 0;
			this._blendFunc.BlendFlags = 0;
			this._blendFunc.SourceConstantAlpha = byte.MaxValue;
			this._blendFunc.AlphaFormat = 1;
			bool flag = UnsafeNativeMethods.UpdateLayeredWindow(intPtr, dc, pptDst, pSizeDst, intPtr2, pptSrc, 0, ref this._blendFunc, 2);
			UnsafeNativeMethods.SelectObject(new HandleRef(null, intPtr2), obj);
			UnsafeNativeMethods.ReleaseDC(default(HandleRef), new HandleRef(null, intPtr2));
			UnsafeNativeMethods.ReleaseDC(default(HandleRef), new HandleRef(null, dc));
			if (!flag)
			{
				UnsafeNativeMethods.HRESULT.Check(Marshal.GetHRForLastWin32Error());
			}
			return intPtr;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x00053180 File Offset: 0x00051780
		public void Close(TimeSpan fadeoutDuration)
		{
			object obj = null;
			if (this._dispatcher != null)
			{
				if (this._dispatcher.CheckAccess())
				{
					obj = this.CloseInternal(fadeoutDuration);
				}
				else
				{
					obj = this._dispatcher.Invoke(DispatcherPriority.Normal, new DispatcherOperationCallback(this.CloseInternal), fadeoutDuration);
				}
			}
			if (obj != BooleanBoxes.TrueBox)
			{
				this.DestroyResources();
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x000531E4 File Offset: 0x000517E4
		private object CloseInternal(object fadeOutArg)
		{
			TimeSpan timeSpan = (TimeSpan)fadeOutArg;
			if (timeSpan <= TimeSpan.Zero)
			{
				this.DestroyResources();
				return BooleanBoxes.TrueBox;
			}
			if (this._dt != null || this._hwnd == IntPtr.Zero)
			{
				return BooleanBoxes.TrueBox;
			}
			if (UnsafeNativeMethods.SetActiveWindow(new HandleRef(null, this._hwnd)) == IntPtr.Zero)
			{
				this.DestroyResources();
				return BooleanBoxes.TrueBox;
			}
			this._dt = new DispatcherTimer();
			this._dt.Interval = TimeSpan.FromMilliseconds(30.0);
			this._fadeoutDuration = timeSpan;
			this._fadeoutEnd = DateTime.UtcNow + this._fadeoutDuration;
			this._dt.Tick += this.Fadeout_Tick;
			this._dt.Start();
			return BooleanBoxes.TrueBox;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x000532C4 File Offset: 0x000518C4
		private void Fadeout_Tick(object unused, EventArgs args)
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow >= this._fadeoutEnd)
			{
				this.DestroyResources();
				return;
			}
			double num = (this._fadeoutEnd - utcNow).TotalMilliseconds / this._fadeoutDuration.TotalMilliseconds;
			this._blendFunc.SourceConstantAlpha = (byte)(255.0 * num);
			UnsafeNativeMethods.UpdateLayeredWindow(this._hwnd, IntPtr.Zero, null, null, IntPtr.Zero, null, 0, ref this._blendFunc, 2);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00053348 File Offset: 0x00051948
		private void DestroyResources()
		{
			if (this._dt != null)
			{
				this._dt.Stop();
				this._dt = null;
			}
			if (this._hwnd != IntPtr.Zero)
			{
				HandleRef hWnd = new HandleRef(null, this._hwnd);
				if (UnsafeNativeMethods.IsWindow(hWnd))
				{
					UnsafeNativeMethods.IntDestroyWindow(hWnd);
				}
				this._hwnd = IntPtr.Zero;
			}
			if (this._hBitmap != null && !this._hBitmap.IsClosed)
			{
				UnsafeNativeMethods.DeleteObject(this._hBitmap.MakeHandleRef(null).Handle);
				this._hBitmap.Close();
				this._hBitmap = null;
			}
			if (this._wndClass != 0)
			{
				if (UnsafeNativeMethods.IntUnregisterClass(new IntPtr((int)this._wndClass), this._hInstance) != 0)
				{
					SplashScreen._defWndProc = null;
				}
				this._wndClass = 0;
			}
			if (this._resourceManager != null)
			{
				this._resourceManager.ReleaseAllResources();
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0005342C File Offset: 0x00051A2C
		private bool CreateLayeredWindowFromImgBuffer(IntPtr pImgBuffer, long cImgBufferLen, bool topMost)
		{
			bool flag = false;
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			IntPtr zero3 = IntPtr.Zero;
			IntPtr zero4 = IntPtr.Zero;
			IntPtr zero5 = IntPtr.Zero;
			IntPtr zero6 = IntPtr.Zero;
			try
			{
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CreateImagingFactory(566U, out zero));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CreateStream(zero, out zero3));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.InitializeStreamFromMemory(zero3, pImgBuffer, (uint)cImgBufferLen));
				Guid empty = Guid.Empty;
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CreateDecoderFromStream(zero, zero3, ref empty, 0U, out zero2));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.GetFrame(zero2, 0U, out zero4));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CreateFormatConverter(zero, out zero5));
				Guid wicpixelFormat32bppPBGRA = UnsafeNativeMethods.WIC.WICPixelFormat32bppPBGRA;
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.InitializeFormatConverter(zero5, zero4, ref wicpixelFormat32bppPBGRA, 0, IntPtr.Zero, 0.0, UnsafeNativeMethods.WIC.WICPaletteType.WICPaletteTypeCustom));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CreateBitmapFlipRotator(zero, out zero6));
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.InitializeBitmapFlipRotator(zero6, zero5, UnsafeNativeMethods.WIC.WICBitmapTransformOptions.WICBitmapTransformFlipVertical));
				int num;
				int num2;
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.GetBitmapSize(zero6, out num, out num2));
				int num3 = num * 4;
				NativeMethods.BITMAPINFO bitmapinfo = new NativeMethods.BITMAPINFO(num, num2, 32);
				bitmapinfo.bmiHeader_biCompression = 0;
				bitmapinfo.bmiHeader_biSizeImage = num3 * num2;
				IntPtr zero7 = IntPtr.Zero;
				this._hBitmap = UnsafeNativeMethods.CreateDIBSection(default(HandleRef), ref bitmapinfo, 0, ref zero7, null, 0);
				Int32Rect int32Rect = new Int32Rect(0, 0, num, num2);
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.WIC.CopyPixels(zero6, ref int32Rect, num3, num3 * num2, zero7));
				this._hwnd = this.CreateWindow(this._hBitmap, num, num2, topMost);
				flag = true;
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.Release(zero);
				}
				if (zero2 != IntPtr.Zero)
				{
					Marshal.Release(zero2);
				}
				if (zero3 != IntPtr.Zero)
				{
					Marshal.Release(zero3);
				}
				if (zero4 != IntPtr.Zero)
				{
					Marshal.Release(zero4);
				}
				if (zero5 != IntPtr.Zero)
				{
					Marshal.Release(zero5);
				}
				if (zero6 != IntPtr.Zero)
				{
					Marshal.Release(zero6);
				}
				if (!flag)
				{
					this.DestroyResources();
				}
			}
			return flag;
		}

		// Token: 0x04001204 RID: 4612
		private IntPtr _hwnd = IntPtr.Zero;

		// Token: 0x04001205 RID: 4613
		private string _resourceName;

		// Token: 0x04001206 RID: 4614
		private IntPtr _hInstance;

		// Token: 0x04001207 RID: 4615
		private NativeMethods.BitmapHandle _hBitmap;

		// Token: 0x04001208 RID: 4616
		private ushort _wndClass;

		// Token: 0x04001209 RID: 4617
		private DispatcherTimer _dt;

		// Token: 0x0400120A RID: 4618
		private TimeSpan _fadeoutDuration;

		// Token: 0x0400120B RID: 4619
		private DateTime _fadeoutEnd;

		// Token: 0x0400120C RID: 4620
		private NativeMethods.BLENDFUNCTION _blendFunc;

		// Token: 0x0400120D RID: 4621
		private ResourceManager _resourceManager;

		// Token: 0x0400120E RID: 4622
		private Dispatcher _dispatcher;

		// Token: 0x0400120F RID: 4623
		private static NativeMethods.WndProc _defWndProc;

		// Token: 0x04001210 RID: 4624
		private const string CLASSNAME = "SplashScreen";
	}
}
