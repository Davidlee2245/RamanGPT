using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000870 RID: 2160
	public sealed class GifBitmapDecoder : BitmapDecoder
	{
		// Token: 0x060054FB RID: 21755 RVA: 0x0019E203 File Offset: 0x0019C803
		private GifBitmapDecoder()
		{
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x0019E254 File Offset: 0x0019C854
		public GifBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatGif)
		{
		}

		// Token: 0x060054FD RID: 21757 RVA: 0x0019E264 File Offset: 0x0019C864
		public GifBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatGif)
		{
		}

		// Token: 0x060054FE RID: 21758 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal GifBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x060054FF RID: 21759 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
