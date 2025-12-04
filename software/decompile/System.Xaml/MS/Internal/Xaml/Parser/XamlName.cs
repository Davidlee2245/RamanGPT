using System;
using System.Globalization;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000CD RID: 205
	internal abstract class XamlName
	{
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x000387A2 File Offset: 0x000375A2
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x000387AA File Offset: 0x000375AA
		public string Name { get; protected set; }

		// Token: 0x060008E7 RID: 2279 RVA: 0x000387B3 File Offset: 0x000375B3
		protected XamlName() : this(string.Empty)
		{
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000387C0 File Offset: 0x000375C0
		public XamlName(string name)
		{
			this.Name = name;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x000387CF File Offset: 0x000375CF
		public XamlName(string prefix, string name)
		{
			this.Name = name;
			this._prefix = (prefix ?? string.Empty);
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060008EA RID: 2282
		public abstract string ScopedName { get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x000387EE File Offset: 0x000375EE
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x000387F6 File Offset: 0x000375F6
		public string Namespace
		{
			get
			{
				return this._namespace;
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000387FE File Offset: 0x000375FE
		public static bool ContainsDot(string name)
		{
			return name.Contains(".");
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0003880C File Offset: 0x0003760C
		public static bool IsValidXamlName(string name)
		{
			if (name.Length == 0)
			{
				return false;
			}
			if (!XamlName.IsValidNameStartChar(name[0]))
			{
				return false;
			}
			for (int i = 1; i < name.Length; i++)
			{
				if (!XamlName.IsValidNameChar(name[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00038855 File Offset: 0x00037655
		public static bool IsValidNameStartChar(char ch)
		{
			return char.IsLetter(ch) || ch == '_';
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00038868 File Offset: 0x00037668
		public static bool IsValidNameChar(char ch)
		{
			if (XamlName.IsValidNameStartChar(ch) || char.IsDigit(ch))
			{
				return true;
			}
			UnicodeCategory unicodeCategory = char.GetUnicodeCategory(ch);
			return unicodeCategory == UnicodeCategory.NonSpacingMark || unicodeCategory == UnicodeCategory.SpacingCombiningMark;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00038899 File Offset: 0x00037699
		public static bool IsValidQualifiedNameChar(char ch)
		{
			return ch == '.' || XamlName.IsValidNameChar(ch);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000388A8 File Offset: 0x000376A8
		public static bool IsValidQualifiedNameCharPlus(char ch)
		{
			return XamlName.IsValidQualifiedNameChar(ch) || ch == '+';
		}

		// Token: 0x0400045B RID: 1115
		public const char PlusSign = '+';

		// Token: 0x0400045C RID: 1116
		public const char UnderScore = '_';

		// Token: 0x0400045D RID: 1117
		public const char Dot = '.';

		// Token: 0x0400045F RID: 1119
		protected string _prefix;

		// Token: 0x04000460 RID: 1120
		protected string _namespace;
	}
}
