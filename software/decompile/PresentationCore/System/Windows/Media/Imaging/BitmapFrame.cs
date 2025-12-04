using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Cache;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200042D RID: 1069
	public abstract class BitmapFrame : BitmapSource, IUriContext
	{
		// Token: 0x06002E09 RID: 11785 RVA: 0x001268F4 File Offset: 0x00124EF4
		protected BitmapFrame()
		{
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x001268FC File Offset: 0x00124EFC
		internal BitmapFrame(bool useVirtuals) : base(useVirtuals)
		{
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x00126908 File Offset: 0x00124F08
		internal static BitmapFrame CreateFromUriOrStream(Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, RequestCachePolicy uriCachePolicy)
		{
			if (uri != null)
			{
				BitmapDecoder bitmapDecoder = BitmapDecoder.CreateFromUriOrStream(baseUri, uri, null, createOptions, cacheOption, uriCachePolicy, true);
				if (bitmapDecoder.Frames.Count == 0)
				{
					throw new ArgumentException(SR.Get("Image_NoDecodeFrames"), "uri");
				}
				return bitmapDecoder.Frames[0];
			}
			else
			{
				BitmapDecoder bitmapDecoder2 = BitmapDecoder.Create(stream, createOptions, cacheOption);
				if (bitmapDecoder2.Frames.Count == 0)
				{
					throw new ArgumentException(SR.Get("Image_NoDecodeFrames"), "stream");
				}
				return bitmapDecoder2.Frames[0];
			}
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x00126990 File Offset: 0x00124F90
		public static BitmapFrame Create(Uri bitmapUri)
		{
			return BitmapFrame.Create(bitmapUri, null);
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x00126999 File Offset: 0x00124F99
		public static BitmapFrame Create(Uri bitmapUri, RequestCachePolicy uriCachePolicy)
		{
			if (bitmapUri == null)
			{
				throw new ArgumentNullException("bitmapUri");
			}
			return BitmapFrame.CreateFromUriOrStream(null, bitmapUri, null, BitmapCreateOptions.None, BitmapCacheOption.Default, uriCachePolicy);
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x001269BA File Offset: 0x00124FBA
		public static BitmapFrame Create(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption)
		{
			return BitmapFrame.Create(bitmapUri, createOptions, cacheOption, null);
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x001269C5 File Offset: 0x00124FC5
		public static BitmapFrame Create(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, RequestCachePolicy uriCachePolicy)
		{
			if (bitmapUri == null)
			{
				throw new ArgumentNullException("bitmapUri");
			}
			return BitmapFrame.CreateFromUriOrStream(null, bitmapUri, null, createOptions, cacheOption, uriCachePolicy);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x001269E6 File Offset: 0x00124FE6
		public static BitmapFrame Create(Stream bitmapStream)
		{
			if (bitmapStream == null)
			{
				throw new ArgumentNullException("bitmapStream");
			}
			return BitmapFrame.CreateFromUriOrStream(null, null, bitmapStream, BitmapCreateOptions.None, BitmapCacheOption.Default, null);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x00126A01 File Offset: 0x00125001
		public static BitmapFrame Create(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption)
		{
			if (bitmapStream == null)
			{
				throw new ArgumentNullException("bitmapStream");
			}
			return BitmapFrame.CreateFromUriOrStream(null, null, bitmapStream, createOptions, cacheOption, null);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x00126A1C File Offset: 0x0012501C
		public static BitmapFrame Create(BitmapSource source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			BitmapMetadata bitmapMetadata = null;
			try
			{
				bitmapMetadata = (source.Metadata as BitmapMetadata);
			}
			catch (NotSupportedException)
			{
			}
			if (bitmapMetadata != null)
			{
				bitmapMetadata = bitmapMetadata.Clone();
			}
			return new BitmapFrameEncode(source, null, bitmapMetadata, null);
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x00126A70 File Offset: 0x00125070
		public static BitmapFrame Create(BitmapSource source, BitmapSource thumbnail)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			BitmapMetadata bitmapMetadata = null;
			try
			{
				bitmapMetadata = (source.Metadata as BitmapMetadata);
			}
			catch (NotSupportedException)
			{
			}
			if (bitmapMetadata != null)
			{
				bitmapMetadata = bitmapMetadata.Clone();
			}
			return BitmapFrame.Create(source, thumbnail, bitmapMetadata, null);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x00126AC4 File Offset: 0x001250C4
		public static BitmapFrame Create(BitmapSource source, BitmapSource thumbnail, BitmapMetadata metadata, ReadOnlyCollection<ColorContext> colorContexts)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return new BitmapFrameEncode(source, thumbnail, metadata, colorContexts);
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002E15 RID: 11797
		// (set) Token: 0x06002E16 RID: 11798
		public abstract Uri BaseUri { get; set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002E17 RID: 11799
		public abstract BitmapSource Thumbnail { get; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002E18 RID: 11800
		public abstract BitmapDecoder Decoder { get; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002E19 RID: 11801
		public abstract ReadOnlyCollection<ColorContext> ColorContexts { get; }

		// Token: 0x06002E1A RID: 11802
		public abstract InPlaceBitmapMetadataWriter CreateInPlaceBitmapMetadataWriter();

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000884F9 File Offset: 0x00086AF9
		// (set) Token: 0x06002E1C RID: 11804 RVA: 0x00088FFD File Offset: 0x000875FD
		internal virtual BitmapMetadata InternalMetadata
		{
			get
			{
				return null;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04001E8F RID: 7823
		internal BitmapSource _thumbnail;

		// Token: 0x04001E90 RID: 7824
		internal BitmapMetadata _metadata;

		// Token: 0x04001E91 RID: 7825
		internal ReadOnlyCollection<ColorContext> _readOnlycolorContexts;
	}
}
