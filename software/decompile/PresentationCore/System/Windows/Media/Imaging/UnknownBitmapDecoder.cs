using System;
using System.IO;
using Microsoft.Win32.SafeHandles;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000876 RID: 2166
	internal sealed class UnknownBitmapDecoder : BitmapDecoder
	{
		// Token: 0x0600551A RID: 21786 RVA: 0x0019E314 File Offset: 0x0019C914
		private UnknownBitmapDecoder()
		{
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x0019E328 File Offset: 0x0019C928
		internal UnknownBitmapDecoder(SafeMILHandle decoderHandle, BitmapDecoder decoder, Uri baseUri, Uri uri, Stream stream, BitmapCreateOptions createOptions, BitmapCacheOption cacheOption, bool insertInDecoderCache, bool originalWritable, Stream uriStream, UnmanagedMemoryStream unmanagedMemoryStream, SafeFileHandle safeFilehandle) : base(decoderHandle, decoder, baseUri, uri, stream, createOptions, cacheOption, insertInDecoderCache, originalWritable, uriStream, unmanagedMemoryStream, safeFilehandle)
		{
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x00088FFD File Offset: 0x000875FD
		internal override void SealObject()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002F79 RID: 12153
		private UnknownBitmapDecoder.CoInitSafeHandle _safeHandle = new UnknownBitmapDecoder.CoInitSafeHandle();

		// Token: 0x0200089B RID: 2203
		private class CoInitSafeHandle : SafeMILHandle
		{
			// Token: 0x060056F6 RID: 22262 RVA: 0x001A4714 File Offset: 0x001A2D14
			public CoInitSafeHandle()
			{
				UnsafeNativeMethods.WICCodec.CoInitialize(IntPtr.Zero);
			}

			// Token: 0x060056F7 RID: 22263 RVA: 0x001A4727 File Offset: 0x001A2D27
			protected override bool ReleaseHandle()
			{
				UnsafeNativeMethods.WICCodec.CoUninitialize();
				return true;
			}
		}
	}
}
