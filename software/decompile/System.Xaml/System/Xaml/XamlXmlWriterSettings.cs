using System;

namespace System.Xaml
{
	// Token: 0x02000052 RID: 82
	public class XamlXmlWriterSettings : XamlWriterSettings
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000281E4 File Offset: 0x00026FE4
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x000281EC File Offset: 0x00026FEC
		public bool AssumeValidInput { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x000281F5 File Offset: 0x00026FF5
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x000281FD File Offset: 0x00026FFD
		public bool CloseOutput { get; set; }

		// Token: 0x06000406 RID: 1030 RVA: 0x00028206 File Offset: 0x00027006
		public XamlXmlWriterSettings Copy()
		{
			return new XamlXmlWriterSettings
			{
				AssumeValidInput = this.AssumeValidInput,
				CloseOutput = this.CloseOutput
			};
		}
	}
}
