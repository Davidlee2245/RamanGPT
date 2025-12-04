using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace dnlib.IO
{
	// Token: 0x02000045 RID: 69
	internal sealed class MemoryMappedDataReaderFactory : DataReaderFactory
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000061C7 File Offset: 0x000043C7
		public override string Filename
		{
			get
			{
				return this.filename;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000061CF File Offset: 0x000043CF
		public override uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000220 RID: 544 RVA: 0x000061D8 File Offset: 0x000043D8
		// (remove) Token: 0x06000221 RID: 545 RVA: 0x00006210 File Offset: 0x00004410
		public override event EventHandler DataReaderInvalidated;

		// Token: 0x06000222 RID: 546 RVA: 0x00006245 File Offset: 0x00004445
		private MemoryMappedDataReaderFactory(string filename)
		{
			this.osType = MemoryMappedDataReaderFactory.OSType.Unknown;
			this.filename = filename;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000625C File Offset: 0x0000445C
		~MemoryMappedDataReaderFactory()
		{
			this.Dispose(false);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000628C File Offset: 0x0000448C
		public override DataReader CreateReader(uint offset, uint length)
		{
			return base.CreateReader(this.stream, offset, length);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000629C File Offset: 0x0000449C
		public override void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000062AB File Offset: 0x000044AB
		internal void SetLength(uint length)
		{
			this.length = length;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000062B4 File Offset: 0x000044B4
		internal static MemoryMappedDataReaderFactory CreateWindows(string filename, bool mapAsImage)
		{
			if (!MemoryMappedDataReaderFactory.canTryWindows)
			{
				return null;
			}
			MemoryMappedDataReaderFactory memoryMappedDataReaderFactory = new MemoryMappedDataReaderFactory(MemoryMappedDataReaderFactory.GetFullPath(filename));
			try
			{
				MemoryMappedDataReaderFactory.Windows.Mmap(memoryMappedDataReaderFactory, mapAsImage);
				return memoryMappedDataReaderFactory;
			}
			catch (EntryPointNotFoundException)
			{
			}
			catch (DllNotFoundException)
			{
			}
			MemoryMappedDataReaderFactory.canTryWindows = false;
			return null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00006310 File Offset: 0x00004510
		internal static MemoryMappedDataReaderFactory CreateUnix(string filename, bool mapAsImage)
		{
			if (!MemoryMappedDataReaderFactory.canTryUnix)
			{
				return null;
			}
			MemoryMappedDataReaderFactory memoryMappedDataReaderFactory = new MemoryMappedDataReaderFactory(MemoryMappedDataReaderFactory.GetFullPath(filename));
			try
			{
				MemoryMappedDataReaderFactory.Unix.Mmap(memoryMappedDataReaderFactory, mapAsImage);
				if (mapAsImage)
				{
					memoryMappedDataReaderFactory.Dispose();
					throw new ArgumentException("mapAsImage == true is not supported on this OS");
				}
				return memoryMappedDataReaderFactory;
			}
			catch (MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException)
			{
			}
			catch (EntryPointNotFoundException)
			{
			}
			catch (DllNotFoundException)
			{
			}
			MemoryMappedDataReaderFactory.canTryUnix = false;
			return null;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00006390 File Offset: 0x00004590
		private static string GetFullPath(string filename)
		{
			string result;
			try
			{
				result = Path.GetFullPath(filename);
			}
			catch
			{
				result = filename;
			}
			return result;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000063BC File Offset: 0x000045BC
		private void Dispose(bool disposing)
		{
			this.FreeMemoryMappedIoData();
			if (disposing)
			{
				this.length = 0U;
				this.stream = EmptyDataStream.Instance;
				this.data = IntPtr.Zero;
				this.filename = null;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600022B RID: 555 RVA: 0x000063EB File Offset: 0x000045EB
		internal bool IsMemoryMappedIO
		{
			get
			{
				return this.dataAry == null;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000063F8 File Offset: 0x000045F8
		internal unsafe void UnsafeDisableMemoryMappedIO()
		{
			if (this.dataAry != null)
			{
				return;
			}
			byte[] array = new byte[this.length];
			Marshal.Copy(this.data, array, 0, array.Length);
			this.FreeMemoryMappedIoData();
			this.length = (uint)array.Length;
			this.dataAry = array;
			this.gcHandle = GCHandle.Alloc(this.dataAry, GCHandleType.Pinned);
			this.data = this.gcHandle.AddrOfPinnedObject();
			this.stream = DataStreamFactory.Create((byte*)((void*)this.data));
			EventHandler dataReaderInvalidated = this.DataReaderInvalidated;
			if (dataReaderInvalidated == null)
			{
				return;
			}
			dataReaderInvalidated(this, EventArgs.Empty);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00006490 File Offset: 0x00004690
		private void FreeMemoryMappedIoData()
		{
			if (this.dataAry == null)
			{
				IntPtr intPtr = Interlocked.Exchange(ref this.data, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					this.length = 0U;
					MemoryMappedDataReaderFactory.OSType ostype = this.osType;
					if (ostype != MemoryMappedDataReaderFactory.OSType.Windows)
					{
						if (ostype != MemoryMappedDataReaderFactory.OSType.Unix)
						{
							throw new InvalidOperationException("Shouldn't be here");
						}
						MemoryMappedDataReaderFactory.Unix.Dispose(intPtr, this.origDataLength);
					}
					else
					{
						MemoryMappedDataReaderFactory.Windows.Dispose(intPtr);
					}
				}
			}
			if (this.gcHandle.IsAllocated)
			{
				try
				{
					this.gcHandle.Free();
				}
				catch (InvalidOperationException)
				{
				}
			}
			this.dataAry = null;
		}

		// Token: 0x04000129 RID: 297
		private DataStream stream;

		// Token: 0x0400012A RID: 298
		private uint length;

		// Token: 0x0400012B RID: 299
		private string filename;

		// Token: 0x0400012C RID: 300
		private GCHandle gcHandle;

		// Token: 0x0400012D RID: 301
		private byte[] dataAry;

		// Token: 0x0400012E RID: 302
		private IntPtr data;

		// Token: 0x0400012F RID: 303
		private MemoryMappedDataReaderFactory.OSType osType;

		// Token: 0x04000130 RID: 304
		private long origDataLength;

		// Token: 0x04000131 RID: 305
		private static volatile bool canTryWindows = true;

		// Token: 0x04000132 RID: 306
		private static volatile bool canTryUnix = true;

		// Token: 0x020002D3 RID: 723
		private enum OSType : byte
		{
			// Token: 0x04000FB0 RID: 4016
			Unknown,
			// Token: 0x04000FB1 RID: 4017
			Windows,
			// Token: 0x04000FB2 RID: 4018
			Unix
		}

		// Token: 0x020002D4 RID: 724
		[Serializable]
		private sealed class MemoryMappedIONotSupportedException : IOException
		{
			// Token: 0x0600214C RID: 8524 RVA: 0x00068664 File Offset: 0x00066864
			public MemoryMappedIONotSupportedException(string s) : base(s)
			{
			}

			// Token: 0x0600214D RID: 8525 RVA: 0x0006866D File Offset: 0x0006686D
			public MemoryMappedIONotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
			{
			}
		}

		// Token: 0x020002D5 RID: 725
		private static class Windows
		{
			// Token: 0x0600214E RID: 8526
			[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
			private static extern SafeFileHandle CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

			// Token: 0x0600214F RID: 8527
			[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
			private static extern SafeFileHandle CreateFileMapping(SafeFileHandle hFile, IntPtr lpAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string lpName);

			// Token: 0x06002150 RID: 8528
			[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
			private static extern IntPtr MapViewOfFile(SafeFileHandle hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, UIntPtr dwNumberOfBytesToMap);

			// Token: 0x06002151 RID: 8529
			[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

			// Token: 0x06002152 RID: 8530
			[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
			private static extern uint GetFileSize(SafeFileHandle hFile, out uint lpFileSizeHigh);

			// Token: 0x06002153 RID: 8531 RVA: 0x00068678 File Offset: 0x00066878
			public unsafe static void Mmap(MemoryMappedDataReaderFactory creator, bool mapAsImage)
			{
				using (SafeFileHandle safeFileHandle = MemoryMappedDataReaderFactory.Windows.CreateFile(creator.filename, 2147483648U, 1U, IntPtr.Zero, 3U, 128U, IntPtr.Zero))
				{
					if (safeFileHandle.IsInvalid)
					{
						throw new IOException(string.Format("Could not open file {0} for reading. Error: {1:X8}", creator.filename, Marshal.GetLastWin32Error()));
					}
					uint num;
					uint fileSize = MemoryMappedDataReaderFactory.Windows.GetFileSize(safeFileHandle, out num);
					int lastWin32Error;
					if (fileSize == 4294967295U && (lastWin32Error = Marshal.GetLastWin32Error()) != 0)
					{
						throw new IOException(string.Format("Could not get file size. File: {0}, error: {1:X8}", creator.filename, lastWin32Error));
					}
					long num2 = (long)((ulong)num << 32 | (ulong)fileSize);
					using (SafeFileHandle safeFileHandle2 = MemoryMappedDataReaderFactory.Windows.CreateFileMapping(safeFileHandle, IntPtr.Zero, 2U | (mapAsImage ? 16777216U : 0U), 0U, 0U, null))
					{
						if (safeFileHandle2.IsInvalid)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not create a file mapping object. File: {0}, error: {1:X8}", creator.filename, Marshal.GetLastWin32Error()));
						}
						creator.data = MemoryMappedDataReaderFactory.Windows.MapViewOfFile(safeFileHandle2, 4U, 0U, 0U, UIntPtr.Zero);
						if (creator.data == IntPtr.Zero)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not map file {0}. Error: {1:X8}", creator.filename, Marshal.GetLastWin32Error()));
						}
						creator.length = (uint)num2;
						creator.osType = MemoryMappedDataReaderFactory.OSType.Windows;
						creator.stream = DataStreamFactory.Create((byte*)((void*)creator.data));
					}
				}
			}

			// Token: 0x06002154 RID: 8532 RVA: 0x0006880C File Offset: 0x00066A0C
			public static void Dispose(IntPtr addr)
			{
				if (addr != IntPtr.Zero)
				{
					MemoryMappedDataReaderFactory.Windows.UnmapViewOfFile(addr);
				}
			}

			// Token: 0x04000FB3 RID: 4019
			private const uint GENERIC_READ = 2147483648U;

			// Token: 0x04000FB4 RID: 4020
			private const uint FILE_SHARE_READ = 1U;

			// Token: 0x04000FB5 RID: 4021
			private const uint OPEN_EXISTING = 3U;

			// Token: 0x04000FB6 RID: 4022
			private const uint FILE_ATTRIBUTE_NORMAL = 128U;

			// Token: 0x04000FB7 RID: 4023
			private const uint PAGE_READONLY = 2U;

			// Token: 0x04000FB8 RID: 4024
			private const uint SEC_IMAGE = 16777216U;

			// Token: 0x04000FB9 RID: 4025
			private const uint SECTION_MAP_READ = 4U;

			// Token: 0x04000FBA RID: 4026
			private const uint FILE_MAP_READ = 4U;

			// Token: 0x04000FBB RID: 4027
			private const uint INVALID_FILE_SIZE = 4294967295U;

			// Token: 0x04000FBC RID: 4028
			private const int NO_ERROR = 0;
		}

		// Token: 0x020002D6 RID: 726
		private static class Unix
		{
			// Token: 0x06002155 RID: 8533
			[DllImport("libc")]
			private static extern int open(string pathname, int flags);

			// Token: 0x06002156 RID: 8534
			[DllImport("libc")]
			private static extern int close(int fd);

			// Token: 0x06002157 RID: 8535
			[DllImport("libc", EntryPoint = "lseek", SetLastError = true)]
			private static extern int lseek32(int fd, int offset, int whence);

			// Token: 0x06002158 RID: 8536
			[DllImport("libc", EntryPoint = "lseek", SetLastError = true)]
			private static extern long lseek64(int fd, long offset, int whence);

			// Token: 0x06002159 RID: 8537
			[DllImport("libc", EntryPoint = "mmap", SetLastError = true)]
			private static extern IntPtr mmap32(IntPtr addr, IntPtr length, int prot, int flags, int fd, int offset);

			// Token: 0x0600215A RID: 8538
			[DllImport("libc", EntryPoint = "mmap", SetLastError = true)]
			private static extern IntPtr mmap64(IntPtr addr, IntPtr length, int prot, int flags, int fd, long offset);

			// Token: 0x0600215B RID: 8539
			[DllImport("libc")]
			private static extern int munmap(IntPtr addr, IntPtr length);

			// Token: 0x0600215C RID: 8540 RVA: 0x00068824 File Offset: 0x00066A24
			public unsafe static void Mmap(MemoryMappedDataReaderFactory creator, bool mapAsImage)
			{
				int num = MemoryMappedDataReaderFactory.Unix.open(creator.filename, 0);
				try
				{
					if (num < 0)
					{
						throw new IOException(string.Format("Could not open file {0} for reading. Error: {1}", creator.filename, num));
					}
					long num2;
					IntPtr intPtr;
					if (IntPtr.Size == 4)
					{
						num2 = (long)MemoryMappedDataReaderFactory.Unix.lseek32(num, 0, 2);
						if (num2 == -1L)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not get length of {0} (lseek failed): {1}", creator.filename, Marshal.GetLastWin32Error()));
						}
						intPtr = MemoryMappedDataReaderFactory.Unix.mmap32(IntPtr.Zero, (IntPtr)num2, 1, 2, num, 0);
						if (intPtr == new IntPtr(-1) || intPtr == IntPtr.Zero)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not map file {0}. Error: {1}", creator.filename, Marshal.GetLastWin32Error()));
						}
					}
					else
					{
						num2 = MemoryMappedDataReaderFactory.Unix.lseek64(num, 0L, 2);
						if (num2 == -1L)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not get length of {0} (lseek failed): {1}", creator.filename, Marshal.GetLastWin32Error()));
						}
						intPtr = MemoryMappedDataReaderFactory.Unix.mmap64(IntPtr.Zero, (IntPtr)num2, 1, 2, num, 0L);
						if (intPtr == new IntPtr(-1) || intPtr == IntPtr.Zero)
						{
							throw new MemoryMappedDataReaderFactory.MemoryMappedIONotSupportedException(string.Format("Could not map file {0}. Error: {1}", creator.filename, Marshal.GetLastWin32Error()));
						}
					}
					creator.data = intPtr;
					creator.length = (uint)num2;
					creator.origDataLength = num2;
					creator.osType = MemoryMappedDataReaderFactory.OSType.Unix;
					creator.stream = DataStreamFactory.Create((byte*)((void*)creator.data));
				}
				finally
				{
					if (num >= 0)
					{
						MemoryMappedDataReaderFactory.Unix.close(num);
					}
				}
			}

			// Token: 0x0600215D RID: 8541 RVA: 0x000689C8 File Offset: 0x00066BC8
			public static void Dispose(IntPtr addr, long size)
			{
				if (addr != IntPtr.Zero)
				{
					MemoryMappedDataReaderFactory.Unix.munmap(addr, new IntPtr(size));
				}
			}

			// Token: 0x04000FBD RID: 4029
			private const int O_RDONLY = 0;

			// Token: 0x04000FBE RID: 4030
			private const int SEEK_END = 2;

			// Token: 0x04000FBF RID: 4031
			private const int PROT_READ = 1;

			// Token: 0x04000FC0 RID: 4032
			private const int MAP_PRIVATE = 2;
		}
	}
}
