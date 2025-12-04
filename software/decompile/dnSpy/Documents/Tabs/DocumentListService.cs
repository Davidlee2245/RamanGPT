using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000587 RID: 1415
	[Export]
	internal sealed class DocumentListService
	{
		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000B66B2 File Offset: 0x000B48B2
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x000B66F4 File Offset: 0x000B48F4
		public DocumentList SelectedDocumentList
		{
			get
			{
				if (this.documentsList.Count == 0)
				{
					this.CreateDefaultList();
				}
				if (this.selectedIndex >= this.documentsList.Count)
				{
					this.selectedIndex = 0;
				}
				return this.documentsList[this.selectedIndex];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int index = this.documentsList.IndexOf(value);
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				this.selectedIndex = index;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x000B672D File Offset: 0x000B492D
		public DocumentList[] DocumentLists
		{
			get
			{
				return this.documentsList.ToArray();
			}
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000B673A File Offset: 0x000B493A
		private DocumentListService()
		{
			this.documentsList = new List<DocumentList>();
			this.selectedIndex = -1;
			this.hasLoaded = false;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000B675C File Offset: 0x000B495C
		private void CreateDefaultList()
		{
			DocumentList fl = new DocumentList("(Default)");
			fl.AddDefaultDocuments();
			this.documentsList.Add(fl);
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000B6788 File Offset: 0x000B4988
		private int IndexOf(string name)
		{
			for (int i = 0; i < this.documentsList.Count; i++)
			{
				if (StringComparer.Ordinal.Equals(this.documentsList[i].Name, name))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000B67CC File Offset: 0x000B49CC
		private void SelectList(string name)
		{
			this.selectedIndex = this.IndexOf(name);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000B67DC File Offset: 0x000B49DC
		public void Load(ISettingsSection section)
		{
			string listName = section.Attribute<string>("name");
			HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
			ISettingsSection[] array = section.SectionsWithName("FileList");
			for (int i = 0; i < array.Length; i++)
			{
				DocumentList documentList = DocumentList.Create(array[i]);
				if (!names.Contains(documentList.Name))
				{
					this.documentsList.Add(documentList);
				}
			}
			this.hasLoaded = true;
			this.SelectList(listName);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000B6850 File Offset: 0x000B4A50
		public void Save(ISettingsSection section)
		{
			section.Attribute<string>("name", this.SelectedDocumentList.Name);
			foreach (DocumentList documentList in this.documentsList)
			{
				documentList.Save(section.CreateSection("FileList"));
			}
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000B68C4 File Offset: 0x000B4AC4
		public bool Remove(DocumentList documentList)
		{
			if (documentList == this.SelectedDocumentList)
			{
				return false;
			}
			DocumentList selected = this.SelectedDocumentList;
			this.documentsList.Remove(documentList);
			this.selectedIndex = this.documentsList.IndexOf(selected);
			return true;
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000B6903 File Offset: 0x000B4B03
		public void Add(DocumentList documentList)
		{
			if (this.documentsList.Contains(documentList))
			{
				return;
			}
			this.documentsList.Add(documentList);
		}

		// Token: 0x04001131 RID: 4401
		private const string CURRENT_LIST_ATTR = "name";

		// Token: 0x04001132 RID: 4402
		private const string DOCUMENT_LIST_SECTION = "FileList";

		// Token: 0x04001133 RID: 4403
		private int selectedIndex;

		// Token: 0x04001134 RID: 4404
		private readonly List<DocumentList> documentsList;

		// Token: 0x04001135 RID: 4405
		private bool hasLoaded;
	}
}
