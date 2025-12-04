using System;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C2 RID: 450
	internal abstract class ViewClassificationFormatMap : IClassificationFormatMap
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x00043DA9 File Offset: 0x00041FA9
		public ReadOnlyCollection<IClassificationType> CurrentPriorityOrder
		{
			get
			{
				return this.categoryMap.CurrentPriorityOrder;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00043DB6 File Offset: 0x00041FB6
		public bool IsInBatchUpdate
		{
			get
			{
				return this.categoryMap.IsInBatchUpdate;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00043DC3 File Offset: 0x00041FC3
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x00043DD0 File Offset: 0x00041FD0
		public TextFormattingRunProperties DefaultTextProperties
		{
			get
			{
				return this.categoryMap.DefaultTextProperties;
			}
			set
			{
				this.categoryMap.DefaultTextProperties = value;
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000ECD RID: 3789 RVA: 0x00043DE0 File Offset: 0x00041FE0
		// (remove) Token: 0x06000ECE RID: 3790 RVA: 0x00043E18 File Offset: 0x00042018
		public event EventHandler<EventArgs> ClassificationFormatMappingChanged;

		// Token: 0x06000ECF RID: 3791 RVA: 0x00043E4D File Offset: 0x0004204D
		protected ViewClassificationFormatMap(ClassificationFormatMapService classificationFormatMapService, string appearanceCategoryName)
		{
			this.categoryMap = null;
			if (classificationFormatMapService == null)
			{
				throw new ArgumentNullException("classificationFormatMapService");
			}
			this.classificationFormatMapService = classificationFormatMapService;
			if (appearanceCategoryName == null)
			{
				throw new ArgumentNullException("appearanceCategoryName");
			}
			this.appearanceCategoryName = appearanceCategoryName;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00043E88 File Offset: 0x00042088
		protected void Initialize()
		{
			this.UpdateAppearanceMap();
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00043E90 File Offset: 0x00042090
		protected void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == this.appearanceCategoryName)
			{
				this.UpdateAppearanceMap();
			}
		}

		// Token: 0x06000ED2 RID: 3794
		protected abstract string GetAppearanceCategory();

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00043EAC File Offset: 0x000420AC
		private void UpdateAppearanceMap()
		{
			IClassificationFormatMap newMap = this.classificationFormatMapService.GetClassificationFormatMap(this.GetAppearanceCategory());
			if (this.categoryMap == newMap)
			{
				return;
			}
			if (this.categoryMap != null)
			{
				this.categoryMap.ClassificationFormatMappingChanged -= this.CategoryMap_ClassificationFormatMappingChanged;
			}
			this.categoryMap = newMap;
			this.categoryMap.ClassificationFormatMappingChanged += this.CategoryMap_ClassificationFormatMappingChanged;
			EventHandler<EventArgs> classificationFormatMappingChanged = this.ClassificationFormatMappingChanged;
			if (classificationFormatMappingChanged == null)
			{
				return;
			}
			classificationFormatMappingChanged(this, EventArgs.Empty);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00043F28 File Offset: 0x00042128
		private void CategoryMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			EventHandler<EventArgs> classificationFormatMappingChanged = this.ClassificationFormatMappingChanged;
			if (classificationFormatMappingChanged == null)
			{
				return;
			}
			classificationFormatMappingChanged(this, EventArgs.Empty);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00043F40 File Offset: 0x00042140
		public TextFormattingRunProperties GetExplicitTextProperties(IClassificationType classificationType)
		{
			return this.categoryMap.GetExplicitTextProperties(classificationType);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00043F4E File Offset: 0x0004214E
		public TextFormattingRunProperties GetTextProperties(IClassificationType classificationType)
		{
			return this.categoryMap.GetTextProperties(classificationType);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00043F5C File Offset: 0x0004215C
		public string GetEditorFormatMapKey(IClassificationType classificationType)
		{
			return this.categoryMap.GetEditorFormatMapKey(classificationType);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00043F6A File Offset: 0x0004216A
		public void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			this.categoryMap.AddExplicitTextProperties(classificationType, properties);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00043F79 File Offset: 0x00042179
		public void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties, IClassificationType priority)
		{
			this.categoryMap.AddExplicitTextProperties(classificationType, properties, priority);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00043F89 File Offset: 0x00042189
		public void SetTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			this.categoryMap.SetTextProperties(classificationType, properties);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00043F98 File Offset: 0x00042198
		public void SetExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			this.categoryMap.SetExplicitTextProperties(classificationType, properties);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00043FA7 File Offset: 0x000421A7
		public void SwapPriorities(IClassificationType firstType, IClassificationType secondType)
		{
			this.categoryMap.SwapPriorities(firstType, secondType);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00043FB6 File Offset: 0x000421B6
		public void BeginBatchUpdate()
		{
			this.categoryMap.BeginBatchUpdate();
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00043FC3 File Offset: 0x000421C3
		public void EndBatchUpdate()
		{
			this.categoryMap.EndBatchUpdate();
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00043FD0 File Offset: 0x000421D0
		public void Dispose()
		{
			if (this.categoryMap != null)
			{
				this.categoryMap.ClassificationFormatMappingChanged -= this.CategoryMap_ClassificationFormatMappingChanged;
			}
			this.DisposeCore();
		}

		// Token: 0x06000EE0 RID: 3808
		protected abstract void DisposeCore();

		// Token: 0x04000684 RID: 1668
		private readonly ClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000685 RID: 1669
		private readonly string appearanceCategoryName;

		// Token: 0x04000686 RID: 1670
		private IClassificationFormatMap categoryMap;
	}
}
