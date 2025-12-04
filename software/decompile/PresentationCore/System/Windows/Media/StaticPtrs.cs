using System;

namespace System.Windows.Media
{
	// Token: 0x020006DA RID: 1754
	internal static class StaticPtrs
	{
		// Token: 0x06004437 RID: 17463 RVA: 0x0016CBBC File Offset: 0x0016B1BC
		static StaticPtrs()
		{
			StaticPtrs.pfnCommit = new StreamDescriptor.Commit(StreamAsIStream.Commit);
			StaticPtrs.pfnCopyTo = new StreamDescriptor.CopyTo(StreamAsIStream.CopyTo);
			StaticPtrs.pfnLockRegion = new StreamDescriptor.LockRegion(StreamAsIStream.LockRegion);
			StaticPtrs.pfnRead = new StreamDescriptor.Read(StreamAsIStream.Read);
			StaticPtrs.pfnRevert = new StreamDescriptor.Revert(StreamAsIStream.Revert);
			StaticPtrs.pfnSeek = new StreamDescriptor.Seek(StreamAsIStream.Seek);
			StaticPtrs.pfnSetSize = new StreamDescriptor.SetSize(StreamAsIStream.SetSize);
			StaticPtrs.pfnStat = new StreamDescriptor.Stat(StreamAsIStream.Stat);
			StaticPtrs.pfnUnlockRegion = new StreamDescriptor.UnlockRegion(StreamAsIStream.UnlockRegion);
			StaticPtrs.pfnWrite = new StreamDescriptor.Write(StreamAsIStream.Write);
			StaticPtrs.pfnCanWrite = new StreamDescriptor.CanWrite(StreamAsIStream.CanWrite);
			StaticPtrs.pfnCanSeek = new StreamDescriptor.CanSeek(StreamAsIStream.CanSeek);
		}

		// Token: 0x04002B42 RID: 11074
		internal static StreamDescriptor.Dispose pfnDispose = new StreamDescriptor.Dispose(StreamDescriptor.StaticDispose);

		// Token: 0x04002B43 RID: 11075
		internal static StreamDescriptor.Read pfnRead;

		// Token: 0x04002B44 RID: 11076
		internal static StreamDescriptor.Seek pfnSeek;

		// Token: 0x04002B45 RID: 11077
		internal static StreamDescriptor.Stat pfnStat;

		// Token: 0x04002B46 RID: 11078
		internal static StreamDescriptor.Write pfnWrite;

		// Token: 0x04002B47 RID: 11079
		internal static StreamDescriptor.CopyTo pfnCopyTo;

		// Token: 0x04002B48 RID: 11080
		internal static StreamDescriptor.SetSize pfnSetSize;

		// Token: 0x04002B49 RID: 11081
		internal static StreamDescriptor.Commit pfnCommit;

		// Token: 0x04002B4A RID: 11082
		internal static StreamDescriptor.Revert pfnRevert;

		// Token: 0x04002B4B RID: 11083
		internal static StreamDescriptor.LockRegion pfnLockRegion;

		// Token: 0x04002B4C RID: 11084
		internal static StreamDescriptor.UnlockRegion pfnUnlockRegion;

		// Token: 0x04002B4D RID: 11085
		internal static StreamDescriptor.Clone pfnClone = new StreamDescriptor.Clone(StreamAsIStream.Clone);

		// Token: 0x04002B4E RID: 11086
		internal static StreamDescriptor.CanWrite pfnCanWrite;

		// Token: 0x04002B4F RID: 11087
		internal static StreamDescriptor.CanSeek pfnCanSeek;
	}
}
