using System;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000054 RID: 84
	internal abstract class TaggerClassificationTypes
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0001072A File Offset: 0x0000E92A
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00010732 File Offset: 0x0000E932
		public ClassificationTag Attribute { get; protected set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0001073B File Offset: 0x0000E93B
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00010743 File Offset: 0x0000E943
		public ClassificationTag AttributeQuotes { get; protected set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0001074C File Offset: 0x0000E94C
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00010754 File Offset: 0x0000E954
		public ClassificationTag AttributeValue { get; protected set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0001075D File Offset: 0x0000E95D
		// (set) Token: 0x060002EF RID: 751 RVA: 0x00010765 File Offset: 0x0000E965
		public ClassificationTag AttributeValueXaml { get; protected set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001076E File Offset: 0x0000E96E
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x00010776 File Offset: 0x0000E976
		public ClassificationTag CDataSection { get; protected set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0001077F File Offset: 0x0000E97F
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00010787 File Offset: 0x0000E987
		public ClassificationTag Comment { get; protected set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00010790 File Offset: 0x0000E990
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00010798 File Offset: 0x0000E998
		public ClassificationTag Delimiter { get; protected set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x000107A1 File Offset: 0x0000E9A1
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x000107A9 File Offset: 0x0000E9A9
		public ClassificationTag Keyword { get; protected set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x000107B2 File Offset: 0x0000E9B2
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x000107BA File Offset: 0x0000E9BA
		public ClassificationTag Name { get; protected set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000107C3 File Offset: 0x0000E9C3
		// (set) Token: 0x060002FB RID: 763 RVA: 0x000107CB File Offset: 0x0000E9CB
		public ClassificationTag ProcessingInstruction { get; protected set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000107D4 File Offset: 0x0000E9D4
		// (set) Token: 0x060002FD RID: 765 RVA: 0x000107DC File Offset: 0x0000E9DC
		public ClassificationTag Text { get; protected set; }
	}
}
