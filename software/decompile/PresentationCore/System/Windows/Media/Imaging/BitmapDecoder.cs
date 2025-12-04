using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Packaging;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Windows.Navigation;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000869 RID: 2153
	public abstract class BitmapDecoder : DispatcherObject
	{
		// Token: 0x0600546E RID: 21614 RVA: 0x0019B93F File Offset: 0x00199F3F
		protected BitmapDecoder()
		{
		}

		// Token: 0x0600546F RID: 21615 RVA: 0x0019B97C File Offset: 0x00199F7C
		internal BitmapDecoder(bool isBuiltIn)
		{
			this._isBuiltInDecoder = isBuiltIn;
		}

		// Token: 0x06005470 RID: 21616 RVA: 0x0019B9CC File Offset: 0x00199FCC
		internal BitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, Guid expectedClsId)
		{
			Guid empty = Guid.Empty;
			bool isOriginalWritable = false;
			if (bitmapUri == null)
			{
				throw new ArgumentNullException("bitmapUri");
			}
			if ((createOptions & BitmapCreateOptions.IgnoreImageCache) != BitmapCreateOptions.None)
			{
				ImagingCache.RemoveFromDecoderCache(bitmapUri);
			}
			BitmapDecoder bitmapDecoder = BitmapDecoder.CheckCache(bitmapUri, out empty);
			if (bitmapDecoder != null)
			{
				this._decoderHandle = bitmapDecoder.InternalDecoder;
			}
			else
			{
				this._decoderHandle = BitmapDecoder.SetupDecoderFromUriOrStream(bitmapUri, null, cacheOption, out empty, out isOriginalWritable, out this._uriStream, out this._unmanagedMemoryStream, out this._safeFilehandle);
				if (this._uriStream == null)
				{
					GC.SuppressFinalize(this);
				}
			}
			if (empty != expectedClsId)
			{
				throw new FileFormatException(bitmapUri, SR.Get("Image_CantDealWithUri"));
			}
			this._uri = bitmapUri;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._syncObject = this._decoderHandle;
			this._isOriginalWritable = isOriginalWritable;
			this.Initialize(bitmapDecoder);
		}

		// Token: 0x06005471 RID: 21617 RVA: 0x0019BAD0 File Offset: 0x0019A0D0
		internal BitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, Guid expectedClsId)
		{
			Guid empty = Guid.Empty;
			bool isOriginalWritable = false;
			if (bitmapStream == null)
			{
				throw new ArgumentNullException("bitmapStream");
			}
			this._decoderHandle = BitmapDecoder.SetupDecoderFromUriOrStream(null, bitmapStream, cacheOption, out empty, out isOriginalWritable, out this._uriStream, out this._unmanagedMemoryStream, out this._safeFilehandle);
			if (this._uriStream == null)
			{
				GC.SuppressFinalize(this);
			}
			if (empty != Guid.Empty && empty != expectedClsId)
			{
				throw new FileFormatException(null, SR.Get("Image_CantDealWithStream"));
			}
			this._stream = bitmapStream;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._syncObject = this._decoderHandle;
			this._isOriginalWritable = isOriginalWritable;
			this.Initialize(null);
		}

		// Token: 0x06005472 RID: 21618 RVA: 0x0019BBB8 File Offset: 0x0019A1B8
		internal BitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool isOriginalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle)
		{
			this._decoderHandle = decoderHandle;
			this._baseUri = baseUri;
			this._uri = uri;
			this._stream = stream;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._syncObject = decoderHandle;
			this._shouldCacheDecoder = insertInDecoderCache;
			this._isOriginalWritable = isOriginalWritable;
			this._uriStream = uriStream;
			this._unmanagedMemoryStream = unmanagedMemoryStream;
			this._safeFilehandle = safeFilehandle;
			if (this._uriStream == null)
			{
				GC.SuppressFinalize(this);
			}
			this.Initialize(decoder);
		}

		// Token: 0x06005473 RID: 21619 RVA: 0x0019BC70 File Offset: 0x0019A270
		~BitmapDecoder()
		{
			if (this._uriStream != null)
			{
				this._uriStream.Close();
			}
		}

		// Token: 0x06005474 RID: 21620 RVA: 0x0019BCAC File Offset: 0x0019A2AC
		internal static BitmapDecoder CreateFromUriOrStream(Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, RequestCachePolicy uriCachePolicy, bool insertInDecoderCache)
		{
			Guid empty = Guid.Empty;
			bool originalWritable = false;
			BitmapDecoder bitmapDecoder = null;
			Uri uri2 = null;
			Stream uriStream = null;
			UnmanagedMemoryStream unmanagedMemoryStream = null;
			SafeFileHandle safeFilehandle = null;
			if (uri != null)
			{
				uri2 = ((baseUri != null) ? BaseUriHelper.GetResolvedUri(baseUri, uri) : uri);
				if (insertInDecoderCache)
				{
					if ((createOptions & BitmapCreateOptions.IgnoreImageCache) != BitmapCreateOptions.None)
					{
						ImagingCache.RemoveFromDecoderCache(uri2);
					}
					bitmapDecoder = BitmapDecoder.CheckCache(uri2, out empty);
				}
			}
			SafeMILHandle decoderHandle;
			if (bitmapDecoder != null)
			{
				decoderHandle = bitmapDecoder.InternalDecoder;
			}
			else
			{
				if (uri2 != null && uri2.IsAbsoluteUri && stream == null && (uri2.Scheme == Uri.UriSchemeHttp || uri2.Scheme == Uri.UriSchemeHttps))
				{
					return new LateBoundBitmapDecoder(baseUri, uri, stream, createOptions, cacheOption, uriCachePolicy);
				}
				if (stream != null && !stream.CanSeek)
				{
					return new LateBoundBitmapDecoder(baseUri, uri, stream, createOptions, cacheOption, uriCachePolicy);
				}
				decoderHandle = BitmapDecoder.SetupDecoderFromUriOrStream(uri2, stream, cacheOption, out empty, out originalWritable, out uriStream, out unmanagedMemoryStream, out safeFilehandle);
			}
			BitmapDecoder result;
			if (MILGuidData.GUID_ContainerFormatBmp == empty)
			{
				result = new BmpBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatGif == empty)
			{
				result = new GifBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatIco == empty)
			{
				result = new IconBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatJpeg == empty)
			{
				result = new JpegBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatPng == empty)
			{
				result = new PngBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatTiff == empty)
			{
				result = new TiffBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else if (MILGuidData.GUID_ContainerFormatWmp == empty)
			{
				result = new WmpBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			else
			{
				result = new UnknownBitmapDecoder(decoderHandle, bitmapDecoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle);
			}
			return result;
		}

		// Token: 0x06005475 RID: 21621 RVA: 0x0019BEC7 File Offset: 0x0019A4C7
		public static BitmapDecoder Create(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption)
		{
			return BitmapDecoder.Create(bitmapUri, createOptions, cacheOption, null);
		}

		// Token: 0x06005476 RID: 21622 RVA: 0x0019BED2 File Offset: 0x0019A4D2
		public static BitmapDecoder Create(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, RequestCachePolicy uriCachePolicy)
		{
			if (bitmapUri == null)
			{
				throw new ArgumentNullException("bitmapUri");
			}
			return BitmapDecoder.CreateFromUriOrStream(null, bitmapUri, null, createOptions, cacheOption, uriCachePolicy, true);
		}

		// Token: 0x06005477 RID: 21623 RVA: 0x0019BEF4 File Offset: 0x0019A4F4
		public static BitmapDecoder Create(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption)
		{
			if (bitmapStream == null)
			{
				throw new ArgumentNullException("bitmapStream");
			}
			return BitmapDecoder.CreateFromUriOrStream(null, null, bitmapStream, createOptions, cacheOption, null, true);
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06005478 RID: 21624 RVA: 0x0019BF10 File Offset: 0x0019A510
		public virtual BitmapPalette Palette
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (!this._isPaletteCached)
				{
					SafeMILHandle safeMILHandle = BitmapPalette.CreateInternalPalette();
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						int num = UnsafeNativeMethods.WICBitmapDecoder.CopyPalette(this._decoderHandle, safeMILHandle);
						if (num != -2003292347)
						{
							HRESULT.Check(num);
							this._palette = new BitmapPalette(safeMILHandle);
						}
					}
					this._isPaletteCached = true;
				}
				return this._palette;
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06005479 RID: 21625 RVA: 0x0019BF98 File Offset: 0x0019A598
		public virtual ReadOnlyCollection<ColorContext> ColorContexts
		{
			get
			{
				base.VerifyAccess();
				return this.InternalColorContexts;
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x0600547A RID: 21626 RVA: 0x0019BFA8 File Offset: 0x0019A5A8
		public virtual BitmapSource Thumbnail
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (!this._isThumbnailCached)
				{
					IntPtr zero = IntPtr.Zero;
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						int thumbnail = UnsafeNativeMethods.WICBitmapDecoder.GetThumbnail(this._decoderHandle, out zero);
						if (thumbnail != -2003292348)
						{
							HRESULT.Check(thumbnail);
						}
					}
					if (zero != IntPtr.Zero)
					{
						BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = new BitmapSourceSafeMILHandle(zero);
						SafeMILHandle safeMILHandle = BitmapPalette.CreateInternalPalette();
						BitmapPalette palette = null;
						if (UnsafeNativeMethods.WICBitmapSource.CopyPalette(bitmapSourceSafeMILHandle, safeMILHandle) == 0)
						{
							palette = new BitmapPalette(safeMILHandle);
						}
						this._thumbnail = new UnmanagedBitmapWrapper(BitmapSource.CreateCachedBitmap(null, bitmapSourceSafeMILHandle, BitmapCreateOptions.PreservePixelFormat, this._cacheOption, palette));
						this._thumbnail.Freeze();
					}
					this._isThumbnailCached = true;
				}
				return this._thumbnail;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x0600547B RID: 21627 RVA: 0x0019C084 File Offset: 0x0019A684
		public virtual BitmapMetadata Metadata
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (!this._isMetadataCached)
				{
					IntPtr zero = IntPtr.Zero;
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						int metadataQueryReader = UnsafeNativeMethods.WICBitmapDecoder.GetMetadataQueryReader(this._decoderHandle, out zero);
						if (metadataQueryReader != -2003292287)
						{
							HRESULT.Check(metadataQueryReader);
						}
					}
					if (zero != IntPtr.Zero)
					{
						SafeMILHandle metadataHandle = new SafeMILHandle(zero);
						this._metadata = new BitmapMetadata(metadataHandle, true, this.IsMetadataFixedSize, this._syncObject);
						this._metadata.Freeze();
					}
					this._isMetadataCached = true;
				}
				return this._metadata;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x0600547C RID: 21628 RVA: 0x0019C140 File Offset: 0x0019A740
		public virtual BitmapCodecInfo CodecInfo
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (this._codecInfo == null)
				{
					SafeMILHandle codecInfoHandle = new SafeMILHandle();
					HRESULT.Check(UnsafeNativeMethods.WICBitmapDecoder.GetDecoderInfo(this._decoderHandle, out codecInfoHandle));
					this._codecInfo = new BitmapCodecInfoInternal(codecInfoHandle);
				}
				return this._codecInfo;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x0600547D RID: 21629 RVA: 0x0019C18B File Offset: 0x0019A78B
		public virtual ReadOnlyCollection<BitmapFrame> Frames
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (this._frames == null)
				{
					this.SetupFrames(null, null);
				}
				if (this._readOnlyFrames == null)
				{
					this._readOnlyFrames = new ReadOnlyCollection<BitmapFrame>(this._frames);
				}
				return this._readOnlyFrames;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x0600547E RID: 21630 RVA: 0x0019C1C8 File Offset: 0x0019A7C8
		public virtual BitmapSource Preview
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				if (!this._isPreviewCached)
				{
					IntPtr zero = IntPtr.Zero;
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						int preview = UnsafeNativeMethods.WICBitmapDecoder.GetPreview(this._decoderHandle, out zero);
						if (preview != -2003292287)
						{
							HRESULT.Check(preview);
						}
					}
					if (zero != IntPtr.Zero)
					{
						BitmapSourceSafeMILHandle bitmapSourceSafeMILHandle = new BitmapSourceSafeMILHandle(zero);
						SafeMILHandle safeMILHandle = BitmapPalette.CreateInternalPalette();
						BitmapPalette palette = null;
						if (UnsafeNativeMethods.WICBitmapSource.CopyPalette(bitmapSourceSafeMILHandle, safeMILHandle) == 0)
						{
							palette = new BitmapPalette(safeMILHandle);
						}
						this._preview = new UnmanagedBitmapWrapper(BitmapSource.CreateCachedBitmap(null, bitmapSourceSafeMILHandle, BitmapCreateOptions.PreservePixelFormat, this._cacheOption, palette));
						this._preview.Freeze();
					}
					this._isPreviewCached = true;
				}
				return this._preview;
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x0600547F RID: 21631 RVA: 0x0019C2A4 File Offset: 0x0019A8A4
		public virtual bool IsDownloading
		{
			get
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				return false;
			}
		}

		// Token: 0x140001D0 RID: 464
		// (add) Token: 0x06005480 RID: 21632 RVA: 0x0019C2B3 File Offset: 0x0019A8B3
		// (remove) Token: 0x06005481 RID: 21633 RVA: 0x0019C2CD File Offset: 0x0019A8CD
		public virtual event EventHandler DownloadCompleted
		{
			add
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._downloadEvent.AddEvent(value);
			}
			remove
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._downloadEvent.RemoveEvent(value);
			}
		}

		// Token: 0x140001D1 RID: 465
		// (add) Token: 0x06005482 RID: 21634 RVA: 0x0019C2E7 File Offset: 0x0019A8E7
		// (remove) Token: 0x06005483 RID: 21635 RVA: 0x0019C301 File Offset: 0x0019A901
		public virtual event EventHandler<DownloadProgressEventArgs> DownloadProgress
		{
			add
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._progressEvent.AddEvent(value);
			}
			remove
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._progressEvent.RemoveEvent(value);
			}
		}

		// Token: 0x140001D2 RID: 466
		// (add) Token: 0x06005484 RID: 21636 RVA: 0x0019C31B File Offset: 0x0019A91B
		// (remove) Token: 0x06005485 RID: 21637 RVA: 0x0019C335 File Offset: 0x0019A935
		public virtual event EventHandler<ExceptionEventArgs> DownloadFailed
		{
			add
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._failedEvent.AddEvent(value);
			}
			remove
			{
				base.VerifyAccess();
				this.EnsureBuiltInDecoder();
				this._failedEvent.RemoveEvent(value);
			}
		}

		// Token: 0x06005486 RID: 21638 RVA: 0x0019C34F File Offset: 0x0019A94F
		public virtual InPlaceBitmapMetadataWriter CreateInPlaceBitmapMetadataWriter()
		{
			base.VerifyAccess();
			this.EnsureBuiltInDecoder();
			this.CheckOriginalWritable();
			return InPlaceBitmapMetadataWriter.CreateFromDecoder(this._decoderHandle, this._syncObject);
		}

		// Token: 0x06005487 RID: 21639 RVA: 0x0019C374 File Offset: 0x0019A974
		public override string ToString()
		{
			base.VerifyAccess();
			if (!this._isBuiltInDecoder)
			{
				return base.ToString();
			}
			if (!(this._uri != null))
			{
				return "image";
			}
			if (this._baseUri != null)
			{
				return BindUriHelper.UriToString(new Uri(this._baseUri, this._uri));
			}
			return BindUriHelper.UriToString(this._uri);
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06005488 RID: 21640 RVA: 0x0019C3DA File Offset: 0x0019A9DA
		internal SafeMILHandle InternalDecoder
		{
			get
			{
				return this._decoderHandle;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06005489 RID: 21641 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool IsMetadataFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x0600548A RID: 21642 RVA: 0x0019C3E2 File Offset: 0x0019A9E2
		internal object SyncObject
		{
			get
			{
				return this._syncObject;
			}
		}

		// Token: 0x0600548B RID: 21643 RVA: 0x0019C3EA File Offset: 0x0019A9EA
		private int GetColorContexts(ref uint numContexts, IntPtr[] colorContextPtrs)
		{
			Invariant.Assert(colorContextPtrs == null || (ulong)numContexts <= (ulong)((long)colorContextPtrs.Length));
			return UnsafeNativeMethods.WICBitmapDecoder.GetColorContexts(this._decoderHandle, numContexts, colorContextPtrs, out numContexts);
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x0600548C RID: 21644 RVA: 0x0019C414 File Offset: 0x0019AA14
		internal ReadOnlyCollection<ColorContext> InternalColorContexts
		{
			get
			{
				this.EnsureBuiltInDecoder();
				if (!this._isColorContextCached)
				{
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						IList<ColorContext> colorContextsHelper = ColorContext.GetColorContextsHelper(new ColorContext.GetColorContextsDelegate(this.GetColorContexts));
						if (colorContextsHelper != null)
						{
							this._readOnlycolorContexts = new ReadOnlyCollection<ColorContext>(colorContextsHelper);
						}
						this._isColorContextCached = true;
					}
				}
				return this._readOnlycolorContexts;
			}
		}

		// Token: 0x0600548D RID: 21645 RVA: 0x0019C48C File Offset: 0x0019AA8C
		internal void CheckOriginalWritable()
		{
			if (!this._isOriginalWritable)
			{
				throw new InvalidOperationException(SR.Get("Image_OriginalStreamReadOnly"));
			}
		}

		// Token: 0x0600548E RID: 21646 RVA: 0x0019C4A8 File Offset: 0x0019AAA8
		internal static SafeMILHandle SetupDecoderFromUriOrStream(Uri uri, Stream stream, BitmapCacheOption cacheOption, out Guid clsId, out bool isOriginalWritable, out Stream uriStream, out UnmanagedMemoryStream unmanagedMemoryStream, out SafeFileHandle safeFilehandle)
		{
			IntPtr zero = IntPtr.Zero;
			Stream stream2 = null;
			string empty = string.Empty;
			unmanagedMemoryStream = null;
			safeFilehandle = null;
			isOriginalWritable = false;
			uriStream = null;
			if (uri != null)
			{
			}
			if (uri != null)
			{
				if (uri.IsAbsoluteUri && string.Compare(uri.Scheme, PackUriHelper.UriSchemePack, StringComparison.OrdinalIgnoreCase) == 0)
				{
					WebResponse webResponse = WpfWebRequestHelper.CreateRequestAndGetResponse(uri);
					string contentType = webResponse.ContentType;
					stream2 = webResponse.GetResponseStream();
					uriStream = stream2;
				}
				if (stream2 == null || stream2 == Stream.Null)
				{
					if (uri.IsAbsoluteUri)
					{
						if (SecurityHelper.MapUrlToZoneWrapper(uri) == 0)
						{
							if (uri.IsFile)
							{
								stream2 = new FileStream(uri.LocalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
							}
						}
						else if (uri.IsFile && uri.IsUnc)
						{
							stream2 = BitmapDecoder.ProcessUncFiles(uri);
						}
						else if (uri.Scheme == Uri.UriSchemeHttp)
						{
							stream2 = BitmapDecoder.ProcessHttpFiles(uri, stream);
						}
						else if (uri.Scheme == Uri.UriSchemeHttps)
						{
							stream2 = BitmapDecoder.ProcessHttpsFiles(uri, stream);
						}
						else
						{
							stream2 = WpfWebRequestHelper.CreateRequestAndGetResponseStream(uri);
						}
					}
					else
					{
						stream2 = new FileStream(uri.OriginalString, FileMode.Open, FileAccess.Read, FileShare.Read);
					}
					uriStream = stream2;
				}
			}
			if (stream2 != null)
			{
				stream = stream2;
			}
			else
			{
				isOriginalWritable = (stream.CanSeek && stream.CanWrite);
			}
			stream = BitmapDecoder.GetSeekableStream(stream);
			if (stream is UnmanagedMemoryStream)
			{
				unmanagedMemoryStream = (stream as UnmanagedMemoryStream);
			}
			IntPtr pIStream = IntPtr.Zero;
			if (stream is FileStream)
			{
				FileStream fileStream = stream as FileStream;
				try
				{
					safeFilehandle = fileStream.SafeFileHandle;
				}
				catch
				{
					safeFilehandle = null;
				}
			}
			SafeMILHandle safeMILHandle;
			try
			{
				Guid guid = new Guid(MILGuidData.GUID_VendorMicrosoft);
				uint metadataFlags = 0U;
				if (cacheOption == BitmapCacheOption.OnLoad)
				{
					metadataFlags = 1U;
				}
				if (safeFilehandle != null)
				{
					using (FactoryMaker factoryMaker = new FactoryMaker())
					{
						HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateDecoderFromFileHandle(factoryMaker.ImagingFactoryPtr, safeFilehandle, ref guid, metadataFlags, out zero));
						goto IL_1E9;
					}
				}
				pIStream = BitmapDecoder.GetIStreamFromStream(ref stream);
				using (FactoryMaker factoryMaker2 = new FactoryMaker())
				{
					HRESULT.Check(UnsafeNativeMethods.WICImagingFactory.CreateDecoderFromStream(factoryMaker2.ImagingFactoryPtr, pIStream, ref guid, metadataFlags, out zero));
				}
				IL_1E9:
				safeMILHandle = new SafeMILHandle(zero);
			}
			catch
			{
				safeMILHandle = null;
				throw;
			}
			finally
			{
				UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref pIStream);
			}
			string text;
			clsId = BitmapDecoder.GetCLSIDFromDecoder(safeMILHandle, out text);
			return safeMILHandle;
		}

		// Token: 0x0600548F RID: 21647 RVA: 0x0019C704 File Offset: 0x0019AD04
		private static Stream ProcessHttpsFiles(Uri uri, Stream stream)
		{
			Stream stream2 = stream;
			if (stream2 == null || !stream2.CanSeek)
			{
				stream2 = WpfWebRequestHelper.GetResponseStream(WpfWebRequestHelper.CreateRequest(uri));
			}
			return stream2;
		}

		// Token: 0x06005490 RID: 21648 RVA: 0x0019C704 File Offset: 0x0019AD04
		private static Stream ProcessHttpFiles(Uri uri, Stream stream)
		{
			Stream stream2 = stream;
			if (stream2 == null || !stream2.CanSeek)
			{
				stream2 = WpfWebRequestHelper.GetResponseStream(WpfWebRequestHelper.CreateRequest(uri));
			}
			return stream2;
		}

		// Token: 0x06005491 RID: 21649 RVA: 0x0019C72B File Offset: 0x0019AD2B
		private static Stream ProcessUncFiles(Uri uri)
		{
			return new FileStream(uri.LocalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x06005492 RID: 21650 RVA: 0x0019C73C File Offset: 0x0019AD3C
		private static Guid GetCLSIDFromDecoder(SafeMILHandle decoderHandle, out string decoderMimeTypes)
		{
			SafeMILHandle this_PTR = new SafeMILHandle();
			HRESULT.Check(UnsafeNativeMethods.WICBitmapDecoder.GetDecoderInfo(decoderHandle, out this_PTR));
			Guid result;
			HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetContainerFormat(this_PTR, out result));
			StringBuilder stringBuilder = null;
			uint num = 0U;
			HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetMimeTypes(this_PTR, 0U, stringBuilder, out num));
			if (num > 0U)
			{
				stringBuilder = new StringBuilder((int)num);
				HRESULT.Check(UnsafeNativeMethods.WICBitmapCodecInfo.GetMimeTypes(this_PTR, num, stringBuilder, out num));
			}
			if (stringBuilder != null)
			{
				decoderMimeTypes = stringBuilder.ToString();
			}
			else
			{
				decoderMimeTypes = string.Empty;
			}
			return result;
		}

		// Token: 0x06005493 RID: 21651 RVA: 0x0019C7AC File Offset: 0x0019ADAC
		private static Stream GetSeekableStream(Stream bitmapStream)
		{
			if (bitmapStream.CanSeek)
			{
				return bitmapStream;
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] buffer = new byte[1024];
			for (;;)
			{
				int num = bitmapStream.Read(buffer, 0, 1024);
				if (num <= 0)
				{
					break;
				}
				memoryStream.Write(buffer, 0, num);
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}

		// Token: 0x06005494 RID: 21652 RVA: 0x0019C7FC File Offset: 0x0019ADFC
		private static BitmapDecoder CheckCache(Uri uri, out Guid clsId)
		{
			clsId = Guid.Empty;
			if (uri != null)
			{
				WeakReference weakReference = ImagingCache.CheckDecoderCache(uri) as WeakReference;
				if (weakReference != null)
				{
					BitmapDecoder bitmapDecoder = weakReference.Target as BitmapDecoder;
					if (bitmapDecoder != null && bitmapDecoder.CheckAccess())
					{
						object syncObject = bitmapDecoder.SyncObject;
						lock (syncObject)
						{
							string text;
							clsId = BitmapDecoder.GetCLSIDFromDecoder(bitmapDecoder.InternalDecoder, out text);
							return bitmapDecoder;
						}
					}
					if (bitmapDecoder == null)
					{
						ImagingCache.RemoveFromDecoderCache(uri);
					}
				}
			}
			return null;
		}

		// Token: 0x06005495 RID: 21653 RVA: 0x0019C898 File Offset: 0x0019AE98
		private void Initialize(BitmapDecoder decoder)
		{
			this._isBuiltInDecoder = true;
			if (decoder != null)
			{
				this.SetupFrames(decoder, null);
				this._cachedDecoder = decoder;
			}
			else if ((this._createOptions & BitmapCreateOptions.DelayCreation) == BitmapCreateOptions.None && this._cacheOption == BitmapCacheOption.OnLoad)
			{
				this.SetupFrames(null, null);
				this.CloseStream();
			}
			if (this._uri != null && decoder == null && this._shouldCacheDecoder)
			{
				ImagingCache.AddToDecoderCache((this._baseUri == null) ? this._uri : new Uri(this._baseUri, this._uri), new WeakReference(this));
			}
		}

		// Token: 0x06005496 RID: 21654 RVA: 0x0019C92C File Offset: 0x0019AF2C
		internal void CloseStream()
		{
			if (this._uriStream != null)
			{
				this._uriStream.Close();
				this._uriStream = null;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06005497 RID: 21655 RVA: 0x0019C950 File Offset: 0x0019AF50
		internal void SetupFrames(BitmapDecoder decoder, ReadOnlyCollection<BitmapFrame> frames)
		{
			uint num = 1U;
			HRESULT.Check(UnsafeNativeMethods.WICBitmapDecoder.GetFrameCount(this._decoderHandle, out num));
			this._frames = new List<BitmapFrame>((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				if (i > 0 && this._cacheOption != BitmapCacheOption.OnLoad)
				{
					this._createOptions |= BitmapCreateOptions.DelayCreation;
				}
				BitmapFrameDecode bitmapFrameDecode;
				if (frames != null && frames.Count == i + 1)
				{
					bitmapFrameDecode = (frames[i] as BitmapFrameDecode);
					bitmapFrameDecode.UpdateDecoder(this);
				}
				else if (decoder == null)
				{
					bitmapFrameDecode = new BitmapFrameDecode(i, this._createOptions, this._cacheOption, this);
					bitmapFrameDecode.Freeze();
				}
				else
				{
					bitmapFrameDecode = new BitmapFrameDecode(i, this._createOptions, this._cacheOption, decoder.Frames[i] as BitmapFrameDecode);
					bitmapFrameDecode.Freeze();
				}
				this._frames.Add(bitmapFrameDecode);
			}
		}

		// Token: 0x06005498 RID: 21656 RVA: 0x0019CA25 File Offset: 0x0019B025
		private void EnsureBuiltInDecoder()
		{
			if (!this._isBuiltInDecoder)
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06005499 RID: 21657 RVA: 0x0019CA38 File Offset: 0x0019B038
		private unsafe static IntPtr GetIStreamFromStream(ref Stream bitmapStream)
		{
			IntPtr intPtr = IntPtr.Zero;
			bool canSeek = bitmapStream.CanSeek;
			if (bitmapStream is UnmanagedMemoryStream)
			{
				UnmanagedMemoryStream unmanagedMemoryStream = bitmapStream as UnmanagedMemoryStream;
				IntPtr intPtr2 = IntPtr.Zero;
				intPtr2 = (IntPtr)((void*)unmanagedMemoryStream.PositionPointer);
				int bufferSize = (int)unmanagedMemoryStream.Length;
				if (intPtr2 != IntPtr.Zero)
				{
					intPtr = StreamAsIStream.IStreamFrom(intPtr2, bufferSize);
				}
			}
			else
			{
				intPtr = StreamAsIStream.IStreamFrom(bitmapStream);
				if (intPtr == IntPtr.Zero)
				{
					throw new InvalidOperationException(SR.Get("Image_CantDealWithStream"));
				}
				if (!canSeek || (!bitmapStream.CanWrite && bitmapStream.Length <= 1048576L))
				{
					IntPtr intPtr3 = StreamAsIStream.IStreamMemoryFrom(intPtr);
					if (intPtr3 != IntPtr.Zero)
					{
						UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref intPtr);
						bitmapStream = Stream.Null;
						return intPtr3;
					}
					if (!canSeek)
					{
						throw new InvalidOperationException(SR.Get("Image_CantDealWithStream"));
					}
				}
			}
			if (intPtr == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.Get("Image_CantDealWithStream"));
			}
			return intPtr;
		}

		// Token: 0x0600549A RID: 21658 RVA: 0x0019CB30 File Offset: 0x0019B130
		internal bool CanConvertToString()
		{
			return this._uri != null;
		}

		// Token: 0x0600549B RID: 21659
		internal abstract void SealObject();

		// Token: 0x04002F3F RID: 12095
		private bool _isBuiltInDecoder;

		// Token: 0x04002F40 RID: 12096
		private SafeMILHandle _decoderHandle;

		// Token: 0x04002F41 RID: 12097
		private bool _shouldCacheDecoder = true;

		// Token: 0x04002F42 RID: 12098
		private bool _isOriginalWritable;

		// Token: 0x04002F43 RID: 12099
		private bool _isPaletteCached;

		// Token: 0x04002F44 RID: 12100
		private BitmapPalette _palette;

		// Token: 0x04002F45 RID: 12101
		private bool _isColorContextCached;

		// Token: 0x04002F46 RID: 12102
		internal ReadOnlyCollection<ColorContext> _readOnlycolorContexts;

		// Token: 0x04002F47 RID: 12103
		private bool _isThumbnailCached;

		// Token: 0x04002F48 RID: 12104
		private BitmapMetadata _metadata;

		// Token: 0x04002F49 RID: 12105
		private bool _isMetadataCached;

		// Token: 0x04002F4A RID: 12106
		private BitmapSource _thumbnail;

		// Token: 0x04002F4B RID: 12107
		private BitmapCodecInfo _codecInfo;

		// Token: 0x04002F4C RID: 12108
		private bool _isPreviewCached;

		// Token: 0x04002F4D RID: 12109
		private BitmapSource _preview;

		// Token: 0x04002F4E RID: 12110
		internal List<BitmapFrame> _frames;

		// Token: 0x04002F4F RID: 12111
		internal ReadOnlyCollection<BitmapFrame> _readOnlyFrames;

		// Token: 0x04002F50 RID: 12112
		internal Stream _stream;

		// Token: 0x04002F51 RID: 12113
		internal Uri _uri;

		// Token: 0x04002F52 RID: 12114
		internal Uri _baseUri;

		// Token: 0x04002F53 RID: 12115
		internal Stream _uriStream;

		// Token: 0x04002F54 RID: 12116
		internal BitmapCreateOptions _createOptions;

		// Token: 0x04002F55 RID: 12117
		internal BitmapCacheOption _cacheOption;

		// Token: 0x04002F56 RID: 12118
		internal UniqueEventHelper _downloadEvent = new UniqueEventHelper();

		// Token: 0x04002F57 RID: 12119
		internal UniqueEventHelper<DownloadProgressEventArgs> _progressEvent = new UniqueEventHelper<DownloadProgressEventArgs>();

		// Token: 0x04002F58 RID: 12120
		internal UniqueEventHelper<ExceptionEventArgs> _failedEvent = new UniqueEventHelper<ExceptionEventArgs>();

		// Token: 0x04002F59 RID: 12121
		private object _syncObject = new object();

		// Token: 0x04002F5A RID: 12122
		private UnmanagedMemoryStream _unmanagedMemoryStream;

		// Token: 0x04002F5B RID: 12123
		private SafeFileHandle _safeFilehandle;

		// Token: 0x04002F5C RID: 12124
		private BitmapDecoder _cachedDecoder;
	}
}
