using System;
using System.Xaml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D4 RID: 212
	internal class XamlScannerFrame
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0003A124 File Offset: 0x00038F24
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0003A12C File Offset: 0x00038F2C
		public XamlType XamlType { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0003A135 File Offset: 0x00038F35
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0003A13D File Offset: 0x00038F3D
		public XamlMember XamlProperty { get; set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0003A146 File Offset: 0x00038F46
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0003A14E File Offset: 0x00038F4E
		public bool XmlSpacePreserve { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0003A157 File Offset: 0x00038F57
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0003A15F File Offset: 0x00038F5F
		public bool InContent { get; set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0003A168 File Offset: 0x00038F68
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0003A170 File Offset: 0x00038F70
		public string TypeNamespace { get; set; }

		// Token: 0x06000978 RID: 2424 RVA: 0x0003A179 File Offset: 0x00038F79
		public XamlScannerFrame(XamlType xamlType, string ns)
		{
			this.XamlType = xamlType;
			this.TypeNamespace = ns;
		}
	}
}
