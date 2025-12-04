using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200063F RID: 1599
	public static class Fonts
	{
		// Token: 0x06003F97 RID: 16279 RVA: 0x0015F74F File Offset: 0x0015DD4F
		public static ICollection<FontFamily> GetFontFamilies(string location)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			return Fonts.GetFontFamilies(null, location);
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x0015F766 File Offset: 0x0015DD66
		public static ICollection<FontFamily> GetFontFamilies(Uri baseUri)
		{
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			return Fonts.GetFontFamilies(baseUri, null);
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x0015F784 File Offset: 0x0015DD84
		public static ICollection<FontFamily> GetFontFamilies(Uri baseUri, string location)
		{
			if (baseUri != null && !baseUri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriNotAbsolute"), "baseUri");
			}
			Uri uri;
			if (!string.IsNullOrEmpty(location) && Uri.TryCreate(location, UriKind.Absolute, out uri))
			{
				if (!Util.IsSupportedSchemeForAbsoluteFontFamilyUri(uri))
				{
					throw new ArgumentException(SR.Get("InvalidAbsoluteUriInFontFamilyName"), "location");
				}
				location = uri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
			}
			else
			{
				if (baseUri == null)
				{
					throw new ArgumentNullException("baseUri", SR.Get("NullBaseUriParam", new object[]
					{
						"baseUri",
						"location"
					}));
				}
				if (string.IsNullOrEmpty(location))
				{
					location = "./";
				}
				else if (Util.IsReferenceToWindowsFonts(location))
				{
					location = "./" + location;
				}
				uri = new Uri(baseUri, location);
			}
			return Fonts.CreateFamilyCollection(uri, baseUri, location);
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x0015F85E File Offset: 0x0015DE5E
		public static ICollection<Typeface> GetTypefaces(string location)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			return new Fonts.TypefaceCollection(Fonts.GetFontFamilies(null, location));
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x0015F87F File Offset: 0x0015DE7F
		public static ICollection<Typeface> GetTypefaces(Uri baseUri)
		{
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			return new Fonts.TypefaceCollection(Fonts.GetFontFamilies(baseUri, null));
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x0015F8A6 File Offset: 0x0015DEA6
		public static ICollection<Typeface> GetTypefaces(Uri baseUri, string location)
		{
			return new Fonts.TypefaceCollection(Fonts.GetFontFamilies(baseUri, location));
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x0015F8B9 File Offset: 0x0015DEB9
		public static ICollection<FontFamily> SystemFontFamilies
		{
			get
			{
				return Fonts._defaultFontCollection;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003F9E RID: 16286 RVA: 0x0015F8C0 File Offset: 0x0015DEC0
		public static ICollection<Typeface> SystemTypefaces
		{
			get
			{
				return new Fonts.TypefaceCollection(Fonts._defaultFontCollection);
			}
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x0015F8D1 File Offset: 0x0015DED1
		private static ICollection<FontFamily> CreateFamilyCollection(Uri fontLocation, Uri fontFamilyBaseUri, string fontFamilyLocationReference)
		{
			return Array.AsReadOnly<FontFamily>(((fontLocation == Util.WindowsFontsUriObject) ? FamilyCollection.FromWindowsFonts(fontLocation) : FamilyCollection.FromUri(fontLocation)).GetFontFamilies(fontFamilyBaseUri, fontFamilyLocationReference));
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x0015F8F5 File Offset: 0x0015DEF5
		private static ICollection<FontFamily> CreateDefaultFamilyCollection()
		{
			return Fonts.CreateFamilyCollection(Util.WindowsFontsUriObject, null, null);
		}

		// Token: 0x040028AA RID: 10410
		private static readonly ICollection<FontFamily> _defaultFontCollection = Fonts.CreateDefaultFamilyCollection();

		// Token: 0x02000640 RID: 1600
		private struct TypefaceCollection : ICollection<Typeface>, IEnumerable<Typeface>, IEnumerable
		{
			// Token: 0x06003FA2 RID: 16290 RVA: 0x0015F90F File Offset: 0x0015DF0F
			public TypefaceCollection(IEnumerable<FontFamily> families)
			{
				this._families = families;
			}

			// Token: 0x06003FA3 RID: 16291 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Add(Typeface item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FA4 RID: 16292 RVA: 0x00087AF7 File Offset: 0x000860F7
			public void Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FA5 RID: 16293 RVA: 0x0015F918 File Offset: 0x0015DF18
			public bool Contains(Typeface item)
			{
				using (IEnumerator<Typeface> enumerator = this.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Equals(item))
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06003FA6 RID: 16294 RVA: 0x0015F968 File Offset: 0x0015DF68
			public void CopyTo(Typeface[] array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new ArgumentException(SR.Get("Collection_BadRank"));
				}
				if (arrayIndex < 0 || arrayIndex >= array.Length || arrayIndex + this.Count > array.Length)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				foreach (Typeface typeface in this)
				{
					array[arrayIndex++] = typeface;
				}
			}

			// Token: 0x17000DDE RID: 3550
			// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x0015F9FC File Offset: 0x0015DFFC
			public int Count
			{
				get
				{
					int num = 0;
					foreach (Typeface typeface in this)
					{
						num++;
					}
					return num;
				}
			}

			// Token: 0x17000DDF RID: 3551
			// (get) Token: 0x06003FA8 RID: 16296 RVA: 0x00087B3A File Offset: 0x0008613A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06003FA9 RID: 16297 RVA: 0x00087AF7 File Offset: 0x000860F7
			public bool Remove(Typeface item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003FAA RID: 16298 RVA: 0x0015FA44 File Offset: 0x0015E044
			public IEnumerator<Typeface> GetEnumerator()
			{
				foreach (FontFamily fontFamily in this._families)
				{
					foreach (Typeface typeface in fontFamily.GetTypefaces())
					{
						yield return typeface;
					}
					IEnumerator<Typeface> enumerator2 = null;
				}
				IEnumerator<FontFamily> enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x06003FAB RID: 16299 RVA: 0x0015FA58 File Offset: 0x0015E058
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Typeface>)this).GetEnumerator();
			}

			// Token: 0x040028AB RID: 10411
			private IEnumerable<FontFamily> _families;
		}
	}
}
