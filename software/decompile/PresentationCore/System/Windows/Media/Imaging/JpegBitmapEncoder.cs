using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200087E RID: 2174
	public sealed class JpegBitmapEncoder : BitmapEncoder
	{
		// Token: 0x0600555E RID: 21854 RVA: 0x0019F724 File Offset: 0x0019DD24
		public JpegBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = true;
			this._supportsMultipleFrames = false;
			this._supportsFrameMetadata = true;
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x0600555F RID: 21855 RVA: 0x0019F775 File Offset: 0x0019DD75
		// (set) Token: 0x06005560 RID: 21856 RVA: 0x0019F77D File Offset: 0x0019DD7D
		public int QualityLevel
		{
			get
			{
				return this._qualityLevel;
			}
			set
			{
				if (value < 1 || value > 100)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						1,
						100
					}));
				}
				this._qualityLevel = value;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06005561 RID: 21857 RVA: 0x0019F7BD File Offset: 0x0019DDBD
		// (set) Token: 0x06005562 RID: 21858 RVA: 0x0019F7E0 File Offset: 0x0019DDE0
		public Rotation Rotation
		{
			get
			{
				if (this.Rotate90)
				{
					return Rotation.Rotate90;
				}
				if (this.Rotate180)
				{
					return Rotation.Rotate180;
				}
				if (this.Rotate270)
				{
					return Rotation.Rotate270;
				}
				return Rotation.Rotate0;
			}
			set
			{
				this.Rotate90 = false;
				this.Rotate180 = false;
				this.Rotate270 = false;
				switch (value)
				{
				case Rotation.Rotate0:
					break;
				case Rotation.Rotate90:
					this.Rotate90 = true;
					return;
				case Rotation.Rotate180:
					this.Rotate180 = true;
					return;
				case Rotation.Rotate270:
					this.Rotate270 = true;
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06005563 RID: 21859 RVA: 0x0019F830 File Offset: 0x0019DE30
		// (set) Token: 0x06005564 RID: 21860 RVA: 0x0019F83F File Offset: 0x0019DE3F
		public bool FlipHorizontal
		{
			get
			{
				return Convert.ToBoolean((int)(this._transformation & WICBitmapTransformOptions.WICBitmapTransformFlipHorizontal));
			}
			set
			{
				if (value != this.FlipHorizontal)
				{
					if (value)
					{
						this._transformation |= WICBitmapTransformOptions.WICBitmapTransformFlipHorizontal;
						return;
					}
					this._transformation &= (WICBitmapTransformOptions)(-9);
				}
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06005565 RID: 21861 RVA: 0x0019F86B File Offset: 0x0019DE6B
		// (set) Token: 0x06005566 RID: 21862 RVA: 0x0019F87B File Offset: 0x0019DE7B
		public bool FlipVertical
		{
			get
			{
				return Convert.ToBoolean((int)(this._transformation & WICBitmapTransformOptions.WICBitmapTransformFlipVertical));
			}
			set
			{
				if (value != this.FlipVertical)
				{
					if (value)
					{
						this._transformation |= WICBitmapTransformOptions.WICBitmapTransformFlipVertical;
						return;
					}
					this._transformation &= (WICBitmapTransformOptions)(-17);
				}
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06005567 RID: 21863 RVA: 0x0019F8A8 File Offset: 0x0019DEA8
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x06005568 RID: 21864 RVA: 0x0019F8B0 File Offset: 0x0019DEB0
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			PROPBAG2 propbag = default(PROPBAG2);
			PROPVARIANT propvariant = default(PROPVARIANT);
			if (this._transformation != WICBitmapTransformOptions.WICBitmapTransformRotate0)
			{
				try
				{
					propbag.Init("BitmapTransform");
					propvariant.Init((byte)this._transformation);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._qualityLevel != 75)
			{
				try
				{
					propbag.Init("ImageQuality");
					propvariant.Init((float)this._qualityLevel / 100f);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.Initialize(frameEncodeHandle, encoderOptions));
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06005569 RID: 21865 RVA: 0x0019F990 File Offset: 0x0019DF90
		// (set) Token: 0x0600556A RID: 21866 RVA: 0x0019F9AC File Offset: 0x0019DFAC
		private bool Rotate90
		{
			get
			{
				return Convert.ToBoolean((int)(this._transformation & WICBitmapTransformOptions.WICBitmapTransformRotate90)) && !this.Rotate270;
			}
			set
			{
				if (value != this.Rotate90)
				{
					bool flipHorizontal = this.FlipHorizontal;
					bool flipVertical = this.FlipVertical;
					if (value)
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate90;
					}
					else
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate0;
					}
					this.FlipHorizontal = flipHorizontal;
					this.FlipVertical = flipVertical;
				}
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x0600556B RID: 21867 RVA: 0x0019F9F1 File Offset: 0x0019DFF1
		// (set) Token: 0x0600556C RID: 21868 RVA: 0x0019FA10 File Offset: 0x0019E010
		private bool Rotate180
		{
			get
			{
				return Convert.ToBoolean((int)(this._transformation & WICBitmapTransformOptions.WICBitmapTransformRotate180)) && !this.Rotate270;
			}
			set
			{
				if (value != this.Rotate180)
				{
					bool flipHorizontal = this.FlipHorizontal;
					bool flipVertical = this.FlipVertical;
					if (value)
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate180;
					}
					else
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate0;
					}
					this.FlipHorizontal = flipHorizontal;
					this.FlipVertical = flipVertical;
				}
			}
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x0600556D RID: 21869 RVA: 0x0019FA55 File Offset: 0x0019E055
		// (set) Token: 0x0600556E RID: 21870 RVA: 0x0019FA68 File Offset: 0x0019E068
		private bool Rotate270
		{
			get
			{
				return Convert.ToBoolean((this._transformation & WICBitmapTransformOptions.WICBitmapTransformRotate270) == WICBitmapTransformOptions.WICBitmapTransformRotate270);
			}
			set
			{
				if (value != this.Rotate270)
				{
					bool flipHorizontal = this.FlipHorizontal;
					bool flipVertical = this.FlipVertical;
					if (value)
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate270;
					}
					else
					{
						this._transformation = WICBitmapTransformOptions.WICBitmapTransformRotate0;
					}
					this.FlipHorizontal = flipHorizontal;
					this.FlipVertical = flipVertical;
				}
			}
		}

		// Token: 0x0600556F RID: 21871 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FA7 RID: 12199
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatJpeg;

		// Token: 0x04002FA8 RID: 12200
		private const int c_defaultQualityLevel = 75;

		// Token: 0x04002FA9 RID: 12201
		private int _qualityLevel = 75;

		// Token: 0x04002FAA RID: 12202
		private const WICBitmapTransformOptions c_defaultTransformation = WICBitmapTransformOptions.WICBitmapTransformRotate0;

		// Token: 0x04002FAB RID: 12203
		private WICBitmapTransformOptions _transformation;
	}
}
