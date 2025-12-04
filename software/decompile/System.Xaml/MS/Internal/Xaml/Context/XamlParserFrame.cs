using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xaml;
using MS.Internal.Xaml.Parser;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E4 RID: 228
	internal class XamlParserFrame : XamlCommonFrame
	{
		// Token: 0x06000AB7 RID: 2743 RVA: 0x0003CE28 File Offset: 0x0003BC28
		public override void Reset()
		{
			base.Reset();
			this.PreviousChildType = null;
			this.CtorArgCount = 0;
			this.ForcedToUseConstructor = false;
			this.InCollectionFromMember = false;
			this.InImplicitArray = false;
			this.InContainerDirective = false;
			this.TypeNamespace = null;
			this.LongestConstructorOfCurrentMarkupExtensionType = null;
			this.EscapeCharacterMapForMarkupExtension = null;
			this.BracketModeParseParameters = null;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x0003CE81 File Offset: 0x0003BC81
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x0003CE89 File Offset: 0x0003BC89
		public XamlType PreviousChildType { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x0003CE92 File Offset: 0x0003BC92
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x0003CE9A File Offset: 0x0003BC9A
		public int CtorArgCount { get; set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0003CEA3 File Offset: 0x0003BCA3
		// (set) Token: 0x06000ABD RID: 2749 RVA: 0x0003CEAB File Offset: 0x0003BCAB
		public bool ForcedToUseConstructor { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0003CEB4 File Offset: 0x0003BCB4
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x0003CEBC File Offset: 0x0003BCBC
		public bool InCollectionFromMember { get; set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0003CEC5 File Offset: 0x0003BCC5
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x0003CECD File Offset: 0x0003BCCD
		public bool InImplicitArray { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0003CED6 File Offset: 0x0003BCD6
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x0003CEDE File Offset: 0x0003BCDE
		public bool InContainerDirective { get; set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0003CEE7 File Offset: 0x0003BCE7
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x0003CEEF File Offset: 0x0003BCEF
		public string TypeNamespace { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0003CEF8 File Offset: 0x0003BCF8
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x0003CF00 File Offset: 0x0003BD00
		public ParameterInfo[] LongestConstructorOfCurrentMarkupExtensionType { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0003CF09 File Offset: 0x0003BD09
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0003CF11 File Offset: 0x0003BD11
		public Dictionary<string, SpecialBracketCharacters> EscapeCharacterMapForMarkupExtension { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x0003CF1A File Offset: 0x0003BD1A
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x0003CF22 File Offset: 0x0003BD22
		public BracketModeParseParameters BracketModeParseParameters { get; set; }
	}
}
