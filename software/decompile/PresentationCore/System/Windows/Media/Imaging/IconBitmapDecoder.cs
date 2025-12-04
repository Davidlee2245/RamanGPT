using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000871 RID: 2161
	public sealed class IconBitmapDecoder : BitmapDecoder
	{
		// Token: 0x06005500 RID: 21760 RVA: 0x0019E203 File Offset: 0x0019C803
		private IconBitmapDecoder()
		{
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x0019E274 File Offset: 0x0019C874
		public IconBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatIco)
		{
		}

		// Token: 0x06005502 RID: 21762 RVA: 0x0019E284 File Offset: 0x0019C884
		public IconBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatIco)
		{
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal IconBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x06005504 RID: 21764 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
