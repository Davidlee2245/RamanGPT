using System;
using System.IO;

namespace MS.Internal
{
	// Token: 0x02000054 RID: 84
	internal abstract class SystemDrawingExtensionMethods
	{
		// Token: 0x060003E9 RID: 1001
		internal abstract bool IsBitmap(object data);

		// Token: 0x060003EA RID: 1002
		internal abstract bool IsImage(object data);

		// Token: 0x060003EB RID: 1003
		internal abstract bool IsMetafile(object data);

		// Token: 0x060003EC RID: 1004
		internal abstract IntPtr GetHandleFromMetafile(object data);

		// Token: 0x060003ED RID: 1005
		internal abstract object GetMetafileFromHemf(IntPtr hMetafile);

		// Token: 0x060003EE RID: 1006
		internal abstract object GetBitmap(object data);

		// Token: 0x060003EF RID: 1007
		internal abstract IntPtr GetHBitmap(object data, out int width, out int height);

		// Token: 0x060003F0 RID: 1008
		internal abstract IntPtr GetHBitmapFromBitmap(object data);

		// Token: 0x060003F1 RID: 1009
		internal abstract IntPtr ConvertMetafileToHBitmap(IntPtr handle);

		// Token: 0x060003F2 RID: 1010
		internal abstract Stream GetCommentFromGifStream(Stream stream);

		// Token: 0x060003F3 RID: 1011
		internal abstract void SaveMetafileToImageStream(MemoryStream metafileStream, Stream imageStream);

		// Token: 0x060003F4 RID: 1012
		internal abstract object GetBitmapFromBitmapSource(object source);
	}
}
