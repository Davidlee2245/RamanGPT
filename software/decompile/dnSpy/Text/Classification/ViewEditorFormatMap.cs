using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C6 RID: 454
	internal abstract class ViewEditorFormatMap : IEditorFormatMap
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x000440E5 File Offset: 0x000422E5
		public bool IsInBatchUpdate
		{
			get
			{
				return this.categoryMap.IsInBatchUpdate;
			}
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06000EE9 RID: 3817 RVA: 0x000440F4 File Offset: 0x000422F4
		// (remove) Token: 0x06000EEA RID: 3818 RVA: 0x0004412C File Offset: 0x0004232C
		public event EventHandler<FormatItemsEventArgs> FormatMappingChanged;

		// Token: 0x06000EEB RID: 3819 RVA: 0x00044164 File Offset: 0x00042364
		protected ViewEditorFormatMap(EditorFormatMapService editorFormatMapService, string appearanceCategoryName)
		{
			this.categoryMap = null;
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.editorFormatMapService = editorFormatMapService;
			if (appearanceCategoryName == null)
			{
				throw new ArgumentNullException("appearanceCategoryName");
			}
			this.appearanceCategoryName = appearanceCategoryName;
			this.viewProps = new HashSet<string>(StringComparer.Ordinal);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000441BA File Offset: 0x000423BA
		protected void Initialize()
		{
			this.UpdateAppearanceMap();
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x000441C2 File Offset: 0x000423C2
		protected void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == this.appearanceCategoryName)
			{
				this.UpdateAppearanceMap();
			}
		}

		// Token: 0x06000EEE RID: 3822
		protected abstract string GetAppearanceCategory();

		// Token: 0x06000EEF RID: 3823 RVA: 0x000441E0 File Offset: 0x000423E0
		private void UpdateAppearanceMap()
		{
			IEditorFormatMap newMap = this.editorFormatMapService.GetEditorFormatMap(this.GetAppearanceCategory());
			if (this.categoryMap == newMap)
			{
				return;
			}
			if (this.categoryMap != null)
			{
				this.categoryMap.FormatMappingChanged -= this.CategoryMap_FormatMappingChanged;
			}
			this.categoryMap = newMap;
			this.categoryMap.FormatMappingChanged += this.CategoryMap_FormatMappingChanged;
			EventHandler<FormatItemsEventArgs> formatMappingChanged = this.FormatMappingChanged;
			if (formatMappingChanged == null)
			{
				return;
			}
			formatMappingChanged(this, new FormatItemsEventArgs(new ReadOnlyCollection<string>(this.viewProps.ToArray<string>())));
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0004426C File Offset: 0x0004246C
		private void CategoryMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			EventHandler<FormatItemsEventArgs> formatMappingChanged = this.FormatMappingChanged;
			if (formatMappingChanged == null)
			{
				return;
			}
			formatMappingChanged(this, e);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00044280 File Offset: 0x00042480
		public void BeginBatchUpdate()
		{
			this.categoryMap.BeginBatchUpdate();
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0004428D File Offset: 0x0004248D
		public void EndBatchUpdate()
		{
			this.categoryMap.EndBatchUpdate();
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0004429A File Offset: 0x0004249A
		public void AddProperties(string key, ResourceDictionary properties)
		{
			this.viewProps.Add(key);
			this.categoryMap.AddProperties(key, properties);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000442B6 File Offset: 0x000424B6
		public ResourceDictionary GetProperties(string key)
		{
			this.viewProps.Add(key);
			return this.categoryMap.GetProperties(key);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000442D1 File Offset: 0x000424D1
		public void SetProperties(string key, ResourceDictionary properties)
		{
			this.viewProps.Add(key);
			this.categoryMap.SetProperties(key, properties);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000442ED File Offset: 0x000424ED
		public void Dispose()
		{
			if (this.categoryMap != null)
			{
				this.categoryMap.FormatMappingChanged -= this.CategoryMap_FormatMappingChanged;
			}
			this.DisposeCore();
		}

		// Token: 0x06000EF7 RID: 3831
		protected abstract void DisposeCore();

		// Token: 0x0400068B RID: 1675
		private readonly EditorFormatMapService editorFormatMapService;

		// Token: 0x0400068C RID: 1676
		private readonly string appearanceCategoryName;

		// Token: 0x0400068D RID: 1677
		private IEditorFormatMap categoryMap;

		// Token: 0x0400068E RID: 1678
		private readonly HashSet<string> viewProps;
	}
}
