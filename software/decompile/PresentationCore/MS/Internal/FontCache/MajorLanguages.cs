using System;
using System.Globalization;

namespace MS.Internal.FontCache
{
	// Token: 0x020002E0 RID: 736
	internal static class MajorLanguages
	{
		// Token: 0x06001EF8 RID: 7928 RVA: 0x000E661C File Offset: 0x000E4C1C
		internal static bool Contains(ScriptTags script, LanguageTags langSys)
		{
			for (int i = 0; i < MajorLanguages.majorLanguages.Length; i++)
			{
				if (script == MajorLanguages.majorLanguages[i].Script && (langSys == LanguageTags.Default || langSys == MajorLanguages.majorLanguages[i].LangSys))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000E666C File Offset: 0x000E4C6C
		internal static bool Contains(CultureInfo culture)
		{
			if (culture == null)
			{
				return false;
			}
			if (culture == CultureInfo.InvariantCulture)
			{
				return true;
			}
			for (int i = 0; i < MajorLanguages.majorLanguages.Length; i++)
			{
				if (MajorLanguages.majorLanguages[i].Culture.Equals(culture) || MajorLanguages.majorLanguages[i].Culture.Equals(culture.Parent))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400151B RID: 5403
		private static readonly MajorLanguages.MajorLanguageDesc[] majorLanguages = new MajorLanguages.MajorLanguageDesc[]
		{
			new MajorLanguages.MajorLanguageDesc(new CultureInfo("en"), ScriptTags.Latin, LanguageTags.English),
			new MajorLanguages.MajorLanguageDesc(new CultureInfo("de"), ScriptTags.Latin, LanguageTags.German),
			new MajorLanguages.MajorLanguageDesc(new CultureInfo("ja"), ScriptTags.CJKIdeographic, LanguageTags.Japanese),
			new MajorLanguages.MajorLanguageDesc(new CultureInfo("ja"), ScriptTags.Hiragana, LanguageTags.Japanese)
		};

		// Token: 0x020002E2 RID: 738
		private struct MajorLanguageDesc
		{
			// Token: 0x06001EFB RID: 7931 RVA: 0x000E676C File Offset: 0x000E4D6C
			internal MajorLanguageDesc(CultureInfo culture, ScriptTags script, LanguageTags langSys)
			{
				this.Culture = culture;
				this.Script = script;
				this.LangSys = langSys;
			}

			// Token: 0x0400151C RID: 5404
			internal readonly CultureInfo Culture;

			// Token: 0x0400151D RID: 5405
			internal readonly ScriptTags Script;

			// Token: 0x0400151E RID: 5406
			internal readonly LanguageTags LangSys;
		}
	}
}
