using System;
using MS.Internal;
using MS.Internal.Composition;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005AD RID: 1453
	internal class FactoryMaker : IDisposable
	{
		// Token: 0x06003A4F RID: 14927 RVA: 0x00150BAC File Offset: 0x0014F1AC
		internal FactoryMaker()
		{
			object obj = FactoryMaker.s_factoryMakerLock;
			lock (obj)
			{
				if (FactoryMaker.s_pFactory == IntPtr.Zero)
				{
					HRESULT.Check(UnsafeNativeMethods.MILFactory2.CreateFactory(out FactoryMaker.s_pFactory, Version.MilSdkVersion));
				}
				FactoryMaker.s_cInstance++;
				this._fValidObject = true;
			}
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x00150C24 File Offset: 0x0014F224
		~FactoryMaker()
		{
			this.Dispose(false);
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x00150C54 File Offset: 0x0014F254
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x00150C60 File Offset: 0x0014F260
		protected virtual void Dispose(bool fDisposing)
		{
			if (!this._disposed)
			{
				if (this._fValidObject)
				{
					object obj = FactoryMaker.s_factoryMakerLock;
					lock (obj)
					{
						FactoryMaker.s_cInstance--;
						this._fValidObject = false;
						if (FactoryMaker.s_cInstance == 0)
						{
							UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref FactoryMaker.s_pFactory);
							if (FactoryMaker.s_pImagingFactory != IntPtr.Zero)
							{
								UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref FactoryMaker.s_pImagingFactory);
							}
							FactoryMaker.s_pFactory = IntPtr.Zero;
							FactoryMaker.s_pImagingFactory = IntPtr.Zero;
						}
					}
				}
				this._disposed = true;
				if (fDisposing)
				{
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x00150D10 File Offset: 0x0014F310
		internal IntPtr FactoryPtr
		{
			get
			{
				return FactoryMaker.s_pFactory;
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06003A54 RID: 14932 RVA: 0x00150D18 File Offset: 0x0014F318
		internal IntPtr ImagingFactoryPtr
		{
			get
			{
				if (FactoryMaker.s_pImagingFactory == IntPtr.Zero)
				{
					object obj = FactoryMaker.s_factoryMakerLock;
					lock (obj)
					{
						HRESULT.Check(UnsafeNativeMethods.WICCodec.CreateImagingFactory(566U, out FactoryMaker.s_pImagingFactory));
					}
				}
				return FactoryMaker.s_pImagingFactory;
			}
		}

		// Token: 0x04002648 RID: 9800
		private bool _disposed;

		// Token: 0x04002649 RID: 9801
		private static IntPtr s_pFactory;

		// Token: 0x0400264A RID: 9802
		private static IntPtr s_pImagingFactory;

		// Token: 0x0400264B RID: 9803
		private static int s_cInstance = 0;

		// Token: 0x0400264C RID: 9804
		private static object s_factoryMakerLock = new object();

		// Token: 0x0400264D RID: 9805
		private bool _fValidObject;
	}
}
