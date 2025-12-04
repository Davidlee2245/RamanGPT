using System;
using System.Runtime.InteropServices.ComTypes;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E3 RID: 227
	internal interface IStream
	{
		// Token: 0x06000725 RID: 1829
		void Read(byte[] pv, int cb, out int pcbRead);

		// Token: 0x06000726 RID: 1830
		void Write(byte[] pv, int cb, out int pcbWritten);

		// Token: 0x06000727 RID: 1831
		void Seek(long dlibMove, int dwOrigin, out long plibNewPosition);

		// Token: 0x06000728 RID: 1832
		void SetSize(long libNewSize);

		// Token: 0x06000729 RID: 1833
		void CopyTo(IStream pstm, long cb, out long pcbRead, out long pcbWritten);

		// Token: 0x0600072A RID: 1834
		void Commit(int grfCommitFlags);

		// Token: 0x0600072B RID: 1835
		void Revert();

		// Token: 0x0600072C RID: 1836
		void LockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x0600072D RID: 1837
		void UnlockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x0600072E RID: 1838
		void Stat(out STATSTG pstatstg, int grfStatFlag);

		// Token: 0x0600072F RID: 1839
		void Clone(out IStream ppstm);
	}
}
