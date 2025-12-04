using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000035 RID: 53
	[Export(typeof(IContentTypeRegistryService))]
	[Export(typeof(IContentTypeRegistryService2))]
	internal sealed class ContentTypeRegistryService : IContentTypeRegistryService2, IContentTypeRegistryService
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000D248 File Offset: 0x0000B448
		public IEnumerable<IContentType> ContentTypes
		{
			get
			{
				object obj = this.lockObj;
				IEnumerable<IContentType> result;
				lock (obj)
				{
					result = this.contentTypes.Values.ToArray<ContentType>();
				}
				return result;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000D294 File Offset: 0x0000B494
		public IContentType UnknownContentType
		{
			get
			{
				object obj = this.lockObj;
				IContentType result;
				lock (obj)
				{
					result = this.contentTypes["UNKNOWN"];
				}
				return result;
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
		[ImportingConstructor]
		private ContentTypeRegistryService([ImportMany] IEnumerable<Lazy<ContentTypeDefinition, IContentTypeDefinitionMetadata>> contentTypeDefinitions)
		{
			this.contentTypes = new Dictionary<string, ContentType>(StringComparer.OrdinalIgnoreCase);
			this.mimeTypeToContentType = new Dictionary<string, ContentType>(StringComparer.Ordinal);
			this.AddContentTypeInternal_NoLock("UNKNOWN", Array.Empty<string>(), null);
			new ContentTypeRegistryService.ContentTypeCreator(this, contentTypeDefinitions);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000D338 File Offset: 0x0000B538
		public IContentType AddContentType(string typeName, IEnumerable<string> baseTypes)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(typeName, "UNKNOWN"))
			{
				throw new ArgumentException("Guid is reserved", "typeName");
			}
			object obj = this.lockObj;
			IContentType result;
			lock (obj)
			{
				result = this.AddContentTypeInternal_NoLock(typeName, baseTypes, null);
			}
			return result;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000D3A0 File Offset: 0x0000B5A0
		private IContentType AddContentTypeInternal_NoLock(string typeName, IEnumerable<string> baseTypesEnumerable, string mimeType)
		{
			if (this.contentTypes.ContainsKey(typeName))
			{
				throw new ArgumentException("Content type already exists", "typeName");
			}
			if (baseTypesEnumerable.ToArray<string>().Any((string a) => a == "UNKNOWN"))
			{
				throw new ArgumentException("Can't derive from the unknown content type", "baseTypesEnumerable");
			}
			IContentType[] baseTypes = (from a in baseTypesEnumerable
			select this.GetContentType(a)).OfType<IContentType>().ToArray<IContentType>();
			return this.AddContentType_NoLock(typeName, baseTypes, mimeType);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000D430 File Offset: 0x0000B630
		private ContentType AddContentType_NoLock(string typeName, IContentType[] baseTypes, string mimeType)
		{
			bool addMimeType;
			if (string2.IsNullOrWhiteSpace(mimeType))
			{
				addMimeType = false;
				mimeType = "text/x-" + typeName.ToLowerInvariant();
			}
			else if (this.mimeTypeToContentType.ContainsKey(mimeType))
			{
				addMimeType = false;
				mimeType = null;
			}
			else
			{
				addMimeType = true;
			}
			ContentType ct = new ContentType(typeName, mimeType, baseTypes);
			this.contentTypes.Add(typeName, ct);
			if (addMimeType)
			{
				this.mimeTypeToContentType.Add(mimeType, ct);
			}
			return ct;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000D49C File Offset: 0x0000B69C
		public IContentType GetContentType(string typeName)
		{
			object obj = this.lockObj;
			ContentType contentType;
			lock (obj)
			{
				this.contentTypes.TryGetValue(typeName, out contentType);
			}
			return contentType;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000D4E8 File Offset: 0x0000B6E8
		public void RemoveContentType(string typeName)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(typeName, "UNKNOWN"))
			{
				throw new ArgumentException("Guid is reserved", "typeName");
			}
			object obj = this.lockObj;
			lock (obj)
			{
				ContentType ct;
				if (this.contentTypes.TryGetValue(typeName, out ct))
				{
					if (ct.MimeType != null)
					{
						this.mimeTypeToContentType.Remove(ct.MimeType);
					}
					this.contentTypes.Remove(typeName);
				}
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000D57C File Offset: 0x0000B77C
		public IContentType GetContentTypeForMimeType(string mimeType)
		{
			if (string.IsNullOrWhiteSpace(mimeType))
			{
				throw new ArgumentException();
			}
			object obj = this.lockObj;
			IContentType result;
			lock (obj)
			{
				ContentType ct;
				if (this.mimeTypeToContentType.TryGetValue(mimeType, out ct))
				{
					result = ct;
				}
				else if (!mimeType.StartsWith("text/"))
				{
					result = null;
				}
				else if (mimeType.StartsWith("text/x-") && this.contentTypes.TryGetValue(mimeType.Substring("text/x-".Length), out ct))
				{
					result = ct;
				}
				else if (this.contentTypes.TryGetValue(mimeType.Substring("text/".Length), out ct))
				{
					result = ct;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000D640 File Offset: 0x0000B840
		public string GetMimeType(IContentType type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ContentType ct = type as ContentType;
			if (ct != null)
			{
				return ct.MimeType;
			}
			throw new ArgumentException();
		}

		// Token: 0x04000097 RID: 151
		private const string UnknownContentTypeName = "UNKNOWN";

		// Token: 0x04000098 RID: 152
		private const string TextPrefix = "text/";

		// Token: 0x04000099 RID: 153
		private const string MimeTypePrefix = "text/x-";

		// Token: 0x0400009A RID: 154
		private readonly object lockObj = new object();

		// Token: 0x0400009B RID: 155
		private readonly Dictionary<string, ContentType> contentTypes;

		// Token: 0x0400009C RID: 156
		private readonly Dictionary<string, ContentType> mimeTypeToContentType;

		// Token: 0x0200077E RID: 1918
		private sealed class ContentTypeCreator
		{
			// Token: 0x060039CA RID: 14794 RVA: 0x000DF400 File Offset: 0x000DD600
			public ContentTypeCreator(ContentTypeRegistryService owner, IEnumerable<Lazy<ContentTypeDefinition, IContentTypeDefinitionMetadata>> contentTypeDefinitions)
			{
				this.owner = owner;
				this.rawContentTypes = new Dictionary<string, ContentTypeRegistryService.ContentTypeCreator.RawContentType>(StringComparer.OrdinalIgnoreCase);
				foreach (IContentTypeDefinitionMetadata md in from a in contentTypeDefinitions
				select a.Metadata)
				{
					string typeName = md.Name;
					if (typeName != null && !this.rawContentTypes.ContainsKey(typeName))
					{
						string[] baseTypes = (md.BaseDefinition ?? Array.Empty<string>()).ToArray<string>();
						if (baseTypes != null)
						{
							ContentTypeRegistryService.ContentTypeCreator.RawContentType rawCt = new ContentTypeRegistryService.ContentTypeCreator.RawContentType(typeName, baseTypes, md.MimeType);
							this.rawContentTypes.Add(rawCt.Typename, rawCt);
						}
					}
				}
				foreach (string typeName2 in (from a in this.rawContentTypes.Values
				select a.Typename).ToArray<string>())
				{
					this.TryCreate(typeName2, 0);
				}
			}

			// Token: 0x060039CB RID: 14795 RVA: 0x000DF530 File Offset: 0x000DD730
			private ContentType TryGet(string typeName)
			{
				ContentType contentType;
				this.owner.contentTypes.TryGetValue(typeName, out contentType);
				return contentType;
			}

			// Token: 0x060039CC RID: 14796 RVA: 0x000DF554 File Offset: 0x000DD754
			private ContentType TryCreate(string typeName, int recurse)
			{
				ContentType ct = this.TryGet(typeName);
				if (ct != null)
				{
					return ct;
				}
				if (recurse > 1000)
				{
					return null;
				}
				ContentTypeRegistryService.ContentTypeCreator.RawContentType rawCt;
				if (!this.rawContentTypes.TryGetValue(typeName, out rawCt))
				{
					return null;
				}
				this.rawContentTypes.Remove(rawCt.Typename);
				ContentType[] baseTypes = new ContentType[rawCt.BaseTypes.Length];
				for (int i = 0; i < baseTypes.Length; i++)
				{
					ContentType btContentType = this.TryCreate(rawCt.BaseTypes[i], recurse + 1);
					if (btContentType == null)
					{
						return null;
					}
					baseTypes[i] = btContentType;
				}
				ContentTypeRegistryService contentTypeRegistryService = this.owner;
				string typename = rawCt.Typename;
				IContentType[] baseTypes2 = baseTypes;
				return contentTypeRegistryService.AddContentType_NoLock(typename, baseTypes2, rawCt.MimeType);
			}

			// Token: 0x04001648 RID: 5704
			private readonly ContentTypeRegistryService owner;

			// Token: 0x04001649 RID: 5705
			private readonly Dictionary<string, ContentTypeRegistryService.ContentTypeCreator.RawContentType> rawContentTypes;

			// Token: 0x02000C68 RID: 3176
			private sealed class RawContentType
			{
				// Token: 0x17001340 RID: 4928
				// (get) Token: 0x06004C9D RID: 19613 RVA: 0x00114350 File Offset: 0x00112550
				public string Typename { get; }

				// Token: 0x17001341 RID: 4929
				// (get) Token: 0x06004C9E RID: 19614 RVA: 0x00114358 File Offset: 0x00112558
				public string[] BaseTypes { get; }

				// Token: 0x17001342 RID: 4930
				// (get) Token: 0x06004C9F RID: 19615 RVA: 0x00114360 File Offset: 0x00112560
				public string MimeType { get; }

				// Token: 0x06004CA0 RID: 19616 RVA: 0x00114368 File Offset: 0x00112568
				public RawContentType(string guid, string[] baseGuids, string mimeType)
				{
					this.Typename = guid;
					this.BaseTypes = baseGuids;
					this.MimeType = mimeType;
				}
			}
		}
	}
}
