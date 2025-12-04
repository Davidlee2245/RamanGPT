using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000873 RID: 2163
	public sealed class PngBitmapDecoder : BitmapDecoder
	{
		// Token: 0x0600550A RID: 21770 RVA: 0x0019E203 File Offset: 0x0019C803
		private PngBitmapDecoder()
		{
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x0019E2B4 File Offset: 0x0019C8B4
		public PngBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatPng)
		{
		}

		// Token: 0x0600550C RID: 21772 RVA: 0x0019E2C4 File Offset: 0x0019C8C4
		public PngBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatPng)
		{
		}

		// Token: 0x0600550D RID: 21773 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal PngBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
