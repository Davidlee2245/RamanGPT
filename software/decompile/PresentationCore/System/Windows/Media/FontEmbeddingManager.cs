using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200063B RID: 1595
	public class FontEmbeddingManager
	{
		// Token: 0x06003F85 RID: 16261 RVA: 0x0015F343 File Offset: 0x0015D943
		public FontEmbeddingManager()
		{
			this._collectedGlyphTypefaces = new Dictionary<Uri, Dictionary<ushort, bool>>(FontEmbeddingManager._uriComparer);
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x0015F35C File Offset: 0x0015D95C
		public void RecordUsage(GlyphRun glyphRun)
		{
			if (glyphRun == null)
			{
				throw new ArgumentNullException("glyphRun");
			}
			Uri fontUri = glyphRun.GlyphTypeface.FontUri;
			Dictionary<ushort, bool> dictionary;
			if (this._collectedGlyphTypefaces.ContainsKey(fontUri))
			{
				dictionary = this._collectedGlyphTypefaces[fontUri];
			}
			else
			{
				dictionary = (this._collectedGlyphTypefaces[fontUri] = new Dictionary<ushort, bool>());
			}
			foreach (ushort key in glyphRun.GlyphIndices)
			{
				dictionary[key] = true;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x0015F3F8 File Offset: 0x0015D9F8
		[CLSCompliant(false)]
		public ICollection<Uri> GlyphTypefaceUris
		{
			get
			{
				return this._collectedGlyphTypefaces.Keys;
			}
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x0015F405 File Offset: 0x0015DA05
		[CLSCompliant(false)]
		public ICollection<ushort> GetUsedGlyphs(Uri glyphTypeface)
		{
			Dictionary<ushort, bool> dictionary = this._collectedGlyphTypefaces[glyphTypeface];
			if (dictionary == null)
			{
				throw new ArgumentException(SR.Get("GlyphTypefaceNotRecorded"), "glyphTypeface");
			}
			return dictionary.Keys;
		}

		// Token: 0x040028A8 RID: 10408
		private Dictionary<Uri, Dictionary<ushort, bool>> _collectedGlyphTypefaces;

		// Token: 0x040028A9 RID: 10409
		private static FontEmbeddingManager.UriComparer _uriComparer = new FontEmbeddingManager.UriComparer();

		// Token: 0x0200063C RID: 1596
		private class UriComparer : IEqualityComparer<Uri>
		{
			// Token: 0x06003F8A RID: 16266 RVA: 0x0015F43C File Offset: 0x0015DA3C
			public bool Equals(Uri x, Uri y)
			{
				return string.Equals(x.ToString(), y.ToString(), StringComparison.OrdinalIgnoreCase);
			}

			// Token: 0x06003F8B RID: 16267 RVA: 0x0015F450 File Offset: 0x0015DA50
			public int GetHashCode(Uri obj)
			{
				return obj.GetHashCode();
			}
		}
	}
}
