using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Themes;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001A8 RID: 424
	internal sealed class CategoryClassificationFormatMap : IClassificationFormatMap
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0004034B File Offset: 0x0003E54B
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00040354 File Offset: 0x0003E554
		public TextFormattingRunProperties DefaultTextProperties
		{
			get
			{
				return this.defaultTextFormattingRunProperties;
			}
			set
			{
				if (value == null)
				{
					return;
				}
				if (value == this.defaultTextFormattingRunProperties)
				{
					return;
				}
				this.defaultTextFormattingRunProperties = value;
				ClassificationFontUtils.CopyTo(this.defaultResourceDictionary, this.defaultTextFormattingRunProperties);
				this.defaultTextFormattingRunProperties = ClassificationFontUtils.Create(this.defaultResourceDictionary);
				EventHandler<EventArgs> classificationFormatMappingChanged = this.ClassificationFormatMappingChanged;
				if (classificationFormatMappingChanged == null)
				{
					return;
				}
				classificationFormatMappingChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06000E4D RID: 3661 RVA: 0x000403B0 File Offset: 0x0003E5B0
		// (remove) Token: 0x06000E4E RID: 3662 RVA: 0x000403E8 File Offset: 0x0003E5E8
		public event EventHandler<EventArgs> ClassificationFormatMappingChanged;

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0004041D File Offset: 0x0003E61D
		public ReadOnlyCollection<IClassificationType> CurrentPriorityOrder
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00040424 File Offset: 0x0003E624
		public bool IsInBatchUpdate
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0004042C File Offset: 0x0003E62C
		public CategoryClassificationFormatMap(IThemeService themeService, IEditorFormatMap editorFormatMap, IEditorFormatDefinitionService editorFormatDefinitionService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			if (editorFormatDefinitionService == null)
			{
				throw new ArgumentNullException("editorFormatDefinitionService");
			}
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			if (themeService == null)
			{
				throw new ArgumentNullException("themeService");
			}
			this.themeService = themeService;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			this.toClassificationInfo = new Dictionary<IClassificationType, CategoryClassificationFormatMap.ClassificationInfo>();
			this.toEditorFormatDefinition = new Dictionary<IClassificationType, Lazy<EditorFormatDefinition, IClassificationFormatMetadata>>(editorFormatDefinitionService.ClassificationFormatDefinitions.Length);
			this.toClassificationTypeOrder = new Dictionary<IClassificationType, int>();
			this.classificationToEditorFormatMapKey = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.defaultResourceDictionary = new ResourceDictionary();
			for (int i = 0; i < editorFormatDefinitionService.ClassificationFormatDefinitions.Length; i++)
			{
				Lazy<EditorFormatDefinition, IClassificationFormatMetadata> e = editorFormatDefinitionService.ClassificationFormatDefinitions[i];
				foreach (string ctString in e.Metadata.ClassificationTypeNames)
				{
					IClassificationType classificationType = classificationTypeRegistryService.GetClassificationType(ctString);
					if (classificationType != null && !this.toEditorFormatDefinition.ContainsKey(classificationType))
					{
						this.toClassificationTypeOrder.Add(classificationType, this.toClassificationTypeOrder.Count);
						this.toEditorFormatDefinition.Add(classificationType, e);
						this.classificationToEditorFormatMapKey.Add(classificationType.Classification, e.Metadata.Name);
					}
				}
			}
			editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.ReinitializeCache();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000405A4 File Offset: 0x0003E7A4
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			this.ReinitializeCache();
			EventHandler<EventArgs> classificationFormatMappingChanged = this.ClassificationFormatMappingChanged;
			if (classificationFormatMappingChanged == null)
			{
				return;
			}
			classificationFormatMappingChanged(this, EventArgs.Empty);
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x000405C2 File Offset: 0x0003E7C2
		private void ReinitializeCache()
		{
			this.toClassificationInfo.Clear();
			ClassificationFontUtils.CopyTo(this.defaultResourceDictionary, this.editorFormatMap.GetProperties("Plain Text"));
			this.defaultTextFormattingRunProperties = ClassificationFontUtils.Create(this.defaultResourceDictionary);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000405FC File Offset: 0x0003E7FC
		private CategoryClassificationFormatMap.ClassificationInfo TryGetClassificationInfo(IClassificationType classificationType, bool canCreate)
		{
			CategoryClassificationFormatMap.ClassificationInfo info;
			if (!this.toClassificationInfo.TryGetValue(classificationType, out info))
			{
				Lazy<EditorFormatDefinition, IClassificationFormatMetadata> lazy;
				if (!this.toEditorFormatDefinition.TryGetValue(classificationType, out lazy))
				{
					if (!canCreate)
					{
						return null;
					}
					lazy = new Lazy<EditorFormatDefinition, IClassificationFormatMetadata>(() => new CategoryClassificationFormatMap.TransientClassificationFormatDefinition(), new CategoryClassificationFormatMap.ClassificationFormatMetadata(classificationType.Classification));
					EditorFormatDefinition value = lazy.Value;
					this.toEditorFormatDefinition.Add(classificationType, lazy);
				}
				this.toClassificationInfo.Add(classificationType, info = new CategoryClassificationFormatMap.ClassificationInfo(lazy, classificationType));
			}
			return info;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00040688 File Offset: 0x0003E888
		public TextFormattingRunProperties GetExplicitTextProperties(IClassificationType classificationType)
		{
			if (classificationType == null)
			{
				throw new ArgumentNullException("classificationType");
			}
			CategoryClassificationFormatMap.ClassificationInfo info = this.TryGetClassificationInfo(classificationType, false);
			if (info == null)
			{
				return TextFormattingRunProperties.CreateTextFormattingRunProperties();
			}
			if (info.ExplicitTextProperties == null)
			{
				this.CreateExplicitTextProperties(info);
			}
			return info.ExplicitTextProperties;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000406CC File Offset: 0x0003E8CC
		public TextFormattingRunProperties GetTextProperties(IClassificationType classificationType)
		{
			if (classificationType == null)
			{
				throw new ArgumentNullException("classificationType");
			}
			CategoryClassificationFormatMap.ClassificationInfo info = this.TryGetClassificationInfo(classificationType, true);
			if (info.InheritedTextProperties == null)
			{
				this.CreateInheritedTextProperties(info);
			}
			return info.InheritedTextProperties;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00040708 File Offset: 0x0003E908
		private void CreateExplicitTextProperties(CategoryClassificationFormatMap.ClassificationInfo info)
		{
			ResourceDictionary props = info.Lazy.Value.CreateThemeResourceDictionary(this.themeService.Theme);
			info.ExplicitResourceDictionary = props;
			info.ExplicitTextProperties = ClassificationFontUtils.Create(info.ExplicitResourceDictionary);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0004074C File Offset: 0x0003E94C
		private void CreateInheritedTextProperties(CategoryClassificationFormatMap.ClassificationInfo info)
		{
			List<IClassificationType> list = new List<IClassificationType>();
			this.AddBaseTypes(list, info.ClassificationType);
			info.InheritedResourceDictionary = this.CreateInheritedResourceDictionary(this.defaultResourceDictionary, list);
			info.InheritedTextProperties = ClassificationFontUtils.Create(info.InheritedResourceDictionary);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00040790 File Offset: 0x0003E990
		private ResourceDictionary CreateInheritedResourceDictionary(ResourceDictionary r, List<IClassificationType> types)
		{
			ResourceDictionary res = new ResourceDictionary();
			res.MergedDictionaries.Add(r);
			for (int i = types.Count - 1; i >= 0; i--)
			{
				CategoryClassificationFormatMap.ClassificationInfo info = this.TryGetClassificationInfo(types[i], false);
				if (info != null)
				{
					if (info.ExplicitTextProperties == null)
					{
						this.CreateExplicitTextProperties(info);
					}
					res.MergedDictionaries.Add(info.ExplicitResourceDictionary);
				}
			}
			return res;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000407F8 File Offset: 0x0003E9F8
		private void AddBaseTypes(List<IClassificationType> list, IClassificationType classificationType)
		{
			if (list.Contains(classificationType))
			{
				return;
			}
			list.Add(classificationType);
			IClassificationType[] baseTypes = classificationType.BaseTypes.ToArray<IClassificationType>();
			if (baseTypes.Length > 1)
			{
				IClassificationType[] array = baseTypes;
				CategoryClassificationFormatMap.ClassificationTypeComparer comparer;
				if ((comparer = this.classificationTypeComparer) == null)
				{
					comparer = (this.classificationTypeComparer = new CategoryClassificationFormatMap.ClassificationTypeComparer(this));
				}
				Array.Sort<IClassificationType>(array, comparer);
			}
			foreach (IClassificationType bt in baseTypes)
			{
				this.AddBaseTypes(list, bt);
			}
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00040868 File Offset: 0x0003EA68
		public string GetEditorFormatMapKey(IClassificationType classificationType)
		{
			if (classificationType == null)
			{
				throw new ArgumentNullException("classificationType");
			}
			string key;
			if (!this.classificationToEditorFormatMapKey.TryGetValue(classificationType.Classification, out key))
			{
				key = classificationType.Classification;
			}
			return key;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000408A0 File Offset: 0x0003EAA0
		public void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000408A7 File Offset: 0x0003EAA7
		public void AddExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties, IClassificationType priority)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000408AE File Offset: 0x0003EAAE
		public void SetTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000408B5 File Offset: 0x0003EAB5
		public void SetExplicitTextProperties(IClassificationType classificationType, TextFormattingRunProperties properties)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000408BC File Offset: 0x0003EABC
		public void SwapPriorities(IClassificationType firstType, IClassificationType secondType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000408C3 File Offset: 0x0003EAC3
		public void BeginBatchUpdate()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000408CA File Offset: 0x0003EACA
		public void EndBatchUpdate()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040004FC RID: 1276
		private readonly IThemeService themeService;

		// Token: 0x040004FD RID: 1277
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x040004FE RID: 1278
		private readonly Dictionary<IClassificationType, CategoryClassificationFormatMap.ClassificationInfo> toClassificationInfo;

		// Token: 0x040004FF RID: 1279
		private readonly Dictionary<IClassificationType, Lazy<EditorFormatDefinition, IClassificationFormatMetadata>> toEditorFormatDefinition;

		// Token: 0x04000500 RID: 1280
		private readonly Dictionary<IClassificationType, int> toClassificationTypeOrder;

		// Token: 0x04000501 RID: 1281
		private readonly Dictionary<string, string> classificationToEditorFormatMapKey;

		// Token: 0x04000502 RID: 1282
		private readonly ResourceDictionary defaultResourceDictionary;

		// Token: 0x04000503 RID: 1283
		private TextFormattingRunProperties defaultTextFormattingRunProperties;

		// Token: 0x04000504 RID: 1284
		private CategoryClassificationFormatMap.ClassificationTypeComparer classificationTypeComparer;

		// Token: 0x02000838 RID: 2104
		private sealed class ClassificationInfo
		{
			// Token: 0x170010B0 RID: 4272
			// (get) Token: 0x06003D8E RID: 15758 RVA: 0x000ED0BB File Offset: 0x000EB2BB
			// (set) Token: 0x06003D8F RID: 15759 RVA: 0x000ED0C3 File Offset: 0x000EB2C3
			public ResourceDictionary ExplicitResourceDictionary { get; set; }

			// Token: 0x170010B1 RID: 4273
			// (get) Token: 0x06003D90 RID: 15760 RVA: 0x000ED0CC File Offset: 0x000EB2CC
			// (set) Token: 0x06003D91 RID: 15761 RVA: 0x000ED0D4 File Offset: 0x000EB2D4
			public ResourceDictionary InheritedResourceDictionary { get; set; }

			// Token: 0x170010B2 RID: 4274
			// (get) Token: 0x06003D92 RID: 15762 RVA: 0x000ED0DD File Offset: 0x000EB2DD
			// (set) Token: 0x06003D93 RID: 15763 RVA: 0x000ED0E5 File Offset: 0x000EB2E5
			public TextFormattingRunProperties ExplicitTextProperties { get; set; }

			// Token: 0x170010B3 RID: 4275
			// (get) Token: 0x06003D94 RID: 15764 RVA: 0x000ED0EE File Offset: 0x000EB2EE
			// (set) Token: 0x06003D95 RID: 15765 RVA: 0x000ED0F6 File Offset: 0x000EB2F6
			public TextFormattingRunProperties InheritedTextProperties { get; set; }

			// Token: 0x170010B4 RID: 4276
			// (get) Token: 0x06003D96 RID: 15766 RVA: 0x000ED0FF File Offset: 0x000EB2FF
			public Lazy<EditorFormatDefinition, IClassificationFormatMetadata> Lazy { get; }

			// Token: 0x170010B5 RID: 4277
			// (get) Token: 0x06003D97 RID: 15767 RVA: 0x000ED107 File Offset: 0x000EB307
			public IClassificationType ClassificationType { get; }

			// Token: 0x06003D98 RID: 15768 RVA: 0x000ED10F File Offset: 0x000EB30F
			public ClassificationInfo(Lazy<EditorFormatDefinition, IClassificationFormatMetadata> lazy, IClassificationType classificationType)
			{
				this.Lazy = lazy;
				this.ClassificationType = classificationType;
			}
		}

		// Token: 0x02000839 RID: 2105
		private sealed class TransientClassificationFormatDefinition : ClassificationFormatDefinition
		{
		}

		// Token: 0x0200083A RID: 2106
		private sealed class ClassificationFormatMetadata : IClassificationFormatMetadata, IEditorFormatMetadata, IOrderable
		{
			// Token: 0x170010B6 RID: 4278
			// (get) Token: 0x06003D9A RID: 15770 RVA: 0x000ED12D File Offset: 0x000EB32D
			public IEnumerable<string> After { get; }

			// Token: 0x170010B7 RID: 4279
			// (get) Token: 0x06003D9B RID: 15771 RVA: 0x000ED135 File Offset: 0x000EB335
			public IEnumerable<string> Before { get; }

			// Token: 0x170010B8 RID: 4280
			// (get) Token: 0x06003D9C RID: 15772 RVA: 0x000ED13D File Offset: 0x000EB33D
			public IEnumerable<string> ClassificationTypeNames { get; }

			// Token: 0x170010B9 RID: 4281
			// (get) Token: 0x06003D9D RID: 15773 RVA: 0x000ED145 File Offset: 0x000EB345
			public string Name { get; }

			// Token: 0x170010BA RID: 4282
			// (get) Token: 0x06003D9E RID: 15774 RVA: 0x000ED14D File Offset: 0x000EB34D
			public bool UserVisible { get; }

			// Token: 0x170010BB RID: 4283
			// (get) Token: 0x06003D9F RID: 15775 RVA: 0x000ED155 File Offset: 0x000EB355
			public int Priority { get; }

			// Token: 0x06003DA0 RID: 15776 RVA: 0x000ED15D File Offset: 0x000EB35D
			public ClassificationFormatMetadata(string classification)
			{
				this.Name = classification;
				this.ClassificationTypeNames = new string[]
				{
					classification
				};
			}
		}

		// Token: 0x0200083B RID: 2107
		private sealed class ClassificationTypeComparer : IComparer<IClassificationType>
		{
			// Token: 0x06003DA1 RID: 15777 RVA: 0x000ED17C File Offset: 0x000EB37C
			public ClassificationTypeComparer(CategoryClassificationFormatMap owner)
			{
				this.owner = owner;
			}

			// Token: 0x06003DA2 RID: 15778 RVA: 0x000ED18B File Offset: 0x000EB38B
			public int Compare([AllowNull] IClassificationType x, [AllowNull] IClassificationType y)
			{
				return this.GetOrder(y) - this.GetOrder(x);
			}

			// Token: 0x06003DA3 RID: 15779 RVA: 0x000ED19C File Offset: 0x000EB39C
			private int GetOrder(IClassificationType a)
			{
				if (a == null)
				{
					return -1;
				}
				int order;
				if (this.owner.toClassificationTypeOrder.TryGetValue(a, out order))
				{
					return order;
				}
				return -1;
			}

			// Token: 0x040019D6 RID: 6614
			private readonly CategoryClassificationFormatMap owner;
		}
	}
}
