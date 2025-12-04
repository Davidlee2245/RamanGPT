using System;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001B7 RID: 439
	internal static class NameValidationHelper
	{
		// Token: 0x0600111F RID: 4383 RVA: 0x0005E0E8 File Offset: 0x0005C6E8
		[FriendAccessAllowed]
		internal static bool NameValidationCallback(object candidateName)
		{
			string text = candidateName as string;
			if (text != null)
			{
				return NameValidationHelper.IsValidIdentifierName(text);
			}
			return candidateName == null;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0005E10C File Offset: 0x0005C70C
		[FriendAccessAllowed]
		internal static bool IsValidIdentifierName(string name)
		{
			for (int i = 0; i < name.Length; i++)
			{
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(name[i]);
				bool flag = unicodeCategory == UnicodeCategory.UppercaseLetter || unicodeCategory == UnicodeCategory.LowercaseLetter || unicodeCategory == UnicodeCategory.TitlecaseLetter || unicodeCategory == UnicodeCategory.OtherLetter || unicodeCategory == UnicodeCategory.LetterNumber || name[i] == '_';
				bool flag2 = unicodeCategory == UnicodeCategory.NonSpacingMark || unicodeCategory == UnicodeCategory.SpacingCombiningMark || unicodeCategory == UnicodeCategory.ModifierLetter || unicodeCategory == UnicodeCategory.DecimalDigitNumber;
				if (i == 0)
				{
					if (!flag)
					{
						return false;
					}
				}
				else if (!flag && !flag2)
				{
					return false;
				}
			}
			return true;
		}
	}
}
