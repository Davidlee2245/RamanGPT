using System;
using MS.Internal.FontCache;

namespace MS.Internal.FontFace
{
	// Token: 0x02000143 RID: 323
	internal struct FontFamilyIdentifier
	{
		// Token: 0x060010F8 RID: 4344 RVA: 0x000B16C4 File Offset: 0x000AFCC4
		internal FontFamilyIdentifier(string friendlyName, Uri baseUri)
		{
			this._friendlyName = friendlyName;
			this._baseUri = baseUri;
			this._tokenCount = ((friendlyName != null) ? -1 : 0);
			this._canonicalReferences = null;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x000B16E8 File Offset: 0x000AFCE8
		internal FontFamilyIdentifier(FontFamilyIdentifier first, FontFamilyIdentifier second)
		{
			first.Canonicalize();
			second.Canonicalize();
			this._friendlyName = null;
			this._tokenCount = first._tokenCount + second._tokenCount;
			this._baseUri = null;
			if (first._tokenCount == 0)
			{
				this._canonicalReferences = second._canonicalReferences;
				return;
			}
			if (second._tokenCount == 0)
			{
				this._canonicalReferences = first._canonicalReferences;
				return;
			}
			this._canonicalReferences = new CanonicalFontFamilyReference[this._tokenCount];
			int num = 0;
			foreach (CanonicalFontFamilyReference canonicalFontFamilyReference in first._canonicalReferences)
			{
				this._canonicalReferences[num++] = canonicalFontFamilyReference;
			}
			foreach (CanonicalFontFamilyReference canonicalFontFamilyReference2 in second._canonicalReferences)
			{
				this._canonicalReferences[num++] = canonicalFontFamilyReference2;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x000B17AF File Offset: 0x000AFDAF
		internal string Source
		{
			get
			{
				return this._friendlyName;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x000B17B7 File Offset: 0x000AFDB7
		internal Uri BaseUri
		{
			get
			{
				return this._baseUri;
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x000B17C0 File Offset: 0x000AFDC0
		public bool Equals(FontFamilyIdentifier other)
		{
			if (this._friendlyName == other._friendlyName && this._baseUri == other._baseUri)
			{
				return true;
			}
			int count = this.Count;
			if (other.Count != count)
			{
				return false;
			}
			if (count != 0)
			{
				this.Canonicalize();
				other.Canonicalize();
				for (int i = 0; i < count; i++)
				{
					if (!this._canonicalReferences[i].Equals(other._canonicalReferences[i]))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x000B183E File Offset: 0x000AFE3E
		public override bool Equals(object obj)
		{
			return obj is FontFamilyIdentifier && this.Equals((FontFamilyIdentifier)obj);
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x000B1858 File Offset: 0x000AFE58
		public override int GetHashCode()
		{
			int hash = 1;
			if (this.Count != 0)
			{
				this.Canonicalize();
				foreach (CanonicalFontFamilyReference canonicalFontFamilyReference in this._canonicalReferences)
				{
					hash = HashFn.HashMultiply(hash) + canonicalFontFamilyReference.GetHashCode();
				}
			}
			return HashFn.HashScramble(hash);
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x000B18A2 File Offset: 0x000AFEA2
		internal int Count
		{
			get
			{
				if (this._tokenCount < 0)
				{
					this._tokenCount = FontFamilyIdentifier.CountTokens(this._friendlyName);
				}
				return this._tokenCount;
			}
		}

		// Token: 0x1700026F RID: 623
		internal CanonicalFontFamilyReference this[int tokenIndex]
		{
			get
			{
				if (tokenIndex < 0 || tokenIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException("tokenIndex");
				}
				if (this._canonicalReferences != null)
				{
					return this._canonicalReferences[tokenIndex];
				}
				int startIndex;
				int length;
				int i = FontFamilyIdentifier.FindToken(this._friendlyName, 0, out startIndex, out length);
				for (int j = 0; j < tokenIndex; j++)
				{
					i = FontFamilyIdentifier.FindToken(this._friendlyName, i, out startIndex, out length);
				}
				return this.GetCanonicalReference(startIndex, length);
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000B1930 File Offset: 0x000AFF30
		internal void Canonicalize()
		{
			if (this._canonicalReferences != null)
			{
				return;
			}
			int count = this.Count;
			if (count == 0)
			{
				return;
			}
			FontFamilyIdentifier.BasedFriendlyName key = new FontFamilyIdentifier.BasedFriendlyName(this._baseUri, this._friendlyName);
			CanonicalFontFamilyReference[] array = TypefaceMetricsCache.ReadonlyLookup(key) as CanonicalFontFamilyReference[];
			if (array == null)
			{
				array = new CanonicalFontFamilyReference[count];
				int startIndex;
				int length;
				int i = FontFamilyIdentifier.FindToken(this._friendlyName, 0, out startIndex, out length);
				array[0] = this.GetCanonicalReference(startIndex, length);
				for (int j = 1; j < count; j++)
				{
					i = FontFamilyIdentifier.FindToken(this._friendlyName, i, out startIndex, out length);
					array[j] = this.GetCanonicalReference(startIndex, length);
				}
				TypefaceMetricsCache.Add(key, array);
			}
			this._canonicalReferences = array;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x000B19D8 File Offset: 0x000AFFD8
		private static int CountTokens(string friendlyName)
		{
			int num = 0;
			int num3;
			int num4;
			int num2 = FontFamilyIdentifier.FindToken(friendlyName, 0, out num3, out num4);
			while (num2 >= 0 && ++num != 32)
			{
				num2 = FontFamilyIdentifier.FindToken(friendlyName, num2, out num3, out num4);
			}
			return num;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x000B1A10 File Offset: 0x000B0010
		private static int FindToken(string friendlyName, int i, out int tokenIndex, out int tokenLength)
		{
			int length = friendlyName.Length;
			while (i < length)
			{
				while (i < length && char.IsWhiteSpace(friendlyName[i]))
				{
					i++;
				}
				int num = i;
				while (i < length)
				{
					if (friendlyName[i] == ',')
					{
						if (i + 1 >= length || friendlyName[i + 1] != ',')
						{
							break;
						}
						i += 2;
					}
					else
					{
						if (friendlyName[i] == '\0')
						{
							break;
						}
						i++;
					}
				}
				int num2 = i;
				while (num2 > num && char.IsWhiteSpace(friendlyName[num2 - 1]))
				{
					num2--;
				}
				if (num < num2)
				{
					tokenIndex = num;
					tokenLength = num2 - num;
					return i + 1;
				}
				i++;
			}
			tokenIndex = length;
			tokenLength = 0;
			return -1;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x000B1ABC File Offset: 0x000B00BC
		private CanonicalFontFamilyReference GetCanonicalReference(int startIndex, int length)
		{
			string normalizedFontFamilyReference = Util.GetNormalizedFontFamilyReference(this._friendlyName, startIndex, length);
			FontFamilyIdentifier.BasedNormalizedName key = new FontFamilyIdentifier.BasedNormalizedName(this._baseUri, normalizedFontFamilyReference);
			CanonicalFontFamilyReference canonicalFontFamilyReference = TypefaceMetricsCache.ReadonlyLookup(key) as CanonicalFontFamilyReference;
			if (canonicalFontFamilyReference == null)
			{
				canonicalFontFamilyReference = CanonicalFontFamilyReference.Create(this._baseUri, normalizedFontFamilyReference);
				TypefaceMetricsCache.Add(key, canonicalFontFamilyReference);
			}
			return canonicalFontFamilyReference;
		}

		// Token: 0x04000B9D RID: 2973
		private string _friendlyName;

		// Token: 0x04000B9E RID: 2974
		private Uri _baseUri;

		// Token: 0x04000B9F RID: 2975
		private int _tokenCount;

		// Token: 0x04000BA0 RID: 2976
		private CanonicalFontFamilyReference[] _canonicalReferences;

		// Token: 0x04000BA1 RID: 2977
		internal const char FamilyNameDelimiter = ',';

		// Token: 0x04000BA2 RID: 2978
		internal const int MaxFamilyNamePerFamilyMapTarget = 32;

		// Token: 0x020002C1 RID: 705
		private sealed class BasedFriendlyName : FontFamilyIdentifier.BasedName
		{
			// Token: 0x06001E30 RID: 7728 RVA: 0x000E3A41 File Offset: 0x000E2041
			public BasedFriendlyName(Uri baseUri, string name) : base(baseUri, name)
			{
			}

			// Token: 0x06001E31 RID: 7729 RVA: 0x000E3A4B File Offset: 0x000E204B
			public override int GetHashCode()
			{
				return base.InternalGetHashCode(1);
			}

			// Token: 0x06001E32 RID: 7730 RVA: 0x000E3A54 File Offset: 0x000E2054
			public override bool Equals(object obj)
			{
				return base.InternalEquals(obj as FontFamilyIdentifier.BasedFriendlyName);
			}
		}

		// Token: 0x020002C2 RID: 706
		private abstract class BasedName
		{
			// Token: 0x06001E33 RID: 7731 RVA: 0x000E3A62 File Offset: 0x000E2062
			protected BasedName(Uri baseUri, string name)
			{
				this._baseUri = baseUri;
				this._name = name;
			}

			// Token: 0x06001E34 RID: 7732
			public abstract override int GetHashCode();

			// Token: 0x06001E35 RID: 7733
			public abstract override bool Equals(object obj);

			// Token: 0x06001E36 RID: 7734 RVA: 0x000E3A78 File Offset: 0x000E2078
			protected int InternalGetHashCode(int seed)
			{
				int num = seed;
				if (this._baseUri != null)
				{
					num += HashFn.HashMultiply(this._baseUri.GetHashCode());
				}
				if (this._name != null)
				{
					num = HashFn.HashMultiply(num) + this._name.GetHashCode();
				}
				return HashFn.HashScramble(num);
			}

			// Token: 0x06001E37 RID: 7735 RVA: 0x000E3AC9 File Offset: 0x000E20C9
			protected bool InternalEquals(FontFamilyIdentifier.BasedName other)
			{
				return other != null && other._baseUri == this._baseUri && other._name == this._name;
			}

			// Token: 0x0400148B RID: 5259
			private Uri _baseUri;

			// Token: 0x0400148C RID: 5260
			private string _name;
		}

		// Token: 0x020002C3 RID: 707
		private sealed class BasedNormalizedName : FontFamilyIdentifier.BasedName
		{
			// Token: 0x06001E38 RID: 7736 RVA: 0x000E3A41 File Offset: 0x000E2041
			public BasedNormalizedName(Uri baseUri, string name) : base(baseUri, name)
			{
			}

			// Token: 0x06001E39 RID: 7737 RVA: 0x000E3AF4 File Offset: 0x000E20F4
			public override int GetHashCode()
			{
				return base.InternalGetHashCode(int.MaxValue);
			}

			// Token: 0x06001E3A RID: 7738 RVA: 0x000E3B01 File Offset: 0x000E2101
			public override bool Equals(object obj)
			{
				return base.InternalEquals(obj as FontFamilyIdentifier.BasedNormalizedName);
			}
		}
	}
}
