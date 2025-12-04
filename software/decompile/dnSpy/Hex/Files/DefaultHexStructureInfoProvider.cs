using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A2 RID: 930
	internal sealed class DefaultHexStructureInfoProvider : HexStructureInfoProvider
	{
		// Token: 0x06001F9A RID: 8090 RVA: 0x0007BB8C File Offset: 0x00079D8C
		public DefaultHexStructureInfoProvider(HexView hexView, HexBufferFileServiceFactory hexBufferFileServiceFactory, HexFileStructureInfoServiceFactory hexFileStructureInfoServiceFactory)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (hexBufferFileServiceFactory == null)
			{
				throw new ArgumentNullException("hexBufferFileServiceFactory");
			}
			if (hexFileStructureInfoServiceFactory == null)
			{
				throw new ArgumentNullException("hexFileStructureInfoServiceFactory");
			}
			this.hexBufferFileService = hexBufferFileServiceFactory.Create(hexView.Buffer);
			this.hexFileStructureInfoService = hexFileStructureInfoServiceFactory.Create(hexView);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x0007BBE8 File Offset: 0x00079DE8
		public override IEnumerable<HexStructureField> GetFields(HexPosition position)
		{
			FileAndStructure? info = this.hexBufferFileService.GetFileAndStructure(position);
			if (info == null)
			{
				yield break;
			}
			ComplexData structure = info.Value.Structure;
			BufferField field = structure.GetSimpleField(position);
			if (field == null)
			{
				yield break;
			}
			yield return new HexStructureField(field.Data.Span, HexStructureFieldKind.CurrentField);
			HexIndexes[] indexes = this.hexFileStructureInfoService.GetSubStructureIndexes(position);
			if (indexes != null)
			{
				if (indexes.Length == 0)
				{
					int num;
					for (int i = 0; i < structure.FieldCount; i = num + 1)
					{
						HexBufferSpan span = structure.GetFieldByIndex(i).Data.Span;
						yield return new HexStructureField(span, HexStructureFieldKind.SubStructure);
						num = i;
					}
				}
				else
				{
					int num;
					for (int i = 0; i < indexes.Length; i = num + 1)
					{
						HexBufferPoint start = structure.GetFieldByIndex(indexes[i].Start).Data.Span.Start;
						HexBufferPoint end = structure.GetFieldByIndex(indexes[i].End - 1).Data.Span.End;
						HexBufferSpan span2 = HexBufferSpan.FromBounds(start, end);
						yield return new HexStructureField(span2, HexStructureFieldKind.SubStructure);
						num = i;
					}
				}
			}
			else
			{
				yield return new HexStructureField(structure.Span, HexStructureFieldKind.Structure);
			}
			yield break;
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x0007BBFF File Offset: 0x00079DFF
		public override object GetToolTip(HexPosition position)
		{
			return this.hexFileStructureInfoService.GetToolTip(position);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x0007BC0D File Offset: 0x00079E0D
		public override object GetReference(HexPosition position)
		{
			return this.hexFileStructureInfoService.GetReference(position);
		}

		// Token: 0x04000BAD RID: 2989
		private readonly HexBufferFileService hexBufferFileService;

		// Token: 0x04000BAE RID: 2990
		private readonly HexFileStructureInfoService hexFileStructureInfoService;
	}
}
