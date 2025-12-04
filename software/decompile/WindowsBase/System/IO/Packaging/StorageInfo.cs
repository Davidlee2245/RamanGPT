using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000115 RID: 277
	public class StorageInfo
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x00044C24 File Offset: 0x00043224
		internal StorageInfo(IStorage safeIStorage)
		{
			this.core = new StorageInfoCore(null, safeIStorage);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00044C39 File Offset: 0x00043239
		private void BuildStorageInfoRelativeToStorage(StorageInfo parent, string fileName)
		{
			this.parentStorage = parent;
			this.core = parent.CoreForChildStorage(fileName);
			this.rootStorage = parent.Root;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00044C5B File Offset: 0x0004325B
		internal StorageInfo(StorageInfo parent, string fileName)
		{
			ContainerUtilities.CheckAgainstNull(parent, "parent");
			ContainerUtilities.CheckAgainstNull(fileName, "fileName");
			this.BuildStorageInfoRelativeToStorage(parent, fileName);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00044C84 File Offset: 0x00043284
		private StorageInfoCore CoreForChildStorage(string storageNname)
		{
			this.CheckDisposedStatus();
			object obj = this.core.elementInfoCores[storageNname];
			if (obj != null && !(obj is StorageInfoCore))
			{
				throw new InvalidOperationException(SR.Get("NameAlreadyInUse", new object[]
				{
					storageNname
				}));
			}
			if (obj == null)
			{
				obj = new StorageInfoCore(storageNname);
				this.core.elementInfoCores[storageNname] = obj;
			}
			return obj as StorageInfoCore;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00044CF0 File Offset: 0x000432F0
		internal StreamInfoCore CoreForChildStream(string streamName)
		{
			this.CheckDisposedStatus();
			object obj = this.core.elementInfoCores[streamName];
			if (obj != null && !(obj is StreamInfoCore))
			{
				throw new InvalidOperationException(SR.Get("NameAlreadyInUse", new object[]
				{
					streamName
				}));
			}
			if (obj == null)
			{
				DataSpaceManager dataSpaceManager = this.Root.GetDataSpaceManager();
				if (dataSpaceManager != null)
				{
					obj = new StreamInfoCore(streamName, dataSpaceManager.DataSpaceOf(new CompoundFileStreamReference(this.FullNameInternal, streamName)));
				}
				else
				{
					obj = new StreamInfoCore(streamName, null, null);
				}
				this.core.elementInfoCores[streamName] = obj;
			}
			return obj as StreamInfoCore;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00044D88 File Offset: 0x00043388
		public string Name
		{
			get
			{
				this.CheckDisposedStatus();
				return this.core.storageName;
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00044D9C File Offset: 0x0004339C
		public StreamInfo CreateStream(string name, CompressionOption compressionOption, EncryptionOption encryptionOption)
		{
			this.CheckDisposedStatus();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(name, EncryptedPackageEnvelope.PackageStreamName))
			{
				throw new ArgumentException(SR.Get("StreamNameNotValid", new object[]
				{
					name
				}));
			}
			StreamInfo streamInfo = new StreamInfo(this, name, compressionOption, encryptionOption);
			if (streamInfo.InternalExists())
			{
				throw new IOException(SR.Get("StreamAlreadyExist"));
			}
			DataSpaceManager dataSpaceManager = this.Root.GetDataSpaceManager();
			string text = null;
			if (dataSpaceManager != null)
			{
				if (compressionOption != CompressionOption.NotCompressed && !dataSpaceManager.TransformLabelIsDefined(StorageInfo.sc_compressionTransformName))
				{
					dataSpaceManager.DefineTransform(CompressionTransform.ClassTransformIdentifier, StorageInfo.sc_compressionTransformName);
				}
				if (encryptionOption == EncryptionOption.RightsManagement && !dataSpaceManager.TransformLabelIsDefined(EncryptedPackageEnvelope.EncryptionTransformName))
				{
					throw new SystemException(SR.Get("RightsManagementEncryptionTransformNotFound"));
				}
				if (compressionOption != CompressionOption.NotCompressed && encryptionOption == EncryptionOption.RightsManagement)
				{
					text = StorageInfo.sc_dataspaceLabelRMEncryptionNormalCompression;
					if (!dataSpaceManager.DataSpaceIsDefined(text))
					{
						dataSpaceManager.DefineDataSpace(new string[]
						{
							EncryptedPackageEnvelope.EncryptionTransformName,
							StorageInfo.sc_compressionTransformName
						}, text);
					}
				}
				else if (compressionOption != CompressionOption.NotCompressed && encryptionOption == EncryptionOption.None)
				{
					text = StorageInfo.sc_dataspaceLabelNoEncryptionNormalCompression;
					if (!dataSpaceManager.DataSpaceIsDefined(text))
					{
						dataSpaceManager.DefineDataSpace(new string[]
						{
							StorageInfo.sc_compressionTransformName
						}, text);
					}
				}
				else if (encryptionOption == EncryptionOption.RightsManagement)
				{
					text = EncryptedPackageEnvelope.DataspaceLabelRMEncryptionNoCompression;
					if (!dataSpaceManager.DataSpaceIsDefined(text))
					{
						dataSpaceManager.DefineDataSpace(new string[]
						{
							EncryptedPackageEnvelope.EncryptionTransformName
						}, text);
					}
				}
			}
			if (text == null)
			{
				streamInfo.Create();
			}
			else
			{
				streamInfo.Create(text);
			}
			return streamInfo;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00044F10 File Offset: 0x00043510
		public StreamInfo CreateStream(string name)
		{
			return this.CreateStream(name, CompressionOption.NotCompressed, EncryptionOption.None);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00044F1C File Offset: 0x0004351C
		public StreamInfo GetStreamInfo(string name)
		{
			this.CheckDisposedStatus();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			StreamInfo streamInfo = new StreamInfo(this, name);
			if (streamInfo.InternalExists())
			{
				return streamInfo;
			}
			throw new IOException(SR.Get("StreamNotExist"));
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00044F5E File Offset: 0x0004355E
		public bool StreamExists(string name)
		{
			this.CheckDisposedStatus();
			return new StreamInfo(this, name).InternalExists();
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00044F74 File Offset: 0x00043574
		public void DeleteStream(string name)
		{
			this.CheckDisposedStatus();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			StreamInfo streamInfo = new StreamInfo(this, name);
			if (streamInfo.InternalExists())
			{
				streamInfo.Delete();
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00044FAB File Offset: 0x000435AB
		public StorageInfo CreateSubStorage(string name)
		{
			this.CheckDisposedStatus();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.CreateStorage(name);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00044FC8 File Offset: 0x000435C8
		public StorageInfo GetSubStorageInfo(string name)
		{
			StorageInfo storageInfo = new StorageInfo(this, name);
			if (storageInfo.InternalExists(name))
			{
				return storageInfo;
			}
			throw new IOException(SR.Get("StorageNotExist"));
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00044FF7 File Offset: 0x000435F7
		public bool SubStorageExists(string name)
		{
			return new StorageInfo(this, name).InternalExists(name);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00045006 File Offset: 0x00043606
		public void DeleteSubStorage(string name)
		{
			this.CheckDisposedStatus();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (new StorageInfo(this, name).InternalExists(name))
			{
				this.InvalidateEnumerators();
				this.DestroyElement(name);
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00045038 File Offset: 0x00043638
		public StreamInfo[] GetStreams()
		{
			this.CheckDisposedStatus();
			this.VerifyExists();
			this.EnsureArrayForEnumeration(StorageInfo.EnumeratorTypes.OnlyStreams);
			ArrayList arrayList = (ArrayList)this.core.validEnumerators[StorageInfo.EnumeratorTypes.OnlyStreams];
			Invariant.Assert(arrayList != null);
			return (StreamInfo[])arrayList.ToArray(typeof(StreamInfo));
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00045090 File Offset: 0x00043690
		public StorageInfo[] GetSubStorages()
		{
			this.CheckDisposedStatus();
			this.VerifyExists();
			this.EnsureArrayForEnumeration(StorageInfo.EnumeratorTypes.OnlyStorages);
			ArrayList arrayList = (ArrayList)this.core.validEnumerators[StorageInfo.EnumeratorTypes.OnlyStorages];
			Invariant.Assert(arrayList != null);
			return (StorageInfo[])arrayList.ToArray(typeof(StorageInfo));
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000450E8 File Offset: 0x000436E8
		internal string FullNameInternal
		{
			get
			{
				this.CheckDisposedStatus();
				return ContainerUtilities.ConvertStringArrayPathToBackSlashPath(this.BuildFullNameInternalFromParentNameInternal());
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x000450FB File Offset: 0x000436FB
		internal StorageRoot Root
		{
			get
			{
				this.CheckDisposedStatus();
				if (this.rootStorage == null)
				{
					return (StorageRoot)this;
				}
				return this.rootStorage;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00045118 File Offset: 0x00043718
		internal bool Exists
		{
			get
			{
				this.CheckDisposedStatus();
				return this.InternalExists();
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00045128 File Offset: 0x00043728
		internal void Create()
		{
			this.CheckDisposedStatus();
			if (this.parentStorage != null)
			{
				if (!this.parentStorage.Exists)
				{
					this.parentStorage.Create();
				}
				if (!this.InternalExists())
				{
					this.parentStorage.CreateStorage(this.core.storageName);
				}
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0004517C File Offset: 0x0004377C
		private StorageInfo CreateStorage(string name)
		{
			StorageInfo storageInfo = new StorageInfo(this, name);
			if (storageInfo.InternalExists(name))
			{
				throw new IOException(SR.Get("StorageAlreadyExist"));
			}
			StorageInfoCore storageInfoCore = this.core.elementInfoCores[name] as StorageInfoCore;
			Invariant.Assert(storageInfoCore != null);
			int num = this.core.safeIStorage.CreateStorage(name, (this.GetStat().grfMode & 3) | 16, 0, 0, out storageInfoCore.safeIStorage);
			if (num == 0)
			{
				this.InvalidateEnumerators();
				return storageInfo;
			}
			if (num == -2147287035)
			{
				throw new UnauthorizedAccessException(SR.Get("CanNotCreateAccessDenied"), new COMException(SR.Get("NamedAPIFailure", new object[]
				{
					"IStorage.CreateStorage"
				}), num));
			}
			throw new IOException(SR.Get("UnableToCreateStorage"), new COMException(SR.Get("NamedAPIFailure", new object[]
			{
				"IStorage.CreateStorage"
			}), num));
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00045268 File Offset: 0x00043868
		internal bool Delete(bool recursive, string name)
		{
			bool result = false;
			this.CheckDisposedStatus();
			if (this.parentStorage == null)
			{
				throw new InvalidOperationException(SR.Get("CanNotDeleteRoot"));
			}
			if (this.InternalExists(name))
			{
				if (!recursive && !this.StorageIsEmpty())
				{
					throw new IOException(SR.Get("CanNotDeleteNonEmptyStorage"));
				}
				this.InvalidateEnumerators();
				this.parentStorage.DestroyElement(name);
				result = true;
			}
			return result;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000452D0 File Offset: 0x000438D0
		internal void RemoveSubStorageEntryFromDataSpaceMap(StorageInfo storageInfo)
		{
			foreach (StorageInfo storageInfo2 in storageInfo.GetSubStorages())
			{
				this.RemoveSubStorageEntryFromDataSpaceMap(storageInfo2);
			}
			StreamInfo[] streams = storageInfo.GetStreams();
			DataSpaceManager dataSpaceManager = this.Root.GetDataSpaceManager();
			foreach (StreamInfo streamInfo in streams)
			{
				dataSpaceManager.RemoveContainerFromDataSpaceMap(new CompoundFileStreamReference(storageInfo.FullNameInternal, streamInfo.Name));
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00045340 File Offset: 0x00043940
		internal void DestroyElement(string elementNameInternal)
		{
			object obj = this.core.elementInfoCores[elementNameInternal];
			if (FileAccess.Read == this.Root.OpenAccess)
			{
				throw new UnauthorizedAccessException(SR.Get("CanNotDeleteInReadOnly"));
			}
			DataSpaceManager dataSpaceManager = this.Root.GetDataSpaceManager();
			if (dataSpaceManager != null)
			{
				if (obj is StorageInfoCore)
				{
					string storageName = ((StorageInfoCore)obj).storageName;
					StorageInfo storageInfo = new StorageInfo(this, storageName);
					this.RemoveSubStorageEntryFromDataSpaceMap(storageInfo);
				}
				else if (obj is StreamInfoCore)
				{
					dataSpaceManager.RemoveContainerFromDataSpaceMap(new CompoundFileStreamReference(this.FullNameInternal, elementNameInternal));
				}
			}
			try
			{
				this.core.safeIStorage.DestroyElement(elementNameInternal);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147287035)
				{
					throw new UnauthorizedAccessException(SR.Get("CanNotDeleteAccessDenied"), ex);
				}
				throw new IOException(SR.Get("CanNotDelete"), ex);
			}
			this.InvalidateEnumerators();
			if (obj is StorageInfoCore)
			{
				StorageInfoCore storageInfoCore = (StorageInfoCore)obj;
				storageInfoCore.storageName = null;
				if (storageInfoCore.safeIStorage != null)
				{
					((IDisposable)storageInfoCore.safeIStorage).Dispose();
					storageInfoCore.safeIStorage = null;
				}
			}
			else if (obj is StreamInfoCore)
			{
				StreamInfoCore streamInfoCore = (StreamInfoCore)obj;
				streamInfoCore.streamName = null;
				try
				{
					if (streamInfoCore.exposedStream != null)
					{
						((Stream)streamInfoCore.exposedStream).Close();
					}
				}
				catch (Exception ex2)
				{
					if (CriticalExceptions.IsCriticalException(ex2))
					{
						throw;
					}
				}
				streamInfoCore.exposedStream = null;
				if (streamInfoCore.safeIStream != null)
				{
					((IDisposable)streamInfoCore.safeIStream).Dispose();
					streamInfoCore.safeIStream = null;
				}
			}
			this.core.elementInfoCores.Remove(elementNameInternal);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000454F0 File Offset: 0x00043AF0
		internal bool FindStatStgOfName(string streamName, out STATSTG statStg)
		{
			bool flag = false;
			IEnumSTATSTG enumSTATSTG = null;
			this.core.safeIStorage.EnumElements(0, IntPtr.Zero, 0, out enumSTATSTG);
			enumSTATSTG.Reset();
			uint num;
			enumSTATSTG.Next(1U, out statStg, out num);
			while (0U < num && !flag)
			{
				if (((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(streamName, statStg.pwcsName))
				{
					flag = true;
				}
				else
				{
					enumSTATSTG.Next(1U, out statStg, out num);
				}
			}
			((IDisposable)enumSTATSTG).Dispose();
			enumSTATSTG = null;
			return flag;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00045564 File Offset: 0x00043B64
		internal bool StorageIsEmpty()
		{
			IEnumSTATSTG enumSTATSTG = null;
			this.core.safeIStorage.EnumElements(0, IntPtr.Zero, 0, out enumSTATSTG);
			enumSTATSTG.Reset();
			STATSTG statstg;
			uint num;
			enumSTATSTG.Next(1U, out statstg, out num);
			((IDisposable)enumSTATSTG).Dispose();
			enumSTATSTG = null;
			return num == 0U;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000455AE File Offset: 0x00043BAE
		internal void InvalidateEnumerators()
		{
			StorageInfo.InvalidateEnumerators(this.core);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x000455BC File Offset: 0x00043BBC
		private static void InvalidateEnumerators(StorageInfoCore invalidateCore)
		{
			foreach (object obj in invalidateCore.validEnumerators.Values)
			{
				((ArrayList)obj).Clear();
			}
			invalidateCore.validEnumerators.Clear();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00045624 File Offset: 0x00043C24
		internal ArrayList BuildFullNameFromParentName()
		{
			if (this.parentStorage == null)
			{
				return new ArrayList();
			}
			ArrayList arrayList = this.parentStorage.BuildFullNameFromParentName();
			arrayList.Add(this.core.storageName);
			return arrayList;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00045651 File Offset: 0x00043C51
		internal ArrayList BuildFullNameInternalFromParentNameInternal()
		{
			if (this.parentStorage == null)
			{
				return new ArrayList();
			}
			ArrayList arrayList = this.parentStorage.BuildFullNameInternalFromParentNameInternal();
			arrayList.Add(this.core.storageName);
			return arrayList;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0004567E File Offset: 0x00043C7E
		internal IStorage SafeIStorage
		{
			get
			{
				this.VerifyExists();
				return this.core.safeIStorage;
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00045691 File Offset: 0x00043C91
		private bool InternalExists()
		{
			return this.InternalExists(this.core.storageName);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000456A4 File Offset: 0x00043CA4
		private bool InternalExists(string name)
		{
			return this.core.safeIStorage != null || this.parentStorage == null || (this.parentStorage.Exists && this.parentStorage.CanOpenStorage(name));
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000456DC File Offset: 0x00043CDC
		private bool CanOpenStorage(string nameInternal)
		{
			bool result = false;
			StorageInfoCore storageInfoCore = this.core.elementInfoCores[nameInternal] as StorageInfoCore;
			int num = this.core.safeIStorage.OpenStorage(nameInternal, null, (this.GetStat().grfMode & 3) | 16, IntPtr.Zero, 0, out storageInfoCore.safeIStorage);
			if (num == 0)
			{
				result = true;
			}
			else if (-2147287038 != num)
			{
				throw new IOException(SR.Get("CanNotOpenStorage"), new COMException(SR.Get("NamedAPIFailure", new object[]
				{
					"IStorage::OpenStorage"
				}), num));
			}
			return result;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00045771 File Offset: 0x00043D71
		private void VerifyExists()
		{
			if (!this.InternalExists())
			{
				throw new DirectoryNotFoundException(SR.Get("CanNotOnNonExistStorage"));
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0004578C File Offset: 0x00043D8C
		private STATSTG GetStat()
		{
			this.VerifyExists();
			STATSTG result;
			this.core.safeIStorage.Stat(out result, 0);
			return result;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000457B3 File Offset: 0x00043DB3
		private DateTime ConvertFILETIMEToDateTime(FILETIME time)
		{
			if (time.dwHighDateTime == 0 && time.dwLowDateTime == 0)
			{
				throw new NotSupportedException(SR.Get("TimeStampNotAvailable"));
			}
			return DateTime.FromFileTime(((long)time.dwHighDateTime << 32) + (long)((ulong)time.dwLowDateTime));
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000457EC File Offset: 0x00043DEC
		internal static void RecursiveStorageInfoCoreRelease(StorageInfoCore startCore)
		{
			if (startCore.safeIStorage == null)
			{
				return;
			}
			try
			{
				foreach (object obj in startCore.elementInfoCores.Values)
				{
					if (obj is StorageInfoCore)
					{
						StorageInfo.RecursiveStorageInfoCoreRelease((StorageInfoCore)obj);
					}
					else if (obj is StreamInfoCore)
					{
						StreamInfoCore streamInfoCore = (StreamInfoCore)obj;
						try
						{
							if (streamInfoCore.exposedStream != null)
							{
								((Stream)streamInfoCore.exposedStream).Close();
							}
							streamInfoCore.exposedStream = null;
						}
						finally
						{
							if (streamInfoCore.safeIStream != null)
							{
								((IDisposable)streamInfoCore.safeIStream).Dispose();
								streamInfoCore.safeIStream = null;
							}
							((StreamInfoCore)obj).streamName = null;
						}
					}
				}
				StorageInfo.InvalidateEnumerators(startCore);
			}
			finally
			{
				if (startCore.safeIStorage != null)
				{
					((IDisposable)startCore.safeIStorage).Dispose();
					startCore.safeIStorage = null;
				}
				startCore.storageName = null;
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00045900 File Offset: 0x00043F00
		internal void CheckDisposedStatus()
		{
			if (this.StorageDisposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StorageInfoDisposed"));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0004591C File Offset: 0x00043F1C
		internal bool StorageDisposed
		{
			get
			{
				if (this.parentStorage != null)
				{
					return this.core.storageName == null || this.parentStorage.StorageDisposed;
				}
				if (this is StorageRoot)
				{
					return ((StorageRoot)this).RootDisposed;
				}
				return this.rootStorage.RootDisposed;
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0004596C File Offset: 0x00043F6C
		private void EnsureArrayForEnumeration(StorageInfo.EnumeratorTypes desiredArrayType)
		{
			if (this.core.validEnumerators[desiredArrayType] == null)
			{
				ArrayList arrayList = new ArrayList();
				IEnumSTATSTG enumSTATSTG = null;
				this.core.safeIStorage.EnumElements(0, IntPtr.Zero, 0, out enumSTATSTG);
				enumSTATSTG.Reset();
				STATSTG statstg;
				uint num;
				enumSTATSTG.Next(1U, out statstg, out num);
				while (0U < num)
				{
					string pwcsName = statstg.pwcsName;
					if (!ContainerUtilities.IsReservedName(pwcsName))
					{
						if (1 == statstg.type)
						{
							if (desiredArrayType == StorageInfo.EnumeratorTypes.Everything || desiredArrayType == StorageInfo.EnumeratorTypes.OnlyStorages)
							{
								arrayList.Add(new StorageInfo(this, pwcsName));
							}
						}
						else
						{
							if (2 != statstg.type)
							{
								throw new NotSupportedException(SR.Get("UnsupportedTypeEncounteredWhenBuildingStgEnum"));
							}
							if (desiredArrayType == StorageInfo.EnumeratorTypes.Everything || desiredArrayType == StorageInfo.EnumeratorTypes.OnlyStreams)
							{
								arrayList.Add(new StreamInfo(this, pwcsName));
							}
						}
					}
					enumSTATSTG.Next(1U, out statstg, out num);
				}
				this.core.validEnumerators[desiredArrayType] = arrayList;
				((IDisposable)enumSTATSTG).Dispose();
				enumSTATSTG = null;
			}
		}

		// Token: 0x040010CE RID: 4302
		private StorageInfo parentStorage;

		// Token: 0x040010CF RID: 4303
		private StorageRoot rootStorage;

		// Token: 0x040010D0 RID: 4304
		internal StorageInfoCore core;

		// Token: 0x040010D1 RID: 4305
		private static readonly string sc_compressionTransformName = "CompressionTransform";

		// Token: 0x040010D2 RID: 4306
		private static readonly string sc_dataspaceLabelNoEncryptionNormalCompression = "NoEncryptionNormalCompression";

		// Token: 0x040010D3 RID: 4307
		private static readonly string sc_dataspaceLabelRMEncryptionNormalCompression = "RMEncryptionNormalCompression";

		// Token: 0x0200030A RID: 778
		private enum EnumeratorTypes
		{
			// Token: 0x040019F6 RID: 6646
			Everything,
			// Token: 0x040019F7 RID: 6647
			OnlyStorages,
			// Token: 0x040019F8 RID: 6648
			OnlyStreams
		}
	}
}
