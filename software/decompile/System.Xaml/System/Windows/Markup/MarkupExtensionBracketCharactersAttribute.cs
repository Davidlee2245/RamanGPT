using System;

namespace System.Windows.Markup
{
	// Token: 0x02000097 RID: 151
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = false)]
	public sealed class MarkupExtensionBracketCharactersAttribute : Attribute
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x00032454 File Offset: 0x00031254
		public MarkupExtensionBracketCharactersAttribute(char openingBracket, char closingBracket)
		{
			this.OpeningBracket = openingBracket;
			this.ClosingBracket = closingBracket;
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0003246A File Offset: 0x0003126A
		public char OpeningBracket { get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00032472 File Offset: 0x00031272
		public char ClosingBracket { get; }
	}
}
