using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200042F RID: 1071
	public class BitmapSizeOptions
	{
		// Token: 0x06002E21 RID: 11809 RVA: 0x00084533 File Offset: 0x00082B33
		private BitmapSizeOptions()
		{
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x00126B57 File Offset: 0x00125157
		public bool PreservesAspectRatio
		{
			get
			{
				return this._preservesAspectRatio;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x00126B5F File Offset: 0x0012515F
		public int PixelWidth
		{
			get
			{
				return this._pixelWidth;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x00126B67 File Offset: 0x00125167
		public int PixelHeight
		{
			get
			{
				return this._pixelHeight;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x00126B6F File Offset: 0x0012516F
		public Rotation Rotation
		{
			get
			{
				return this._rotationAngle;
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x00126B77 File Offset: 0x00125177
		public static BitmapSizeOptions FromEmptyOptions()
		{
			return new BitmapSizeOptions
			{
				_rotationAngle = Rotation.Rotate0,
				_preservesAspectRatio = true,
				_pixelHeight = 0,
				_pixelWidth = 0
			};
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x00126B9A File Offset: 0x0012519A
		public static BitmapSizeOptions FromHeight(int pixelHeight)
		{
			if (pixelHeight <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelHeight", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			return new BitmapSizeOptions
			{
				_rotationAngle = Rotation.Rotate0,
				_preservesAspectRatio = true,
				_pixelHeight = pixelHeight,
				_pixelWidth = 0
			};
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x00126BD6 File Offset: 0x001251D6
		public static BitmapSizeOptions FromWidth(int pixelWidth)
		{
			if (pixelWidth <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelWidth", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			return new BitmapSizeOptions
			{
				_rotationAngle = Rotation.Rotate0,
				_preservesAspectRatio = true,
				_pixelWidth = pixelWidth,
				_pixelHeight = 0
			};
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x00126C14 File Offset: 0x00125214
		public static BitmapSizeOptions FromWidthAndHeight(int pixelWidth, int pixelHeight)
		{
			if (pixelWidth <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelWidth", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (pixelHeight <= 0)
			{
				throw new ArgumentOutOfRangeException("pixelHeight", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			return new BitmapSizeOptions
			{
				_rotationAngle = Rotation.Rotate0,
				_preservesAspectRatio = false,
				_pixelWidth = pixelWidth,
				_pixelHeight = pixelHeight
			};
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x00126C74 File Offset: 0x00125274
		public static BitmapSizeOptions FromRotation(Rotation rotation)
		{
			if (rotation > Rotation.Rotate270)
			{
				throw new ArgumentException(SR.Get("Image_SizeOptionsAngle"), "rotation");
			}
			return new BitmapSizeOptions
			{
				_rotationAngle = rotation,
				_preservesAspectRatio = true,
				_pixelWidth = 0,
				_pixelHeight = 0
			};
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x00126CB0 File Offset: 0x001252B0
		internal void GetScaledWidthAndHeight(uint width, uint height, out uint newWidth, out uint newHeight)
		{
			if (this._pixelWidth == 0 && this._pixelHeight != 0)
			{
				newWidth = (uint)((long)this._pixelHeight * (long)((ulong)width) / (long)((ulong)height));
				newHeight = (uint)this._pixelHeight;
				return;
			}
			if (this._pixelWidth != 0 && this._pixelHeight == 0)
			{
				newWidth = (uint)this._pixelWidth;
				newHeight = (uint)((long)this._pixelWidth * (long)((ulong)height) / (long)((ulong)width));
				return;
			}
			if (this._pixelWidth != 0 && this._pixelHeight != 0)
			{
				newWidth = (uint)this._pixelWidth;
				newHeight = (uint)this._pixelHeight;
				return;
			}
			newWidth = width;
			newHeight = height;
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x00126D3A File Offset: 0x0012533A
		internal bool DoesScale
		{
			get
			{
				return this._pixelWidth != 0 || this._pixelHeight != 0;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x00126D50 File Offset: 0x00125350
		internal WICBitmapTransformOptions WICTransformOptions
		{
			get
			{
				WICBitmapTransformOptions result = WICBitmapTransformOptions.WICBitmapTransformRotate0;
				switch (this._rotationAngle)
				{
				case Rotation.Rotate0:
					result = WICBitmapTransformOptions.WICBitmapTransformRotate0;
					break;
				case Rotation.Rotate90:
					result = WICBitmapTransformOptions.WICBitmapTransformRotate90;
					break;
				case Rotation.Rotate180:
					result = WICBitmapTransformOptions.WICBitmapTransformRotate180;
					break;
				case Rotation.Rotate270:
					result = WICBitmapTransformOptions.WICBitmapTransformRotate270;
					break;
				}
				return result;
			}
		}

		// Token: 0x04001E92 RID: 7826
		private bool _preservesAspectRatio;

		// Token: 0x04001E93 RID: 7827
		private int _pixelWidth;

		// Token: 0x04001E94 RID: 7828
		private int _pixelHeight;

		// Token: 0x04001E95 RID: 7829
		private Rotation _rotationAngle;
	}
}
