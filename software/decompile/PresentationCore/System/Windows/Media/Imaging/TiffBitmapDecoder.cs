using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000874 RID: 2164
	public sealed class TiffBitmapDecoder : BitmapDecoder
	{
		// Token: 0x0600550F RID: 21775 RVA: 0x0019E203 File Offset: 0x0019C803
		private TiffBitmapDecoder()
		{
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x0019E2D4 File Offset: 0x0019C8D4
		public TiffBitmapDecoder(Uri bitmapUri, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapUri, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatTiff)
		{
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0019E2E4 File Offset: 0x0019C8E4
		public TiffBitmapDecoder(Stream bitmapStream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption) : base(bitmapStream, createOptions, cacheOption, MILGuidData.GUID_ContainerFormatTiff)
		{
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x0019E22C File Offset: 0x0019C82C
		internal TiffBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06005513 RID: 21779 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override bool IsMetadataFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}
	}
}
