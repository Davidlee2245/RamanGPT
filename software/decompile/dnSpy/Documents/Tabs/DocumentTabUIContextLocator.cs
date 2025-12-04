using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000591 RID: 1425
	internal sealed class DocumentTabUIContextLocator : IDocumentTabUIContextLocator, IDisposable
	{
		// Token: 0x06002D22 RID: 11554 RVA: 0x000B7EC4 File Offset: 0x000B60C4
		public DocumentTabUIContextLocator(Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata>[] documentTabUIContextProviders)
		{
			this.documentTabUIContextProviders = documentTabUIContextProviders;
			this.weakCachedInstances = new Dictionary<object, WeakReference>();
			this.strongCachedInstances = new Dictionary<object, object>();
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000B7EEC File Offset: 0x000B60EC
		private T GetOrCreate<T>(object key, Func<DocumentTabUIContextLocator.ReferenceResult<T>> creator) where T : class
		{
			object obj;
			if (this.strongCachedInstances.TryGetValue(key, out obj))
			{
				return (T)((object)obj);
			}
			WeakReference weakRef;
			if (this.weakCachedInstances.TryGetValue(key, out weakRef))
			{
				obj = weakRef.Target;
				if (obj != null)
				{
					return (T)((object)obj);
				}
			}
			DocumentTabUIContextLocator.ReferenceResult<T> res = creator();
			if (res.Reference == null)
			{
				throw new InvalidOperationException();
			}
			if (res.UseStrongReference)
			{
				this.strongCachedInstances[key] = res.Reference;
			}
			else
			{
				this.weakCachedInstances[key] = new WeakReference(res.Reference);
			}
			return res.Reference;
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000B7F94 File Offset: 0x000B6194
		private DocumentTabUIContextLocator.ReferenceResult<T> Create<T>() where T : class
		{
			foreach (Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata> c in this.documentTabUIContextProviders)
			{
				T t = c.Value.Create<T>() as T;
				if (t != null)
				{
					return new DocumentTabUIContextLocator.ReferenceResult<T>(t, c.Metadata.UseStrongReference);
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000B7FEF File Offset: 0x000B61EF
		public T Get<T>() where T : class
		{
			return this.GetOrCreate<T>(typeof(T), () => this.Create<T>());
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000B800D File Offset: 0x000B620D
		public T Get<T>(object key, Func<T> creator) where T : class
		{
			return this.Get<T>(key, false, creator);
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000B8018 File Offset: 0x000B6218
		public T Get<T>(object key, bool useStrongReference, Func<T> creator) where T : class
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			return this.GetOrCreate<T>(new DocumentTabUIContextLocator.Key(key), () => new DocumentTabUIContextLocator.ReferenceResult<T>(creator(), useStrongReference));
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000B8074 File Offset: 0x000B6274
		public void Dispose()
		{
			foreach (WeakReference weakReference in this.weakCachedInstances.Values)
			{
				IDisposable disposable = weakReference.Target as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			foreach (object obj in this.strongCachedInstances.Values)
			{
				IDisposable disposable2 = obj as IDisposable;
				if (disposable2 != null)
				{
					disposable2.Dispose();
				}
			}
			this.weakCachedInstances.Clear();
			this.strongCachedInstances.Clear();
		}

		// Token: 0x04001158 RID: 4440
		private readonly Lazy<IDocumentTabUIContextProvider, IDocumentTabUIContextProviderMetadata>[] documentTabUIContextProviders;

		// Token: 0x04001159 RID: 4441
		private readonly Dictionary<object, WeakReference> weakCachedInstances;

		// Token: 0x0400115A RID: 4442
		private readonly Dictionary<object, object> strongCachedInstances;

		// Token: 0x02000B64 RID: 2916
		private readonly struct ReferenceResult<T> where T : class
		{
			// Token: 0x17001282 RID: 4738
			// (get) Token: 0x06004813 RID: 18451 RVA: 0x001098C3 File Offset: 0x00107AC3
			public T Reference { get; }

			// Token: 0x17001283 RID: 4739
			// (get) Token: 0x06004814 RID: 18452 RVA: 0x001098CB File Offset: 0x00107ACB
			public bool UseStrongReference { get; }

			// Token: 0x06004815 RID: 18453 RVA: 0x001098D3 File Offset: 0x00107AD3
			public ReferenceResult(T reference, bool useStrongReference)
			{
				this.Reference = reference;
				this.UseStrongReference = useStrongReference;
			}
		}

		// Token: 0x02000B65 RID: 2917
		private sealed class Key : IEquatable<DocumentTabUIContextLocator.Key>
		{
			// Token: 0x06004816 RID: 18454 RVA: 0x001098E3 File Offset: 0x00107AE3
			public Key(object obj)
			{
				if (obj == null)
				{
					throw new ArgumentNullException("obj");
				}
				this.obj = obj;
			}

			// Token: 0x06004817 RID: 18455 RVA: 0x00109901 File Offset: 0x00107B01
			public bool Equals(DocumentTabUIContextLocator.Key other)
			{
				return other != null && this.obj.Equals(other.obj);
			}

			// Token: 0x06004818 RID: 18456 RVA: 0x00109919 File Offset: 0x00107B19
			public override bool Equals(object obj)
			{
				return this.Equals(obj as DocumentTabUIContextLocator.Key);
			}

			// Token: 0x06004819 RID: 18457 RVA: 0x00109927 File Offset: 0x00107B27
			public override int GetHashCode()
			{
				return this.obj.GetHashCode();
			}

			// Token: 0x040020F6 RID: 8438
			private readonly object obj;
		}
	}
}
