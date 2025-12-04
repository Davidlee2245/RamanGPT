using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024A RID: 586
	internal sealed class DataReaderIStream : IStream, IDisposable
	{
		// Token: 0x06001C4D RID: 7245 RVA: 0x00056E54 File Offset: 0x00055054
		public DataReaderIStream(DataReaderFactory dataReaderFactory) : this(dataReaderFactory, dataReaderFactory.CreateReader(), string.Empty)
		{
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00056E68 File Offset: 0x00055068
		private DataReaderIStream(DataReaderFactory dataReaderFactory, DataReader reader, string name)
		{
			if (dataReaderFactory == null)
			{
				throw new ArgumentNullException("dataReaderFactory");
			}
			this.dataReaderFactory = dataReaderFactory;
			this.reader = reader;
			this.name = (name ?? string.Empty);
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00056E9D File Offset: 0x0005509D
		public void Clone(out IStream ppstm)
		{
			ppstm = new DataReaderIStream(this.dataReaderFactory, this.reader, this.name);
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00056EB8 File Offset: 0x000550B8
		public void Commit(int grfCommitFlags)
		{
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00056EBC File Offset: 0x000550BC
		public void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
		{
			if (cb > 2147483647L)
			{
				cb = 2147483647L;
			}
			else if (cb < 0L)
			{
				cb = 0L;
			}
			int num = (int)cb;
			if ((ulong)this.reader.Position + (ulong)num > (ulong)this.reader.Length)
			{
				num = (int)(this.reader.Length - Math.Min(this.reader.Position, this.reader.Length));
			}
			byte[] array = new byte[num];
			this.Read(array, num, pcbRead);
			if (pcbRead != IntPtr.Zero)
			{
				Marshal.WriteInt64(pcbRead, (long)Marshal.ReadInt32(pcbRead));
			}
			pstm.Write(array, array.Length, pcbWritten);
			if (pcbWritten != IntPtr.Zero)
			{
				Marshal.WriteInt64(pcbWritten, (long)Marshal.ReadInt32(pcbWritten));
			}
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00056F80 File Offset: 0x00055180
		public void LockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00056F8C File Offset: 0x0005518C
		public void Read(byte[] pv, int cb, IntPtr pcbRead)
		{
			if (cb < 0)
			{
				cb = 0;
			}
			cb = (int)Math.Min(this.reader.BytesLeft, (uint)cb);
			this.reader.ReadBytes(pv, 0, cb);
			if (pcbRead != IntPtr.Zero)
			{
				Marshal.WriteInt32(pcbRead, cb);
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00056FCA File Offset: 0x000551CA
		public void Revert()
		{
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00056FCC File Offset: 0x000551CC
		public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
		{
			switch (dwOrigin)
			{
			case 0:
				this.reader.Position = (uint)dlibMove;
				break;
			case 1:
				this.reader.Position = (uint)((ulong)this.reader.Position + (ulong)dlibMove);
				break;
			case 2:
				this.reader.Position = (uint)((ulong)this.reader.Length + (ulong)dlibMove);
				break;
			}
			if (plibNewPosition != IntPtr.Zero)
			{
				Marshal.WriteInt64(plibNewPosition, (long)((ulong)this.reader.Position));
			}
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00057053 File Offset: 0x00055253
		public void SetSize(long libNewSize)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00057060 File Offset: 0x00055260
		public void Stat(out STATSTG pstatstg, int grfStatFlag)
		{
			STATSTG statstg = default(STATSTG);
			statstg.cbSize = (long)((ulong)this.reader.Length);
			statstg.clsid = Guid.Empty;
			statstg.grfLocksSupported = 0;
			statstg.grfMode = 0;
			statstg.grfStateBits = 0;
			if ((grfStatFlag & 1) == 0)
			{
				statstg.pwcsName = this.name;
			}
			statstg.reserved = 0;
			statstg.type = 2;
			pstatstg = statstg;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000570D5 File Offset: 0x000552D5
		public void UnlockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000570E1 File Offset: 0x000552E1
		public void Write(byte[] pv, int cb, IntPtr pcbWritten)
		{
			Marshal.ThrowExceptionForHR(-2147286781);
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000570ED File Offset: 0x000552ED
		public void Dispose()
		{
		}

		// Token: 0x04000AE5 RID: 2789
		private readonly DataReaderFactory dataReaderFactory;

		// Token: 0x04000AE6 RID: 2790
		private DataReader reader;

		// Token: 0x04000AE7 RID: 2791
		private readonly string name;

		// Token: 0x04000AE8 RID: 2792
		private const int STG_E_INVALIDFUNCTION = -2147287039;

		// Token: 0x04000AE9 RID: 2793
		private const int STG_E_CANTSAVE = -2147286781;

		// Token: 0x02000345 RID: 837
		private enum STREAM_SEEK
		{
			// Token: 0x040011C2 RID: 4546
			SET,
			// Token: 0x040011C3 RID: 4547
			CUR,
			// Token: 0x040011C4 RID: 4548
			END
		}

		// Token: 0x02000346 RID: 838
		private enum STATFLAG
		{
			// Token: 0x040011C6 RID: 4550
			DEFAULT,
			// Token: 0x040011C7 RID: 4551
			NONAME,
			// Token: 0x040011C8 RID: 4552
			NOOPEN
		}

		// Token: 0x02000347 RID: 839
		private enum STGTY
		{
			// Token: 0x040011CA RID: 4554
			STORAGE = 1,
			// Token: 0x040011CB RID: 4555
			STREAM,
			// Token: 0x040011CC RID: 4556
			LOCKBYTES,
			// Token: 0x040011CD RID: 4557
			PROPERTY
		}
	}
}
