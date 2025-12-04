using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200057F RID: 1407
	internal sealed class DefaultDocumentList
	{
		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x000B5454 File Offset: 0x000B3654
		public string Name { get; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x000B545C File Offset: 0x000B365C
		public DsDocumentInfo[] Documents
		{
			get
			{
				return this.files.ToArray();
			}
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000B5469 File Offset: 0x000B3669
		public DefaultDocumentList(string name)
		{
			this.Name = name;
			this.files = new List<DsDocumentInfo>();
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000B5484 File Offset: 0x000B3684
		public DefaultDocumentList(string name, IEnumerable<DsDocumentInfo> asmNames)
		{
			this.Name = name;
			this.files = new List<DsDocumentInfo>(asmNames);
			this.files.Sort((DsDocumentInfo a, DsDocumentInfo b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000B54D4 File Offset: 0x000B36D4
		public void Add(DsDocumentInfo file)
		{
			this.files.Add(file);
		}

		// Token: 0x04001120 RID: 4384
		private readonly List<DsDocumentInfo> files;
	}
}
