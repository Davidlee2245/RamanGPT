using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057C RID: 1404
	[Export(typeof(IDecompilationCache))]
	internal sealed class DecompilationCache : IDecompilationCache
	{
		// Token: 0x06002C79 RID: 11385 RVA: 0x000B4F2B File Offset: 0x000B312B
		[ImportingConstructor]
		private DecompilationCache(IDsDocumentService documentService)
		{
			this.documentService = documentService;
			DecompilationCache.AddTimerWait(this);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000B4F58 File Offset: 0x000B3158
		private static void AddTimerWait(DecompilationCache dc)
		{
			Timer timer = null;
			WeakReference weakSelf = new WeakReference(dc);
			timer = new Timer(delegate(object a)
			{
				timer.Dispose();
				DecompilationCache self = weakSelf.Target as DecompilationCache;
				if (self != null)
				{
					self.ClearOld();
					DecompilationCache.AddTimerWait(self);
				}
			}, null, -1, -1);
			timer.Change(30000, -1);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000B4FA8 File Offset: 0x000B31A8
		public DocumentViewerContent Lookup(IDecompiler decompiler, DocumentTreeNodeData[] nodes, out IContentType contentType)
		{
			DecompilerSettingsBase settings = decompiler.Settings;
			object obj = this.lockObj;
			lock (obj)
			{
				DecompilationCache.Key key = new DecompilationCache.Key(decompiler, nodes, settings);
				DecompilationCache.Item item;
				if (this.cachedItems.TryGetValue(key, out item))
				{
					contentType = item.ContentType;
					item.Hit();
					DocumentViewerContent content = item.Content;
					if (content == null)
					{
						this.cachedItems.Remove(key);
					}
					return content;
				}
			}
			contentType = null;
			return null;
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000B5038 File Offset: 0x000B3238
		public void Cache(IDecompiler decompiler, DocumentTreeNodeData[] nodes, DocumentViewerContent content, IContentType contentType)
		{
			DecompilerSettingsBase settings = decompiler.Settings;
			object obj = this.lockObj;
			lock (obj)
			{
				DecompilationCache.Key key = new DecompilationCache.Key(decompiler, nodes, settings);
				this.cachedItems[key] = new DecompilationCache.Item(content, contentType);
			}
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000B5098 File Offset: 0x000B3298
		private void ClearOld()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				foreach (KeyValuePair<DecompilationCache.Key, DecompilationCache.Item> kv in new List<KeyValuePair<DecompilationCache.Key, DecompilationCache.Item>>(this.cachedItems))
				{
					if (kv.Value.Age.TotalMilliseconds > 300000.0)
					{
						kv.Value.MakeWeakReference();
						WeakReference wc = kv.Value.WeakContent;
						if (wc != null && wc.Target == null)
						{
							this.cachedItems.Remove(kv.Key);
						}
					}
				}
			}
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000B516C File Offset: 0x000B336C
		public void ClearAll()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.cachedItems.Clear();
			}
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000B51B4 File Offset: 0x000B33B4
		public void Clear(HashSet<IDsDocument> modules)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				foreach (KeyValuePair<DecompilationCache.Key, DecompilationCache.Item> kv in this.cachedItems.ToArray<KeyValuePair<DecompilationCache.Key, DecompilationCache.Item>>())
				{
					if (InModifiedModuleHelper.IsInModifiedModule(modules, kv.Key.Nodes) || DecompilationCache.IsInModifiedModule(this.documentService, modules, kv.Value))
					{
						this.cachedItems.Remove(kv.Key);
					}
				}
			}
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000B5250 File Offset: 0x000B3450
		private static bool IsInModifiedModule(IDsDocumentService documentService, HashSet<IDsDocument> modules, DecompilationCache.Item item)
		{
			DocumentViewerContent result = item.Content;
			if (result == null && item.WeakContent != null)
			{
				result = (DocumentViewerContent)item.WeakContent.Target;
			}
			SpanDataCollection<ReferenceInfo> refs = (result != null) ? result.ReferenceCollection : null;
			if (refs == null)
			{
				return false;
			}
			return InModifiedModuleHelper.IsInModifiedModule(documentService, modules, from a in refs
			select a.Data.Reference);
		}

		// Token: 0x0400111A RID: 4378
		private const int CLEAR_OLD_ITEMS_EVERY_MS = 30000;

		// Token: 0x0400111B RID: 4379
		private const int OLD_ITEM_MS = 300000;

		// Token: 0x0400111C RID: 4380
		private readonly object lockObj = new object();

		// Token: 0x0400111D RID: 4381
		private readonly Dictionary<DecompilationCache.Key, DecompilationCache.Item> cachedItems = new Dictionary<DecompilationCache.Key, DecompilationCache.Item>();

		// Token: 0x0400111E RID: 4382
		private readonly IDsDocumentService documentService;

		// Token: 0x02000B3E RID: 2878
		private sealed class Item
		{
			// Token: 0x1700125D RID: 4701
			// (get) Token: 0x0600474C RID: 18252 RVA: 0x001073E1 File Offset: 0x001055E1
			public TimeSpan Age
			{
				get
				{
					return DateTime.UtcNow - this.LastHitUTC;
				}
			}

			// Token: 0x0600474D RID: 18253 RVA: 0x001073F3 File Offset: 0x001055F3
			public Item(DocumentViewerContent content, IContentType contentType)
			{
				this.Content = content;
				this.ContentType = contentType;
				this.LastHitUTC = DateTime.UtcNow;
			}

			// Token: 0x0600474E RID: 18254 RVA: 0x00107414 File Offset: 0x00105614
			public void Hit()
			{
				this.LastHitUTC = DateTime.UtcNow;
				if (this.WeakContent != null)
				{
					this.Content = (DocumentViewerContent)this.WeakContent.Target;
					this.WeakContent = null;
				}
			}

			// Token: 0x0600474F RID: 18255 RVA: 0x00107448 File Offset: 0x00105648
			public void MakeWeakReference()
			{
				DocumentViewerContent content = Interlocked.CompareExchange<DocumentViewerContent>(ref this.Content, null, this.Content);
				if (content != null)
				{
					this.WeakContent = new WeakReference(content);
				}
			}

			// Token: 0x0400204E RID: 8270
			public DocumentViewerContent Content;

			// Token: 0x0400204F RID: 8271
			public IContentType ContentType;

			// Token: 0x04002050 RID: 8272
			public WeakReference WeakContent;

			// Token: 0x04002051 RID: 8273
			private DateTime LastHitUTC;
		}

		// Token: 0x02000B3F RID: 2879
		private readonly struct Key : IEquatable<DecompilationCache.Key>
		{
			// Token: 0x06004750 RID: 18256 RVA: 0x00107477 File Offset: 0x00105677
			public Key(IDecompiler decompiler, DocumentTreeNodeData[] nodes, DecompilerSettingsBase settings)
			{
				this.Decompiler = decompiler;
				this.Nodes = new List<DocumentTreeNodeData>(nodes).ToArray();
				this.Settings = settings.Clone();
			}

			// Token: 0x06004751 RID: 18257 RVA: 0x001074A0 File Offset: 0x001056A0
			public bool Equals(DecompilationCache.Key other)
			{
				if (this.Decompiler != other.Decompiler)
				{
					return false;
				}
				if (this.Nodes.Length != other.Nodes.Length)
				{
					return false;
				}
				for (int i = 0; i < this.Nodes.Length; i++)
				{
					if (this.Nodes[i] != other.Nodes[i])
					{
						return false;
					}
				}
				return this.Settings.Equals(other.Settings);
			}

			// Token: 0x06004752 RID: 18258 RVA: 0x0010750E File Offset: 0x0010570E
			public override bool Equals(object obj)
			{
				return obj is DecompilationCache.Key && this.Equals((DecompilationCache.Key)obj);
			}

			// Token: 0x06004753 RID: 18259 RVA: 0x00107528 File Offset: 0x00105728
			public override int GetHashCode()
			{
				int h = this.Decompiler.UniqueGuid.GetHashCode();
				foreach (DocumentTreeNodeData node in this.Nodes)
				{
					h ^= node.GetHashCode();
				}
				return h ^ this.Settings.GetHashCode();
			}

			// Token: 0x04002052 RID: 8274
			public readonly IDecompiler Decompiler;

			// Token: 0x04002053 RID: 8275
			public readonly DocumentTreeNodeData[] Nodes;

			// Token: 0x04002054 RID: 8276
			public readonly DecompilerSettingsBase Settings;
		}
	}
}
