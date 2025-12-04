using System;
using System.IO;
using System.IO.IsolatedStorage;
using System.Security.Principal;
using System.Text;
using System.Xml;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B2 RID: 178
	[FriendAccessAllowed]
	internal static class PackagingUtilities
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x00037F48 File Offset: 0x00036548
		internal static void PerformInitailReadAndVerifyEncoding(XmlTextReader reader)
		{
			Invariant.Assert(reader != null && reader.ReadState == ReadState.Initial);
			if (reader.Read() && reader.NodeType == XmlNodeType.XmlDeclaration && reader.Depth == 0)
			{
				string text = reader.GetAttribute("encoding");
				if (text != null && text.Length > 0)
				{
					text = text.ToUpperInvariant();
					if (string.CompareOrdinal(text, PackagingUtilities._webNameUTF8) == 0 || string.CompareOrdinal(text, PackagingUtilities._webNameUnicode) == 0)
					{
						return;
					}
					throw new FileFormatException(SR.Get("EncodingNotSupported"));
				}
			}
			if (!(reader.Encoding is UnicodeEncoding) && !(reader.Encoding is UTF8Encoding))
			{
				throw new FileFormatException(SR.Get("EncodingNotSupported"));
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00037FF8 File Offset: 0x000365F8
		internal static void VerifyStreamReadArgs(Stream s, byte[] buffer, int offset, int count)
		{
			if (!s.CanRead)
			{
				throw new NotSupportedException(SR.Get("ReadNotSupported"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.Get("OffsetNegative"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.Get("ReadCountNegative"));
			}
			if (checked(offset + count) > buffer.Length)
			{
				throw new ArgumentException(SR.Get("ReadBufferTooSmall"), "buffer");
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0003807C File Offset: 0x0003667C
		internal static void VerifyStreamWriteArgs(Stream s, byte[] buffer, int offset, int count)
		{
			if (!s.CanWrite)
			{
				throw new NotSupportedException(SR.Get("WriteNotSupported"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.Get("OffsetNegative"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.Get("WriteCountNegative"));
			}
			if (checked(offset + count) > buffer.Length)
			{
				throw new ArgumentException(SR.Get("WriteBufferTooSmall"), "buffer");
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000380FE File Offset: 0x000366FE
		internal static int ReliableRead(Stream stream, byte[] buffer, int offset, int count)
		{
			return PackagingUtilities.ReliableRead(stream, buffer, offset, count, count);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0003810C File Offset: 0x0003670C
		internal static int ReliableRead(Stream stream, byte[] buffer, int offset, int requestedCount, int requiredCount)
		{
			Invariant.Assert(stream != null);
			Invariant.Assert(buffer != null);
			Invariant.Assert(buffer.Length != 0);
			Invariant.Assert(offset >= 0);
			Invariant.Assert(requestedCount >= 0);
			Invariant.Assert(requiredCount >= 0);
			Invariant.Assert(checked(offset + requestedCount) <= buffer.Length);
			Invariant.Assert(requiredCount <= requestedCount);
			int i;
			int num;
			for (i = 0; i < requiredCount; i += num)
			{
				num = stream.Read(buffer, offset + i, requestedCount - i);
				if (num == 0)
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00038196 File Offset: 0x00036796
		internal static int ReliableRead(BinaryReader reader, byte[] buffer, int offset, int count)
		{
			return PackagingUtilities.ReliableRead(reader, buffer, offset, count, count);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000381A4 File Offset: 0x000367A4
		internal static int ReliableRead(BinaryReader reader, byte[] buffer, int offset, int requestedCount, int requiredCount)
		{
			Invariant.Assert(reader != null);
			Invariant.Assert(buffer != null);
			Invariant.Assert(buffer.Length != 0);
			Invariant.Assert(offset >= 0);
			Invariant.Assert(requestedCount >= 0);
			Invariant.Assert(requiredCount >= 0);
			Invariant.Assert(checked(offset + requestedCount) <= buffer.Length);
			Invariant.Assert(requiredCount <= requestedCount);
			int i;
			int num;
			for (i = 0; i < requiredCount; i += num)
			{
				num = reader.Read(buffer, offset + i, requestedCount - i);
				if (num == 0)
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00038230 File Offset: 0x00036830
		internal static long CopyStream(Stream sourceStream, Stream targetStream, long bytesToCopy, int bufferSize)
		{
			Invariant.Assert(sourceStream != null);
			Invariant.Assert(targetStream != null);
			Invariant.Assert(bytesToCopy >= 0L);
			Invariant.Assert(bufferSize > 0);
			byte[] buffer = new byte[bufferSize];
			int num2;
			for (long num = bytesToCopy; num > 0L; num -= (long)num2)
			{
				num2 = sourceStream.Read(buffer, 0, (int)Math.Min(num, (long)bufferSize));
				if (num2 == 0)
				{
					targetStream.Flush();
					return bytesToCopy - num;
				}
				targetStream.Write(buffer, 0, num2);
			}
			targetStream.Flush();
			return bytesToCopy;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000382AC File Offset: 0x000368AC
		internal static Stream CreateUserScopedIsolatedStorageFileStreamWithRandomName(int retryCount, out string fileName)
		{
			if (retryCount < 0 || retryCount > 100)
			{
				throw new ArgumentOutOfRangeException("retryCount");
			}
			Stream result = null;
			fileName = null;
			for (;;)
			{
				try
				{
					fileName = Path.GetRandomFileName();
					object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
					lock (isoStoreSyncRoot)
					{
						object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
						lock (isolatedStorageFileLock)
						{
							result = PackagingUtilities.GetDefaultIsolatedStorageFile().GetStream(fileName);
						}
					}
				}
				catch (IOException)
				{
					if (--retryCount < 0)
					{
						throw;
					}
					continue;
				}
				break;
			}
			return result;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0003835C File Offset: 0x0003695C
		internal static void CalculateOverlap(long block1Offset, long block1Size, long block2Offset, long block2Size, out long overlapBlockOffset, out long overlapBlockSize)
		{
			overlapBlockOffset = Math.Max(block1Offset, block2Offset);
			overlapBlockSize = checked(Math.Min(block1Offset + block1Size, block2Offset + block2Size) - overlapBlockOffset);
			if (overlapBlockSize <= 0L)
			{
				overlapBlockSize = 0L;
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00038388 File Offset: 0x00036988
		internal static int GetNonXmlnsAttributeCount(XmlReader reader)
		{
			int num = 0;
			while (reader.MoveToNextAttribute())
			{
				if (string.CompareOrdinal(reader.Name, "xmlns") != 0 && string.CompareOrdinal(reader.Prefix, "xmlns") != 0)
				{
					num++;
				}
			}
			reader.MoveToElement();
			return num;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000383D1 File Offset: 0x000369D1
		internal static object IsoStoreSyncRoot
		{
			get
			{
				return PackagingUtilities._isoStoreSyncObject;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x000383D8 File Offset: 0x000369D8
		internal static object IsolatedStorageFileLock
		{
			get
			{
				return PackagingUtilities._isolatedStorageFileLock;
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000383E0 File Offset: 0x000369E0
		private static void DeleteIsolatedStorageFile(string fileName)
		{
			object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
			lock (isoStoreSyncRoot)
			{
				object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
				lock (isolatedStorageFileLock)
				{
					try
					{
						PackagingUtilities.GetDefaultIsolatedStorageFile().IsoFile.DeleteFile(fileName);
					}
					catch (IsolatedStorageException)
					{
					}
				}
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00038460 File Offset: 0x00036A60
		private static PackagingUtilities.ReliableIsolatedStorageFileFolder GetDefaultIsolatedStorageFile()
		{
			if (PackagingUtilities._defaultFile == null || PackagingUtilities._defaultFile.IsDisposed())
			{
				PackagingUtilities._defaultFile = new PackagingUtilities.ReliableIsolatedStorageFileFolder();
			}
			return PackagingUtilities._defaultFile;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00038484 File Offset: 0x00036A84
		private static bool UserHasProfile()
		{
			bool result = false;
			RegistryKey registryKey = null;
			try
			{
				string value = WindowsIdentity.GetCurrent().User.Value;
				registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\ProfileList\\" + value);
				result = (registryKey != null);
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
			return result;
		}

		// Token: 0x04000C13 RID: 3091
		internal static readonly string RelationshipNamespaceUri = "http://schemas.openxmlformats.org/package/2006/relationships";

		// Token: 0x04000C14 RID: 3092
		internal static readonly ContentType RelationshipPartContentType = new ContentType("application/vnd.openxmlformats-package.relationships+xml");

		// Token: 0x04000C15 RID: 3093
		internal const string ContainerFileExtension = "xps";

		// Token: 0x04000C16 RID: 3094
		internal const string XamlFileExtension = "xaml";

		// Token: 0x04000C17 RID: 3095
		private static object _isoStoreSyncObject = new object();

		// Token: 0x04000C18 RID: 3096
		private static object _isolatedStorageFileLock = new object();

		// Token: 0x04000C19 RID: 3097
		private static PackagingUtilities.ReliableIsolatedStorageFileFolder _defaultFile;

		// Token: 0x04000C1A RID: 3098
		private const string XmlNamespace = "xmlns";

		// Token: 0x04000C1B RID: 3099
		private const string _encodingAttribute = "encoding";

		// Token: 0x04000C1C RID: 3100
		private static readonly string _webNameUTF8 = Encoding.UTF8.WebName.ToUpperInvariant();

		// Token: 0x04000C1D RID: 3101
		private static readonly string _webNameUnicode = Encoding.Unicode.WebName.ToUpperInvariant();

		// Token: 0x04000C1E RID: 3102
		private const string _profileListKeyName = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\ProfileList";

		// Token: 0x04000C1F RID: 3103
		private const string _fullProfileListKeyName = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\ProfileList";

		// Token: 0x020002E5 RID: 741
		private class SafeIsolatedStorageFileStream : IsolatedStorageFileStream
		{
			// Token: 0x060015A3 RID: 5539 RVA: 0x0006022C File Offset: 0x0005E82C
			internal SafeIsolatedStorageFileStream(string path, FileMode mode, FileAccess access, FileShare share, PackagingUtilities.ReliableIsolatedStorageFileFolder folder) : base(path, mode, access, share, folder.IsoFile)
			{
				if (path == null)
				{
					throw new ArgumentNullException("path");
				}
				this._path = path;
				this._folder = folder;
				this._folder.AddRef();
			}

			// Token: 0x060015A4 RID: 5540 RVA: 0x00060268 File Offset: 0x0005E868
			protected override void Dispose(bool disposing)
			{
				if (!this._disposed)
				{
					if (disposing)
					{
						base.Dispose(disposing);
						if (this._path != null)
						{
							PackagingUtilities.DeleteIsolatedStorageFile(this._path);
							this._path = null;
						}
						this._folder.DecRef();
						this._folder = null;
						GC.SuppressFinalize(this);
					}
					this._disposed = true;
				}
			}

			// Token: 0x04001983 RID: 6531
			private string _path;

			// Token: 0x04001984 RID: 6532
			private PackagingUtilities.ReliableIsolatedStorageFileFolder _folder;

			// Token: 0x04001985 RID: 6533
			private bool _disposed;
		}

		// Token: 0x020002E6 RID: 742
		private class ReliableIsolatedStorageFileFolder : IDisposable
		{
			// Token: 0x1700037A RID: 890
			// (get) Token: 0x060015A5 RID: 5541 RVA: 0x000602C0 File Offset: 0x0005E8C0
			internal IsolatedStorageFile IsoFile
			{
				get
				{
					this.CheckDisposed();
					return PackagingUtilities.ReliableIsolatedStorageFileFolder._file;
				}
			}

			// Token: 0x060015A6 RID: 5542 RVA: 0x000602D0 File Offset: 0x0005E8D0
			internal void AddRef()
			{
				object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
				checked
				{
					lock (isoStoreSyncRoot)
					{
						this.CheckDisposed();
						this._refCount++;
					}
				}
			}

			// Token: 0x060015A7 RID: 5543 RVA: 0x00060320 File Offset: 0x0005E920
			internal void DecRef()
			{
				object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
				checked
				{
					lock (isoStoreSyncRoot)
					{
						this.CheckDisposed();
						this._refCount--;
						if (this._refCount <= 0)
						{
							this.Dispose();
						}
					}
				}
			}

			// Token: 0x060015A8 RID: 5544 RVA: 0x0006037C File Offset: 0x0005E97C
			internal bool IsDisposed()
			{
				return this._disposed;
			}

			// Token: 0x060015A9 RID: 5545 RVA: 0x00060384 File Offset: 0x0005E984
			internal ReliableIsolatedStorageFileFolder()
			{
				PackagingUtilities.ReliableIsolatedStorageFileFolder._userHasProfile = PackagingUtilities.UserHasProfile();
				PackagingUtilities.ReliableIsolatedStorageFileFolder._file = this.GetCurrentStore();
			}

			// Token: 0x060015AA RID: 5546 RVA: 0x000603A1 File Offset: 0x0005E9A1
			internal Stream GetStream(string fileName)
			{
				this.CheckDisposed();
				return new PackagingUtilities.SafeIsolatedStorageFileStream(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None, this);
			}

			// Token: 0x060015AB RID: 5547 RVA: 0x000603B3 File Offset: 0x0005E9B3
			public void Dispose()
			{
				this.Dispose(true);
			}

			// Token: 0x060015AC RID: 5548 RVA: 0x000603BC File Offset: 0x0005E9BC
			protected virtual void Dispose(bool disposing)
			{
				try
				{
					if (disposing)
					{
						object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
						lock (isoStoreSyncRoot)
						{
							IsolatedStorageFile file = PackagingUtilities.ReliableIsolatedStorageFileFolder._file;
							PackagingUtilities.ReliableIsolatedStorageFileFolder._file = null;
							GC.SuppressFinalize(this);
							if (!this._disposed)
							{
								this._disposed = true;
								using (file)
								{
									object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
									lock (isolatedStorageFileLock)
									{
										file.Remove();
									}
								}
							}
							goto IL_92;
						}
					}
					using (IsolatedStorageFile currentStore = this.GetCurrentStore())
					{
						currentStore.Remove();
					}
					IL_92:;
				}
				catch (IsolatedStorageException)
				{
				}
			}

			// Token: 0x060015AD RID: 5549 RVA: 0x000604A0 File Offset: 0x0005EAA0
			private IsolatedStorageFile GetCurrentStore()
			{
				if (PackagingUtilities.ReliableIsolatedStorageFileFolder._userHasProfile)
				{
					return IsolatedStorageFile.GetUserStoreForDomain();
				}
				return IsolatedStorageFile.GetMachineStoreForDomain();
			}

			// Token: 0x060015AE RID: 5550 RVA: 0x000604B4 File Offset: 0x0005EAB4
			~ReliableIsolatedStorageFileFolder()
			{
				this.Dispose(false);
			}

			// Token: 0x060015AF RID: 5551 RVA: 0x000604E4 File Offset: 0x0005EAE4
			private void CheckDisposed()
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ReliableIsolatedStorageFileFolder");
				}
			}

			// Token: 0x04001986 RID: 6534
			private static IsolatedStorageFile _file;

			// Token: 0x04001987 RID: 6535
			private static bool _userHasProfile;

			// Token: 0x04001988 RID: 6536
			private int _refCount;

			// Token: 0x04001989 RID: 6537
			private bool _disposed;
		}
	}
}
