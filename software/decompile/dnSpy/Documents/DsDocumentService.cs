using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using dnlib.DotNet;
using dnlib.PE;
using dnSpy.Contracts.DnSpy.Metadata;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x02000503 RID: 1283
	[Export(typeof(IDsDocumentService))]
	internal sealed class DsDocumentService : IDsDocumentService
	{
		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x000AC1F8 File Offset: 0x000AA3F8
		public IAssemblyResolver AssemblyResolver
		{
			get
			{
				return this.assemblyResolver;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x000AC200 File Offset: 0x000AA400
		private bool AssemblyLoadEnabled
		{
			get
			{
				return this.counter_DisableAssemblyLoad == 0;
			}
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x000AC20B File Offset: 0x000AA40B
		public IDisposable DisableAssemblyLoad()
		{
			return new DsDocumentService.DisableAssemblyLoadHelper(this);
		}

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x06002983 RID: 10627 RVA: 0x000AC214 File Offset: 0x000AA414
		// (remove) Token: 0x06002984 RID: 10628 RVA: 0x000AC24C File Offset: 0x000AA44C
		public event EventHandler<NotifyDocumentCollectionChangedEventArgs> CollectionChanged;

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002985 RID: 10629 RVA: 0x000AC281 File Offset: 0x000AA481
		public IDsDocumentServiceSettings Settings { get; }

		// Token: 0x06002986 RID: 10630 RVA: 0x000AC28C File Offset: 0x000AA48C
		[ImportingConstructor]
		public DsDocumentService(IDsDocumentServiceSettings documentServiceSettings, [ImportMany] IDsDocumentProvider[] documentProviders, [ImportMany] Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] runtimeAsmResolvers)
		{
			this.rwLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
			this.documents = new List<DsDocumentService.DocumentInfo>();
			this.tempCacheLock = new object();
			this.tempCache = new HashSet<IDsDocument>();
			this.assemblyResolver = new AssemblyResolver(this, (from a in runtimeAsmResolvers
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>>());
			this.documentProviders = (from a in documentProviders
			orderby a.Order
			select a).ToArray<IDsDocumentProvider>();
			this.Settings = documentServiceSettings;
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000AC33C File Offset: 0x000AA53C
		private void CallCollectionChanged(NotifyDocumentCollectionChangedEventArgs eventArgs, bool delayLoad = true)
		{
			if (delayLoad && this.dispatcher != null)
			{
				this.dispatcher(delegate
				{
					this.CallCollectionChanged2(eventArgs);
				});
				return;
			}
			this.CallCollectionChanged2(eventArgs);
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000AC38C File Offset: 0x000AA58C
		private void CallCollectionChanged2(NotifyDocumentCollectionChangedEventArgs eventArgs)
		{
			if (eventArgs.Type == NotifyDocumentCollectionType.Clear)
			{
				this.assemblyResolver.OnAssembliesCleared();
			}
			EventHandler<NotifyDocumentCollectionChangedEventArgs> collectionChanged = this.CollectionChanged;
			if (collectionChanged == null)
			{
				return;
			}
			collectionChanged(this, eventArgs);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000AC3B4 File Offset: 0x000AA5B4
		public IDsDocument[] GetDocuments()
		{
			this.rwLock.EnterReadLock();
			IDsDocument[] result;
			try
			{
				result = (from a in this.documents
				select a.Document).ToArray<IDsDocument>();
			}
			finally
			{
				this.rwLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000AC41C File Offset: 0x000AA61C
		public void Clear()
		{
			this.rwLock.EnterWriteLock();
			IDsDocument[] oldDocuments;
			try
			{
				oldDocuments = (from a in this.documents
				select a.Document).ToArray<IDsDocument>();
				this.documents.Clear();
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
			if (oldDocuments.Length != 0)
			{
				this.CallCollectionChanged(NotifyDocumentCollectionChangedEventArgs.CreateClear(oldDocuments, null), true);
			}
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000AC4A0 File Offset: 0x000AA6A0
		private static AssemblyNameComparerFlags ToAssemblyNameComparerFlags(FindAssemblyOptions options)
		{
			AssemblyNameComparerFlags flags = (AssemblyNameComparerFlags)0;
			if ((options & FindAssemblyOptions.Name) != FindAssemblyOptions.None)
			{
				flags |= AssemblyNameComparerFlags.Name;
			}
			if ((options & FindAssemblyOptions.Version) != FindAssemblyOptions.None)
			{
				flags |= AssemblyNameComparerFlags.Version;
			}
			if ((options & FindAssemblyOptions.PublicKeyToken) != FindAssemblyOptions.None)
			{
				flags |= AssemblyNameComparerFlags.PublicKeyToken;
			}
			if ((options & FindAssemblyOptions.Culture) != FindAssemblyOptions.None)
			{
				flags |= AssemblyNameComparerFlags.Culture;
			}
			if ((options & FindAssemblyOptions.ContentType) != FindAssemblyOptions.None)
			{
				flags |= AssemblyNameComparerFlags.ContentType;
			}
			return flags;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000AC4DF File Offset: 0x000AA6DF
		public IDsDocument FindAssembly(IAssembly assembly)
		{
			return this.FindAssembly(assembly, (FindAssemblyOptions)29);
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000AC4EC File Offset: 0x000AA6EC
		public IDsDocument FindAssembly(IAssembly assembly, FindAssemblyOptions options)
		{
			AssemblyNameComparerFlags flags = DsDocumentService.ToAssemblyNameComparerFlags(options);
			AssemblyNameComparer comparer = new AssemblyNameComparer(flags);
			this.rwLock.EnterReadLock();
			try
			{
				foreach (DsDocumentService.DocumentInfo info in this.documents)
				{
					if (comparer.Equals(info.Document.AssemblyDef, assembly))
					{
						return info.Document;
					}
				}
				foreach (DsDocumentService.DocumentInfo info2 in this.documents)
				{
					if (info2.IsAlternativeAssemblyName(assembly))
					{
						return info2.Document;
					}
				}
			}
			finally
			{
				this.rwLock.ExitReadLock();
			}
			object obj = this.tempCacheLock;
			lock (obj)
			{
				foreach (IDsDocument document in this.tempCache)
				{
					if (comparer.Equals(document.AssemblyDef, assembly))
					{
						return document;
					}
				}
			}
			return null;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000AC664 File Offset: 0x000AA864
		public IDsDocument Resolve(IAssembly asm, ModuleDef sourceModule)
		{
			IDsDocument document = this.FindAssembly(asm);
			if (document != null)
			{
				return document;
			}
			if (this.AssemblyResolver.Resolve(asm, sourceModule) != null)
			{
				return this.FindAssembly(asm);
			}
			return null;
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000AC696 File Offset: 0x000AA896
		public IDsDocument Find(IDsDocumentNameKey key)
		{
			return this.Find(key, false);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000AC6A0 File Offset: 0x000AA8A0
		internal IDsDocument Find(IDsDocumentNameKey key, bool checkTempCache)
		{
			this.rwLock.EnterReadLock();
			IDsDocument doc;
			try
			{
				doc = this.Find_NoLock(key).Document;
			}
			finally
			{
				this.rwLock.ExitReadLock();
			}
			if (doc != null)
			{
				return doc;
			}
			if (checkTempCache)
			{
				object obj = this.tempCacheLock;
				lock (obj)
				{
					foreach (IDsDocument document in this.tempCache)
					{
						if (key.Equals(document.Key))
						{
							return document;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000AC768 File Offset: 0x000AA968
		private DsDocumentService.DocumentInfo Find_NoLock(IDsDocumentNameKey key)
		{
			if (key == null)
			{
				return default(DsDocumentService.DocumentInfo);
			}
			foreach (DsDocumentService.DocumentInfo info in this.documents)
			{
				if (key.Equals(info.Document.Key))
				{
					return info;
				}
			}
			return default(DsDocumentService.DocumentInfo);
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000AC7E4 File Offset: 0x000AA9E4
		public IDsDocument GetOrAdd(IDsDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.rwLock.EnterUpgradeableReadLock();
			IDsDocument result;
			try
			{
				IDsDocument existing = this.Find_NoLock(document.Key).Document;
				if (existing != null)
				{
					result = existing;
				}
				else
				{
					this.rwLock.EnterWriteLock();
					try
					{
						this.documents.Add(new DsDocumentService.DocumentInfo(document));
						result = document;
					}
					finally
					{
						this.rwLock.ExitWriteLock();
					}
				}
			}
			finally
			{
				this.rwLock.ExitUpgradeableReadLock();
			}
			if (result == document)
			{
				this.NotifyDocumentAdded(result, null, true);
			}
			return result;
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000AC888 File Offset: 0x000AAA88
		private void NotifyDocumentAdded(IDsDocument document, object data, bool delayLoad = true)
		{
			IDsDocument2 dsDocument = document as IDsDocument2;
			if (dsDocument != null)
			{
				dsDocument.OnAdded();
			}
			this.CallCollectionChanged(NotifyDocumentCollectionChangedEventArgs.CreateAdd(document, data), delayLoad);
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000AC8AC File Offset: 0x000AAAAC
		public IDsDocument ForceAdd(IDsDocument document, bool delayLoad, object data)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.rwLock.EnterWriteLock();
			try
			{
				this.documents.Add(new DsDocumentService.DocumentInfo(document));
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
			this.NotifyDocumentAdded(document, data, delayLoad);
			return document;
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000AC90C File Offset: 0x000AAB0C
		internal IDsDocument GetOrAddCanDispose(IDsDocument document, IAssembly origAssemblyRef, bool isAutoLoaded)
		{
			document.IsAutoLoaded = isAutoLoaded;
			this.rwLock.EnterReadLock();
			DsDocumentService.DocumentInfo info;
			IDsDocument result;
			try
			{
				info = this.Find_NoLock(document.Key);
				result = info.Document;
			}
			finally
			{
				this.rwLock.ExitReadLock();
			}
			if (result == null)
			{
				if (!this.AssemblyLoadEnabled)
				{
					return this.AddTempCachedDocument(document);
				}
				result = this.GetOrAdd(document);
			}
			if (info.Document != null && origAssemblyRef != null)
			{
				AssemblyDef asm = document.AssemblyDef;
				if (asm != null && !AssemblyNameComparer.CompareAll.Equals(origAssemblyRef, asm))
				{
					this.rwLock.EnterWriteLock();
					try
					{
						info.AddAlternativeAssemblyName(origAssemblyRef);
					}
					finally
					{
						this.rwLock.ExitWriteLock();
					}
				}
			}
			if (result != document)
			{
				DsDocumentService.Dispose(document);
			}
			return result;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000AC9D4 File Offset: 0x000AABD4
		private IDsDocument AddTempCachedDocument(IDsDocument document)
		{
			object obj = this.tempCacheLock;
			bool addIt;
			lock (obj)
			{
				addIt = (!this.AssemblyLoadEnabled && !this.tempCache.Contains(document));
			}
			if (addIt)
			{
				DsDocumentService.DisableMMapdIO(document);
				obj = this.tempCacheLock;
				lock (obj)
				{
					if (!this.AssemblyLoadEnabled)
					{
						this.tempCache.Add(document);
					}
				}
			}
			return document;
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000ACA74 File Offset: 0x000AAC74
		private void ClearTempCache()
		{
			object obj = this.tempCacheLock;
			lock (obj)
			{
				if (this.tempCache.Count > 0)
				{
					this.tempCache = new HashSet<IDsDocument>();
				}
			}
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000ACAC8 File Offset: 0x000AACC8
		private static IDsDocument DisableMMapdIO(IDsDocument document)
		{
			MemoryMappedIOHelper.DisableMemoryMappedIO(document);
			return document;
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000ACAD1 File Offset: 0x000AACD1
		public IDsDocument TryGetOrCreate(DsDocumentInfo info, bool isAutoLoaded)
		{
			return this.TryGetOrCreateInternal(info, isAutoLoaded, false);
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000ACADC File Offset: 0x000AACDC
		internal IDsDocument TryGetOrCreateInternal(DsDocumentInfo info, bool isAutoLoaded, bool isResolve)
		{
			IDsDocumentNameKey key = this.TryCreateKey(info);
			if (key == null)
			{
				return null;
			}
			IDsDocument existing = this.Find(key);
			if (existing != null)
			{
				return existing;
			}
			IDsDocument newDocument = this.TryCreateDocument(info);
			if (newDocument == null)
			{
				return null;
			}
			newDocument.IsAutoLoaded = isAutoLoaded;
			if (isResolve && !this.AssemblyLoadEnabled)
			{
				return this.AddTempCachedDocument(newDocument);
			}
			IDsDocument orAdd = this.GetOrAdd(newDocument);
			if (orAdd != newDocument)
			{
				DsDocumentService.Dispose(newDocument);
			}
			return orAdd;
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000ACB3B File Offset: 0x000AAD3B
		private static void Dispose(IDsDocument document)
		{
			IDisposable disposable = document as IDisposable;
			if (disposable == null)
			{
				return;
			}
			disposable.Dispose();
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x000ACB50 File Offset: 0x000AAD50
		private IDsDocumentNameKey TryCreateKey(DsDocumentInfo info)
		{
			foreach (IDsDocumentProvider provider in this.documentProviders)
			{
				try
				{
					IDsDocumentNameKey key = provider.CreateKey(this, info);
					if (key != null)
					{
						return key;
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000ACBA0 File Offset: 0x000AADA0
		internal IDsDocument TryCreateDocument(DsDocumentInfo info)
		{
			foreach (IDsDocumentProvider provider in this.documentProviders)
			{
				try
				{
					IDsDocument document = provider.Create(this, info);
					if (document != null)
					{
						return document;
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000ACBF0 File Offset: 0x000AADF0
		public IDsDocument TryCreateOnly(DsDocumentInfo info)
		{
			return this.TryCreateDocument(info);
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000ACBF9 File Offset: 0x000AADF9
		public IDsDocument CreateDocument(DsDocumentInfo documentInfo, string filename, bool isModule)
		{
			return this.CreateDocumentCore(documentInfo, null, filename, true, isModule);
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000ACC06 File Offset: 0x000AAE06
		public IDsDocument CreateDocument(DsDocumentInfo documentInfo, byte[] fileData, string filename, bool isFileLayout, bool isModule)
		{
			return this.CreateDocumentCore(documentInfo, fileData, filename ?? string.Empty, isFileLayout, isModule);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000ACC20 File Offset: 0x000AAE20
		private IDsDocument CreateDocumentCore(DsDocumentInfo documentInfo, byte[] fileData, string filename, bool isFileLayout, bool isModule)
		{
			try
			{
				IPEImage peImage;
				if (fileData != null)
				{
					peImage = new PEImage(fileData, filename, isFileLayout ? ImageLayout.File : ImageLayout.Memory, true);
				}
				else
				{
					if (!File.Exists(filename))
					{
						return new DsUnknownDocument(filename);
					}
					if (this.Settings.UseMemoryMappedIO)
					{
						peImage = new PEImage(filename);
					}
					else
					{
						peImage = new PEImage(File.ReadAllBytes(filename), filename);
					}
				}
				if (peImage.ImageNTHeaders.OptionalHeader.DataDirectories[14].VirtualAddress > (RVA)0U)
				{
					try
					{
						ModuleCreationOptions options = new ModuleCreationOptions(DsDotNetDocumentBase.CreateModuleContext(this.assemblyResolver));
						options.TryToLoadPdbFromDisk = false;
						if (isModule)
						{
							return DsDotNetDocument.CreateModule(documentInfo, ModuleDefMD.Load(peImage, options), true);
						}
						return DsDotNetDocument.CreateAssembly(documentInfo, ModuleDefMD.Load(peImage, options), true);
					}
					catch
					{
					}
				}
				return new DsPEDocument(peImage);
			}
			catch
			{
			}
			return new DsUnknownDocument(filename);
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000ACD08 File Offset: 0x000AAF08
		public void Remove(IDsDocumentNameKey key)
		{
			if (key == null)
			{
				return;
			}
			this.rwLock.EnterWriteLock();
			IDsDocument removedDocument;
			try
			{
				removedDocument = this.Remove_NoLock(key);
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
			if (removedDocument != null)
			{
				this.CallCollectionChanged(NotifyDocumentCollectionChangedEventArgs.CreateRemove(removedDocument, null), true);
			}
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000ACD5C File Offset: 0x000AAF5C
		private IDsDocument Remove_NoLock(IDsDocumentNameKey key)
		{
			if (key == null)
			{
				return null;
			}
			for (int i = 0; i < this.documents.Count; i++)
			{
				DsDocumentService.DocumentInfo info = this.documents[i];
				if (key.Equals(info.Document.Key))
				{
					this.documents.RemoveAt(i);
					return info.Document;
				}
			}
			return null;
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x000ACDB8 File Offset: 0x000AAFB8
		public void Remove(IEnumerable<IDsDocument> documents)
		{
			List<IDsDocument> removedDocuments = new List<IDsDocument>();
			this.rwLock.EnterWriteLock();
			try
			{
				Dictionary<IDsDocument, int> dict = new Dictionary<IDsDocument, int>();
				int i = 0;
				foreach (DsDocumentService.DocumentInfo j in this.documents)
				{
					dict[j.Document] = i++;
				}
				List<ValueTuple<IDsDocument, int>> list = new List<ValueTuple<IDsDocument, int>>(documents.Select(delegate(IDsDocument a)
				{
					int k;
					return new ValueTuple<IDsDocument, int>(a, dict.TryGetValue(a, out k) ? k : -1);
				}));
				list.Sort(([TupleElementNames(new string[]
				{
					"document",
					"index"
				})] ValueTuple<IDsDocument, int> a, [TupleElementNames(new string[]
				{
					"document",
					"index"
				})] ValueTuple<IDsDocument, int> b) => b.Item2.CompareTo(a.Item2));
				foreach (ValueTuple<IDsDocument, int> t in list)
				{
					if (t.Item2 >= 0)
					{
						this.documents.RemoveAt(t.Item2);
						removedDocuments.Add(t.Item1);
					}
				}
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
			if (removedDocuments.Count > 0)
			{
				this.CallCollectionChanged(NotifyDocumentCollectionChangedEventArgs.CreateRemove(removedDocuments.ToArray(), null), true);
			}
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000ACF10 File Offset: 0x000AB110
		public void SetDispatcher(Action<Action> action)
		{
			if (this.dispatcher != null)
			{
				throw new InvalidOperationException("SetDispatcher() can only be called once");
			}
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			this.dispatcher = action;
		}

		// Token: 0x04001001 RID: 4097
		private readonly ReaderWriterLockSlim rwLock;

		// Token: 0x04001002 RID: 4098
		private readonly List<DsDocumentService.DocumentInfo> documents;

		// Token: 0x04001003 RID: 4099
		private readonly object tempCacheLock;

		// Token: 0x04001004 RID: 4100
		private HashSet<IDsDocument> tempCache;

		// Token: 0x04001005 RID: 4101
		private readonly IDsDocumentProvider[] documentProviders;

		// Token: 0x04001006 RID: 4102
		private readonly AssemblyResolver assemblyResolver;

		// Token: 0x04001007 RID: 4103
		private int counter_DisableAssemblyLoad;

		// Token: 0x0400100A RID: 4106
		internal const FindAssemblyOptions DefaultOptions = (FindAssemblyOptions)29;

		// Token: 0x0400100B RID: 4107
		private Action<Action> dispatcher;

		// Token: 0x02000AF1 RID: 2801
		private readonly struct DocumentInfo
		{
			// Token: 0x0600458A RID: 17802 RVA: 0x001023AB File Offset: 0x001005AB
			public DocumentInfo(IDsDocument document)
			{
				this.alternativeAssemblyNames = new List<AssemblyRef>();
				this.Document = document;
			}

			// Token: 0x0600458B RID: 17803 RVA: 0x001023C0 File Offset: 0x001005C0
			public bool IsAlternativeAssemblyName(IAssembly asm)
			{
				List<AssemblyRef> list = this.alternativeAssemblyNames;
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (AssemblyNameComparer.CompareAll.Equals(list[i], asm))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600458C RID: 17804 RVA: 0x001023FE File Offset: 0x001005FE
			public void AddAlternativeAssemblyName(IAssembly asm)
			{
				if (!this.IsAlternativeAssemblyName(asm))
				{
					this.alternativeAssemblyNames.Add(asm.ToAssemblyRef());
				}
			}

			// Token: 0x04001F40 RID: 8000
			private readonly List<AssemblyRef> alternativeAssemblyNames;

			// Token: 0x04001F41 RID: 8001
			public readonly IDsDocument Document;
		}

		// Token: 0x02000AF2 RID: 2802
		private sealed class DisableAssemblyLoadHelper : IDisposable
		{
			// Token: 0x0600458D RID: 17805 RVA: 0x0010241A File Offset: 0x0010061A
			public DisableAssemblyLoadHelper(DsDocumentService documentService)
			{
				this.documentService = documentService;
				Interlocked.Increment(ref documentService.counter_DisableAssemblyLoad);
			}

			// Token: 0x0600458E RID: 17806 RVA: 0x00102435 File Offset: 0x00100635
			public void Dispose()
			{
				if (Interlocked.Decrement(ref this.documentService.counter_DisableAssemblyLoad) == 0)
				{
					this.documentService.ClearTempCache();
				}
			}

			// Token: 0x04001F42 RID: 8002
			private readonly DsDocumentService documentService;
		}
	}
}
