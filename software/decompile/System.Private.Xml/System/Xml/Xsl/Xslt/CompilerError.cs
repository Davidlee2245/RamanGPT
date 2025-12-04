using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200040A RID: 1034
	internal class CompilerError
	{
		// Token: 0x06002A80 RID: 10880 RVA: 0x00147E30 File Offset: 0x00146A30
		public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
		{
			this.Line = line;
			this.Column = column;
			this.ErrorNumber = errorNumber;
			this.ErrorText = errorText;
			this.FileName = fileName;
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x00147E5D File Offset: 0x00146A5D
		// (set) Token: 0x06002A82 RID: 10882 RVA: 0x00147E65 File Offset: 0x00146A65
		public int Line { get; set; }

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002A83 RID: 10883 RVA: 0x00147E6E File Offset: 0x00146A6E
		// (set) Token: 0x06002A84 RID: 10884 RVA: 0x00147E76 File Offset: 0x00146A76
		public int Column { get; set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x00147E7F File Offset: 0x00146A7F
		// (set) Token: 0x06002A86 RID: 10886 RVA: 0x00147E87 File Offset: 0x00146A87
		public string ErrorNumber { get; set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002A87 RID: 10887 RVA: 0x00147E90 File Offset: 0x00146A90
		// (set) Token: 0x06002A88 RID: 10888 RVA: 0x00147E98 File Offset: 0x00146A98
		public string ErrorText { get; set; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x00147EA1 File Offset: 0x00146AA1
		// (set) Token: 0x06002A8A RID: 10890 RVA: 0x00147EA9 File Offset: 0x00146AA9
		public bool IsWarning { get; set; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002A8B RID: 10891 RVA: 0x00147EB2 File Offset: 0x00146AB2
		// (set) Token: 0x06002A8C RID: 10892 RVA: 0x00147EBA File Offset: 0x00146ABA
		public string FileName { get; set; }
	}
}
