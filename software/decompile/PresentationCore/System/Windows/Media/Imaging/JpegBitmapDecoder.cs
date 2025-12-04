using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000872 RID: 2162
	public sealed class JpegBitmapDecoder : BitmapDecoder
	{
		// Token: 0x06005505 RID: 21765 RVA: 0x0019E203 File Offset: 0x0019C803
		private JpegBitmapDecoder()
		{
		}

		// Token: 0x06005506 RID: 21766 RVA: 0x0019E294 File Offset: 0x0019C894
		public JpegBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatJpeg)
		{
		}

		// Token: 0x06005507 RID: 21767 RVA: 0x0019E2A4 File Offset: 0x0019C8A4
		public JpegBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatJpeg)
		{
		}

		// Token: 0x06005508 RID: 21768 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal JpegBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
