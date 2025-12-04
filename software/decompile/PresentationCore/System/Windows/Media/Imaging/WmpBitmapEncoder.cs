using System;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000881 RID: 2177
	public sealed class WmpBitmapEncoder : BitmapEncoder
	{
		// Token: 0x0600557D RID: 21885 RVA: 0x0019FC64 File Offset: 0x0019E264
		public WmpBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsMultipleFrames = false;
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x0600557E RID: 21886 RVA: 0x0019FCD5 File Offset: 0x0019E2D5
		// (set) Token: 0x0600557F RID: 21887 RVA: 0x0019FCE0 File Offset: 0x0019E2E0
		public float ImageQualityLevel
		{
			get
			{
				return this._imagequalitylevel;
			}
			set
			{
				if ((double)value < 0.0 || (double)value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0.0,
						1.0
					}));
				}
				this._imagequalitylevel = value;
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06005580 RID: 21888 RVA: 0x0019FD4B File Offset: 0x0019E34B
		// (set) Token: 0x06005581 RID: 21889 RVA: 0x0019FD53 File Offset: 0x0019E353
		public bool Lossless
		{
			get
			{
				return this._lossless;
			}
			set
			{
				this._lossless = value;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06005582 RID: 21890 RVA: 0x0019FD5C File Offset: 0x0019E35C
		// (set) Token: 0x06005583 RID: 21891 RVA: 0x0019FD80 File Offset: 0x0019E380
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

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x0019FDD0 File Offset: 0x0019E3D0
		// (set) Token: 0x06005585 RID: 21893 RVA: 0x0019FDDF File Offset: 0x0019E3DF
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

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06005586 RID: 21894 RVA: 0x0019FE0B File Offset: 0x0019E40B
		// (set) Token: 0x06005587 RID: 21895 RVA: 0x0019FE1B File Offset: 0x0019E41B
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

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x06005588 RID: 21896 RVA: 0x0019FE48 File Offset: 0x0019E448
		// (set) Token: 0x06005589 RID: 21897 RVA: 0x0019FE50 File Offset: 0x0019E450
		public bool UseCodecOptions
		{
			get
			{
				return this._usecodecoptions;
			}
			set
			{
				this._usecodecoptions = value;
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600558A RID: 21898 RVA: 0x0019FE59 File Offset: 0x0019E459
		// (set) Token: 0x0600558B RID: 21899 RVA: 0x0019FE64 File Offset: 0x0019E464
		public byte QualityLevel
		{
			get
			{
				return this._qualitylevel;
			}
			set
			{
				if (value < 1 || value > 255)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						1,
						255
					}));
				}
				this._qualitylevel = value;
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x0600558C RID: 21900 RVA: 0x0019FEB5 File Offset: 0x0019E4B5
		// (set) Token: 0x0600558D RID: 21901 RVA: 0x0019FEBD File Offset: 0x0019E4BD
		public byte SubsamplingLevel
		{
			get
			{
				return this._subsamplinglevel;
			}
			set
			{
				if (value < 0 || value > 3)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						3
					}));
				}
				this._subsamplinglevel = value;
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x0600558E RID: 21902 RVA: 0x0019FEFB File Offset: 0x0019E4FB
		// (set) Token: 0x0600558F RID: 21903 RVA: 0x0019FF03 File Offset: 0x0019E503
		public byte OverlapLevel
		{
			get
			{
				return this._overlaplevel;
			}
			set
			{
				if (value < 0 || value > 2)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						2
					}));
				}
				this._overlaplevel = value;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06005590 RID: 21904 RVA: 0x0019FF41 File Offset: 0x0019E541
		// (set) Token: 0x06005591 RID: 21905 RVA: 0x0019FF4C File Offset: 0x0019E54C
		public short HorizontalTileSlices
		{
			get
			{
				return this._horizontaltileslices;
			}
			set
			{
				if (value < 0 || value > 4096)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						4096
					}));
				}
				this._horizontaltileslices = value;
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06005592 RID: 21906 RVA: 0x0019FF9D File Offset: 0x0019E59D
		// (set) Token: 0x06005593 RID: 21907 RVA: 0x0019FFA8 File Offset: 0x0019E5A8
		public short VerticalTileSlices
		{
			get
			{
				return this._verticaltileslices;
			}
			set
			{
				if (value < 0 || value > 4096)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						4096
					}));
				}
				this._verticaltileslices = value;
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06005594 RID: 21908 RVA: 0x0019FFF9 File Offset: 0x0019E5F9
		// (set) Token: 0x06005595 RID: 21909 RVA: 0x001A0001 File Offset: 0x0019E601
		public bool FrequencyOrder
		{
			get
			{
				return this._frequencyorder;
			}
			set
			{
				this._frequencyorder = value;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06005596 RID: 21910 RVA: 0x001A000A File Offset: 0x0019E60A
		// (set) Token: 0x06005597 RID: 21911 RVA: 0x001A0012 File Offset: 0x0019E612
		public bool InterleavedAlpha
		{
			get
			{
				return this._interleavedalpha;
			}
			set
			{
				this._interleavedalpha = value;
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06005598 RID: 21912 RVA: 0x001A001B File Offset: 0x0019E61B
		// (set) Token: 0x06005599 RID: 21913 RVA: 0x001A0024 File Offset: 0x0019E624
		public byte AlphaQualityLevel
		{
			get
			{
				return this._alphaqualitylevel;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						255
					}));
				}
				this._alphaqualitylevel = value;
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x0600559A RID: 21914 RVA: 0x001A0075 File Offset: 0x0019E675
		// (set) Token: 0x0600559B RID: 21915 RVA: 0x001A007D File Offset: 0x0019E67D
		public bool CompressedDomainTranscode
		{
			get
			{
				return this._compresseddomaintranscode;
			}
			set
			{
				this._compresseddomaintranscode = value;
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x0600559C RID: 21916 RVA: 0x001A0086 File Offset: 0x0019E686
		// (set) Token: 0x0600559D RID: 21917 RVA: 0x001A008E File Offset: 0x0019E68E
		public byte ImageDataDiscardLevel
		{
			get
			{
				return this._imagedatadiscardlevel;
			}
			set
			{
				if (value < 0 || value > 3)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						3
					}));
				}
				this._imagedatadiscardlevel = value;
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x0600559E RID: 21918 RVA: 0x001A00CC File Offset: 0x0019E6CC
		// (set) Token: 0x0600559F RID: 21919 RVA: 0x001A00D4 File Offset: 0x0019E6D4
		public byte AlphaDataDiscardLevel
		{
			get
			{
				return this._alphadatadiscardlevel;
			}
			set
			{
				if (value < 0 || value > 4)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						4
					}));
				}
				this._alphadatadiscardlevel = value;
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x060055A0 RID: 21920 RVA: 0x001A0112 File Offset: 0x0019E712
		// (set) Token: 0x060055A1 RID: 21921 RVA: 0x001A011A File Offset: 0x0019E71A
		public bool IgnoreOverlap
		{
			get
			{
				return this._ignoreoverlap;
			}
			set
			{
				this._ignoreoverlap = value;
			}
		}

		// Token: 0x060055A2 RID: 21922 RVA: 0x001A0124 File Offset: 0x0019E724
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			PROPBAG2 propbag = default(PROPBAG2);
			PROPVARIANT propvariant = default(PROPVARIANT);
			if (this._imagequalitylevel != 0.9f)
			{
				try
				{
					propbag.Init("ImageQuality");
					propvariant.Init(this._imagequalitylevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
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
			if (this._lossless)
			{
				try
				{
					propbag.Init("Lossless");
					propvariant.Init(this._lossless);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._usecodecoptions)
			{
				try
				{
					propbag.Init("UseCodecOptions");
					propvariant.Init(this._usecodecoptions);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._qualitylevel != 10)
			{
				try
				{
					propbag.Init("Quality");
					propvariant.Init(this._qualitylevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._subsamplinglevel != 3)
			{
				try
				{
					propbag.Init("Subsampling");
					propvariant.Init(this._subsamplinglevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._overlaplevel != 1)
			{
				try
				{
					propbag.Init("Overlap");
					propvariant.Init(this._overlaplevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._horizontaltileslices != 0)
			{
				try
				{
					propbag.Init("HorizontalTileSlices");
					propvariant.Init((ushort)this._horizontaltileslices);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._verticaltileslices != 0)
			{
				try
				{
					propbag.Init("VerticalTileSlices");
					propvariant.Init((ushort)this._verticaltileslices);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (!this._frequencyorder)
			{
				try
				{
					propbag.Init("FrequencyOrder");
					propvariant.Init(this._frequencyorder);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._interleavedalpha)
			{
				try
				{
					propbag.Init("InterleavedAlpha");
					propvariant.Init(this._interleavedalpha);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._alphaqualitylevel != 1)
			{
				try
				{
					propbag.Init("AlphaQuality");
					propvariant.Init(this._alphaqualitylevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (!this._compresseddomaintranscode)
			{
				try
				{
					propbag.Init("CompressedDomainTranscode");
					propvariant.Init(this._compresseddomaintranscode);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._imagedatadiscardlevel != 0)
			{
				try
				{
					propbag.Init("ImageDataDiscard");
					propvariant.Init(this._imagedatadiscardlevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._alphadatadiscardlevel != 0)
			{
				try
				{
					propbag.Init("AlphaDataDiscard");
					propvariant.Init(this._alphadatadiscardlevel);
					HRESULT.Check(UnsafeNativeMethods.IPropertyBag2.Write(encoderOptions, 1U, ref propbag, ref propvariant));
				}
				finally
				{
					propbag.Clear();
					propvariant.Clear();
				}
			}
			if (this._ignoreoverlap)
			{
				try
				{
					propbag.Init("IgnoreOverlap");
					propvariant.Init(this._ignoreoverlap);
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

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x060055A3 RID: 21923 RVA: 0x001A0690 File Offset: 0x0019EC90
		// (set) Token: 0x060055A4 RID: 21924 RVA: 0x001A06AC File Offset: 0x0019ECAC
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

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x060055A5 RID: 21925 RVA: 0x001A06F1 File Offset: 0x0019ECF1
		// (set) Token: 0x060055A6 RID: 21926 RVA: 0x001A0710 File Offset: 0x0019ED10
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

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x060055A7 RID: 21927 RVA: 0x001A0755 File Offset: 0x0019ED55
		// (set) Token: 0x060055A8 RID: 21928 RVA: 0x001A0768 File Offset: 0x0019ED68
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

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x060055A9 RID: 21929 RVA: 0x001A07AD File Offset: 0x0019EDAD
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FB2 RID: 12210
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatWmp;

		// Token: 0x04002FB3 RID: 12211
		private const bool c_defaultLossless = false;

		// Token: 0x04002FB4 RID: 12212
		private bool _lossless;

		// Token: 0x04002FB5 RID: 12213
		private const float c_defaultImageQualityLevel = 0.9f;

		// Token: 0x04002FB6 RID: 12214
		private float _imagequalitylevel = 0.9f;

		// Token: 0x04002FB7 RID: 12215
		private const WICBitmapTransformOptions c_defaultTransformation = WICBitmapTransformOptions.WICBitmapTransformRotate0;

		// Token: 0x04002FB8 RID: 12216
		private WICBitmapTransformOptions _transformation;

		// Token: 0x04002FB9 RID: 12217
		private const bool c_defaultUseCodecOptions = false;

		// Token: 0x04002FBA RID: 12218
		private bool _usecodecoptions;

		// Token: 0x04002FBB RID: 12219
		private const byte c_defaultQualityLevel = 10;

		// Token: 0x04002FBC RID: 12220
		private byte _qualitylevel = 10;

		// Token: 0x04002FBD RID: 12221
		private const byte c_defaultSubsamplingLevel = 3;

		// Token: 0x04002FBE RID: 12222
		private byte _subsamplinglevel = 3;

		// Token: 0x04002FBF RID: 12223
		private const byte c_defaultOverlapLevel = 1;

		// Token: 0x04002FC0 RID: 12224
		private byte _overlaplevel = 1;

		// Token: 0x04002FC1 RID: 12225
		private const short c_defaultHorizontalTileSlices = 0;

		// Token: 0x04002FC2 RID: 12226
		private short _horizontaltileslices;

		// Token: 0x04002FC3 RID: 12227
		private const short c_defaultVerticalTileSlices = 0;

		// Token: 0x04002FC4 RID: 12228
		private short _verticaltileslices;

		// Token: 0x04002FC5 RID: 12229
		private const bool c_defaultFrequencyOrder = true;

		// Token: 0x04002FC6 RID: 12230
		private bool _frequencyorder = true;

		// Token: 0x04002FC7 RID: 12231
		private const bool c_defaultInterleavedAlpha = false;

		// Token: 0x04002FC8 RID: 12232
		private bool _interleavedalpha;

		// Token: 0x04002FC9 RID: 12233
		private const byte c_defaultAlphaQualityLevel = 1;

		// Token: 0x04002FCA RID: 12234
		private byte _alphaqualitylevel = 1;

		// Token: 0x04002FCB RID: 12235
		private const bool c_defaultCompressedDomainTranscode = true;

		// Token: 0x04002FCC RID: 12236
		private bool _compresseddomaintranscode = true;

		// Token: 0x04002FCD RID: 12237
		private const byte c_defaultImageDataDiscardLevel = 0;

		// Token: 0x04002FCE RID: 12238
		private byte _imagedatadiscardlevel;

		// Token: 0x04002FCF RID: 12239
		private const byte c_defaultAlphaDataDiscardLevel = 0;

		// Token: 0x04002FD0 RID: 12240
		private byte _alphadatadiscardlevel;

		// Token: 0x04002FD1 RID: 12241
		private const bool c_defaultIgnoreOverlap = false;

		// Token: 0x04002FD2 RID: 12242
		private bool _ignoreoverlap;
	}
}
