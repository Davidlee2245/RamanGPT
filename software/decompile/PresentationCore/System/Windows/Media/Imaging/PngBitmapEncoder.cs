using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200087F RID: 2175
	public sealed class PngBitmapEncoder : BitmapEncoder
	{
		// Token: 0x06005570 RID: 21872 RVA: 0x0019FAAD File Offset: 0x0019E0AD
		public PngBitmapEncoder() : base(true)
		{
			this._supportsPreview = false;
			this._supportsGlobalThumbnail = false;
			this._supportsGlobalMetadata = false;
			this._supportsFrameThumbnails = false;
			this._supportsMultipleFrames = false;
			this._supportsFrameMetadata = true;
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06005571 RID: 21873 RVA: 0x0019FAEB File Offset: 0x0019E0EB
		// (set) Token: 0x06005572 RID: 21874 RVA: 0x0019FAF3 File Offset: 0x0019E0F3
		public PngInterlaceOption Interlace
		{
			get
			{
				return this._interlaceOption;
			}
			set
			{
				this._interlaceOption = value;
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06005573 RID: 21875 RVA: 0x0019FAFC File Offset: 0x0019E0FC
		internal override Guid ContainerFormat
		{
			get
			{
				return this._containerFormat;
			}
		}

		// Token: 0x06005574 RID: 21876 RVA: 0x0019FB04 File Offset: 0x0019E104
		internal override void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			PROPBAG2 propbag = default(PROPBAG2);
			PROPVARIANT propvariant = default(PROPVARIANT);
			if (this._interlaceOption != PngInterlaceOption.Default)
			{
				try
				{
					propbag.Init("InterlaceOption");
					propvariant.Init(this._interlaceOption == PngInterlaceOption.On);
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

		// Token: 0x06005575 RID: 21877 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002FAC RID: 12204
		private Guid _containerFormat = MILGuidData.GUID_ContainerFormatPng;

		// Token: 0x04002FAD RID: 12205
		private const PngInterlaceOption c_defaultInterlaceOption = PngInterlaceOption.Default;

		// Token: 0x04002FAE RID: 12206
		private PngInterlaceOption _interlaceOption;
	}
}
