using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000882 RID: 2178
	internal sealed class UnknownBitmapEncoder : BitmapEncoder
	{
		// Token: 0x060055AB RID: 21931 RVA: 0x001A07B5 File Offset: 0x0019EDB5
		public UnknownBitmapEncoder(Guid containerFormat) : base(true)
		{
			this._containerFormat = containerFormat;
			this._supportsPreview = true;
			this._supportsGlobalThumbnail = true;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = true;
			this._supportsMultipleFrames = true;
			this._supportsFrameMetadata = true;
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x060055AC RID: 21932 RVA: 0x001A07EF File Offset: 0x0019EDEF
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x060055AD RID: 21933 RVA: 0x001272B6 File Offset: 0x001258B6
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.Initialize(frameEncodeHandle, encoderOptions));
		}

		// Token: 0x060055AE RID: 21934 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FD3 RID: 12243
		private Guid _containerFormat;
	}
}
