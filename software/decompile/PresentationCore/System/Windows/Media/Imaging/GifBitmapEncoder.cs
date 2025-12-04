using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200087D RID: 2173
	public sealed class GifBitmapEncoder : BitmapEncoder
	{
		// Token: 0x0600555A RID: 21850 RVA: 0x0019F6DC File Offset: 0x0019DCDC
		public GifBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = false;
			this._supportsMultipleFrames = true;
			this._supportsFrameMetadata = false;
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x0600555B RID: 21851 RVA: 0x0019F71A File Offset: 0x0019DD1A
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x0600555C RID: 21852 RVA: 0x001272B6 File Offset: 0x001258B6
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.Initialize(frameEncodeHandle, encoderOptions));
		}

		// Token: 0x0600555D RID: 21853 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FA6 RID: 12198
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatGif;
	}
}
