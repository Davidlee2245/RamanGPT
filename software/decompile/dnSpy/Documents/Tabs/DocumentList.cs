using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using System.Xml;
using dnlib.DotNet;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000584 RID: 1412
	internal sealed class DocumentList
	{
		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000B5E3B File Offset: 0x000B403B
		public string Name { get; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002C9B RID: 11419 RVA: 0x000B5E43 File Offset: 0x000B4043
		public List<DsDocumentInfo> Documents { get; }

		// Token: 0x06002C9C RID: 11420 RVA: 0x000B5E4B File Offset: 0x000B404B
		public DocumentList(string name)
		{
			this.Documents = new List<DsDocumentInfo>();
			this.Name = name;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000B5E65 File Offset: 0x000B4065
		public DocumentList(DefaultDocumentList defaultList)
		{
			this.Documents = new List<DsDocumentInfo>(defaultList.Documents);
			this.Name = defaultList.Name;
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x000B5E8C File Offset: 0x000B408C
		public static DocumentList Create(ISettingsSection section)
		{
			DocumentList documentList = new DocumentList(section.Attribute<string>("name"));
			ISettingsSection[] array = section.SectionsWithName("File");
			for (int i = 0; i < array.Length; i++)
			{
				DsDocumentInfo? info = DsDocumentInfoSerializer.TryLoad(array[i]);
				if (info != null)
				{
					documentList.Documents.Add(info.Value);
				}
			}
			return documentList;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x000B5EEC File Offset: 0x000B40EC
		public void Save(ISettingsSection section)
		{
			section.Attribute<string>("name", this.Name);
			foreach (DsDocumentInfo info in this.Documents)
			{
				DsDocumentInfoSerializer.Save(section.CreateSection("File"), info);
			}
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x000B5F5C File Offset: 0x000B415C
		public void Update(IEnumerable<IDsDocument> documents)
		{
			this.Documents.Clear();
			foreach (IDsDocument d in documents)
			{
				if (!d.IsAutoLoaded)
				{
					DsDocumentInfo? info = d.SerializedDocument;
					if (info != null)
					{
						this.Documents.Add(info.Value);
					}
				}
			}
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000B5FD4 File Offset: 0x000B41D4
		private void AddDocument(Assembly asm)
		{
			this.Documents.Add(DsDocumentInfo.CreateDocument(asm.Location));
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000B5FEC File Offset: 0x000B41EC
		public void AddDefaultDocuments()
		{
			this.AddDocument(typeof(int).Assembly);
			this.AddDocument(typeof(Uri).Assembly);
			this.AddDocument(typeof(Enumerable).Assembly);
			this.AddDocument(typeof(XmlDocument).Assembly);
			this.AddDocument(typeof(MarkupExtension).Assembly);
			this.AddDocument(typeof(Rect).Assembly);
			this.AddDocument(typeof(UIElement).Assembly);
			this.AddDocument(typeof(FrameworkElement).Assembly);
			this.AddDocument(typeof(ModuleDefMD).Assembly);
			this.AddDocument(base.GetType().Assembly);
		}

		// Token: 0x04001126 RID: 4390
		public const string DEFAULT_NAME = "(Default)";

		// Token: 0x04001127 RID: 4391
		private const string DOCUMENTLIST_NAME_ATTR = "name";

		// Token: 0x04001128 RID: 4392
		private const string DOCUMENT_SECTION = "File";
	}
}
