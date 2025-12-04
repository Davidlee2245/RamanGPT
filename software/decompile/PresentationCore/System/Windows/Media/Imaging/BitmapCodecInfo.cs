using System;
using System.Text;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000867 RID: 2151
	public abstract class BitmapCodecInfo
	{
		// Token: 0x0600545C RID: 21596 RVA: 0x00084533 File Offset: 0x00082B33
		protected BitmapCodecInfo()
		{
		}

		// Token: 0x0600545D RID: 21597 RVA: 0x0019B581 File Offset: 0x00199B81
		internal BitmapCodecInfo(SafeMILHandle codecInfoHandle)
		{
			this._isBuiltIn = true;
			this._codecInfoHandle = codecInfoHandle;
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x0019B598 File Offset: 0x00199B98
		public virtual Guid ContainerFormat
		{
			get
			{
				this.EnsureBuiltIn();
				Guid result;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetContainerFormat(this._codecInfoHandle, out result));
				return result;
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x0600545F RID: 21599 RVA: 0x0019B5C0 File Offset: 0x00199BC0
		public virtual string Author
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetAuthor(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetAuthor(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06005460 RID: 21600 RVA: 0x0019B61C File Offset: 0x00199C1C
		public virtual Version Version
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetVersion(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetVersion(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return new Version(stringBuilder.ToString());
				}
				return new Version();
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06005461 RID: 21601 RVA: 0x0019B67C File Offset: 0x00199C7C
		public virtual Version SpecificationVersion
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetSpecVersion(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetSpecVersion(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return new Version(stringBuilder.ToString());
				}
				return new Version();
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x0019B6DC File Offset: 0x00199CDC
		public virtual string FriendlyName
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetFriendlyName(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICComponentInfo.GetFriendlyName(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06005463 RID: 21603 RVA: 0x0019B738 File Offset: 0x00199D38
		public virtual string DeviceManufacturer
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetDeviceManufacturer(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetDeviceManufacturer(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06005464 RID: 21604 RVA: 0x0019B794 File Offset: 0x00199D94
		public virtual string DeviceModels
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetDeviceModels(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetDeviceModels(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06005465 RID: 21605 RVA: 0x0019B7F0 File Offset: 0x00199DF0
		public virtual string MimeTypes
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetMimeTypes(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetMimeTypes(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x0019B84C File Offset: 0x00199E4C
		public virtual string FileExtensions
		{
			get
			{
				this.EnsureBuiltIn();
				StringBuilder stringBuilder = null;
				uint num = 0U;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetFileExtensions(this._codecInfoHandle, 0U, stringBuilder, out num));
				if (num > 0U)
				{
					stringBuilder = new StringBuilder((int)num);
					HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetFileExtensions(this._codecInfoHandle, num, stringBuilder, out num));
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06005467 RID: 21607 RVA: 0x0019B8A8 File Offset: 0x00199EA8
		public virtual bool SupportsAnimation
		{
			get
			{
				this.EnsureBuiltIn();
				bool result;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.DoesSupportAnimation(this._codecInfoHandle, out result));
				return result;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06005468 RID: 21608 RVA: 0x0019B8D0 File Offset: 0x00199ED0
		public virtual bool SupportsLossless
		{
			get
			{
				this.EnsureBuiltIn();
				bool result;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.DoesSupportLossless(this._codecInfoHandle, out result));
				return result;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06005469 RID: 21609 RVA: 0x0019B8F8 File Offset: 0x00199EF8
		public virtual bool SupportsMultipleFrames
		{
			get
			{
				this.EnsureBuiltIn();
				bool result;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.DoesSupportMultiframe(this._codecInfoHandle, out result));
				return result;
			}
		}

		// Token: 0x0600546A RID: 21610 RVA: 0x0019B91E File Offset: 0x00199F1E
		private void EnsureBuiltIn()
		{
			if (!this._isBuiltIn)
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04002F3D RID: 12093
		private bool _isBuiltIn;

		// Token: 0x04002F3E RID: 12094
		private SafeMILHandle _codecInfoHandle;
	}
}
