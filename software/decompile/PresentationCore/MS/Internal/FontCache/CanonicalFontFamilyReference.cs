using System;

namespace MS.Internal.FontCache
{
	// Token: 0x02000147 RID: 327
	internal sealed class CanonicalFontFamilyReference
	{
		// Token: 0x06001135 RID: 4405 RVA: 0x000B2340 File Offset: 0x000B0940
		public static CanonicalFontFamilyReference Create(Uri baseUri, string normalizedString)
		{
			string text;
			string stringToUnescape;
			if (CanonicalFontFamilyReference.SplitFontFamilyReference(normalizedString, out text, out stringToUnescape))
			{
				Uri uri = null;
				string text2 = null;
				bool flag = false;
				if (text == null || Util.IsReferenceToWindowsFonts(text))
				{
					text2 = text;
					flag = true;
				}
				else if (Uri.TryCreate(text, UriKind.Absolute, out uri))
				{
					flag = Util.IsSupportedSchemeForAbsoluteFontFamilyUri(uri);
				}
				else if (baseUri != null && Util.IsEnumerableFontUriScheme(baseUri))
				{
					flag = Uri.TryCreate(baseUri, text, out uri);
				}
				if (flag)
				{
					string familyName = Uri.UnescapeDataString(stringToUnescape);
					if (text2 != null)
					{
						return new CanonicalFontFamilyReference(text2, familyName);
					}
					return new CanonicalFontFamilyReference(uri, familyName);
				}
			}
			return CanonicalFontFamilyReference._unresolved;
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x000B23C9 File Offset: 0x000B09C9
		public static CanonicalFontFamilyReference Unresolved
		{
			get
			{
				return CanonicalFontFamilyReference._unresolved;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x000B23D0 File Offset: 0x000B09D0
		public string FamilyName
		{
			get
			{
				return this._familyName;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x000B23D8 File Offset: 0x000B09D8
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x000B23E0 File Offset: 0x000B09E0
		public string EscapedFileName { get; private set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x000B23E9 File Offset: 0x000B09E9
		public Uri LocationUri
		{
			get
			{
				return this._absoluteLocationUri;
			}
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000B23F1 File Offset: 0x000B09F1
		public bool Equals(CanonicalFontFamilyReference other)
		{
			return other != null && other._absoluteLocationUri == this._absoluteLocationUri && other.EscapedFileName == this.EscapedFileName && other._familyName == this._familyName;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000B242F File Offset: 0x000B0A2F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as CanonicalFontFamilyReference);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000B2440 File Offset: 0x000B0A40
		public override int GetHashCode()
		{
			if (this._absoluteLocationUri == null && this.EscapedFileName == null)
			{
				return this._familyName.GetHashCode();
			}
			return HashFn.HashScramble(HashFn.HashMultiply((this._absoluteLocationUri != null) ? this._absoluteLocationUri.GetHashCode() : this.EscapedFileName.GetHashCode()) + this._familyName.GetHashCode());
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000B24AB File Offset: 0x000B0AAB
		private CanonicalFontFamilyReference(string escapedFileName, string familyName)
		{
			this.EscapedFileName = escapedFileName;
			this._familyName = familyName;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x000B24C1 File Offset: 0x000B0AC1
		private CanonicalFontFamilyReference(Uri absoluteLocationUri, string familyName)
		{
			this._absoluteLocationUri = absoluteLocationUri;
			this._familyName = familyName;
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x000B24D8 File Offset: 0x000B0AD8
		private static bool SplitFontFamilyReference(string normalizedString, out string locationString, out string escapedFamilyName)
		{
			int num;
			if (normalizedString[0] == '#')
			{
				locationString = null;
				num = 1;
			}
			else
			{
				int num2 = normalizedString.IndexOf('#');
				locationString = normalizedString.Substring(0, num2);
				num = num2 + 1;
			}
			if (num < normalizedString.Length)
			{
				escapedFamilyName = normalizedString.Substring(num);
				return true;
			}
			escapedFamilyName = null;
			return false;
		}

		// Token: 0x04000BB0 RID: 2992
		private Uri _absoluteLocationUri;

		// Token: 0x04000BB1 RID: 2993
		private string _familyName;

		// Token: 0x04000BB2 RID: 2994
		private static readonly CanonicalFontFamilyReference _unresolved = new CanonicalFontFamilyReference(null, string.Empty);
	}
}
