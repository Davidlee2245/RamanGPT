using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D6 RID: 726
	internal class LocalizedName
	{
		// Token: 0x06001EC0 RID: 7872 RVA: 0x000E5B44 File Offset: 0x000E4144
		internal LocalizedName(XmlLanguage language, string name) : this(language, name, language.GetEquivalentCulture().LCID)
		{
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000E5B59 File Offset: 0x000E4159
		internal LocalizedName(XmlLanguage language, string name, int originalLCID)
		{
			this._language = language;
			this._name = name;
			this._originalLCID = originalLCID;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x000E5B76 File Offset: 0x000E4176
		internal XmlLanguage Language
		{
			get
			{
				return this._language;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x000E5B7E File Offset: 0x000E417E
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000E5B86 File Offset: 0x000E4186
		internal int OriginalLCID
		{
			get
			{
				return this._originalLCID;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000E5B8E File Offset: 0x000E418E
		internal static IComparer<LocalizedName> NameComparer
		{
			get
			{
				return LocalizedName._nameComparer;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x000E5B95 File Offset: 0x000E4195
		internal static IComparer<LocalizedName> LanguageComparer
		{
			get
			{
				return LocalizedName._languageComparer;
			}
		}

		// Token: 0x040014DF RID: 5343
		private XmlLanguage _language;

		// Token: 0x040014E0 RID: 5344
		private string _name;

		// Token: 0x040014E1 RID: 5345
		private int _originalLCID;

		// Token: 0x040014E2 RID: 5346
		private static LocalizedName.NameComparerClass _nameComparer = new LocalizedName.NameComparerClass();

		// Token: 0x040014E3 RID: 5347
		private static LocalizedName.LanguageComparerClass _languageComparer = new LocalizedName.LanguageComparerClass();

		// Token: 0x020002D7 RID: 727
		private class NameComparerClass : IComparer<LocalizedName>
		{
			// Token: 0x06001EC8 RID: 7880 RVA: 0x000E5BB2 File Offset: 0x000E41B2
			int IComparer<LocalizedName>.Compare(LocalizedName x, LocalizedName y)
			{
				return Util.CompareOrdinalIgnoreCase(x._name, y._name);
			}
		}

		// Token: 0x020002D8 RID: 728
		private class LanguageComparerClass : IComparer<LocalizedName>
		{
			// Token: 0x06001ECA RID: 7882 RVA: 0x000E5BC5 File Offset: 0x000E41C5
			int IComparer<LocalizedName>.Compare(LocalizedName x, LocalizedName y)
			{
				return string.Compare(x._language.IetfLanguageTag, y._language.IetfLanguageTag, StringComparison.OrdinalIgnoreCase);
			}
		}
	}
}
