using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using MS.Internal.PresentationCore;

namespace System.Windows.Markup
{
	// Token: 0x02000139 RID: 313
	[TypeConverter(typeof(XmlLanguageConverter))]
	public class XmlLanguage
	{
		// Token: 0x0600101C RID: 4124 RVA: 0x000AF859 File Offset: 0x000ADE59
		private XmlLanguage(string lowercase)
		{
			this._lowerCaseTag = lowercase;
			this._equivalentCulture = null;
			this._specificCulture = null;
			this._compatibleCulture = null;
			this._specificity = -1;
			this._equivalentCultureFailed = false;
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x000AF88B File Offset: 0x000ADE8B
		public static XmlLanguage Empty
		{
			get
			{
				if (XmlLanguage._empty == null)
				{
					XmlLanguage._empty = XmlLanguage.GetLanguage(string.Empty);
				}
				return XmlLanguage._empty;
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x000AF8A8 File Offset: 0x000ADEA8
		public static XmlLanguage GetLanguage(string ietfLanguageTag)
		{
			if (ietfLanguageTag == null)
			{
				throw new ArgumentNullException("ietfLanguageTag");
			}
			string text = XmlLanguage.AsciiToLower(ietfLanguageTag);
			XmlLanguage xmlLanguage = (XmlLanguage)XmlLanguage._cache[text];
			if (xmlLanguage == null)
			{
				XmlLanguage.ValidateLowerCaseTag(text);
				object syncRoot = XmlLanguage._cache.SyncRoot;
				lock (syncRoot)
				{
					xmlLanguage = (XmlLanguage)XmlLanguage._cache[text];
					if (xmlLanguage == null)
					{
						xmlLanguage = (XmlLanguage._cache[text] = new XmlLanguage(text));
					}
				}
			}
			return xmlLanguage;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x000AF940 File Offset: 0x000ADF40
		public string IetfLanguageTag
		{
			get
			{
				return this._lowerCaseTag;
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x000AF948 File Offset: 0x000ADF48
		public override string ToString()
		{
			return this.IetfLanguageTag;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000AF950 File Offset: 0x000ADF50
		public CultureInfo GetEquivalentCulture()
		{
			if (this._equivalentCulture == null)
			{
				string text = this._lowerCaseTag;
				if (string.CompareOrdinal(text, "und") == 0)
				{
					text = string.Empty;
				}
				try
				{
					this._equivalentCulture = SafeSecurityHelper.GetCultureInfoByIetfLanguageTag(text);
				}
				catch (ArgumentException innerException)
				{
					this._equivalentCultureFailed = true;
					throw new InvalidOperationException(SR.Get("XmlLangGetCultureFailure", new object[]
					{
						text
					}), innerException);
				}
			}
			return this._equivalentCulture;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000AF9C8 File Offset: 0x000ADFC8
		public CultureInfo GetSpecificCulture()
		{
			if (this._specificCulture == null)
			{
				if (this._lowerCaseTag.Length == 0 || string.CompareOrdinal(this._lowerCaseTag, "und") == 0)
				{
					this._specificCulture = this.GetEquivalentCulture();
				}
				else
				{
					CultureInfo cultureInfo = this.GetCompatibleCulture();
					if (cultureInfo.IetfLanguageTag.Length == 0)
					{
						throw new InvalidOperationException(SR.Get("XmlLangGetSpecificCulture", new object[]
						{
							this._lowerCaseTag
						}));
					}
					if (!cultureInfo.IsNeutralCulture)
					{
						this._specificCulture = cultureInfo;
					}
					else
					{
						try
						{
							cultureInfo = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
							this._specificCulture = SafeSecurityHelper.GetCultureInfoByIetfLanguageTag(cultureInfo.IetfLanguageTag);
						}
						catch (ArgumentException innerException)
						{
							throw new InvalidOperationException(SR.Get("XmlLangGetSpecificCulture", new object[]
							{
								this._lowerCaseTag
							}), innerException);
						}
					}
				}
			}
			return this._specificCulture;
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000AFAAC File Offset: 0x000AE0AC
		[FriendAccessAllowed]
		internal CultureInfo GetCompatibleCulture()
		{
			if (this._compatibleCulture == null)
			{
				CultureInfo cultureInfo = null;
				if (!this.TryGetEquivalentCulture(out cultureInfo))
				{
					string text = this.IetfLanguageTag;
					do
					{
						text = XmlLanguage.Shorten(text);
						if (text == null)
						{
							cultureInfo = CultureInfo.InvariantCulture;
						}
						else
						{
							try
							{
								cultureInfo = SafeSecurityHelper.GetCultureInfoByIetfLanguageTag(text);
							}
							catch (ArgumentException)
							{
							}
						}
					}
					while (cultureInfo == null);
				}
				this._compatibleCulture = cultureInfo;
			}
			return this._compatibleCulture;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x000AFB14 File Offset: 0x000AE114
		[FriendAccessAllowed]
		internal bool RangeIncludes(XmlLanguage language)
		{
			return this.IsPrefixOf(language.IetfLanguageTag) || this.RangeIncludes(language.GetCompatibleCulture());
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x000AFB34 File Offset: 0x000AE134
		internal bool RangeIncludes(CultureInfo culture)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			for (int i = 0; i < 32; i++)
			{
				if (this.IsPrefixOf(culture.IetfLanguageTag))
				{
					return true;
				}
				CultureInfo parent = culture.Parent;
				if (parent == null || parent.Equals(CultureInfo.InvariantCulture) || parent == culture)
				{
					break;
				}
				culture = parent;
			}
			return false;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000AFB8C File Offset: 0x000AE18C
		internal int GetSpecificity()
		{
			if (this._specificity < 0)
			{
				CultureInfo compatibleCulture = this.GetCompatibleCulture();
				int num = XmlLanguage.GetSpecificity(compatibleCulture, 32);
				if (compatibleCulture != this._equivalentCulture)
				{
					num += XmlLanguage.GetSubtagCount(this._lowerCaseTag) - XmlLanguage.GetSubtagCount(compatibleCulture.IetfLanguageTag);
				}
				this._specificity = num;
			}
			return this._specificity;
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x000AFBE4 File Offset: 0x000AE1E4
		private static int GetSpecificity(CultureInfo culture, int maxDepth)
		{
			int result = 0;
			if (maxDepth != 0 && culture != null)
			{
				string ietfLanguageTag = culture.IetfLanguageTag;
				if (ietfLanguageTag.Length > 0)
				{
					result = Math.Max(XmlLanguage.GetSubtagCount(ietfLanguageTag), 1 + XmlLanguage.GetSpecificity(culture.Parent, maxDepth - 1));
				}
			}
			return result;
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x000AFC28 File Offset: 0x000AE228
		private static int GetSubtagCount(string languageTag)
		{
			int length = languageTag.Length;
			int num = 0;
			if (length > 0)
			{
				num = 1;
				for (int i = 0; i < length; i++)
				{
					if (languageTag[i] == '-')
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x000AFC60 File Offset: 0x000AE260
		internal XmlLanguage.MatchingLanguageCollection MatchingLanguages
		{
			get
			{
				return new XmlLanguage.MatchingLanguageCollection(this);
			}
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x000AFC68 File Offset: 0x000AE268
		private bool IsPrefixOf(string longTag)
		{
			string ietfLanguageTag = this.IetfLanguageTag;
			return longTag.StartsWith(ietfLanguageTag, StringComparison.OrdinalIgnoreCase) && (ietfLanguageTag.Length == 0 || ietfLanguageTag.Length == longTag.Length || longTag[ietfLanguageTag.Length] == '-');
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x000AFCB0 File Offset: 0x000AE2B0
		private bool TryGetEquivalentCulture(out CultureInfo culture)
		{
			culture = null;
			if (this._equivalentCulture == null && !this._equivalentCultureFailed)
			{
				try
				{
					this.GetEquivalentCulture();
				}
				catch (InvalidOperationException)
				{
				}
			}
			culture = this._equivalentCulture;
			return culture != null;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x000AFCFC File Offset: 0x000AE2FC
		private XmlLanguage PrefixLanguage
		{
			get
			{
				return XmlLanguage.GetLanguage(XmlLanguage.Shorten(this.IetfLanguageTag));
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x000AFD10 File Offset: 0x000AE310
		private static string Shorten(string languageTag)
		{
			if (languageTag.Length == 0)
			{
				return null;
			}
			int num = languageTag.Length - 1;
			while (languageTag[num] != '-' && num > 0)
			{
				num--;
			}
			return languageTag.Substring(0, num);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x000AFD50 File Offset: 0x000AE350
		private static void ValidateLowerCaseTag(string ietfLanguageTag)
		{
			if (ietfLanguageTag == null)
			{
				throw new ArgumentNullException("ietfLanguageTag");
			}
			if (ietfLanguageTag.Length > 0)
			{
				using (StringReader stringReader = new StringReader(ietfLanguageTag))
				{
					for (int num = XmlLanguage.ParseSubtag(ietfLanguageTag, stringReader, true); num != -1; num = XmlLanguage.ParseSubtag(ietfLanguageTag, stringReader, false))
					{
					}
				}
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x000AFDB0 File Offset: 0x000AE3B0
		private static int ParseSubtag(string ietfLanguageTag, StringReader reader, bool isPrimary)
		{
			int num = reader.Read();
			bool flag = XmlLanguage.IsLowerAlpha(num);
			if (!flag && !isPrimary)
			{
				flag = XmlLanguage.IsDigit(num);
			}
			if (!flag)
			{
				XmlLanguage.ThrowParseException(ietfLanguageTag);
			}
			int num2 = 1;
			for (;;)
			{
				num = reader.Read();
				num2++;
				flag = XmlLanguage.IsLowerAlpha(num);
				if (!flag && !isPrimary)
				{
					flag = XmlLanguage.IsDigit(num);
				}
				if (!flag)
				{
					if (num == -1 || num == 45)
					{
						break;
					}
					XmlLanguage.ThrowParseException(ietfLanguageTag);
				}
				else if (num2 > 8)
				{
					XmlLanguage.ThrowParseException(ietfLanguageTag);
				}
			}
			return num;
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x000AFE23 File Offset: 0x000AE423
		private static bool IsLowerAlpha(int c)
		{
			return c >= 97 && c <= 122;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x000AFE34 File Offset: 0x000AE434
		private static bool IsDigit(int c)
		{
			return c >= 48 && c <= 57;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x000AFE45 File Offset: 0x000AE445
		private static void ThrowParseException(string ietfLanguageTag)
		{
			throw new ArgumentException(SR.Get("XmlLangMalformed", new object[]
			{
				ietfLanguageTag
			}), "ietfLanguageTag");
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x000AFE68 File Offset: 0x000AE468
		private static string AsciiToLower(string tag)
		{
			int length = tag.Length;
			for (int i = 0; i < length; i++)
			{
				if (tag[i] > '\u007f')
				{
					XmlLanguage.ThrowParseException(tag);
				}
			}
			return tag.ToLowerInvariant();
		}

		// Token: 0x04000B79 RID: 2937
		private static Hashtable _cache = new Hashtable(10);

		// Token: 0x04000B7A RID: 2938
		private const int InitialDictionarySize = 10;

		// Token: 0x04000B7B RID: 2939
		private const int MaxCultureDepth = 32;

		// Token: 0x04000B7C RID: 2940
		private static XmlLanguage _empty = null;

		// Token: 0x04000B7D RID: 2941
		private readonly string _lowerCaseTag;

		// Token: 0x04000B7E RID: 2942
		private CultureInfo _equivalentCulture;

		// Token: 0x04000B7F RID: 2943
		private CultureInfo _specificCulture;

		// Token: 0x04000B80 RID: 2944
		private CultureInfo _compatibleCulture;

		// Token: 0x04000B81 RID: 2945
		private int _specificity;

		// Token: 0x04000B82 RID: 2946
		private bool _equivalentCultureFailed;

		// Token: 0x020002B6 RID: 694
		internal struct MatchingLanguageEnumerator : IEnumerator<XmlLanguage>, IEnumerator, IDisposable
		{
			// Token: 0x06001DC0 RID: 7616 RVA: 0x000E1882 File Offset: 0x000DFE82
			public MatchingLanguageEnumerator(XmlLanguage start)
			{
				this._start = start;
				this._current = start;
				this._pastEnd = false;
				this._atStart = true;
				this._maxCultureDepth = 32;
			}

			// Token: 0x06001DC1 RID: 7617 RVA: 0x000E18A8 File Offset: 0x000DFEA8
			public void Reset()
			{
				this._current = this._start;
				this._pastEnd = false;
				this._atStart = true;
				this._maxCultureDepth = 32;
			}

			// Token: 0x170005E2 RID: 1506
			// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000E18CC File Offset: 0x000DFECC
			public XmlLanguage Current
			{
				get
				{
					if (this._atStart)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_NotStarted"));
					}
					if (this._pastEnd)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_ReachedEnd"));
					}
					return this._current;
				}
			}

			// Token: 0x06001DC3 RID: 7619 RVA: 0x000E1904 File Offset: 0x000DFF04
			public bool MoveNext()
			{
				if (this._atStart)
				{
					this._atStart = false;
					return true;
				}
				if (this._current.IetfLanguageTag.Length == 0)
				{
					this._atStart = false;
					this._pastEnd = true;
					return false;
				}
				XmlLanguage prefixLanguage = this._current.PrefixLanguage;
				CultureInfo cultureInfo = null;
				if (this._maxCultureDepth > 0)
				{
					if (this._current.TryGetEquivalentCulture(out cultureInfo))
					{
						cultureInfo = cultureInfo.Parent;
					}
					else
					{
						cultureInfo = null;
					}
				}
				if (cultureInfo == null)
				{
					this._current = prefixLanguage;
					this._atStart = false;
					return true;
				}
				XmlLanguage language = XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag);
				if (language.IsPrefixOf(prefixLanguage.IetfLanguageTag))
				{
					this._current = prefixLanguage;
					this._atStart = false;
					return true;
				}
				this._maxCultureDepth--;
				this._current = language;
				this._atStart = false;
				return true;
			}

			// Token: 0x170005E3 RID: 1507
			// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x000E19CF File Offset: 0x000DFFCF
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06001DC5 RID: 7621 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x04001408 RID: 5128
			private readonly XmlLanguage _start;

			// Token: 0x04001409 RID: 5129
			private XmlLanguage _current;

			// Token: 0x0400140A RID: 5130
			private bool _atStart;

			// Token: 0x0400140B RID: 5131
			private bool _pastEnd;

			// Token: 0x0400140C RID: 5132
			private int _maxCultureDepth;
		}

		// Token: 0x020002B7 RID: 695
		internal struct MatchingLanguageCollection : IEnumerable<XmlLanguage>, IEnumerable
		{
			// Token: 0x06001DC6 RID: 7622 RVA: 0x000E19D7 File Offset: 0x000DFFD7
			public MatchingLanguageCollection(XmlLanguage start)
			{
				this._start = start;
			}

			// Token: 0x06001DC7 RID: 7623 RVA: 0x000E19E0 File Offset: 0x000DFFE0
			public XmlLanguage.MatchingLanguageEnumerator GetEnumerator()
			{
				return new XmlLanguage.MatchingLanguageEnumerator(this._start);
			}

			// Token: 0x06001DC8 RID: 7624 RVA: 0x000E19ED File Offset: 0x000DFFED
			IEnumerator<XmlLanguage> IEnumerable<XmlLanguage>.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06001DC9 RID: 7625 RVA: 0x000E19ED File Offset: 0x000DFFED
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0400140D RID: 5133
			private XmlLanguage _start;
		}
	}
}
