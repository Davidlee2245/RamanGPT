using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086F RID: 2159
	public sealed class BmpBitmapDecoder : BitmapDecoder
	{
		// Token: 0x060054F6 RID: 21750 RVA: 0x0019E203 File Offset: 0x0019C803
		private BmpBitmapDecoder()
		{
		}

		// Token: 0x060054F7 RID: 21751 RVA: 0x0019E20B File Offset: 0x0019C80B
		public BmpBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatBmp)
		{
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x0019E21B File Offset: 0x0019C81B
		public BmpBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatBmp)
		{
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal BmpBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
