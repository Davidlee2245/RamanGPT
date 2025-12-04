using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Cache;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086E RID: 2158
	public sealed class LateBoundBitmapDecoder : BitmapDecoder
	{
		// Token: 0x060054E8 RID: 21736 RVA: 0x0019DECC File Offset: 0x0019C4CC
		internal LateBoundBitmapDecoder(Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, RequestCachePolicy requestCachePolicy) : base(true)
		{
			this._baseUri = baseUri;
			this._uri = uri;
			this._stream = stream;
			this._createOptions = createOptions;
			this._cacheOption = cacheOption;
			this._requestCachePolicy = requestCachePolicy;
			Uri uri2 = (this._baseUri != null) ? new Uri(this._baseUri, this._uri) : this._uri;
			if (uri2 != null && (uri2.Scheme == Uri.UriSchemeHttp || uri2.Scheme == Uri.UriSchemeHttps))
			{
				BitmapDownload.BeginDownload(this, uri2, this._requestCachePolicy, this._stream);
				this._isDownloading = true;
			}
			if (this._stream != null && !this._stream.CanSeek)
			{
				BitmapDownload.BeginDownload(this, uri2, this._requestCachePolicy, this._stream);
				this._isDownloading = true;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x060054E9 RID: 21737 RVA: 0x0019DFAB File Offset: 0x0019C5AB
		public override BitmapPalette Palette
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					return null;
				}
				return this.Decoder.Palette;
			}
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x060054EA RID: 21738 RVA: 0x0019DFC8 File Offset: 0x0019C5C8
		public override ReadOnlyCollection<ColorContext> ColorContexts
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					return null;
				}
				return this.Decoder.ColorContexts;
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x060054EB RID: 21739 RVA: 0x0019DFE5 File Offset: 0x0019C5E5
		public override BitmapSource Thumbnail
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					return null;
				}
				return this.Decoder.Thumbnail;
			}
		}

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x060054EC RID: 21740 RVA: 0x0019E002 File Offset: 0x0019C602
		public override BitmapCodecInfo CodecInfo
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					return null;
				}
				return this.Decoder.CodecInfo;
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x060054ED RID: 21741 RVA: 0x0019E020 File Offset: 0x0019C620
		public override ReadOnlyCollection<BitmapFrame> Frames
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					if (this._readOnlyFrames == null)
					{
						this._frames = new List<BitmapFrame>(1);
						this._frames.Add(new BitmapFrameDecode(0, this._createOptions, this._cacheOption, this));
						this._readOnlyFrames = new ReadOnlyCollection<BitmapFrame>(this._frames);
					}
					return this._readOnlyFrames;
				}
				return this.Decoder.Frames;
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x0019E090 File Offset: 0x0019C690
		public override BitmapSource Preview
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading)
				{
					return null;
				}
				return this.Decoder.Preview;
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x060054EF RID: 21743 RVA: 0x0019E0AD File Offset: 0x0019C6AD
		public BitmapDecoder Decoder
		{
			get
			{
				base.VerifyAccess();
				if (this._isDownloading || this._failed)
				{
					return null;
				}
				this.EnsureDecoder();
				return this._realDecoder;
			}
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x060054F0 RID: 21744 RVA: 0x0019E0D3 File Offset: 0x0019C6D3
		public override bool IsDownloading
		{
			get
			{
				base.VerifyAccess();
				return this._isDownloading;
			}
		}

		// Token: 0x060054F1 RID: 21745 RVA: 0x0019E0E4 File Offset: 0x0019C6E4
		private void EnsureDecoder()
		{
			if (this._realDecoder == null)
			{
				this._realDecoder = BitmapDecoder.CreateFromUriOrStream(this._baseUri, this._uri, this._stream, this._createOptions & ~BitmapCreateOptions.DelayCreation, this._cacheOption, this._requestCachePolicy, true);
				if (this._readOnlyFrames != null)
				{
					this._realDecoder.SetupFrames(null, this._readOnlyFrames);
					this._readOnlyFrames = null;
					this._frames = null;
				}
			}
		}

		// Token: 0x060054F2 RID: 21746 RVA: 0x0019E154 File Offset: 0x0019C754
		internal object DownloadCallback(object arg)
		{
			Stream stream = (Stream)arg;
			this._stream = stream;
			if ((this._createOptions & BitmapCreateOptions.DelayCreation) == BitmapCreateOptions.None)
			{
				try
				{
					this.EnsureDecoder();
				}
				catch (Exception arg2)
				{
					return this.ExceptionCallback(arg2);
				}
			}
			this._isDownloading = false;
			this._downloadEvent.InvokeEvents(this, null);
			return null;
		}

		// Token: 0x060054F3 RID: 21747 RVA: 0x0019E1B4 File Offset: 0x0019C7B4
		internal object ProgressCallback(object arg)
		{
			int percentComplete = (int)arg;
			this._progressEvent.InvokeEvents(this, new DownloadProgressEventArgs(percentComplete));
			return null;
		}

		// Token: 0x060054F4 RID: 21748 RVA: 0x0019E1DB File Offset: 0x0019C7DB
		internal object ExceptionCallback(object arg)
		{
			this._isDownloading = false;
			this._failed = true;
			this._failedEvent.InvokeEvents(this, new ExceptionEventArgs((Exception)arg));
			return null;
		}

		// Token: 0x060054F5 RID: 21749 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002F75 RID: 12149
		private bool _isDownloading;

		// Token: 0x04002F76 RID: 12150
		private bool _failed;

		// Token: 0x04002F77 RID: 12151
		private BitmapDecoder _realDecoder;

		// Token: 0x04002F78 RID: 12152
		private RequestCachePolicy _requestCachePolicy;
	}
}
