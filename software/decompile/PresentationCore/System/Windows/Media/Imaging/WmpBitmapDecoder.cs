using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000875 RID: 2165
	public sealed class WmpBitmapDecoder : BitmapDecoder
	{
		// Token: 0x06005515 RID: 21781 RVA: 0x0019E203 File Offset: 0x0019C803
		private WmpBitmapDecoder()
		{
		}

		// Token: 0x06005516 RID: 21782 RVA: 0x0019E2F4 File Offset: 0x0019C8F4
		public WmpBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatWmp)
		{
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x0019E304 File Offset: 0x0019C904
		public WmpBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatWmp)
		{
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal WmpBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
