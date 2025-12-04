using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200001A RID: 26
	internal class BitmapSourceSafeMILHandle : SafeMILHandle
	{
		// Token: 0x0600003F RID: 63 RVA: 0x000849BA File Offset: 0x00082FBA
		internal BitmapSourceSafeMILHandle()
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000849C2 File Offset: 0x00082FC2
		internal BitmapSourceSafeMILHandle(IntPtr handle)
		{
			base.SetHandle(handle);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000849D1 File Offset: 0x00082FD1
		internal BitmapSourceSafeMILHandle(IntPtr handle, SafeMILHandle copyMemoryPressureFrom) : this(handle)
		{
			base.CopyMemoryPressure(copyMemoryPressureFrom);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000849E1 File Offset: 0x00082FE1
		internal void CalculateSize()
		{
			base.UpdateEstimatedSize(BitmapSourceSafeMILHandle.ComputeEstimatedSize(this.handle));
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000849F4 File Offset: 0x00082FF4
		private static long ComputeEstimatedSize(IntPtr bitmapObject)
		{
			long result = 0L;
			IntPtr handle;
			if (bitmapObject != IntPtr.Zero && UnsafeNativeMethods.MILUnknown.QueryInterface(bitmapObject, ref BitmapSourceSafeMILHandle._uuidBitmap, out handle) == 0)
			{
				SafeMILHandle this_PTR = new SafeMILHandle(handle);
				uint num = 0U;
				uint num2 = 0U;
				Guid guidPixelFormat;
				if (UnsafeNativeMethods.WICBitmapSource.GetSize(this_PTR, out num, out num2) == 0 && UnsafeNativeMethods.WICBitmapSource.GetPixelFormat(this_PTR, out guidPixelFormat) == 0)
				{
					PixelFormat pixelFormat = new PixelFormat(guidPixelFormat);
					long num3 = (long)((ulong)num * (ulong)((long)pixelFormat.InternalBitsPerPixel) / 8UL);
					if (num3 < 1073741824L)
					{
						result = (long)((ulong)num2 * (ulong)num3);
					}
				}
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00084A6D File Offset: 0x0008306D
		protected override bool ReleaseHandle()
		{
			return base.ReleaseHandle();
		}

		// Token: 0x04000050 RID: 80
		private static Guid _uuidBitmap = MILGuidData.IID_IWICBitmapSource;
	}
}
