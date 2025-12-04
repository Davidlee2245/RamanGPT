using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000118 RID: 280
	public class StreamInfo
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x00045EF6 File Offset: 0x000444F6
		private void BuildStreamInfoRelativeToStorage(StorageInfo parent, string path)
		{
			this.parentStorage = parent;
			this.core = this.parentStorage.CoreForChildStream(path);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00045F11 File Offset: 0x00044511
		private StreamInfo(StorageRoot root, string streamPath) : this(root, streamPath)
		{
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00045F1B File Offset: 0x0004451B
		internal StreamInfo(StorageInfo parent, string streamName) : this(parent, streamName, CompressionOption.NotCompressed, EncryptionOption.None)
		{
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00045F28 File Offset: 0x00044528
		internal StreamInfo(StorageInfo parent, string streamName, CompressionOption compressionOption, EncryptionOption encryptionOption)
		{
			ContainerUtilities.CheckAgainstNull(parent, "parent");
			ContainerUtilities.CheckStringAgainstNullAndEmpty(streamName, "streamName");
			this.BuildStreamInfoRelativeToStorage(parent, streamName);
			this._compressionOption = compressionOption;
			this._encryptionOption = encryptionOption;
			this._streamReference = new CompoundFileStreamReference(this.parentStorage.FullNameInternal, this.core.streamName);
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x00045F90 File Offset: 0x00044590
		public CompressionOption CompressionOption
		{
			get
			{
				if (this.StreamInfoDisposed)
				{
					return CompressionOption.NotCompressed;
				}
				this.EnsureTransformInformation();
				return this._compressionOption;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00045FA8 File Offset: 0x000445A8
		public EncryptionOption EncryptionOption
		{
			get
			{
				if (this.StreamInfoDisposed)
				{
					return EncryptionOption.None;
				}
				this.EnsureTransformInformation();
				return this._encryptionOption;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x00045FC0 File Offset: 0x000445C0
		public string Name
		{
			get
			{
				if (this.StreamInfoDisposed)
				{
					return "";
				}
				return this.core.streamName;
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00045FDB File Offset: 0x000445DB
		public Stream GetStream()
		{
			return this.GetStream(FileMode.OpenOrCreate, this.parentStorage.Root.OpenAccess);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00045FF4 File Offset: 0x000445F4
		public Stream GetStream(FileMode mode)
		{
			return this.GetStream(mode, this.parentStorage.Root.OpenAccess);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00046010 File Offset: 0x00044610
		public Stream GetStream(FileMode mode, FileAccess access)
		{
			this.CheckDisposedStatus();
			int num = 0;
			IStream stream = null;
			this.openFileAccess = access;
			if (this.parentStorage.Root.OpenAccess == FileAccess.ReadWrite)
			{
				access = FileAccess.ReadWrite;
			}
			SafeNativeCompoundFileMethods.UpdateModeFlagFromFileAccess(access, ref num);
			num |= 16;
			this.CheckAccessMode(num);
			switch (mode)
			{
			case FileMode.CreateNew:
				throw new ArgumentException(SR.Get("FileModeUnsupported"));
			case FileMode.Create:
				this.CreateTimeReadOnlyCheck(this.openFileAccess);
				if (this.core.exposedStream != null)
				{
					((Stream)this.core.exposedStream).Close();
				}
				this.core.exposedStream = null;
				if (this.core.safeIStream != null)
				{
					((IDisposable)this.core.safeIStream).Dispose();
					this.core.safeIStream = null;
				}
				num |= 4096;
				stream = this.CreateStreamOnParentIStorage(this.core.streamName, num);
				break;
			case FileMode.Open:
				if (this.core.safeIStream != null)
				{
					return this.CFStreamOfClone(this.openFileAccess);
				}
				stream = this.OpenStreamOnParentIStorage(this.core.streamName, num);
				break;
			case FileMode.OpenOrCreate:
				if (this.core.safeIStream != null)
				{
					return this.CFStreamOfClone(this.openFileAccess);
				}
				if (FileAccess.Read != this.parentStorage.Root.OpenAccess && FileAccess.Read != this.openFileAccess)
				{
					if (!this.parentStorage.Exists)
					{
						this.parentStorage.Create();
					}
					int num2 = this.parentStorage.SafeIStorage.CreateStream(this.core.streamName, num, 0, 0, out stream);
					if (num2 != 0 && -2147286960 != num2)
					{
						throw new IOException(SR.Get("UnableToCreateStream"), new COMException(SR.Get("NamedAPIFailure", new object[]
						{
							"IStorage.CreateStream"
						}), num2));
					}
					this.parentStorage.InvalidateEnumerators();
				}
				if (stream == null)
				{
					stream = this.OpenStreamOnParentIStorage(this.core.streamName, num);
				}
				break;
			case FileMode.Truncate:
				throw new ArgumentException(SR.Get("FileModeUnsupported"));
			case FileMode.Append:
				throw new ArgumentException(SR.Get("FileModeUnsupported"));
			default:
				throw new ArgumentException(SR.Get("FileModeInvalid"));
			}
			this.core.safeIStream = stream;
			Stream stream2 = this.BuildStreamOnUnderlyingIStream(this.core.safeIStream, this.openFileAccess, this);
			this.core.exposedStream = stream2;
			return stream2;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00046277 File Offset: 0x00044877
		internal Stream Create()
		{
			return this.Create(FileMode.Create, this.parentStorage.Root.OpenAccess, null);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00046291 File Offset: 0x00044891
		private Stream Create(FileMode mode)
		{
			return this.Create(mode, this.parentStorage.Root.OpenAccess, null);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000462AB File Offset: 0x000448AB
		internal Stream Create(string dataSpaceLabel)
		{
			return this.Create(FileMode.Create, this.parentStorage.Root.OpenAccess, dataSpaceLabel);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x000462C5 File Offset: 0x000448C5
		private Stream Create(FileMode mode, FileAccess access)
		{
			return this.Create(mode, access, null);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000462D0 File Offset: 0x000448D0
		internal Stream Create(FileMode mode, FileAccess access, string dataSpace)
		{
			this.CheckDisposedStatus();
			int num = 0;
			DataSpaceManager dataSpaceManager = null;
			this.CreateTimeReadOnlyCheck(access);
			if (dataSpace != null)
			{
				if (dataSpace.Length == 0)
				{
					throw new ArgumentException(SR.Get("DataSpaceLabelInvalidEmpty"));
				}
				dataSpaceManager = this.parentStorage.Root.GetDataSpaceManager();
				if (!dataSpaceManager.DataSpaceIsDefined(dataSpace))
				{
					throw new ArgumentException(SR.Get("DataSpaceLabelUndefined"));
				}
			}
			this.openFileAccess = access;
			if (this.parentStorage.Root.OpenAccess == FileAccess.ReadWrite)
			{
				access = FileAccess.ReadWrite;
			}
			SafeNativeCompoundFileMethods.UpdateModeFlagFromFileAccess(access, ref num);
			num |= 16;
			this.CheckAccessMode(num);
			IStream safeIStream;
			switch (mode)
			{
			case FileMode.CreateNew:
				if (this.core.safeIStream != null)
				{
					throw new IOException(SR.Get("StreamAlreadyExist"));
				}
				safeIStream = this.CreateStreamOnParentIStorage(this.core.streamName, num);
				goto IL_169;
			case FileMode.Create:
				if (this.core.exposedStream != null)
				{
					((Stream)this.core.exposedStream).Close();
				}
				this.core.exposedStream = null;
				if (this.core.safeIStream != null)
				{
					((IDisposable)this.core.safeIStream).Dispose();
					this.core.safeIStream = null;
				}
				num |= 4096;
				safeIStream = this.CreateStreamOnParentIStorage(this.core.streamName, num);
				goto IL_169;
			}
			throw new ArgumentException(SR.Get("FileModeInvalid"));
			IL_169:
			this.core.safeIStream = safeIStream;
			this.core.dataSpaceLabel = dataSpace;
			if (dataSpace != null)
			{
				dataSpaceManager.CreateDataSpaceMapping(new CompoundFileStreamReference(this.parentStorage.FullNameInternal, this.core.streamName), this.core.dataSpaceLabel);
			}
			Stream stream = this.BuildStreamOnUnderlyingIStream(this.core.safeIStream, this.openFileAccess, this);
			this._needToGetTransformInfo = false;
			this.core.exposedStream = stream;
			return stream;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000464BC File Offset: 0x00044ABC
		private Stream BuildStreamOnUnderlyingIStream(IStream underlyingIStream, FileAccess access, StreamInfo parent)
		{
			Stream stream = new CFStream(underlyingIStream, access, parent);
			if (this.core.dataSpaceLabel == null)
			{
				return new BufferedStream(stream);
			}
			return this.parentStorage.Root.GetDataSpaceManager().CreateDataSpaceStream(this.StreamReference, stream);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00046502 File Offset: 0x00044B02
		private void CreateTimeReadOnlyCheck(FileAccess access)
		{
			if (FileAccess.Read == this.parentStorage.Root.OpenAccess)
			{
				throw new IOException(SR.Get("CanNotCreateInReadOnly"));
			}
			if (access == FileAccess.Read)
			{
				throw new ArgumentException(SR.Get("CanNotCreateAsReadOnly"));
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0004653C File Offset: 0x00044B3C
		private IStream CreateStreamOnParentIStorage(string name, int mode)
		{
			IStream result = null;
			if (!this.parentStorage.Exists)
			{
				this.parentStorage.Create();
			}
			int num = this.parentStorage.SafeIStorage.CreateStream(name, mode, 0, 0, out result);
			if (-2147286785 == num)
			{
				throw new ArgumentException(SR.Get("StorageFlagsUnsupported"));
			}
			if (num != 0)
			{
				throw new IOException(SR.Get("UnableToCreateStream"), new COMException(SR.Get("NamedAPIFailure", new object[]
				{
					"IStorage.CreateStream"
				}), num));
			}
			this.parentStorage.InvalidateEnumerators();
			return result;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000465D4 File Offset: 0x00044BD4
		private IStream OpenStreamOnParentIStorage(string name, int mode)
		{
			IStream result = null;
			int num = this.parentStorage.SafeIStorage.OpenStream(name, 0, mode, 0, out result);
			if (num != 0)
			{
				throw new IOException(SR.Get("UnableToOpenStream"), new COMException(SR.Get("NamedAPIFailure", new object[]
				{
					"IStorage.OpenStream"
				}), num));
			}
			return result;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00046630 File Offset: 0x00044C30
		internal void Delete()
		{
			this.CheckDisposedStatus();
			if (this.InternalExists())
			{
				if (this.core.safeIStream != null)
				{
					((IDisposable)this.core.safeIStream).Dispose();
					this.core.safeIStream = null;
				}
				this.parentStorage.DestroyElement(this.core.streamName);
				this.parentStorage.InvalidateEnumerators();
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0004669C File Offset: 0x00044C9C
		internal bool InternalExists()
		{
			return this.core.safeIStream != null || (this.parentStorage.Exists && this.parentStorage.SafeIStorage.OpenStream(this.core.streamName, 0, 16, 0, out this.core.safeIStream) == 0);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000466F4 File Offset: 0x00044CF4
		private void VerifyExists()
		{
			if (!this.InternalExists())
			{
				throw new IOException(SR.Get("StreamNotExist"));
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00046710 File Offset: 0x00044D10
		private Stream CFStreamOfClone(FileAccess access)
		{
			long num = 0L;
			IStream stream = null;
			this.core.safeIStream.Clone(out stream);
			stream.Seek(0L, 0, out num);
			Stream stream2 = this.BuildStreamOnUnderlyingIStream(stream, access, this);
			this.core.exposedStream = stream2;
			return stream2;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00046756 File Offset: 0x00044D56
		internal void CheckDisposedStatus()
		{
			if (this.StreamInfoDisposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamInfoDisposed"));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00046771 File Offset: 0x00044D71
		internal bool StreamInfoDisposed
		{
			get
			{
				return this.core.streamName == null || this.parentStorage.StorageDisposed;
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00046790 File Offset: 0x00044D90
		internal void CheckAccessMode(int grfMode)
		{
			if (this.core.safeIStream != null && this.core.exposedStream == null)
			{
				STATSTG statstg;
				this.core.safeIStream.Stat(out statstg, 1);
				if (grfMode != statstg.grfMode)
				{
					((IDisposable)this.core.safeIStream).Dispose();
					this.core.safeIStream = null;
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x000467F4 File Offset: 0x00044DF4
		internal CompoundFileStreamReference StreamReference
		{
			get
			{
				return this._streamReference;
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000467FC File Offset: 0x00044DFC
		private void EnsureTransformInformation()
		{
			if (this._needToGetTransformInfo && this.InternalExists())
			{
				this._encryptionOption = EncryptionOption.None;
				this._compressionOption = CompressionOption.NotCompressed;
				foreach (IDataTransform dataTransform in this.parentStorage.Root.GetDataSpaceManager().GetTransformsForStreamInfo(this))
				{
					string text = dataTransform.TransformIdentifier as string;
					if (text != null)
					{
						text = text.ToUpperInvariant();
						if (string.CompareOrdinal(text, RightsManagementEncryptionTransform.ClassTransformIdentifier.ToUpperInvariant()) == 0 && dataTransform is RightsManagementEncryptionTransform)
						{
							this._encryptionOption = EncryptionOption.RightsManagement;
						}
						else if (string.CompareOrdinal(text, CompressionTransform.ClassTransformIdentifier.ToUpperInvariant()) == 0 && dataTransform is CompressionTransform)
						{
							this._compressionOption = CompressionOption.Maximum;
						}
					}
				}
				this._needToGetTransformInfo = false;
			}
		}

		// Token: 0x040010E1 RID: 4321
		private const FileMode defaultFileOpenMode = FileMode.OpenOrCreate;

		// Token: 0x040010E2 RID: 4322
		private const FileMode defaultFileCreateMode = FileMode.Create;

		// Token: 0x040010E3 RID: 4323
		private const string defaultDataSpace = null;

		// Token: 0x040010E4 RID: 4324
		private StorageInfo parentStorage;

		// Token: 0x040010E5 RID: 4325
		private StreamInfoCore core;

		// Token: 0x040010E6 RID: 4326
		private CompoundFileStreamReference _streamReference;

		// Token: 0x040010E7 RID: 4327
		private FileAccess openFileAccess;

		// Token: 0x040010E8 RID: 4328
		private CompressionOption _compressionOption;

		// Token: 0x040010E9 RID: 4329
		private EncryptionOption _encryptionOption;

		// Token: 0x040010EA RID: 4330
		private bool _needToGetTransformInfo = true;
	}
}
