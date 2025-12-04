using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace System.Windows.Media
{
	// Token: 0x0200000F RID: 15
	internal struct StreamDescriptor
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00084828 File Offset: 0x00082E28
		internal static void StaticDispose(ref StreamDescriptor pSD)
		{
			StreamAsIStream streamAsIStream = (StreamAsIStream)pSD.m_handle.Target;
			GCHandle handle = pSD.m_handle;
			handle.Free();
		}

		// Token: 0x04000007 RID: 7
		internal StreamDescriptor.Dispose pfnDispose;

		// Token: 0x04000008 RID: 8
		internal StreamDescriptor.Read pfnRead;

		// Token: 0x04000009 RID: 9
		internal StreamDescriptor.Seek pfnSeek;

		// Token: 0x0400000A RID: 10
		internal StreamDescriptor.Stat pfnStat;

		// Token: 0x0400000B RID: 11
		internal StreamDescriptor.Write pfnWrite;

		// Token: 0x0400000C RID: 12
		internal StreamDescriptor.CopyTo pfnCopyTo;

		// Token: 0x0400000D RID: 13
		internal StreamDescriptor.SetSize pfnSetSize;

		// Token: 0x0400000E RID: 14
		internal StreamDescriptor.Commit pfnCommit;

		// Token: 0x0400000F RID: 15
		internal StreamDescriptor.Revert pfnRevert;

		// Token: 0x04000010 RID: 16
		internal StreamDescriptor.LockRegion pfnLockRegion;

		// Token: 0x04000011 RID: 17
		internal StreamDescriptor.UnlockRegion pfnUnlockRegion;

		// Token: 0x04000012 RID: 18
		internal StreamDescriptor.Clone pfnClone;

		// Token: 0x04000013 RID: 19
		internal StreamDescriptor.CanWrite pfnCanWrite;

		// Token: 0x04000014 RID: 20
		internal StreamDescriptor.CanSeek pfnCanSeek;

		// Token: 0x04000015 RID: 21
		internal GCHandle m_handle;

		// Token: 0x020006CB RID: 1739
		// (Invoke) Token: 0x060043DE RID: 17374
		internal delegate void Dispose(ref StreamDescriptor pSD);

		// Token: 0x020006CC RID: 1740
		// (Invoke) Token: 0x060043E2 RID: 17378
		internal delegate int Read(ref StreamDescriptor pSD, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] byte[] buffer, uint cb, out uint cbRead);

		// Token: 0x020006CD RID: 1741
		// (Invoke) Token: 0x060043E6 RID: 17382
		internal unsafe delegate int Seek(ref StreamDescriptor pSD, long offset, uint origin, long* plibNewPostion);

		// Token: 0x020006CE RID: 1742
		// (Invoke) Token: 0x060043EA RID: 17386
		internal delegate int Stat(ref StreamDescriptor pSD, out STATSTG statstg, uint grfStatFlag);

		// Token: 0x020006CF RID: 1743
		// (Invoke) Token: 0x060043EE RID: 17390
		internal delegate int Write(ref StreamDescriptor pSD, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, uint cb, out uint cbWritten);

		// Token: 0x020006D0 RID: 1744
		// (Invoke) Token: 0x060043F2 RID: 17394
		internal delegate int CopyTo(ref StreamDescriptor pSD, IntPtr pstm, long cb, out long cbRead, out long cbWritten);

		// Token: 0x020006D1 RID: 1745
		// (Invoke) Token: 0x060043F6 RID: 17398
		internal delegate int SetSize(ref StreamDescriptor pSD, long value);

		// Token: 0x020006D2 RID: 1746
		// (Invoke) Token: 0x060043FA RID: 17402
		internal delegate int Revert(ref StreamDescriptor pSD);

		// Token: 0x020006D3 RID: 1747
		// (Invoke) Token: 0x060043FE RID: 17406
		internal delegate int Commit(ref StreamDescriptor pSD, uint grfCommitFlags);

		// Token: 0x020006D4 RID: 1748
		// (Invoke) Token: 0x06004402 RID: 17410
		internal delegate int LockRegion(ref StreamDescriptor pSD, long libOffset, long cb, uint dwLockType);

		// Token: 0x020006D5 RID: 1749
		// (Invoke) Token: 0x06004406 RID: 17414
		internal delegate int UnlockRegion(ref StreamDescriptor pSD, long libOffset, long cb, uint dwLockType);

		// Token: 0x020006D6 RID: 1750
		// (Invoke) Token: 0x0600440A RID: 17418
		internal delegate int Clone(ref StreamDescriptor pSD, out IntPtr stream);

		// Token: 0x020006D7 RID: 1751
		// (Invoke) Token: 0x0600440E RID: 17422
		internal delegate int CanWrite(ref StreamDescriptor pSD, out bool canWrite);

		// Token: 0x020006D8 RID: 1752
		// (Invoke) Token: 0x06004412 RID: 17426
		internal delegate int CanSeek(ref StreamDescriptor pSD, out bool canSeek);
	}
}
