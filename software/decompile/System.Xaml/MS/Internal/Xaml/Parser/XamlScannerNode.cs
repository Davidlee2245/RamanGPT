using System;
using System.Diagnostics;
using System.Xaml;
using System.Xml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D3 RID: 211
	[DebuggerDisplay("{NodeType}")]
	internal class XamlScannerNode
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x0003A004 File Offset: 0x00038E04
		public XamlScannerNode(IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				this.LineNumber = lineInfo.LineNumber;
				this.LinePosition = lineInfo.LinePosition;
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0003A027 File Offset: 0x00038E27
		public XamlScannerNode(XamlAttribute attr)
		{
			this.LineNumber = attr.LineNumber;
			this.LinePosition = attr.LinePosition;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0003A047 File Offset: 0x00038E47
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0003A04F File Offset: 0x00038E4F
		public ScannerNodeType NodeType { get; set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0003A058 File Offset: 0x00038E58
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0003A060 File Offset: 0x00038E60
		public XamlType Type { get; set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0003A069 File Offset: 0x00038E69
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x0003A071 File Offset: 0x00038E71
		public string TypeNamespace { get; set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0003A07A File Offset: 0x00038E7A
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0003A082 File Offset: 0x00038E82
		public XamlMember PropertyAttribute { get; set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003A08B File Offset: 0x00038E8B
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x0003A093 File Offset: 0x00038E93
		public XamlText PropertyAttributeText { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0003A09C File Offset: 0x00038E9C
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x0003A0A4 File Offset: 0x00038EA4
		public bool IsCtorForcingMember { get; set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0003A0AD File Offset: 0x00038EAD
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x0003A0B5 File Offset: 0x00038EB5
		public XamlMember PropertyElement { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0003A0BE File Offset: 0x00038EBE
		// (set) Token: 0x06000963 RID: 2403 RVA: 0x0003A0C6 File Offset: 0x00038EC6
		public bool IsEmptyTag { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0003A0CF File Offset: 0x00038ECF
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x0003A0D7 File Offset: 0x00038ED7
		public XamlText TextContent { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0003A0E0 File Offset: 0x00038EE0
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0003A0E8 File Offset: 0x00038EE8
		public bool IsXDataText { get; set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0003A0F1 File Offset: 0x00038EF1
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x0003A0F9 File Offset: 0x00038EF9
		public string Prefix { get; set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x0003A102 File Offset: 0x00038F02
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x0003A10A File Offset: 0x00038F0A
		public int LineNumber { get; private set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0003A113 File Offset: 0x00038F13
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0003A11B File Offset: 0x00038F1B
		public int LinePosition { get; private set; }
	}
}
