using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006D9 RID: 1753
	internal class StreamAsIStream
	{
		// Token: 0x06004415 RID: 17429 RVA: 0x0016C3D8 File Offset: 0x0016A9D8
		private StreamAsIStream(Stream dataStream)
		{
			this.dataStream = dataStream;
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x0016C3F0 File Offset: 0x0016A9F0
		private void ActualizeVirtualPosition()
		{
			if (this.virtualPosition == -1L)
			{
				return;
			}
			if (this.virtualPosition > this.dataStream.Length)
			{
				this.dataStream.SetLength(this.virtualPosition);
			}
			this.dataStream.Position = this.virtualPosition;
			this.virtualPosition = -1L;
		}

		// Token: 0x06004417 RID: 17431 RVA: 0x0016C448 File Offset: 0x0016AA48
		public int Clone(out IntPtr stream)
		{
			stream = IntPtr.Zero;
			try
			{
				this.Verify();
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return -2147467263;
		}

		// Token: 0x06004418 RID: 17432 RVA: 0x0016C48C File Offset: 0x0016AA8C
		public int Commit(uint grfCommitFlags)
		{
			try
			{
				this.Verify();
				this.dataStream.Flush();
				this.ActualizeVirtualPosition();
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x06004419 RID: 17433 RVA: 0x0016C4D8 File Offset: 0x0016AAD8
		public int CopyTo(IntPtr pstm, long cb, out long cbRead, out long cbWritten)
		{
			int result = 0;
			uint num = 4096U;
			byte[] buffer = new byte[num];
			cbWritten = 0L;
			cbRead = 0L;
			try
			{
				this.Verify();
				while (cbWritten < cb)
				{
					uint num2 = num;
					if (cbWritten + (long)((ulong)num2) > cb)
					{
						num2 = (uint)(cb - cbWritten);
					}
					uint num3 = 0U;
					result = this.Read(buffer, num2, out num3);
					if (num3 == 0U)
					{
						break;
					}
					cbRead += (long)((ulong)num3);
					uint num4 = 0U;
					result = StreamAsIStream.MILIStreamWrite(pstm, buffer, num3, out num4);
					if (num4 != num3)
					{
						return result;
					}
					cbWritten += (long)((ulong)num3);
				}
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return result;
		}

		// Token: 0x0600441A RID: 17434 RVA: 0x0016C588 File Offset: 0x0016AB88
		public int LockRegion(long libOffset, long cb, uint dwLockType)
		{
			try
			{
				this.Verify();
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return -2147467263;
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x0016C5C8 File Offset: 0x0016ABC8
		public int Read(byte[] buffer, uint cb, out uint cbRead)
		{
			cbRead = 0U;
			try
			{
				this.Verify();
				this.ActualizeVirtualPosition();
				cbRead = (uint)this.dataStream.Read(buffer, 0, (int)cb);
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x0016C588 File Offset: 0x0016AB88
		public int Revert()
		{
			try
			{
				this.Verify();
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return -2147467263;
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x0016C61C File Offset: 0x0016AC1C
		public unsafe int Seek(long offset, uint origin, long* plibNewPostion)
		{
			try
			{
				this.Verify();
				long position = this.virtualPosition;
				if (this.virtualPosition == -1L)
				{
					position = this.dataStream.Position;
				}
				long length = this.dataStream.Length;
				switch (origin)
				{
				case 0U:
					if (offset <= length)
					{
						this.dataStream.Position = offset;
						this.virtualPosition = -1L;
					}
					else
					{
						this.virtualPosition = offset;
					}
					break;
				case 1U:
					if (offset + position <= length)
					{
						this.dataStream.Position = position + offset;
						this.virtualPosition = -1L;
					}
					else
					{
						this.virtualPosition = offset + position;
					}
					break;
				case 2U:
					if (offset <= 0L)
					{
						this.dataStream.Position = length + offset;
						this.virtualPosition = -1L;
					}
					else
					{
						this.virtualPosition = length + offset;
					}
					break;
				}
				if (plibNewPostion != null)
				{
					if (this.virtualPosition != -1L)
					{
						*plibNewPostion = this.virtualPosition;
					}
					else
					{
						*plibNewPostion = this.dataStream.Position;
					}
				}
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x0016C72C File Offset: 0x0016AD2C
		public int SetSize(long value)
		{
			try
			{
				this.Verify();
				this.dataStream.SetLength(value);
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x0016C774 File Offset: 0x0016AD74
		public int Stat(out STATSTG statstg, uint grfStatFlag)
		{
			STATSTG statstg2 = default(STATSTG);
			statstg = statstg2;
			try
			{
				this.Verify();
				statstg2.type = 2;
				statstg2.cbSize = this.dataStream.Length;
				statstg2.grfLocksSupported = 2;
				statstg2.pwcsName = null;
				statstg = statstg2;
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x0016C588 File Offset: 0x0016AB88
		public int UnlockRegion(long libOffset, long cb, uint dwLockType)
		{
			try
			{
				this.Verify();
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return -2147467263;
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x0016C7F0 File Offset: 0x0016ADF0
		public int Write(byte[] buffer, uint cb, out uint cbWritten)
		{
			cbWritten = 0U;
			try
			{
				this.Verify();
				this.ActualizeVirtualPosition();
				this.dataStream.Write(buffer, 0, (int)cb);
				cbWritten = cb;
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x0016C844 File Offset: 0x0016AE44
		public int CanWrite(out bool canWrite)
		{
			canWrite = false;
			try
			{
				this.Verify();
				canWrite = this.dataStream.CanWrite;
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x0016C890 File Offset: 0x0016AE90
		public int CanSeek(out bool canSeek)
		{
			canSeek = false;
			try
			{
				this.Verify();
				canSeek = this.dataStream.CanSeek;
			}
			catch (Exception ex)
			{
				this._lastException = ex;
				return SecurityHelper.GetHRForException(ex);
			}
			return 0;
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x0016C8DC File Offset: 0x0016AEDC
		private void Verify()
		{
			if (this.dataStream == null)
			{
				throw new ObjectDisposedException(SR.Get("Media_StreamClosed"));
			}
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x0016C8F8 File Offset: 0x0016AEF8
		internal static StreamAsIStream FromSD(ref StreamDescriptor sd)
		{
			GCHandle handle = sd.m_handle;
			return (StreamAsIStream)handle.Target;
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x0016C918 File Offset: 0x0016AF18
		internal static int Clone(ref StreamDescriptor pSD, out IntPtr stream)
		{
			return StreamAsIStream.FromSD(ref pSD).Clone(out stream);
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x0016C926 File Offset: 0x0016AF26
		internal static int Commit(ref StreamDescriptor pSD, uint grfCommitFlags)
		{
			return StreamAsIStream.FromSD(ref pSD).Commit(grfCommitFlags);
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x0016C934 File Offset: 0x0016AF34
		internal static int CopyTo(ref StreamDescriptor pSD, IntPtr pstm, long cb, out long cbRead, out long cbWritten)
		{
			return StreamAsIStream.FromSD(ref pSD).CopyTo(pstm, cb, out cbRead, out cbWritten);
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x0016C946 File Offset: 0x0016AF46
		internal static int LockRegion(ref StreamDescriptor pSD, long libOffset, long cb, uint dwLockType)
		{
			return StreamAsIStream.FromSD(ref pSD).LockRegion(libOffset, cb, dwLockType);
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x0016C956 File Offset: 0x0016AF56
		internal static int Read(ref StreamDescriptor pSD, byte[] buffer, uint cb, out uint cbRead)
		{
			return StreamAsIStream.FromSD(ref pSD).Read(buffer, cb, out cbRead);
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0016C966 File Offset: 0x0016AF66
		internal static int Revert(ref StreamDescriptor pSD)
		{
			return StreamAsIStream.FromSD(ref pSD).Revert();
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x0016C973 File Offset: 0x0016AF73
		internal unsafe static int Seek(ref StreamDescriptor pSD, long offset, uint origin, long* plibNewPostion)
		{
			return StreamAsIStream.FromSD(ref pSD).Seek(offset, origin, plibNewPostion);
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x0016C983 File Offset: 0x0016AF83
		internal static int SetSize(ref StreamDescriptor pSD, long value)
		{
			return StreamAsIStream.FromSD(ref pSD).SetSize(value);
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x0016C991 File Offset: 0x0016AF91
		internal static int Stat(ref StreamDescriptor pSD, out STATSTG statstg, uint grfStatFlag)
		{
			return StreamAsIStream.FromSD(ref pSD).Stat(out statstg, grfStatFlag);
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x0016C9A0 File Offset: 0x0016AFA0
		internal static int UnlockRegion(ref StreamDescriptor pSD, long libOffset, long cb, uint dwLockType)
		{
			return StreamAsIStream.FromSD(ref pSD).UnlockRegion(libOffset, cb, dwLockType);
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x0016C9B0 File Offset: 0x0016AFB0
		internal static int Write(ref StreamDescriptor pSD, byte[] buffer, uint cb, out uint cbWritten)
		{
			return StreamAsIStream.FromSD(ref pSD).Write(buffer, cb, out cbWritten);
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x0016C9C0 File Offset: 0x0016AFC0
		internal static int CanWrite(ref StreamDescriptor pSD, out bool canWrite)
		{
			return StreamAsIStream.FromSD(ref pSD).CanWrite(out canWrite);
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x0016C9CE File Offset: 0x0016AFCE
		internal static int CanSeek(ref StreamDescriptor pSD, out bool canSeek)
		{
			return StreamAsIStream.FromSD(ref pSD).CanSeek(out canSeek);
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x0016C9DC File Offset: 0x0016AFDC
		internal static IntPtr IStreamMemoryFrom(IntPtr comStream)
		{
			IntPtr zero = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				if (HRESULT.Failed(UnsafeNativeMethods.WICImagingFactory.CreateStream(factoryMaker.ImagingFactoryPtr, out zero)))
				{
					return IntPtr.Zero;
				}
				if (HRESULT.Failed(UnsafeNativeMethods.WICStream.InitializeFromIStream(zero, comStream)))
				{
					UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref zero);
					return IntPtr.Zero;
				}
			}
			return zero;
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x0016CA50 File Offset: 0x0016B050
		internal static IntPtr IStreamFrom(IntPtr memoryBuffer, int bufferSize)
		{
			IntPtr zero = IntPtr.Zero;
			using (FactoryMaker factoryMaker = new FactoryMaker())
			{
				if (HRESULT.Failed(UnsafeNativeMethods.WICImagingFactory.CreateStream(factoryMaker.ImagingFactoryPtr, out zero)))
				{
					return IntPtr.Zero;
				}
				if (HRESULT.Failed(UnsafeNativeMethods.WICStream.InitializeFromMemory(zero, memoryBuffer, (uint)bufferSize)))
				{
					UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref zero);
					return IntPtr.Zero;
				}
			}
			return zero;
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x0016CAC4 File Offset: 0x0016B0C4
		internal static IntPtr IStreamFrom(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			IntPtr zero = IntPtr.Zero;
			StreamAsIStream value = new StreamAsIStream(stream);
			StreamDescriptor streamDescriptor = default(StreamDescriptor);
			streamDescriptor.pfnDispose = StaticPtrs.pfnDispose;
			streamDescriptor.pfnClone = StaticPtrs.pfnClone;
			streamDescriptor.pfnCommit = StaticPtrs.pfnCommit;
			streamDescriptor.pfnCopyTo = StaticPtrs.pfnCopyTo;
			streamDescriptor.pfnLockRegion = StaticPtrs.pfnLockRegion;
			streamDescriptor.pfnRead = StaticPtrs.pfnRead;
			streamDescriptor.pfnRevert = StaticPtrs.pfnRevert;
			streamDescriptor.pfnSeek = StaticPtrs.pfnSeek;
			streamDescriptor.pfnSetSize = StaticPtrs.pfnSetSize;
			streamDescriptor.pfnStat = StaticPtrs.pfnStat;
			streamDescriptor.pfnUnlockRegion = StaticPtrs.pfnUnlockRegion;
			streamDescriptor.pfnWrite = StaticPtrs.pfnWrite;
			streamDescriptor.pfnCanWrite = StaticPtrs.pfnCanWrite;
			streamDescriptor.pfnCanSeek = StaticPtrs.pfnCanSeek;
			streamDescriptor.m_handle = GCHandle.Alloc(value, GCHandleType.Normal);
			HRESULT.Check(UnsafeNativeMethods.MilCoreApi.MILCreateStreamFromStreamDescriptor(ref streamDescriptor, out zero));
			return zero;
		}

		// Token: 0x06004436 RID: 17462
		[DllImport("wpfgfx_cor3.dll")]
		private static extern int MILIStreamWrite(IntPtr pStream, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, uint cb, out uint cbWritten);

		// Token: 0x04002B3C RID: 11068
		private const int STREAM_SEEK_SET = 0;

		// Token: 0x04002B3D RID: 11069
		private const int STREAM_SEEK_CUR = 1;

		// Token: 0x04002B3E RID: 11070
		private const int STREAM_SEEK_END = 2;

		// Token: 0x04002B3F RID: 11071
		protected Stream dataStream;

		// Token: 0x04002B40 RID: 11072
		private Exception _lastException;

		// Token: 0x04002B41 RID: 11073
		private long virtualPosition = -1L;
	}
}
