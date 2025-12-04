using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A9 RID: 937
	internal sealed class HexFileStructureInfoServiceImpl : HexFileStructureInfoService
	{
		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x0007D02A File Offset: 0x0007B22A
		private HexFileStructureInfoProvider[] HexFileStructureInfoProviders
		{
			get
			{
				if (this.hexFileStructureInfoProviders == null)
				{
					this.hexFileStructureInfoProviders = this.CreateProviders();
				}
				return this.hexFileStructureInfoProviders;
			}
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x0007D048 File Offset: 0x0007B248
		public HexFileStructureInfoServiceImpl(HexView hexView, HexBufferFileServiceFactory hexBufferFileServiceFactory, Lazy<HexFileStructureInfoProviderFactory, IOrderable>[] hexFileStructureInfoProviderFactories)
		{
			if (hexBufferFileServiceFactory == null)
			{
				throw new ArgumentNullException("hexBufferFileServiceFactory");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			this.hexBufferFileService = hexBufferFileServiceFactory.Create(hexView.Buffer);
			if (hexFileStructureInfoProviderFactories == null)
			{
				throw new ArgumentNullException("hexFileStructureInfoProviderFactories");
			}
			this.hexFileStructureInfoProviderFactories = hexFileStructureInfoProviderFactories;
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x0007D0A8 File Offset: 0x0007B2A8
		private HexFileStructureInfoProvider[] CreateProviders()
		{
			List<HexFileStructureInfoProvider> providers = new List<HexFileStructureInfoProvider>(this.hexFileStructureInfoProviderFactories.Length);
			Lazy<HexFileStructureInfoProviderFactory, IOrderable>[] array = this.hexFileStructureInfoProviderFactories;
			for (int i = 0; i < array.Length; i++)
			{
				HexFileStructureInfoProvider provider = array[i].Value.Create(this.hexView);
				if (provider != null)
				{
					providers.Add(provider);
				}
			}
			return providers.ToArray();
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x0007D0FC File Offset: 0x0007B2FC
		public override HexIndexes[] GetSubStructureIndexes(HexPosition position)
		{
			FileAndStructure? info = this.hexBufferFileService.GetFileAndStructure(position);
			if (info == null)
			{
				return null;
			}
			HexBufferFile file = info.Value.File;
			ComplexData structure = info.Value.Structure;
			HexFileStructureInfoProvider[] array = this.HexFileStructureInfoProviders;
			for (int i = 0; i < array.Length; i++)
			{
				HexIndexes[] indexes = array[i].GetSubStructureIndexes(file, structure, position);
				if (indexes != null && HexFileStructureInfoServiceImpl.IsValidIndexes(indexes, structure))
				{
					return indexes;
				}
			}
			return null;
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x0007D180 File Offset: 0x0007B380
		private static bool IsValidIndexes(HexIndexes[] indexes, ComplexData structure)
		{
			if (indexes == null)
			{
				return false;
			}
			if (indexes.Length == 0)
			{
				return true;
			}
			if (indexes[0].End > structure.FieldCount)
			{
				return false;
			}
			if (indexes[0].IsEmpty)
			{
				return false;
			}
			for (int i = 1; i < indexes.Length; i++)
			{
				if (indexes[i - 1].End > indexes[i].Start)
				{
					return false;
				}
				if (indexes[i].End > structure.FieldCount)
				{
					return false;
				}
				if (indexes[i].IsEmpty)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x0007D214 File Offset: 0x0007B414
		public override object GetToolTip(HexPosition position)
		{
			FileAndStructure? info = this.hexBufferFileService.GetFileAndStructure(position);
			if (info == null)
			{
				return null;
			}
			HexBufferFile file = info.Value.File;
			ComplexData structure = info.Value.Structure;
			HexFileStructureInfoProvider[] array = this.HexFileStructureInfoProviders;
			for (int i = 0; i < array.Length; i++)
			{
				object toolTip = array[i].GetToolTip(file, structure, position);
				if (toolTip != null)
				{
					return toolTip;
				}
			}
			return null;
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x0007D28C File Offset: 0x0007B48C
		public override object GetReference(HexPosition position)
		{
			FileAndStructure? info = this.hexBufferFileService.GetFileAndStructure(position);
			if (info == null)
			{
				return null;
			}
			HexBufferFile file = info.Value.File;
			ComplexData structure = info.Value.Structure;
			HexFileStructureInfoProvider[] array = this.HexFileStructureInfoProviders;
			for (int i = 0; i < array.Length; i++)
			{
				object toolTip = array[i].GetReference(file, structure, position);
				if (toolTip != null)
				{
					return toolTip;
				}
			}
			return null;
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x0007D304 File Offset: 0x0007B504
		public override HexSpan? GetFieldReferenceSpan(HexPosition position)
		{
			FileAndStructure? info = this.hexBufferFileService.GetFileAndStructure(position);
			if (info == null)
			{
				return null;
			}
			HexBufferFile file = info.Value.File;
			ComplexData structure = info.Value.Structure;
			HexFileStructureInfoProvider[] array = this.HexFileStructureInfoProviders;
			HexSpan? span;
			for (int i = 0; i < array.Length; i++)
			{
				span = array[i].GetFieldReferenceSpan(file, structure, position);
				if (span != null)
				{
					return span;
				}
			}
			BufferField simpleField = structure.GetSimpleField(position);
			SimpleData simpleData = ((simpleField != null) ? simpleField.Data : null) as SimpleData;
			span = ((simpleData != null) ? simpleData.GetFieldReferenceSpan(file) : null);
			if (span != null)
			{
				return span;
			}
			return null;
		}

		// Token: 0x04000BCD RID: 3021
		private readonly HexView hexView;

		// Token: 0x04000BCE RID: 3022
		private readonly HexBufferFileService hexBufferFileService;

		// Token: 0x04000BCF RID: 3023
		private readonly Lazy<HexFileStructureInfoProviderFactory, IOrderable>[] hexFileStructureInfoProviderFactories;

		// Token: 0x04000BD0 RID: 3024
		private HexFileStructureInfoProvider[] hexFileStructureInfoProviders;
	}
}
