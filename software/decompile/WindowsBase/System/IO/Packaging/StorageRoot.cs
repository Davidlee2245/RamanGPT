using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000116 RID: 278
	internal class StorageRoot : StorageInfo
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x00045A82 File Offset: 0x00044082
		private StorageRoot(IStorage root, bool readOnly) : base(root)
		{
			this.rootIStorage = root;
			this.containerIsReadOnly = readOnly;
			this.dataSpaceManagerInitializationInProgress = false;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00045AA0 File Offset: 0x000440A0
		internal FileAccess OpenAccess
		{
			get
			{
				this.CheckRootDisposedStatus();
				if (this.containerIsReadOnly)
				{
					return FileAccess.Read;
				}
				return FileAccess.ReadWrite;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00045AB3 File Offset: 0x000440B3
		internal static StorageRoot CreateOnStream(Stream baseStream)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (baseStream.Length == 0L)
			{
				return StorageRoot.CreateOnStream(baseStream, FileMode.Create);
			}
			return StorageRoot.CreateOnStream(baseStream, FileMode.Open);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00045ADC File Offset: 0x000440DC
		internal static StorageRoot CreateOnStream(Stream baseStream, FileMode mode)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			int num = 16;
			if (!baseStream.CanRead)
			{
				throw new ArgumentException(SR.Get("CanNotCreateStorageRootOnNonReadableStream"));
			}
			if (baseStream.CanWrite)
			{
				num |= 2;
			}
			else
			{
				num |= 0;
				if (FileMode.Create == mode)
				{
					throw new ArgumentException(SR.Get("CanNotCreateContainerOnReadOnlyStream"));
				}
			}
			IStorage root;
			int num2;
			if (FileMode.Create == mode)
			{
				num2 = SafeNativeCompoundFileMethods.SafeStgCreateDocfileOnStream(baseStream, num | 4096, out root);
			}
			else
			{
				if (FileMode.Open != mode)
				{
					throw new ArgumentException(SR.Get("CreateModeMustBeCreateOrOpen"));
				}
				num2 = SafeNativeCompoundFileMethods.SafeStgOpenStorageOnStream(baseStream, num, out root);
			}
			if (num2 == 0)
			{
				return StorageRoot.CreateOnIStorage(root);
			}
			throw new IOException(SR.Get("UnableToCreateOnStream"), new COMException(SR.Get("CFAPIFailure"), num2));
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00045B97 File Offset: 0x00044197
		internal static StorageRoot Open(string path)
		{
			return StorageRoot.Open(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 512);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00045BA7 File Offset: 0x000441A7
		internal static StorageRoot Open(string path, FileMode mode)
		{
			return StorageRoot.Open(path, mode, FileAccess.ReadWrite, FileShare.None, 512);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00045BB7 File Offset: 0x000441B7
		internal static StorageRoot Open(string path, FileMode mode, FileAccess access)
		{
			return StorageRoot.Open(path, mode, access, FileShare.None, 512);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00045BC7 File Offset: 0x000441C7
		internal static StorageRoot Open(string path, FileMode mode, FileAccess access, FileShare share)
		{
			return StorageRoot.Open(path, mode, access, share, 512);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00045BD8 File Offset: 0x000441D8
		internal static StorageRoot Open(string path, FileMode mode, FileAccess access, FileShare share, int sectorSize)
		{
			int num = 0;
			ContainerUtilities.CheckStringAgainstNullAndEmpty(path, "Path");
			Guid guid = new Guid(11, 0, 0, 192, 0, 0, 0, 0, 0, 0, 70);
			switch (mode)
			{
			case FileMode.CreateNew:
				if (new FileInfo(path).Exists)
				{
					throw new IOException(SR.Get("FileAlreadyExists"));
				}
				break;
			case FileMode.Create:
				break;
			case FileMode.Open:
				goto IL_AF;
			case FileMode.OpenOrCreate:
				if (new FileInfo(path).Exists)
				{
					goto IL_AF;
				}
				break;
			case FileMode.Truncate:
				throw new ArgumentException(SR.Get("FileModeUnsupported"));
			case FileMode.Append:
				throw new ArgumentException(SR.Get("FileModeUnsupported"));
			default:
				throw new ArgumentException(SR.Get("FileModeInvalid"));
			}
			num |= 4096;
			IL_AF:
			SafeNativeCompoundFileMethods.UpdateModeFlagFromFileAccess(access, ref num);
			if ((share & FileShare.Inheritable) != FileShare.None)
			{
				throw new ArgumentException(SR.Get("FileShareUnsupported"));
			}
			if (share == FileShare.None)
			{
				num |= 16;
			}
			else if (share == FileShare.Read)
			{
				num |= 32;
			}
			else if (share == FileShare.Write)
			{
				num |= 48;
			}
			else
			{
				if (share != FileShare.ReadWrite)
				{
					throw new ArgumentException(SR.Get("FileShareInvalid"));
				}
				num |= 64;
			}
			IStorage root;
			int num2;
			if ((num & 4096) != 0)
			{
				num2 = SafeNativeCompoundFileMethods.SafeStgCreateStorageEx(path, num, 5, 0, IntPtr.Zero, IntPtr.Zero, ref guid, out root);
			}
			else
			{
				num2 = SafeNativeCompoundFileMethods.SafeStgOpenStorageEx(path, num, 5, 0, IntPtr.Zero, IntPtr.Zero, ref guid, out root);
			}
			if (num2 == -2147287038)
			{
				throw new FileNotFoundException(SR.Get("ContainerNotFound"));
			}
			if (num2 == -2147286785)
			{
				throw new ArgumentException(SR.Get("StorageFlagsUnsupported"), new COMException(SR.Get("CFAPIFailure"), num2));
			}
			if (num2 == 0)
			{
				return StorageRoot.CreateOnIStorage(root);
			}
			throw new IOException(SR.Get("ContainerCanNotOpen"), new COMException(SR.Get("CFAPIFailure"), num2));
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00045D94 File Offset: 0x00044394
		internal void Close()
		{
			if (this.rootIStorage == null)
			{
				return;
			}
			if (this.dataSpaceManager != null)
			{
				this.dataSpaceManager.Dispose();
				this.dataSpaceManager = null;
			}
			try
			{
				if (!this.containerIsReadOnly)
				{
					this.rootIStorage.Commit(0);
				}
			}
			finally
			{
				StorageInfo.RecursiveStorageInfoCoreRelease(this.core);
				this.rootIStorage = null;
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00045E00 File Offset: 0x00044400
		internal void Flush()
		{
			this.CheckRootDisposedStatus();
			if (!this.containerIsReadOnly)
			{
				this.rootIStorage.Commit(0);
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00045E1C File Offset: 0x0004441C
		internal DataSpaceManager GetDataSpaceManager()
		{
			this.CheckRootDisposedStatus();
			if (this.dataSpaceManager == null)
			{
				if (this.dataSpaceManagerInitializationInProgress)
				{
					return null;
				}
				this.dataSpaceManagerInitializationInProgress = true;
				this.dataSpaceManager = new DataSpaceManager(this);
				this.dataSpaceManagerInitializationInProgress = false;
			}
			return this.dataSpaceManager;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00045E56 File Offset: 0x00044456
		internal IStorage GetRootIStorage()
		{
			return this.rootIStorage;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00045E5E File Offset: 0x0004445E
		internal void CheckRootDisposedStatus()
		{
			if (this.RootDisposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StorageRootDisposed"));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00045E79 File Offset: 0x00044479
		internal bool RootDisposed
		{
			get
			{
				return this.rootIStorage == null;
			}
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00045E84 File Offset: 0x00044484
		private static StorageRoot CreateOnIStorage(IStorage root)
		{
			Invariant.Assert(root != null);
			STATSTG statstg;
			root.Stat(out statstg, 1);
			bool readOnly = 1 != (statstg.grfMode & 1) && 2 != (statstg.grfMode & 2);
			return new StorageRoot(root, readOnly);
		}

		// Token: 0x040010D4 RID: 4308
		private const FileMode defaultFileMode = FileMode.OpenOrCreate;

		// Token: 0x040010D5 RID: 4309
		private const FileAccess defaultFileAccess = FileAccess.ReadWrite;

		// Token: 0x040010D6 RID: 4310
		private const FileShare defaultFileShare = FileShare.None;

		// Token: 0x040010D7 RID: 4311
		private const int defaultSectorSize = 512;

		// Token: 0x040010D8 RID: 4312
		private const int stgFormatDocFile = 5;

		// Token: 0x040010D9 RID: 4313
		private IStorage rootIStorage;

		// Token: 0x040010DA RID: 4314
		private DataSpaceManager dataSpaceManager;

		// Token: 0x040010DB RID: 4315
		private bool containerIsReadOnly;

		// Token: 0x040010DC RID: 4316
		private bool dataSpaceManagerInitializationInProgress;
	}
}
