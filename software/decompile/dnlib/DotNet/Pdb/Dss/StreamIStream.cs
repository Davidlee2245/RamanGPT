using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024E RID: 590
	internal sealed class StreamIStream : IStream
	{
		// Token: 0x06001CD7 RID: 7383 RVA: 0x00057AB4 File Offset: 0x00055CB4
		public StreamIStream(Stream stream) : this(stream, string.Empty)
		{
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00057AC2 File Offset: 0x00055CC2
		public StreamIStream(Stream stream, string name)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.name = (name ?? string.Empty);
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00057AF0 File Offset: 0x00055CF0
		public void Clone(out IStream ppstm)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
			throw new Exception();
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00057B01 File Offset: 0x00055D01
		public void Commit(int grfCommitFlags)
		{
			this.stream.Flush();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x00057B10 File Offset: 0x00055D10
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
			if (this.stream.Position + (long)num < (long)num || this.stream.Position + (long)num > this.stream.Length)
			{
				num = (int)(this.stream.Length - Math.Min(this.stream.Position, this.stream.Length));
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

		// Token: 0x06001CDC RID: 7388 RVA: 0x00057BE5 File Offset: 0x00055DE5
		public void LockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x00057BF1 File Offset: 0x00055DF1
		public void Read(byte[] pv, int cb, IntPtr pcbRead)
		{
			if (cb < 0)
			{
				cb = 0;
			}
			cb = this.stream.Read(pv, 0, cb);
			if (pcbRead != IntPtr.Zero)
			{
				Marshal.WriteInt32(pcbRead, cb);
			}
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x00057C1E File Offset: 0x00055E1E
		public void Revert()
		{
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00057C20 File Offset: 0x00055E20
		public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
		{
			switch (dwOrigin)
			{
			case 0:
				this.stream.Position = dlibMove;
				break;
			case 1:
				this.stream.Position += dlibMove;
				break;
			case 2:
				this.stream.Position = this.stream.Length + dlibMove;
				break;
			}
			if (plibNewPosition != IntPtr.Zero)
			{
				Marshal.WriteInt64(plibNewPosition, this.stream.Position);
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00057C9C File Offset: 0x00055E9C
		public void SetSize(long libNewSize)
		{
			this.stream.SetLength(libNewSize);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00057CAC File Offset: 0x00055EAC
		public void Stat(out STATSTG pstatstg, int grfStatFlag)
		{
			STATSTG statstg = default(STATSTG);
			statstg.cbSize = this.stream.Length;
			statstg.clsid = Guid.Empty;
			statstg.grfLocksSupported = 0;
			statstg.grfMode = 2;
			statstg.grfStateBits = 0;
			if ((grfStatFlag & 1) == 0)
			{
				statstg.pwcsName = this.name;
			}
			statstg.reserved = 0;
			statstg.type = 2;
			pstatstg = statstg;
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00057D20 File Offset: 0x00055F20
		public void UnlockRegion(long libOffset, long cb, int dwLockType)
		{
			Marshal.ThrowExceptionForHR(-2147287039);
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00057D2C File Offset: 0x00055F2C
		public void Write(byte[] pv, int cb, IntPtr pcbWritten)
		{
			this.stream.Write(pv, 0, cb);
			if (pcbWritten != IntPtr.Zero)
			{
				Marshal.WriteInt32(pcbWritten, cb);
			}
		}

		// Token: 0x04000AF0 RID: 2800
		private readonly Stream stream;

		// Token: 0x04000AF1 RID: 2801
		private readonly string name;

		// Token: 0x04000AF2 RID: 2802
		private const int STG_E_INVALIDFUNCTION = -2147287039;

		// Token: 0x02000348 RID: 840
		private enum STREAM_SEEK
		{
			// Token: 0x040011CF RID: 4559
			SET,
			// Token: 0x040011D0 RID: 4560
			CUR,
			// Token: 0x040011D1 RID: 4561
			END
		}

		// Token: 0x02000349 RID: 841
		private enum STATFLAG
		{
			// Token: 0x040011D3 RID: 4563
			DEFAULT,
			// Token: 0x040011D4 RID: 4564
			NONAME,
			// Token: 0x040011D5 RID: 4565
			NOOPEN
		}

		// Token: 0x0200034A RID: 842
		private enum STGTY
		{
			// Token: 0x040011D7 RID: 4567
			STORAGE = 1,
			// Token: 0x040011D8 RID: 4568
			STREAM,
			// Token: 0x040011D9 RID: 4569
			LOCKBYTES,
			// Token: 0x040011DA RID: 4570
			PROPERTY
		}
	}
}
