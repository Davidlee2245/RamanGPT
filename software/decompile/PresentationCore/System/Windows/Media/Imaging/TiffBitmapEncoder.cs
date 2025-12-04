using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000880 RID: 2176
	public sealed class TiffBitmapEncoder : BitmapEncoder
	{
		// Token: 0x06005576 RID: 21878 RVA: 0x0019FB88 File Offset: 0x0019E188
		public TiffBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = true;
			this._supportsMultipleFrames = true;
			this._supportsFrameMetadata = true;
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06005577 RID: 21879 RVA: 0x0019FBC6 File Offset: 0x0019E1C6
		// (set) Token: 0x06005578 RID: 21880 RVA: 0x0019FBCE File Offset: 0x0019E1CE
		public TiffCompressOption Compression
		{
			get
			{
				return this._compressionMethod;
			}
			set
			{
				this._compressionMethod = value;
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06005579 RID: 21881 RVA: 0x0019FBD7 File Offset: 0x0019E1D7
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x0600557A RID: 21882 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsMetadataFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600557B RID: 21883 RVA: 0x0019FBE0 File Offset: 0x0019E1E0
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			PROPBAG2 propbag = default(PROPBAG2);
			PROPVARIANT propvariant = default(PROPVARIANT);
			if (this._compressionMethod != TiffCompressOption.Default)
			{
				try
				{
					propbag.Init("TiffCompressionMethod");
					propvariant.Init((byte)this._compressionMethod);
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

		// Token: 0x0600557C RID: 21884 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FAF RID: 12207
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatTiff;

		// Token: 0x04002FB0 RID: 12208
		private const TiffCompressOption c_defaultCompressionMethod = TiffCompressOption.Default;

		// Token: 0x04002FB1 RID: 12209
		private TiffCompressOption _compressionMethod;
	}
}
