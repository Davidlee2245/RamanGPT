using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.RightsManagement;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000119 RID: 281
	public class EncryptedPackageEnvelope : IDisposable
	{
		// Token: 0x06000976 RID: 2422 RVA: 0x000468E0 File Offset: 0x00044EE0
		internal EncryptedPackageEnvelope(string envelopeFileName, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			if (envelopeFileName == null)
			{
				throw new ArgumentNullException("envelopeFileName");
			}
			this.ThrowIfRMEncryptionInfoInvalid(publishLicense, cryptoProvider);
			this._root = StorageRoot.Open(envelopeFileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			this.InitializeRMForCreate(publishLicense, cryptoProvider);
			this.EmbedPackage(null);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0004691C File Offset: 0x00044F1C
		internal EncryptedPackageEnvelope(Stream envelopeStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			if (envelopeStream == null)
			{
				throw new ArgumentNullException("envelopeStream");
			}
			this.ThrowIfRMEncryptionInfoInvalid(publishLicense, cryptoProvider);
			this._root = StorageRoot.CreateOnStream(envelopeStream, FileMode.Create);
			if (this._root.OpenAccess != FileAccess.ReadWrite)
			{
				throw new NotSupportedException(SR.Get("StreamNeedsReadWriteAccess"));
			}
			this.InitializeRMForCreate(publishLicense, cryptoProvider);
			this.EmbedPackage(null);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00046980 File Offset: 0x00044F80
		internal EncryptedPackageEnvelope(string envelopeFileName, Stream packageStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			if (envelopeFileName == null)
			{
				throw new ArgumentNullException("envelopeFileName");
			}
			if (packageStream == null)
			{
				throw new ArgumentNullException("packageStream");
			}
			this.ThrowIfRMEncryptionInfoInvalid(publishLicense, cryptoProvider);
			this._root = StorageRoot.Open(envelopeFileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			this.InitializeRMForCreate(publishLicense, cryptoProvider);
			this.EmbedPackage(packageStream);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x000469D8 File Offset: 0x00044FD8
		internal EncryptedPackageEnvelope(Stream envelopeStream, Stream packageStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			if (envelopeStream == null)
			{
				throw new ArgumentNullException("envelopeStream");
			}
			if (packageStream == null)
			{
				throw new ArgumentNullException("packageStream");
			}
			this.ThrowIfRMEncryptionInfoInvalid(publishLicense, cryptoProvider);
			this._root = StorageRoot.CreateOnStream(envelopeStream, FileMode.Create);
			if (this._root.OpenAccess != FileAccess.ReadWrite)
			{
				throw new NotSupportedException(SR.Get("StreamNeedsReadWriteAccess"));
			}
			this.InitializeRMForCreate(publishLicense, cryptoProvider);
			this.EmbedPackage(packageStream);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00046A4B File Offset: 0x0004504B
		internal EncryptedPackageEnvelope(string envelopeFileName, FileAccess access, FileShare sharing)
		{
			if (envelopeFileName == null)
			{
				throw new ArgumentNullException("envelopeFileName");
			}
			this._root = StorageRoot.Open(envelopeFileName, FileMode.Open, access, sharing);
			this.InitForOpen();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00046A76 File Offset: 0x00045076
		internal EncryptedPackageEnvelope(Stream envelopeStream)
		{
			if (envelopeStream == null)
			{
				throw new ArgumentNullException("envelopeStream");
			}
			this._root = StorageRoot.CreateOnStream(envelopeStream, FileMode.Open);
			this.InitForOpen();
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00046A9F File Offset: 0x0004509F
		public static EncryptedPackageEnvelope Create(string envelopeFileName, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			return new EncryptedPackageEnvelope(envelopeFileName, publishLicense, cryptoProvider);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00046AA9 File Offset: 0x000450A9
		public static EncryptedPackageEnvelope Create(Stream envelopeStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			return new EncryptedPackageEnvelope(envelopeStream, publishLicense, cryptoProvider);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00046AB3 File Offset: 0x000450B3
		public static EncryptedPackageEnvelope CreateFromPackage(string envelopeFileName, Stream packageStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			return new EncryptedPackageEnvelope(envelopeFileName, packageStream, publishLicense, cryptoProvider);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00046ABE File Offset: 0x000450BE
		public static EncryptedPackageEnvelope CreateFromPackage(Stream envelopeStream, Stream packageStream, PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			return new EncryptedPackageEnvelope(envelopeStream, packageStream, publishLicense, cryptoProvider);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00046AC9 File Offset: 0x000450C9
		public static EncryptedPackageEnvelope Open(string envelopeFileName)
		{
			return EncryptedPackageEnvelope.Open(envelopeFileName, FileAccess.ReadWrite, FileShare.None);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00046AD3 File Offset: 0x000450D3
		public static EncryptedPackageEnvelope Open(string envelopeFileName, FileAccess access)
		{
			return EncryptedPackageEnvelope.Open(envelopeFileName, access, FileShare.None);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00046ADD File Offset: 0x000450DD
		public static EncryptedPackageEnvelope Open(string envelopeFileName, FileAccess access, FileShare sharing)
		{
			return new EncryptedPackageEnvelope(envelopeFileName, access, sharing);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00046AE7 File Offset: 0x000450E7
		public static EncryptedPackageEnvelope Open(Stream envelopeStream)
		{
			return new EncryptedPackageEnvelope(envelopeStream);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00046AF0 File Offset: 0x000450F0
		public static bool IsEncryptedPackageEnvelope(string fileName)
		{
			bool result = false;
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			StorageRoot storageRoot = null;
			try
			{
				storageRoot = StorageRoot.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
				result = EncryptedPackageEnvelope.ContainsEncryptedPackageStream(storageRoot);
			}
			catch (IOException ex)
			{
				COMException ex2 = ex.InnerException as COMException;
				if (ex2 != null && ex2.ErrorCode == -2147286960)
				{
					return false;
				}
				throw;
			}
			finally
			{
				if (storageRoot != null)
				{
					storageRoot.Close();
				}
			}
			return result;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00046B6C File Offset: 0x0004516C
		public static bool IsEncryptedPackageEnvelope(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			bool result = false;
			StorageRoot storageRoot = null;
			try
			{
				storageRoot = StorageRoot.CreateOnStream(stream, FileMode.Open);
				result = EncryptedPackageEnvelope.ContainsEncryptedPackageStream(storageRoot);
			}
			catch (IOException ex)
			{
				COMException ex2 = ex.InnerException as COMException;
				if (ex2 != null && ex2.ErrorCode == -2147286960)
				{
					return false;
				}
				throw;
			}
			finally
			{
				if (storageRoot != null)
				{
					storageRoot.Close();
				}
			}
			return result;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00046BE8 File Offset: 0x000451E8
		public void Flush()
		{
			this.CheckDisposed();
			if (this._package != null)
			{
				this._package.Flush();
			}
			if (this._packageStream != null)
			{
				this._packageStream.Flush();
			}
			Invariant.Assert(this._root != null, "The envelope cannot be null");
			this._root.Flush();
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00046C3F File Offset: 0x0004523F
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00046C47 File Offset: 0x00045247
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00046C56 File Offset: 0x00045256
		public RightsManagementInformation RightsManagementInformation
		{
			get
			{
				this.CheckDisposed();
				return this._rmi;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00046C64 File Offset: 0x00045264
		public PackageProperties PackageProperties
		{
			get
			{
				this.CheckDisposed();
				if (this._packageProperties == null)
				{
					this._packageProperties = new StorageBasedPackageProperties(this._root);
				}
				return this._packageProperties;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00046C8B File Offset: 0x0004528B
		public FileAccess FileOpenAccess
		{
			get
			{
				this.CheckDisposed();
				return this._root.OpenAccess;
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00046CA0 File Offset: 0x000452A0
		public Package GetPackage()
		{
			this.CheckDisposed();
			Invariant.Assert(!this._handedOutPackageStream, "Copy of package stream has been already handed out");
			if (this._package == null)
			{
				this.EnsurePackageStream();
				FileAccess fileAccess = (FileAccess)0;
				if (this._packageStream.CanRead)
				{
					fileAccess |= FileAccess.Read;
				}
				if (this._packageStream.CanWrite)
				{
					fileAccess |= FileAccess.Write;
				}
				fileAccess &= this.FileOpenAccess;
				this._package = Package.Open(this._packageStream, FileMode.Open, fileAccess);
			}
			this._handedOutPackage = true;
			return this._package;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00046D21 File Offset: 0x00045321
		public StorageInfo StorageInfo
		{
			get
			{
				this.CheckDisposed();
				return this._root;
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00046D30 File Offset: 0x00045330
		internal Stream GetPackageStream()
		{
			this.CheckDisposed();
			Invariant.Assert(!this._handedOutPackage, "Copy of package has been already handed out");
			this.EnsurePackageStream();
			this._handedOutPackageStream = true;
			if (this._package != null)
			{
				try
				{
					this._package.Close();
				}
				finally
				{
					this._package = null;
				}
			}
			return this._packageStream;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00046D98 File Offset: 0x00045398
		internal static string EncryptionTransformName
		{
			get
			{
				return "EncryptionTransform";
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x00046D9F File Offset: 0x0004539F
		internal static string PackageStreamName
		{
			get
			{
				return "EncryptedPackage";
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00046DA6 File Offset: 0x000453A6
		internal static string DataspaceLabelRMEncryptionNoCompression
		{
			get
			{
				return "RMEncryptionNoCompression";
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00046DB0 File Offset: 0x000453B0
		private void InitializeRMForCreate(PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			DataSpaceManager dataSpaceManager = this._root.GetDataSpaceManager();
			dataSpaceManager.DefineTransform(RightsManagementEncryptionTransform.ClassTransformIdentifier, EncryptedPackageEnvelope.EncryptionTransformName);
			string[] transformStack = new string[]
			{
				EncryptedPackageEnvelope.EncryptionTransformName
			};
			this._dataSpaceName = EncryptedPackageEnvelope.DataspaceLabelRMEncryptionNoCompression;
			dataSpaceManager.DefineDataSpace(transformStack, this._dataSpaceName);
			RightsManagementEncryptionTransform rightsManagementEncryptionTransform = dataSpaceManager.GetTransformFromName(EncryptedPackageEnvelope.EncryptionTransformName) as RightsManagementEncryptionTransform;
			this._rmi = new RightsManagementInformation(rightsManagementEncryptionTransform);
			rightsManagementEncryptionTransform.SavePublishLicense(publishLicense);
			rightsManagementEncryptionTransform.CryptoProvider = cryptoProvider;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00046E2C File Offset: 0x0004542C
		private void InitForOpen()
		{
			StreamInfo streamInfo = new StreamInfo(this._root, EncryptedPackageEnvelope.PackageStreamName);
			if (!streamInfo.InternalExists())
			{
				throw new FileFormatException(SR.Get("PackageNotFound"));
			}
			List<IDataTransform> transformsForStreamInfo = this._root.GetDataSpaceManager().GetTransformsForStreamInfo(streamInfo);
			RightsManagementEncryptionTransform rightsManagementEncryptionTransform = null;
			foreach (IDataTransform dataTransform in transformsForStreamInfo)
			{
				string text = dataTransform.TransformIdentifier as string;
				if (text != null && string.CompareOrdinal(text.ToUpperInvariant(), RightsManagementEncryptionTransform.ClassTransformIdentifier.ToUpperInvariant()) == 0)
				{
					if (rightsManagementEncryptionTransform != null)
					{
						throw new FileFormatException(SR.Get("MultipleRightsManagementEncryptionTransformFound"));
					}
					rightsManagementEncryptionTransform = (dataTransform as RightsManagementEncryptionTransform);
				}
			}
			if (rightsManagementEncryptionTransform == null)
			{
				throw new FileFormatException(SR.Get("RightsManagementEncryptionTransformNotFound"));
			}
			this._rmi = new RightsManagementInformation(rightsManagementEncryptionTransform);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00046F10 File Offset: 0x00045510
		private static bool ContainsEncryptedPackageStream(StorageRoot root)
		{
			return new StreamInfo(root, EncryptedPackageEnvelope.PackageStreamName).InternalExists();
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00046F24 File Offset: 0x00045524
		private void EnsurePackageStream()
		{
			if (this._packageStream != null)
			{
				return;
			}
			StreamInfo streamInfo = new StreamInfo(this._root, EncryptedPackageEnvelope.PackageStreamName);
			if (streamInfo.InternalExists())
			{
				this._packageStream = streamInfo.GetStream(FileMode.Open, this.FileOpenAccess);
				return;
			}
			throw new FileFormatException(SR.Get("PackageNotFound"));
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00046F78 File Offset: 0x00045578
		protected virtual void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					try
					{
						if (this._package != null)
						{
							this._package.Close();
						}
					}
					finally
					{
						this._package = null;
						try
						{
							if (this._packageStream != null)
							{
								this._packageStream.Close();
							}
						}
						finally
						{
							this._packageStream = null;
							try
							{
								if (this._packageProperties != null)
								{
									this._packageProperties.Dispose();
								}
							}
							finally
							{
								this._packageProperties = null;
								try
								{
									if (this._root != null)
									{
										this._root.Close();
									}
								}
								finally
								{
									this._root = null;
								}
							}
						}
					}
				}
			}
			finally
			{
				this._disposed = true;
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00047048 File Offset: 0x00045648
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("EncryptedPackageEnvelopeDisposed"));
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00047064 File Offset: 0x00045664
		private void EmbedPackage(Stream packageStream)
		{
			StreamInfo streamInfo = new StreamInfo(this._root, EncryptedPackageEnvelope.PackageStreamName);
			this._packageStream = streamInfo.Create(FileMode.Create, this._root.OpenAccess, this._dataSpaceName);
			if (packageStream != null)
			{
				PackagingUtilities.CopyStream(packageStream, this._packageStream, long.MaxValue, 4096);
				this._package = Package.Open(this._packageStream, FileMode.Open, this.FileOpenAccess);
				return;
			}
			this._package = Package.Open(this._packageStream, FileMode.Create, FileAccess.ReadWrite);
			this._package.Flush();
			this._packageStream.Flush();
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00047100 File Offset: 0x00045700
		private void ThrowIfRMEncryptionInfoInvalid(PublishLicense publishLicense, CryptoProvider cryptoProvider)
		{
			if (publishLicense == null)
			{
				throw new ArgumentNullException("publishLicense");
			}
			if (cryptoProvider == null)
			{
				throw new ArgumentNullException("cryptoProvider");
			}
		}

		// Token: 0x040010EB RID: 4331
		private bool _disposed;

		// Token: 0x040010EC RID: 4332
		private bool _handedOutPackage;

		// Token: 0x040010ED RID: 4333
		private bool _handedOutPackageStream;

		// Token: 0x040010EE RID: 4334
		private StorageRoot _root;

		// Token: 0x040010EF RID: 4335
		private Package _package;

		// Token: 0x040010F0 RID: 4336
		private string _dataSpaceName;

		// Token: 0x040010F1 RID: 4337
		private Stream _packageStream;

		// Token: 0x040010F2 RID: 4338
		private StorageBasedPackageProperties _packageProperties;

		// Token: 0x040010F3 RID: 4339
		private RightsManagementInformation _rmi;

		// Token: 0x040010F4 RID: 4340
		private const string _encryptionTransformName = "EncryptionTransform";

		// Token: 0x040010F5 RID: 4341
		private const string _packageStreamName = "EncryptedPackage";

		// Token: 0x040010F6 RID: 4342
		private const string _dataspaceLabelRMEncryptionNoCompression = "RMEncryptionNoCompression";

		// Token: 0x040010F7 RID: 4343
		private const int STG_E_FILEALREADYEXISTS = -2147286960;

		// Token: 0x040010F8 RID: 4344
		private const FileMode _defaultFileModeForCreate = FileMode.Create;

		// Token: 0x040010F9 RID: 4345
		private const FileAccess _defaultFileAccess = FileAccess.ReadWrite;

		// Token: 0x040010FA RID: 4346
		private const FileShare _defaultFileShare = FileShare.None;

		// Token: 0x040010FB RID: 4347
		private const FileMode _defaultFileModeForOpen = FileMode.Open;
	}
}
