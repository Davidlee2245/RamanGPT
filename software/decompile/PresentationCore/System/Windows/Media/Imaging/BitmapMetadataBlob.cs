using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000890 RID: 2192
	public class BitmapMetadataBlob
	{
		// Token: 0x060056B4 RID: 22196 RVA: 0x001A3C7D File Offset: 0x001A227D
		public BitmapMetadataBlob(byte[] blob)
		{
			this._blob = blob;
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x001A3C8C File Offset: 0x001A228C
		public byte[] GetBlobValue()
		{
			return (byte[])this._blob.Clone();
		}

		// Token: 0x060056B6 RID: 22198 RVA: 0x001A3C9E File Offset: 0x001A229E
		internal byte[] InternalGetBlobValue()
		{
			return this._blob;
		}

		// Token: 0x04003022 RID: 12322
		private byte[] _blob;
	}
}
