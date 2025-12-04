using System;
using System.Collections.Generic;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C8 RID: 200
	internal class BracketModeParseParameters
	{
		// Token: 0x060008C6 RID: 2246 RVA: 0x0003834C File Offset: 0x0003714C
		internal BracketModeParseParameters(XamlParserContext context)
		{
			this.CurrentConstructorParam = 0;
			this.IsBracketEscapeMode = false;
			this.BracketCharacterStack = new Stack<char>();
			if (context.CurrentLongestConstructorOfMarkupExtension != null)
			{
				this.IsConstructorParsingMode = (context.CurrentLongestConstructorOfMarkupExtension.Length != 0);
				this.MaxConstructorParams = context.CurrentLongestConstructorOfMarkupExtension.Length;
				return;
			}
			this.IsConstructorParsingMode = false;
			this.MaxConstructorParams = 0;
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x000383AD File Offset: 0x000371AD
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x000383B5 File Offset: 0x000371B5
		internal int CurrentConstructorParam { get; set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x000383BE File Offset: 0x000371BE
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x000383C6 File Offset: 0x000371C6
		internal int MaxConstructorParams { get; set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x000383CF File Offset: 0x000371CF
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x000383D7 File Offset: 0x000371D7
		internal bool IsConstructorParsingMode { get; set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x000383E0 File Offset: 0x000371E0
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x000383E8 File Offset: 0x000371E8
		internal bool IsBracketEscapeMode { get; set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x000383F1 File Offset: 0x000371F1
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x000383F9 File Offset: 0x000371F9
		internal Stack<char> BracketCharacterStack { get; set; }
	}
}
