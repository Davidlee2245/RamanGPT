using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000879 RID: 2169
	internal sealed class BitmapFrameDecode : BitmapFrame
	{
		// Token: 0x06005530 RID: 21808 RVA: 0x0019E604 File Offset: 0x0019CC04
		internal BitmapFrameDecode(int frameNumber, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, BitmapDecoder decoder) : base(true)
		{
			this._bitmapInit.BeginInit();
			this._frameNumber = frameNumber;
			this._isThumbnailCached = false;
			this._isMetadataCached = false;
			this._frameSource = null;
			this._decoder = decoder;
			this._syncObject = decoder.SyncObject;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._bitmapInit.EndInit();
			if ((createOptions & BitmapCreateOptions.DelayCreation) != BitmapCreateOptions.None)
			{
				base.DelayCreation = true;
				return;
			}
			this.FinalizeCreation();
		}

		// Token: 0x06005531 RID: 21809 RVA: 0x0019E680 File Offset: 0x0019CC80
		internal BitmapFrameDecode(int frameNumber, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, BitmapFrameDecode frameDecode) : base(true)
		{
			this._bitmapInit.BeginInit();
			this._frameNumber = frameNumber;
			base.WicSourceHandle = frameDecode.WicSourceHandle;
			base.IsSourceCached = frameDecode.IsSourceCached;
			base.CreationCompleted = frameDecode.CreationCompleted;
			this._frameSource = frameDecode._frameSource;
			this._decoder = frameDecode.Decoder;
			this._syncObject = this._decoder.SyncObject;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._thumbnail = frameDecode._thumbnail;
			this._isThumbnailCached = frameDecode._isThumbnailCached;
			this._metadata = frameDecode._metadata;
			this._isMetadataCached = frameDecode._isMetadataCached;
			this._readOnlycolorContexts = frameDecode._readOnlycolorContexts;
			this._isColorContextCached = frameDecode._isColorContextCached;
			this._bitmapInit.EndInit();
			if ((createOptions & BitmapCreateOptions.DelayCreation) != BitmapCreateOptions.None)
			{
				base.DelayCreation = true;
				return;
			}
			if (!base.CreationCompleted)
			{
				this.FinalizeCreation();
				return;
			}
			this.UpdateCachedSettings();
		}

		// Token: 0x06005532 RID: 21810 RVA: 0x0019E784 File Offset: 0x0019CD84
		internal BitmapFrameDecode(int frameNumber, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, LateBoundBitmapDecoder decoder) : base(true)
		{
			this._bitmapInit.BeginInit();
			this._frameNumber = frameNumber;
			byte[] pixels = new byte[4];
			BitmapSource bitmapSource = BitmapSource.Create(1, 1, 96.0, 96.0, PixelFormats.Pbgra32, null, pixels, 4);
			base.WicSourceHandle = bitmapSource.WicSourceHandle;
			this._decoder = decoder;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._decoder.DownloadCompleted += this.OnDownloadCompleted;
			this._decoder.DownloadProgress += this.OnDownloadProgress;
			this._decoder.DownloadFailed += this.OnDownloadFailed;
			this._bitmapInit.EndInit();
		}

		// Token: 0x06005533 RID: 21811 RVA: 0x0019E845 File Offset: 0x0019CE45
		private BitmapFrameDecode() : base(true)
		{
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06005534 RID: 21812 RVA: 0x0019E84E File Offset: 0x0019CE4E
		// (set) Token: 0x06005535 RID: 21813 RVA: 0x00113D47 File Offset: 0x00112347
		public override Uri BaseUri
		{
			get
			{
				base.ReadPreamble();
				return this._decoder._baseUri;
			}
			set
			{
				base.WritePreamble();
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06005536 RID: 21814 RVA: 0x0019E861 File Offset: 0x0019CE61
		public override BitmapSource Thumbnail
		{
			get
			{
				base.ReadPreamble();
				this.EnsureThumbnail();
				return this._thumbnail;
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06005537 RID: 21815 RVA: 0x0019E875 File Offset: 0x0019CE75
		public override ImageMetadata Metadata
		{
			get
			{
				base.ReadPreamble();
				return this.InternalMetadata;
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x0019E883 File Offset: 0x0019CE83
		public override BitmapDecoder Decoder
		{
			get
			{
				base.ReadPreamble();
				return this._decoder;
			}
		}

		// Token: 0x06005539 RID: 21817 RVA: 0x0019E891 File Offset: 0x0019CE91
		private int GetColorContexts(ref uint numContexts, IntPtr[] colorContextPtrs)
		{
			Invariant.Assert(colorContextPtrs == null || (ulong)numContexts <= (ulong)((long)colorContextPtrs.Length));
			return UnsafeNativeMethods.WICBitmapFrameDecode.GetColorContexts(this._frameSource, numContexts, colorContextPtrs, out numContexts);
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x0019E8BC File Offset: 0x0019CEBC
		public override ReadOnlyCollection<ColorContext> ColorContexts
		{
			get
			{
				base.ReadPreamble();
				if (!this._isColorContextCached && !this.IsDownloading)
				{
					this.EnsureSource();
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

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x0600553B RID: 21819 RVA: 0x0019E940 File Offset: 0x0019CF40
		public override bool IsDownloading
		{
			get
			{
				base.ReadPreamble();
				return this.Decoder.IsDownloading;
			}
		}

		// Token: 0x0600553C RID: 21820 RVA: 0x0019E953 File Offset: 0x0019CF53
		public override InPlaceBitmapMetadataWriter CreateInPlaceBitmapMetadataWriter()
		{
			base.ReadPreamble();
			if (this._decoder != null)
			{
				this._decoder.CheckOriginalWritable();
			}
			base.CheckIfSiteOfOrigin();
			this.EnsureSource();
			return InPlaceBitmapMetadataWriter.CreateFromFrameDecode(this._frameSource, this._syncObject);
		}

		// Token: 0x0600553D RID: 21821 RVA: 0x0019E98B File Offset: 0x0019CF8B
		internal override bool CanSerializeToString()
		{
			base.ReadPreamble();
			return this._decoder.CanConvertToString();
		}

		// Token: 0x0600553E RID: 21822 RVA: 0x0019E99E File Offset: 0x0019CF9E
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			if (this._decoder != null)
			{
				return this._decoder.ToString();
			}
			return base.ConvertToString(format, provider);
		}

		// Token: 0x0600553F RID: 21823 RVA: 0x0019E9C2 File Offset: 0x0019CFC2
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapFrameDecode();
		}

		// Token: 0x06005540 RID: 21824 RVA: 0x0019E9CC File Offset: 0x0019CFCC
		private void CopyCommon(BitmapFrameDecode sourceBitmapFrameDecode)
		{
			this._bitmapInit.BeginInit();
			this._frameNumber = sourceBitmapFrameDecode._frameNumber;
			this._isThumbnailCached = sourceBitmapFrameDecode._isThumbnailCached;
			this._isMetadataCached = sourceBitmapFrameDecode._isMetadataCached;
			this._isColorContextCached = sourceBitmapFrameDecode._isColorContextCached;
			this._frameSource = sourceBitmapFrameDecode._frameSource;
			this._thumbnail = sourceBitmapFrameDecode._thumbnail;
			this._metadata = sourceBitmapFrameDecode.InternalMetadata;
			this._readOnlycolorContexts = sourceBitmapFrameDecode._readOnlycolorContexts;
			this._decoder = sourceBitmapFrameDecode._decoder;
			if (this._decoder != null && this._decoder.IsDownloading)
			{
				this._weakBitmapFrameDecodeEventSink = new BitmapFrameDecode.WeakBitmapFrameDecodeEventSink(this, sourceBitmapFrameDecode);
			}
			this._syncObject = this._decoder.SyncObject;
			this._createOptions = sourceBitmapFrameDecode._createOptions;
			this._cacheOption = sourceBitmapFrameDecode._cacheOption;
			this._bitmapInit.EndInit();
		}

		// Token: 0x06005541 RID: 21825 RVA: 0x0019EAA8 File Offset: 0x0019D0A8
		protected override void CloneCore(Freezable sourceFreezable)
		{
			BitmapFrameDecode sourceBitmapFrameDecode = (BitmapFrameDecode)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameDecode);
		}

		// Token: 0x06005542 RID: 21826 RVA: 0x0019EACC File Offset: 0x0019D0CC
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			BitmapFrameDecode sourceBitmapFrameDecode = (BitmapFrameDecode)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameDecode);
		}

		// Token: 0x06005543 RID: 21827 RVA: 0x0019EAF0 File Offset: 0x0019D0F0
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapFrameDecode sourceBitmapFrameDecode = (BitmapFrameDecode)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameDecode);
		}

		// Token: 0x06005544 RID: 21828 RVA: 0x0019EB14 File Offset: 0x0019D114
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			BitmapFrameDecode sourceBitmapFrameDecode = (BitmapFrameDecode)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceBitmapFrameDecode);
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x0019EB36 File Offset: 0x0019D136
		internal void UpdateDecoder(BitmapDecoder decoder)
		{
			this._decoder = decoder;
			this._syncObject = decoder.SyncObject;
			base.WicSourceHandle = null;
			this._needsUpdate = true;
			this.FinalizeCreation();
			base.RegisterForAsyncUpdateResource();
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x0019EB68 File Offset: 0x0019D168
		internal override void FinalizeCreation()
		{
			this.EnsureSource();
			base.WicSourceHandle = this._frameSource;
			this.UpdateCachedSettings();
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				base.WicSourceHandle = BitmapSource.CreateCachedBitmap(this, this._frameSource, this._createOptions, this._cacheOption, this.Palette);
			}
			base.IsSourceCached = (this._cacheOption != BitmapCacheOption.None);
			base.CreationCompleted = true;
			this.UpdateCachedSettings();
			this.EnsureThumbnail();
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06005547 RID: 21831 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal override bool ShouldCloneEventDelegates
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x0019EC04 File Offset: 0x0019D204
		private void OnDownloadCompleted(object sender, EventArgs e)
		{
			LateBoundBitmapDecoder lateBoundBitmapDecoder = (LateBoundBitmapDecoder)sender;
			lateBoundBitmapDecoder.DownloadCompleted -= this.OnDownloadCompleted;
			lateBoundBitmapDecoder.DownloadProgress -= this.OnDownloadProgress;
			lateBoundBitmapDecoder.DownloadFailed -= this.OnDownloadFailed;
			base.FireChanged();
			this._downloadEvent.InvokeEvents(this, null);
		}

		// Token: 0x06005549 RID: 21833 RVA: 0x00123AD9 File Offset: 0x001220D9
		private void OnDownloadProgress(object sender, DownloadProgressEventArgs e)
		{
			this._progressEvent.InvokeEvents(this, e);
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x0019EC60 File Offset: 0x0019D260
		private void OnDownloadFailed(object sender, ExceptionEventArgs e)
		{
			LateBoundBitmapDecoder lateBoundBitmapDecoder = (LateBoundBitmapDecoder)sender;
			lateBoundBitmapDecoder.DownloadCompleted -= this.OnDownloadCompleted;
			lateBoundBitmapDecoder.DownloadProgress -= this.OnDownloadProgress;
			lateBoundBitmapDecoder.DownloadFailed -= this.OnDownloadFailed;
			this._failedEvent.InvokeEvents(this, e);
		}

		// Token: 0x0600554B RID: 21835 RVA: 0x0019ECB5 File Offset: 0x0019D2B5
		private void OnOriginalDownloadCompleted(BitmapFrameDecode original, EventArgs e)
		{
			this.CleanUpWeakEventSink();
			this.UpdateDecoder(original.Decoder);
			base.FireChanged();
			this._downloadEvent.InvokeEvents(this, e);
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x0019ECDC File Offset: 0x0019D2DC
		private void OnOriginalDownloadFailed(ExceptionEventArgs e)
		{
			this.CleanUpWeakEventSink();
			this._failedEvent.InvokeEvents(this, e);
		}

		// Token: 0x0600554D RID: 21837 RVA: 0x0019ECF1 File Offset: 0x0019D2F1
		private void CleanUpWeakEventSink()
		{
			this._weakBitmapFrameDecodeEventSink.DetachSourceDownloadHandlers();
			this._weakBitmapFrameDecodeEventSink = null;
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x0019ED08 File Offset: 0x0019D308
		private void EnsureThumbnail()
		{
			if (this._isThumbnailCached || this.IsDownloading)
			{
				return;
			}
			this.EnsureSource();
			IntPtr zero = IntPtr.Zero;
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				int thumbnail = UnsafeNativeMethods.WICBitmapFrameDecode.GetThumbnail(this._frameSource, out zero);
				if (thumbnail != -2003292348)
				{
					HRESULT.Check(thumbnail);
				}
			}
			this._isThumbnailCached = true;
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
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x0600554F RID: 21839 RVA: 0x0019EDDC File Offset: 0x0019D3DC
		// (set) Token: 0x06005550 RID: 21840 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override BitmapMetadata InternalMetadata
		{
			get
			{
				base.CheckIfSiteOfOrigin();
				if (!this._isMetadataCached && !this.IsDownloading)
				{
					this.EnsureSource();
					IntPtr zero = IntPtr.Zero;
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						int metadataQueryReader = UnsafeNativeMethods.WICBitmapFrameDecode.GetMetadataQueryReader(this._frameSource, out zero);
						if (metadataQueryReader != -2003292287)
						{
							HRESULT.Check(metadataQueryReader);
						}
					}
					if (zero != IntPtr.Zero)
					{
						SafeMILHandle metadataHandle = new SafeMILHandle(zero);
						this._metadata = new BitmapMetadata(metadataHandle, true, this._decoder != null && this._decoder.IsMetadataFixedSize, this._syncObject);
						this._metadata.Freeze();
					}
					this._isMetadataCached = true;
				}
				return this._metadata;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x0019EEB4 File Offset: 0x0019D4B4
		private void EnsureSource()
		{
			if (this._frameSource == null)
			{
				if (this._decoder == null)
				{
					HRESULT.Check(-2003292404);
				}
				if (this._decoder.InternalDecoder == null)
				{
					this._decoder = ((LateBoundBitmapDecoder)this._decoder).Decoder;
					this._syncObject = this._decoder.SyncObject;
				}
				IntPtr zero = IntPtr.Zero;
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					HRESULT.Check(UnsafeNativeMethods.WICBitmapDecoder.GetFrame(this._decoder.InternalDecoder, (uint)this._frameNumber, out zero));
					this._frameSource = new BitmapSourceSafeMILHandle(zero);
					this._frameSource.CalculateSize();
				}
			}
		}

		// Token: 0x04002F7B RID: 12155
		private BitmapSourceSafeMILHandle _frameSource;

		// Token: 0x04002F7C RID: 12156
		private int _frameNumber;

		// Token: 0x04002F7D RID: 12157
		private bool _isThumbnailCached;

		// Token: 0x04002F7E RID: 12158
		private bool _isMetadataCached;

		// Token: 0x04002F7F RID: 12159
		private bool _isColorContextCached;

		// Token: 0x04002F80 RID: 12160
		private BitmapCreateOptions _createOptions;

		// Token: 0x04002F81 RID: 12161
		private BitmapCacheOption _cacheOption;

		// Token: 0x04002F82 RID: 12162
		private BitmapDecoder _decoder;

		// Token: 0x04002F83 RID: 12163
		private BitmapFrameDecode.WeakBitmapFrameDecodeEventSink _weakBitmapFrameDecodeEventSink;

		// Token: 0x02000884 RID: 2180
		private class WeakBitmapFrameDecodeEventSink : WeakReference
		{
			// Token: 0x060055C1 RID: 21953 RVA: 0x001A09C4 File Offset: 0x0019EFC4
			public WeakBitmapFrameDecodeEventSink(BitmapFrameDecode cloned, BitmapFrameDecode original) : base(cloned)
			{
				this._original = original;
				if (!this._original.IsFrozen)
				{
					this._original.DownloadCompleted += this.OnSourceDownloadCompleted;
					this._original.DownloadFailed += this.OnSourceDownloadFailed;
					this._original.DownloadProgress += this.OnSourceDownloadProgress;
				}
			}

			// Token: 0x060055C2 RID: 21954 RVA: 0x001A0A34 File Offset: 0x0019F034
			public void OnSourceDownloadCompleted(object sender, EventArgs e)
			{
				BitmapFrameDecode bitmapFrameDecode = this.Target as BitmapFrameDecode;
				if (bitmapFrameDecode != null)
				{
					bitmapFrameDecode.OnOriginalDownloadCompleted(this._original, e);
					return;
				}
				this.DetachSourceDownloadHandlers();
			}

			// Token: 0x060055C3 RID: 21955 RVA: 0x001A0A64 File Offset: 0x0019F064
			public void OnSourceDownloadFailed(object sender, ExceptionEventArgs e)
			{
				BitmapFrameDecode bitmapFrameDecode = this.Target as BitmapFrameDecode;
				if (bitmapFrameDecode != null)
				{
					bitmapFrameDecode.OnOriginalDownloadFailed(e);
					return;
				}
				this.DetachSourceDownloadHandlers();
			}

			// Token: 0x060055C4 RID: 21956 RVA: 0x001A0A90 File Offset: 0x0019F090
			public void OnSourceDownloadProgress(object sender, DownloadProgressEventArgs e)
			{
				BitmapFrameDecode bitmapFrameDecode = this.Target as BitmapFrameDecode;
				if (bitmapFrameDecode != null)
				{
					bitmapFrameDecode.OnDownloadProgress(sender, e);
					return;
				}
				this.DetachSourceDownloadHandlers();
			}

			// Token: 0x060055C5 RID: 21957 RVA: 0x001A0ABC File Offset: 0x0019F0BC
			public void DetachSourceDownloadHandlers()
			{
				if (!this._original.IsFrozen)
				{
					this._original.DownloadCompleted -= this.OnSourceDownloadCompleted;
					this._original.DownloadFailed -= this.OnSourceDownloadFailed;
					this._original.DownloadProgress -= this.OnSourceDownloadProgress;
				}
			}

			// Token: 0x04002FD5 RID: 12245
			private BitmapFrameDecode _original;
		}
	}
}
