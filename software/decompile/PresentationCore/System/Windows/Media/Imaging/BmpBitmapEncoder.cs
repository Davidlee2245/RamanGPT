using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000435 RID: 1077
	public sealed class BmpBitmapEncoder : BitmapEncoder
	{
		// Token: 0x06002E52 RID: 11858 RVA: 0x00127270 File Offset: 0x00125870
		public BmpBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = false;
			this._supportsMultipleFrames = false;
			this._supportsFrameMetadata = false;
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x001272AE File Offset: 0x001258AE
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x001272B6 File Offset: 0x001258B6
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.Initialize(frameEncodeHandle, encoderOptions));
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001E9B RID: 7835
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatBmp;
	}
}
