using System;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Search;

namespace dnSpy.Search
{
	// Token: 0x02000235 RID: 565
	internal sealed class SearchTypeVM : ViewModelBase
	{
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x00053CB5 File Offset: 0x00051EB5
		public ImageReference Image { get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x00053CBD File Offset: 0x00051EBD
		public string Name { get; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00053CC5 File Offset: 0x00051EC5
		public string ToolTip { get; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x00053CCD File Offset: 0x00051ECD
		public SearchType SearchType { get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x00053CD5 File Offset: 0x00051ED5
		public VisibleMembersFlags Flags { get; }

		// Token: 0x060012CF RID: 4815 RVA: 0x00053CDD File Offset: 0x00051EDD
		public SearchTypeVM(SearchType searchType, string name, string toolTip, ImageReference imageReference, VisibleMembersFlags flags)
		{
			this.SearchType = searchType;
			this.Name = name;
			this.ToolTip = toolTip;
			this.Image = imageReference;
			this.Flags = flags;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00053D0A File Offset: 0x00051F0A
		public void RefreshUI()
		{
			base.OnPropertyChanged("Name");
		}
	}
}
