using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DC RID: 220
	internal class CompoundFileDeflateTransform : IDeflateTransform
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x0003E1B0 File Offset: 0x0003C7B0
		public void Decompress(Stream source, Stream sink)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (sink == null)
			{
				throw new ArgumentNullException("sink");
			}
			Invariant.Assert(source.CanRead);
			Invariant.Assert(sink.CanWrite, "Logic Error - Cannot decompress into a read-only stream");
			long position = -1L;
			checked
			{
				try
				{
					if (source.CanSeek)
					{
						position = source.Position;
						source.Position = 0L;
					}
					if (sink.CanSeek)
					{
						sink.Position = 0L;
					}
					ZLibNative.ZLibStreamHandle zlibStreamHandle;
					CompoundFileDeflateTransform.ThrowIfZLibError(ZLibNative.CreateZLibStreamForInflate(out zlibStreamHandle, 15));
					byte[] buffer = null;
					byte[] array = null;
					GCHandle gchandle = default(GCHandle);
					GCHandle gchandle2 = default(GCHandle);
					try
					{
						long num = 0L;
						int num2;
						int num3;
						while (this.ReadBlockHeader(source, out num2, out num3))
						{
							CompoundFileDeflateTransform.AllocOrRealloc(num3, ref buffer, ref gchandle);
							CompoundFileDeflateTransform.AllocOrRealloc(num2, ref array, ref gchandle2);
							int num4 = PackagingUtilities.ReliableRead(source, buffer, 0, num3);
							if (num4 > 0)
							{
								if (num3 != num4)
								{
									throw new FileFormatException(SR.Get("CorruptStream"));
								}
								zlibStreamHandle.NextIn = gchandle.AddrOfPinnedObject();
								zlibStreamHandle.NextOut = gchandle2.AddrOfPinnedObject();
								zlibStreamHandle.AvailIn = (uint)num4;
								zlibStreamHandle.AvailOut = (uint)array.Length;
								CompoundFileDeflateTransform.ThrowIfZLibError(zlibStreamHandle.Inflate(ZLibNative.FlushCode.SyncFlush));
								int num5 = array.Length - (int)zlibStreamHandle.AvailOut;
								if (num5 != num2)
								{
									throw new FileFormatException(SR.Get("CorruptStream"));
								}
								num += unchecked((long)num5);
								sink.Write(array, 0, num5);
							}
							else if (num3 != 0)
							{
								throw new FileFormatException(SR.Get("CorruptStream"));
							}
						}
						if (sink.CanSeek)
						{
							sink.SetLength(num);
						}
					}
					finally
					{
						if (gchandle.IsAllocated)
						{
							gchandle.Free();
						}
						if (gchandle2.IsAllocated)
						{
							gchandle2.Free();
						}
					}
				}
				finally
				{
					if (source.CanSeek)
					{
						source.Position = position;
					}
				}
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0003E394 File Offset: 0x0003C994
		public void Compress(Stream source, Stream sink)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (sink == null)
			{
				throw new ArgumentNullException("sink");
			}
			Invariant.Assert(source.CanRead);
			Invariant.Assert(sink.CanWrite, "Logic Error - Cannot compress into a read-only stream");
			long position = -1L;
			try
			{
				int num;
				if (source.CanSeek)
				{
					position = source.Position;
					source.Position = 0L;
					num = (int)Math.Min(source.Length, 4096L);
				}
				else
				{
					num = 4096;
				}
				if (sink.CanSeek)
				{
					sink.Position = 0L;
				}
				ZLibNative.ZLibStreamHandle zlibStreamHandle;
				CompoundFileDeflateTransform.ThrowIfZLibError(ZLibNative.CreateZLibStreamForDeflate(out zlibStreamHandle, ZLibNative.CompressionLevel.DefaultCompression, 15, 8, ZLibNative.CompressionStrategy.DefaultStrategy));
				long num2 = 0L;
				byte[] array = null;
				byte[] array2 = null;
				GCHandle gchandle = default(GCHandle);
				GCHandle gchandle2 = default(GCHandle);
				checked
				{
					try
					{
						CompoundFileDeflateTransform.AllocOrRealloc(num, ref array, ref gchandle);
						CompoundFileDeflateTransform.AllocOrRealloc(6144, ref array2, ref gchandle2);
						BinaryWriter binaryWriter = new BinaryWriter(sink);
						int num3;
						while ((num3 = PackagingUtilities.ReliableRead(source, array, 0, array.Length)) > 0)
						{
							Invariant.Assert(num3 <= num);
							zlibStreamHandle.NextIn = gchandle.AddrOfPinnedObject();
							zlibStreamHandle.NextOut = gchandle2.AddrOfPinnedObject();
							zlibStreamHandle.AvailIn = (uint)num3;
							zlibStreamHandle.AvailOut = (uint)array2.Length;
							CompoundFileDeflateTransform.ThrowIfZLibError(zlibStreamHandle.Deflate(ZLibNative.FlushCode.SyncFlush));
							int num4 = array2.Length - (int)zlibStreamHandle.AvailOut;
							Invariant.Assert(num4 > 0, "compressing non-zero bytes creates a non-empty block");
							Invariant.Assert(zlibStreamHandle.AvailIn == 0U, "Expecting all data to be compressed!");
							binaryWriter.Write(4000U);
							binaryWriter.Write((uint)num3);
							binaryWriter.Write((uint)num4);
							num2 += unchecked((long)this._headerBuf.Length);
							sink.Write(array2, 0, num4);
							num2 += unchecked((long)num4);
						}
						if (sink.CanSeek)
						{
							sink.SetLength(num2);
						}
					}
					finally
					{
						if (gchandle.IsAllocated)
						{
							gchandle.Free();
						}
						if (gchandle2.IsAllocated)
						{
							gchandle2.Free();
						}
					}
				}
			}
			finally
			{
				if (sink.CanSeek)
				{
					source.Position = position;
				}
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0003E5AC File Offset: 0x0003CBAC
		private static void AllocOrRealloc(int size, ref byte[] buffer, ref GCHandle gcHandle)
		{
			Invariant.Assert(size >= 0, "Cannot allocate negative number of bytes");
			if (buffer != null)
			{
				if (buffer.Length >= size)
				{
					return;
				}
				size = Math.Max(size, buffer.Length + (buffer.Length >> 1));
				if (gcHandle.IsAllocated)
				{
					gcHandle.Free();
				}
			}
			buffer = new byte[size];
			gcHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0003E610 File Offset: 0x0003CC10
		private bool ReadBlockHeader(Stream source, out int uncompressedSize, out int compressedSize)
		{
			int num = PackagingUtilities.ReliableRead(source, this._headerBuf, 0, this._headerBuf.Length);
			checked
			{
				if (num > 0)
				{
					if (num < this._headerBuf.Length)
					{
						throw new FileFormatException(SR.Get("CorruptStream"));
					}
					if (BitConverter.ToUInt32(this._headerBuf, 0) != 4000U)
					{
						throw new FileFormatException(SR.Get("CorruptStream"));
					}
					uncompressedSize = (int)BitConverter.ToUInt32(this._headerBuf, 4);
					compressedSize = (int)BitConverter.ToUInt32(this._headerBuf, 8);
					if (uncompressedSize < 0 || uncompressedSize > 1048575 || compressedSize < 0 || compressedSize > 1048575)
					{
						throw new FileFormatException(SR.Get("CorruptStream"));
					}
				}
				else
				{
					uncompressedSize = (compressedSize = 0);
				}
				return num > 0;
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0003E6D0 File Offset: 0x0003CCD0
		private static void ThrowIfZLibError(ZLibNative.ErrorCode retVal)
		{
			bool flag = false;
			bool flag2 = false;
			switch (retVal)
			{
			case ZLibNative.ErrorCode.VersionError:
				throw new InvalidOperationException(SR.Get("ZLibVersionError", new object[]
				{
					Encoding.UTF8.GetString(Interop.zlib.ZLibVersion, 0, Interop.zlib.ZLibVersion.Length)
				}));
			case ZLibNative.ErrorCode.BufError:
				flag = true;
				goto IL_84;
			case ZLibNative.ErrorCode.MemError:
				throw new OutOfMemoryException();
			case ZLibNative.ErrorCode.DataError:
				flag2 = true;
				goto IL_84;
			case ZLibNative.ErrorCode.StreamError:
				flag2 = true;
				goto IL_84;
			case ZLibNative.ErrorCode.Ok:
				return;
			case ZLibNative.ErrorCode.StreamEnd:
				flag = true;
				goto IL_84;
			case ZLibNative.ErrorCode.NeedDictionary:
				flag2 = true;
				goto IL_84;
			}
			throw new IOException();
			IL_84:
			if (flag)
			{
				throw new InvalidOperationException();
			}
			if (flag2)
			{
				throw new FileFormatException(SR.Get("CorruptStream"));
			}
		}

		// Token: 0x04000CFD RID: 3325
		private byte[] _headerBuf = new byte[12];

		// Token: 0x04000CFE RID: 3326
		private const int _defaultBlockSize = 4096;

		// Token: 0x04000CFF RID: 3327
		private const int _maxAllowableBlockSize = 1048575;

		// Token: 0x04000D00 RID: 3328
		private const int _ulongSize = 4;

		// Token: 0x04000D01 RID: 3329
		private const uint _blockHeaderToken = 4000U;

		// Token: 0x04000D02 RID: 3330
		private const int _blockHeaderSize = 12;

		// Token: 0x04000D03 RID: 3331
		private const int DEFAULT_WINDOW_BITS = 15;

		// Token: 0x04000D04 RID: 3332
		private const int DEFAULT_MEM_LEVEL = 8;
	}
}
