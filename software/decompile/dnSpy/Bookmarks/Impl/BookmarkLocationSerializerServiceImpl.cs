using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000728 RID: 1832
	[Export(typeof(BookmarkLocationSerializerService))]
	internal sealed class BookmarkLocationSerializerServiceImpl : BookmarkLocationSerializerService
	{
		// Token: 0x0600376B RID: 14187 RVA: 0x000D9057 File Offset: 0x000D7257
		[ImportingConstructor]
		private BookmarkLocationSerializerServiceImpl([ImportMany] IEnumerable<Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata>> bookmarkLocationSerializers)
		{
			this.bookmarkLocationSerializers = bookmarkLocationSerializers.ToArray<Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata>>();
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000D906C File Offset: 0x000D726C
		private Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata> TryGetSerializer(string type)
		{
			foreach (Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata> lz in this.bookmarkLocationSerializers)
			{
				if (Array.IndexOf<string>(lz.Metadata.Types, type) >= 0)
				{
					return lz;
				}
			}
			return null;
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x000D90AC File Offset: 0x000D72AC
		public override void Serialize(ISettingsSection section, BookmarkLocation location)
		{
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			string bmType = location.Type;
			Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata> serializer = this.TryGetSerializer(bmType);
			if (serializer == null)
			{
				return;
			}
			section.Attribute<string>("__BMT", bmType);
			serializer.Value.Serialize(section, location);
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x000D9104 File Offset: 0x000D7304
		public override BookmarkLocation Deserialize(ISettingsSection section)
		{
			if (section == null)
			{
				return null;
			}
			string typeFullName = section.Attribute<string>("__BMT");
			if (typeFullName == null)
			{
				return null;
			}
			Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata> serializer = this.TryGetSerializer(typeFullName);
			if (serializer == null)
			{
				return null;
			}
			return serializer.Value.Deserialize(section);
		}

		// Token: 0x04001543 RID: 5443
		private readonly Lazy<BookmarkLocationSerializer, IBookmarkLocationSerializerMetadata>[] bookmarkLocationSerializers;
	}
}
