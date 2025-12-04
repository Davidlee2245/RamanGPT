using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000436 RID: 1078
	public abstract class BitmapEncoder : DispatcherObject
	{
		// Token: 0x06002E56 RID: 11862 RVA: 0x001272C4 File Offset: 0x001258C4
		protected BitmapEncoder()
		{
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x00127314 File Offset: 0x00125914
		internal BitmapEncoder(bool isBuiltIn)
		{
			this._isBuiltIn = isBuiltIn;
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x0012736C File Offset: 0x0012596C
		public static BitmapEncoder Create(Guid containerFormat)
		{
			if (containerFormat == Guid.Empty)
			{
				throw new ArgumentException(SR.Get("Image_GuidEmpty", new object[]
				{
					"containerFormat"
				}), "containerFormat");
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatBmp)
			{
				return new BmpBitmapEncoder();
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatGif)
			{
				return new GifBitmapEncoder();
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatJpeg)
			{
				return new JpegBitmapEncoder();
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatPng)
			{
				return new PngBitmapEncoder();
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatTiff)
			{
				return new TiffBitmapEncoder();
			}
			if (containerFormat == MILGuidData.GUID_ContainerFormatWmp)
			{
				return new WmpBitmapEncoder();
			}
			return new UnknownBitmapEncoder(containerFormat);
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x00127421 File Offset: 0x00125A21
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x00127435 File Offset: 0x00125A35
		public virtual ReadOnlyCollection<ColorContext> ColorContexts
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				return this._readOnlycolorContexts;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this._supportsColorContext)
				{
					throw new InvalidOperationException(SR.Get("Image_EncoderNoColorContext"));
				}
				this._readOnlycolorContexts = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x00127470 File Offset: 0x00125A70
		// (set) Token: 0x06002E5C RID: 11868 RVA: 0x00127484 File Offset: 0x00125A84
		public virtual BitmapSource Thumbnail
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				return this._thumbnail;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this._supportsGlobalThumbnail)
				{
					throw new InvalidOperationException(SR.Get("Image_EncoderNoGlobalThumbnail"));
				}
				this._thumbnail = value;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x001274BF File Offset: 0x00125ABF
		// (set) Token: 0x06002E5E RID: 11870 RVA: 0x001274DC File Offset: 0x00125ADC
		public virtual BitmapMetadata Metadata
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				this.EnsureMetadata(true);
				return this._metadata;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.GuidFormat != this.ContainerFormat)
				{
					throw new InvalidOperationException(SR.Get("Image_MetadataNotCompatible"));
				}
				if (!this._supportsGlobalMetadata)
				{
					throw new InvalidOperationException(SR.Get("Image_EncoderNoGlobalMetadata"));
				}
				this._metadata = value;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x00127545 File Offset: 0x00125B45
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x00127559 File Offset: 0x00125B59
		public virtual BitmapSource Preview
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				return this._preview;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this._supportsPreview)
				{
					throw new InvalidOperationException(SR.Get("Image_EncoderNoPreview"));
				}
				this._preview = value;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00127594 File Offset: 0x00125B94
		public virtual BitmapCodecInfo CodecInfo
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				this.EnsureUnmanagedEncoder();
				if (this._codecInfo == null)
				{
					SafeMILHandle codecInfoHandle = new SafeMILHandle();
					HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.GetEncoderInfo(this._encoderHandle, out codecInfoHandle));
					this._codecInfo = new BitmapCodecInfoInternal(codecInfoHandle);
				}
				return this._codecInfo;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x001275E5 File Offset: 0x00125BE5
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x001275F9 File Offset: 0x00125BF9
		public virtual BitmapPalette Palette
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				return this._palette;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._palette = value;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x0012761C File Offset: 0x00125C1C
		// (set) Token: 0x06002E65 RID: 11877 RVA: 0x00127644 File Offset: 0x00125C44
		public virtual IList<BitmapFrame> Frames
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (this._frames == null)
				{
					this._frames = new List<BitmapFrame>(0);
				}
				return this._frames;
			}
			set
			{
				base.VerifyAccess();
				this.EnsureBuiltIn();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._frames = value;
			}
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x00127668 File Offset: 0x00125C68
		public virtual void Save(Stream stream)
		{
			base.VerifyAccess();
			this.EnsureBuiltIn();
			this.EnsureUnmanagedEncoder();
			BitmapEncoder.EncodeState encodeState = this._encodeState;
			if (this._hasSaved)
			{
				throw new InvalidOperationException(SR.Get("Image_OnlyOneSave"));
			}
			if (this._frames == null)
			{
				throw new NotSupportedException(SR.Get("Image_NoFrames", null));
			}
			int count = this._frames.Count;
			if (count <= 0)
			{
				throw new NotSupportedException(SR.Get("Image_NoFrames", null));
			}
			IntPtr pStream = IntPtr.Zero;
			SafeMILHandle encoderHandle = this._encoderHandle;
			try
			{
				pStream = StreamAsIStream.IStreamFrom(stream);
				HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.Initialize(encoderHandle, pStream, WICBitmapEncodeCacheOption.WICBitmapEncodeNoCache));
				this._encodeState = BitmapEncoder.EncodeState.EncoderInitialized;
				if (this._thumbnail != null)
				{
					SafeMILHandle wicSourceHandle = this._thumbnail.WicSourceHandle;
					object syncObject = this._thumbnail.SyncObject;
					lock (syncObject)
					{
						HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.SetThumbnail(encoderHandle, wicSourceHandle));
						this._encodeState = BitmapEncoder.EncodeState.EncoderThumbnailSet;
					}
				}
				if (this._palette != null && this._palette.Colors.Count > 0)
				{
					SafeMILHandle internalPalette = this._palette.InternalPalette;
					HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.SetPalette(encoderHandle, internalPalette));
					this._encodeState = BitmapEncoder.EncodeState.EncoderPaletteSet;
				}
				if (this._metadata != null && this._metadata.GuidFormat == this.ContainerFormat)
				{
					this.EnsureMetadata(false);
					if (this._metadata.InternalMetadataHandle != this._metadataHandle)
					{
						PROPVARIANT propvariant = default(PROPVARIANT);
						try
						{
							propvariant.Init(this._metadata);
							object syncObject = this._metadata.SyncObject;
							lock (syncObject)
							{
								HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryWriter.SetMetadataByName(this._metadataHandle, "/", ref propvariant));
							}
						}
						finally
						{
							propvariant.Clear();
						}
					}
				}
				for (int i = 0; i < count; i++)
				{
					SafeMILHandle safeMILHandle = new SafeMILHandle();
					SafeMILHandle encoderOptions = new SafeMILHandle();
					HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.CreateNewFrame(encoderHandle, out safeMILHandle, out encoderOptions));
					this._encodeState = BitmapEncoder.EncodeState.EncoderCreatedNewFrame;
					this._frameHandles.Add(safeMILHandle);
					this.SaveFrame(safeMILHandle, encoderOptions, this._frames[i]);
					if (!this._supportsMultipleFrames)
					{
						break;
					}
				}
				HRESULT.Check(UnsafeNativeMethods.WICBitmapEncoder.Commit(encoderHandle));
				this._encodeState = BitmapEncoder.EncodeState.EncoderCommitted;
			}
			finally
			{
				UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref pStream);
			}
			this._hasSaved = true;
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x00127914 File Offset: 0x00125F14
		internal virtual Guid ContainerFormat
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool IsMetadataFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x00088FFD File Offset: 0x000875FD
		internal virtual void SetupFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x0012791B File Offset: 0x00125F1B
		private void EnsureBuiltIn()
		{
			if (!this._isBuiltIn)
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x0012792C File Offset: 0x00125F2C
		private void EnsureMetadata(bool createBitmapMetadata)
		{
			if (!this._supportsGlobalMetadata)
			{
				return;
			}
			if (this._metadataHandle == null)
			{
				SafeMILHandle metadataHandle = new SafeMILHandle();
				int metadataQueryWriter = UnsafeNativeMethods.WICBitmapEncoder.GetMetadataQueryWriter(this._encoderHandle, out metadataHandle);
				if (metadataQueryWriter == -2003292287)
				{
					this._supportsGlobalMetadata = false;
					return;
				}
				HRESULT.Check(metadataQueryWriter);
				this._metadataHandle = metadataHandle;
			}
			if (createBitmapMetadata && this._metadata == null && this._metadataHandle != null)
			{
				this._metadata = new BitmapMetadata(this._metadataHandle, false, this.IsMetadataFixedSize, this._metadataHandle);
			}
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x001279AC File Offset: 0x00125FAC
		private void EnsureUnmanagedEncoder()
		{
			if (this._encoderHandle == null)
			{
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					SafeMILHandle encoderHandle = null;
					Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
					Guid containerFormat = this.ContainerFormat;
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateEncoder(factoryMaker.ImagingFactoryPtr, ref containerFormat, ref guid, out encoderHandle));
					this._encoderHandle = encoderHandle;
				}
			}
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x00127A18 File Offset: 0x00126018
		private void SaveFrame(SafeMILHandle frameEncodeHandle, SafeMILHandle encoderOptions, BitmapFrame frame)
		{
			this.SetupFrame(frameEncodeHandle, encoderOptions);
			this._encodeState = BitmapEncoder.EncodeState.FrameEncodeInitialized;
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.SetSize(frameEncodeHandle, frame.PixelWidth, frame.PixelHeight));
			this._encodeState = BitmapEncoder.EncodeState.FrameEncodeSizeSet;
			double num = frame.DpiX;
			double num2 = frame.DpiY;
			if (num <= 0.0)
			{
				num = 96.0;
			}
			if (num2 <= 0.0)
			{
				num2 = 96.0;
			}
			HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.SetResolution(frameEncodeHandle, num, num2));
			this._encodeState = BitmapEncoder.EncodeState.FrameEncodeResolutionSet;
			object syncObject;
			if (this._supportsFrameThumbnails)
			{
				BitmapSource thumbnail = frame.Thumbnail;
				if (thumbnail != null)
				{
					SafeMILHandle wicSourceHandle = thumbnail.WicSourceHandle;
					syncObject = thumbnail.SyncObject;
					lock (syncObject)
					{
						HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.SetThumbnail(frameEncodeHandle, wicSourceHandle));
						this._encodeState = BitmapEncoder.EncodeState.FrameEncodeThumbnailSet;
					}
				}
			}
			if (frame._isColorCorrected)
			{
				ColorContext colorContext = new ColorContext(frame.Format);
				IntPtr[] ppIColorContext = new IntPtr[]
				{
					colorContext.ColorContextHandle.DangerousGetHandle()
				};
				if (UnsafeNativeMethods.WICBitmapFrameEncode.SetColorContexts(frameEncodeHandle, 1U, ppIColorContext) == 0)
				{
					this._encodeState = BitmapEncoder.EncodeState.FrameEncodeColorContextsSet;
				}
			}
			else
			{
				IList<ColorContext> colorContexts = frame.ColorContexts;
				if (colorContexts != null && colorContexts.Count > 0)
				{
					int count = colorContexts.Count;
					IntPtr[] array = new IntPtr[count];
					for (int i = 0; i < count; i++)
					{
						array[i] = colorContexts[i].ColorContextHandle.DangerousGetHandle();
					}
					if (UnsafeNativeMethods.WICBitmapFrameEncode.SetColorContexts(frameEncodeHandle, (uint)count, array) == 0)
					{
						this._encodeState = BitmapEncoder.EncodeState.FrameEncodeColorContextsSet;
					}
				}
			}
			syncObject = frame.SyncObject;
			lock (syncObject)
			{
				SafeMILHandle safeMILHandle = new SafeMILHandle();
				SafeMILHandle wicSourceHandle2 = frame.WicSourceHandle;
				SafeMILHandle pIPalette = new SafeMILHandle();
				HRESULT.Check(UnsafeNativeMethods.WICCodec.WICSetEncoderFormat(wicSourceHandle2, pIPalette, frameEncodeHandle, out safeMILHandle));
				this._encodeState = BitmapEncoder.EncodeState.FrameEncodeFormatSet;
				this._writeSourceHandles.Add(safeMILHandle);
				if (this._supportsFrameMetadata)
				{
					BitmapMetadata bitmapMetadata = frame.Metadata as BitmapMetadata;
					if (bitmapMetadata != null && bitmapMetadata.GuidFormat == this.ContainerFormat)
					{
						SafeMILHandle this_PTR = new SafeMILHandle();
						HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.GetMetadataQueryWriter(frameEncodeHandle, out this_PTR));
						PROPVARIANT propvariant = default(PROPVARIANT);
						try
						{
							propvariant.Init(bitmapMetadata);
							object syncObject2 = bitmapMetadata.SyncObject;
							lock (syncObject2)
							{
								HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryWriter.SetMetadataByName(this_PTR, "/", ref propvariant));
								this._encodeState = BitmapEncoder.EncodeState.FrameEncodeMetadataSet;
							}
						}
						finally
						{
							propvariant.Clear();
						}
					}
				}
				Int32Rect int32Rect = default(Int32Rect);
				HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.WriteSource(frameEncodeHandle, safeMILHandle, ref int32Rect));
				this._encodeState = BitmapEncoder.EncodeState.FrameEncodeSourceWritten;
				HRESULT.Check(UnsafeNativeMethods.WICBitmapFrameEncode.Commit(frameEncodeHandle));
				this._encodeState = BitmapEncoder.EncodeState.FrameEncodeCommitted;
			}
		}

		// Token: 0x06002E6E RID: 11886
		internal abstract void SealObject();

		// Token: 0x04001E9C RID: 7836
		internal bool _supportsPreview = true;

		// Token: 0x04001E9D RID: 7837
		internal bool _supportsGlobalThumbnail = true;

		// Token: 0x04001E9E RID: 7838
		internal bool _supportsGlobalMetadata = true;

		// Token: 0x04001E9F RID: 7839
		internal bool _supportsFrameThumbnails = true;

		// Token: 0x04001EA0 RID: 7840
		internal bool _supportsFrameMetadata = true;

		// Token: 0x04001EA1 RID: 7841
		internal bool _supportsMultipleFrames;

		// Token: 0x04001EA2 RID: 7842
		internal bool _supportsColorContext;

		// Token: 0x04001EA3 RID: 7843
		private bool _isBuiltIn;

		// Token: 0x04001EA4 RID: 7844
		private SafeMILHandle _encoderHandle;

		// Token: 0x04001EA5 RID: 7845
		private BitmapMetadata _metadata;

		// Token: 0x04001EA6 RID: 7846
		private SafeMILHandle _metadataHandle;

		// Token: 0x04001EA7 RID: 7847
		private ReadOnlyCollection<ColorContext> _readOnlycolorContexts;

		// Token: 0x04001EA8 RID: 7848
		private BitmapCodecInfoInternal _codecInfo;

		// Token: 0x04001EA9 RID: 7849
		private BitmapSource _thumbnail;

		// Token: 0x04001EAA RID: 7850
		private BitmapSource _preview;

		// Token: 0x04001EAB RID: 7851
		private BitmapPalette _palette;

		// Token: 0x04001EAC RID: 7852
		private IList<BitmapFrame> _frames;

		// Token: 0x04001EAD RID: 7853
		private bool _hasSaved;

		// Token: 0x04001EAE RID: 7854
		private IList<SafeMILHandle> _frameHandles = new List<SafeMILHandle>(0);

		// Token: 0x04001EAF RID: 7855
		private IList<SafeMILHandle> _writeSourceHandles = new List<SafeMILHandle>(0);

		// Token: 0x04001EB0 RID: 7856
		private BitmapEncoder.EncodeState _encodeState;

		// Token: 0x0200087C RID: 2172
		private enum EncodeState
		{
			// Token: 0x04002F97 RID: 12183
			None,
			// Token: 0x04002F98 RID: 12184
			EncoderInitialized,
			// Token: 0x04002F99 RID: 12185
			EncoderThumbnailSet,
			// Token: 0x04002F9A RID: 12186
			EncoderPaletteSet,
			// Token: 0x04002F9B RID: 12187
			EncoderCreatedNewFrame,
			// Token: 0x04002F9C RID: 12188
			FrameEncodeInitialized,
			// Token: 0x04002F9D RID: 12189
			FrameEncodeSizeSet,
			// Token: 0x04002F9E RID: 12190
			FrameEncodeResolutionSet,
			// Token: 0x04002F9F RID: 12191
			FrameEncodeThumbnailSet,
			// Token: 0x04002FA0 RID: 12192
			FrameEncodeMetadataSet,
			// Token: 0x04002FA1 RID: 12193
			FrameEncodeFormatSet,
			// Token: 0x04002FA2 RID: 12194
			FrameEncodeSourceWritten,
			// Token: 0x04002FA3 RID: 12195
			FrameEncodeCommitted,
			// Token: 0x04002FA4 RID: 12196
			EncoderCommitted,
			// Token: 0x04002FA5 RID: 12197
			FrameEncodeColorContextsSet
		}
	}
}
