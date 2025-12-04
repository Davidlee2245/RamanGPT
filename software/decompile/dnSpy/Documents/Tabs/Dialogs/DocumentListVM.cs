using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065A RID: 1626
	internal sealed class DocumentListVM : ViewModelBase
	{
		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x000C6FE3 File Offset: 0x000C51E3
		public object NameObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x000C6FE6 File Offset: 0x000C51E6
		public object DocumentCountObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06003124 RID: 12580 RVA: 0x000C6FE9 File Offset: 0x000C51E9
		public string Name
		{
			get
			{
				return DocumentListVM.Filter(this.DocumentList.Name);
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06003125 RID: 12581 RVA: 0x000C6FFB File Offset: 0x000C51FB
		public int DocumentCount
		{
			get
			{
				return this.DocumentList.Documents.Count;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x000C700D File Offset: 0x000C520D
		public OpenDocumentListVM Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x000C7015 File Offset: 0x000C5215
		public DocumentList DocumentList { get; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06003128 RID: 12584 RVA: 0x000C701D File Offset: 0x000C521D
		public bool IsExistingList { get; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x000C7025 File Offset: 0x000C5225
		public bool IsUserList { get; }

		// Token: 0x0600312A RID: 12586 RVA: 0x000C702D File Offset: 0x000C522D
		public DocumentListVM(OpenDocumentListVM owner, DocumentList documentList, bool isExistingList, bool isUserList)
		{
			this.owner = owner;
			this.DocumentList = documentList;
			this.IsExistingList = isExistingList;
			this.IsUserList = isUserList;
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000C7052 File Offset: 0x000C5252
		private static string Filter(string s)
		{
			if (s == null)
			{
				return string.Empty;
			}
			if (s.Length > 512)
			{
				s = s.Substring(0, 512);
			}
			return s;
		}

		// Token: 0x040012D9 RID: 4825
		private readonly OpenDocumentListVM owner;
	}
}
