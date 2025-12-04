using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000514 RID: 1300
	[Export(typeof(AssemblyExplorerMostRecentlyUsedList))]
	internal sealed class AssemblyExplorerMostRecentlyUsedListImpl : AssemblyExplorerMostRecentlyUsedList
	{
		// Token: 0x060029DD RID: 10717 RVA: 0x000ADA6C File Offset: 0x000ABC6C
		[ImportingConstructor]
		private AssemblyExplorerMostRecentlyUsedListImpl(ISettingsService settingsService)
		{
			this.fileList = new List<string>(30);
			this.fileSection = settingsService.GetOrCreateSection(AssemblyExplorerMostRecentlyUsedListImpl.SETTINGS_GUID);
			foreach (ISettingsSection fileSect in this.fileSection.SectionsWithName("file"))
			{
				if (this.fileList.Count == 30)
				{
					break;
				}
				string name = fileSect.Attribute<string>("name");
				if (name != null)
				{
					this.fileList.Add(name);
				}
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x000ADAEA File Offset: 0x000ABCEA
		public override string[] RecentFiles
		{
			get
			{
				return this.fileList.ToArray();
			}
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x000ADAF8 File Offset: 0x000ABCF8
		public override void Add(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return;
			}
			int index = this.GetIndexOf(filename);
			if (index >= 0)
			{
				this.fileList.RemoveAt(index);
			}
			if (this.fileList.Count == 30)
			{
				this.fileList.RemoveAt(this.fileList.Count - 1);
			}
			this.fileList.Insert(0, filename);
			this.Save();
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x000ADB60 File Offset: 0x000ABD60
		private int GetIndexOf(string filename)
		{
			for (int i = 0; i < this.fileList.Count; i++)
			{
				if (StringComparer.OrdinalIgnoreCase.Equals(filename, this.fileList[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000ADBA0 File Offset: 0x000ABDA0
		private void Save()
		{
			this.fileSection.RemoveSection("file");
			foreach (string file in this.fileList)
			{
				this.fileSection.CreateSection("file").Attribute<string>("name", file);
			}
		}

		// Token: 0x0400102D RID: 4141
		private static readonly Guid SETTINGS_GUID = new Guid("642B9276-3C9A-4EFE-9B3B-D62046824B18");

		// Token: 0x0400102E RID: 4142
		private const int MaxFileCount = 30;

		// Token: 0x0400102F RID: 4143
		private const string filenameSectionName = "file";

		// Token: 0x04001030 RID: 4144
		private const string filenameAttributeName = "name";

		// Token: 0x04001031 RID: 4145
		private readonly ISettingsSection fileSection;

		// Token: 0x04001032 RID: 4146
		private readonly List<string> fileList;
	}
}
