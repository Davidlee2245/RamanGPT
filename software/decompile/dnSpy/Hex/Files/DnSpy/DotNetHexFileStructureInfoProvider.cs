using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Hex.Files.DotNet;
using dnSpy.Properties;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000403 RID: 1027
	internal sealed class DotNetHexFileStructureInfoProvider : HexFileStructureInfoProvider
	{
		// Token: 0x0600226C RID: 8812 RVA: 0x0008CF2D File Offset: 0x0008B12D
		public DotNetHexFileStructureInfoProvider(ToolTipCreatorFactory toolTipCreatorFactory)
		{
			if (toolTipCreatorFactory == null)
			{
				throw new ArgumentNullException("toolTipCreatorFactory");
			}
			this.toolTipCreatorFactory = toolTipCreatorFactory;
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x0008CF4C File Offset: 0x0008B14C
		public override object GetToolTip(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			DotNetMethodBody body = structure as DotNetMethodBody;
			if (body != null)
			{
				return this.GetToolTip(body, position);
			}
			DotNetEmbeddedResource resource = structure as DotNetEmbeddedResource;
			if (resource != null)
			{
				return this.GetToolTip(resource, position);
			}
			MultiResourceDataHeaderData resDataHdr = structure as MultiResourceDataHeaderData;
			if (resDataHdr != null)
			{
				return this.GetToolTip(resDataHdr, position);
			}
			GuidHeapRecordData guidRecord = structure as GuidHeapRecordData;
			if (guidRecord != null)
			{
				return this.GetToolTip(guidRecord, position);
			}
			StringsHeapRecordData stringsRecord = structure as StringsHeapRecordData;
			if (stringsRecord != null)
			{
				return this.GetToolTip(stringsRecord, position);
			}
			USHeapRecordData usRecord = structure as USHeapRecordData;
			if (usRecord != null)
			{
				return this.GetToolTip(usRecord, position);
			}
			BlobHeapRecordData blobRecord = structure as BlobHeapRecordData;
			if (blobRecord != null)
			{
				return this.GetToolTip(blobRecord, position);
			}
			TableRecordData tableRecord = structure as TableRecordData;
			if (tableRecord != null)
			{
				return this.GetToolTip(tableRecord, position);
			}
			return null;
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x0008D000 File Offset: 0x0008B200
		private void WriteTokens(HexFieldFormatter writer, IList<uint> tokens)
		{
			for (int i = 0; i < tokens.Count; i++)
			{
				if (i > 0)
				{
					writer.Write(",", "Punctuation");
					writer.WriteSpace();
				}
				if (i >= 10)
				{
					writer.Write("...", "Error");
					return;
				}
				writer.Write("0x" + tokens[i].ToString("X8"), "Number");
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x0008D078 File Offset: 0x0008B278
		private object GetToolTip(DotNetMethodBody body, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator toolTipContentCreator = toolTipCreator.ToolTipContentCreator;
			toolTipContentCreator.Image = DsImages.MethodPublic;
			HexFieldFormatter writer = toolTipContentCreator.Writer;
			writer.Write("Method", "Text");
			writer.WriteSpace();
			this.WriteTokens(writer, body.Tokens);
			toolTipContentCreator.CreateNewWriter();
			toolTipContentCreator.Writer.WriteFieldAndValue(body, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x0008D0E8 File Offset: 0x0008B2E8
		private object GetToolTip(DotNetEmbeddedResource resource, HexPosition position)
		{
			DotNetMetadataHeaders mdHeaders = resource.ResourceProvider.File.GetHeaders<DotNetMetadataHeaders>();
			if (mdHeaders == null)
			{
				return null;
			}
			TablesHeap tablesStream = mdHeaders.TablesStream;
			TableRecordData rec = (tablesStream != null) ? tablesStream.GetRecord(resource.Token) : null;
			if (rec == null)
			{
				return null;
			}
			StringsHeap stringsStream = mdHeaders.StringsStream;
			string filteredName = NameUtils.FilterName(((stringsStream != null) ? stringsStream.Read(rec.ReadColumn(2)) : null) ?? string.Empty);
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator toolTipContentCreator = toolTipCreator.ToolTipContentCreator;
			toolTipContentCreator.Image = this.GetResourceImage(resource, filteredName);
			toolTipContentCreator.Writer.WriteFilename(filteredName);
			toolTipContentCreator.Writer.WriteSpace();
			toolTipContentCreator.Writer.Write("(", "Punctuation");
			toolTipContentCreator.Writer.WriteToken(resource.Token.Raw);
			toolTipContentCreator.Writer.Write(")", "Punctuation");
			toolTipContentCreator.CreateNewWriter();
			toolTipContentCreator.Writer.WriteFieldAndValue(resource, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0008D1E8 File Offset: 0x0008B3E8
		private ImageReference GetResourceImage(DotNetEmbeddedResource resource, string filename)
		{
			HexBufferSpan span = resource.Content.Data.Span;
			if (span.Length >= 4 && span.Buffer.ReadUInt32(span.Start) == 3203386062U)
			{
				return DsImages.SourceFileGroup;
			}
			ImageReference? imageReference = ImageReferenceUtils.GetImageReference(filename);
			if (imageReference == null)
			{
				return DsImages.Dialog;
			}
			return imageReference.GetValueOrDefault();
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x0008D25C File Offset: 0x0008B45C
		private object GetToolTip(MultiResourceDataHeaderData resDataHdr, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator contentCreator = toolTipCreator.ToolTipContentCreator;
			contentCreator.Image = (ImageReferenceUtils.GetImageReference(resDataHdr.ResourceInfo.Name) ?? ImageReferenceUtils.GetImageReference(resDataHdr.ResourceInfo.TypeCode));
			contentCreator.Writer.WriteFilename(resDataHdr.ResourceInfo.Name);
			if (string.IsNullOrEmpty(resDataHdr.ResourceInfo.UserTypeName))
			{
				contentCreator.Writer.WriteSpace();
				contentCreator.Writer.Write("(", "Punctuation");
				ResourceTypeCode typeCode = resDataHdr.ResourceInfo.TypeCode;
				if (typeCode < ResourceTypeCode.UserTypes)
				{
					contentCreator.Writer.Write(typeCode.ToString(), "EnumField");
				}
				else
				{
					contentCreator.Writer.Write("UserType" + (typeCode - ResourceTypeCode.UserTypes).ToString(), "EnumField");
				}
				contentCreator.Writer.Write(")", "Punctuation");
				contentCreator.CreateNewWriter();
			}
			else
			{
				contentCreator.CreateNewWriter();
				contentCreator.Writer.Write(resDataHdr.ResourceInfo.UserTypeName, "Text");
				contentCreator.Writer.WriteLine();
			}
			contentCreator.Writer.WriteFieldAndValue(resDataHdr, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x0008D3CC File Offset: 0x0008B5CC
		private object GetToolTip(GuidHeapRecordData guidRecord, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator toolTipContentCreator = toolTipCreator.ToolTipContentCreator;
			toolTipContentCreator.Image = DsImages.StructurePublic;
			toolTipContentCreator.Writer.Write("#GUID", "DotNetHeapName");
			toolTipContentCreator.Writer.Write(", ", "Text");
			toolTipContentCreator.Writer.Write(dnSpy_Resources.HexToolTipIndex, "Text");
			toolTipContentCreator.Writer.WriteSpace();
			toolTipContentCreator.Writer.WriteUInt32(guidRecord.Index);
			toolTipContentCreator.Writer.WriteSpace();
			toolTipContentCreator.Writer.Write("(", "Punctuation");
			toolTipContentCreator.Writer.Write(new Guid(guidRecord.Span.GetData()).ToString(), "Text");
			toolTipContentCreator.Writer.Write(")", "Punctuation");
			toolTipContentCreator.CreateNewWriter();
			toolTipContentCreator.Writer.WriteFieldAndValue(guidRecord, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x0008D4D4 File Offset: 0x0008B6D4
		private object GetToolTip(StringsHeapRecordData stringsRecord, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator contentCreator = toolTipCreator.ToolTipContentCreator;
			contentCreator.Image = DsImages.String;
			contentCreator.Writer.Write("#Strings", "DotNetHeapName");
			contentCreator.Writer.Write(", ", "Text");
			contentCreator.Writer.Write(dnSpy_Resources.HexToolTipOffset, "Text");
			contentCreator.Writer.WriteSpace();
			uint offset = (uint)(stringsRecord.Span.Span.Start - stringsRecord.Heap.Span.Span.Start).ToUInt64();
			contentCreator.Writer.WriteUInt32(offset);
			if (stringsRecord.Tokens.Count > 0)
			{
				contentCreator.Writer.WriteSpace();
				contentCreator.Writer.Write("(", "Punctuation");
				this.WriteTokens(contentCreator.Writer, stringsRecord.Tokens);
				contentCreator.Writer.Write(")", "Punctuation");
			}
			contentCreator.CreateNewWriter();
			contentCreator.Writer.WriteFieldAndValue(stringsRecord, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x0008D608 File Offset: 0x0008B808
		private object GetToolTip(USHeapRecordData usRecord, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator toolTipContentCreator = toolTipCreator.ToolTipContentCreator;
			toolTipContentCreator.Image = DsImages.String;
			toolTipContentCreator.Writer.Write("#US", "DotNetHeapName");
			toolTipContentCreator.Writer.Write(", ", "Text");
			uint token = 1879048192U + (uint)(usRecord.Span.Span.Start - usRecord.Heap.Span.Span.Start).ToUInt64();
			toolTipContentCreator.Writer.Write("0x" + token.ToString("X8"), "Number");
			toolTipContentCreator.CreateNewWriter();
			toolTipContentCreator.Writer.WriteFieldAndValue(usRecord, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x0008D6E4 File Offset: 0x0008B8E4
		private object GetToolTip(BlobHeapRecordData blobRecord, HexPosition position)
		{
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator contentCreator = toolTipCreator.ToolTipContentCreator;
			contentCreator.Image = DsImages.Binary;
			contentCreator.Writer.Write("#Blob", "DotNetHeapName");
			contentCreator.Writer.Write(", ", "Text");
			contentCreator.Writer.Write(dnSpy_Resources.HexToolTipOffset, "Text");
			contentCreator.Writer.WriteSpace();
			uint offset = (uint)(blobRecord.Span.Span.Start - blobRecord.Heap.Span.Span.Start).ToUInt64();
			contentCreator.Writer.WriteUInt32(offset);
			if (blobRecord.Tokens.Count != 0)
			{
				contentCreator.Writer.WriteSpace();
				contentCreator.Writer.Write("(", "Punctuation");
				this.WriteTokens(contentCreator.Writer, blobRecord.Tokens);
				contentCreator.Writer.Write(")", "Punctuation");
			}
			contentCreator.CreateNewWriter();
			contentCreator.Writer.WriteFieldAndValue(blobRecord, position);
			return toolTipCreator.Create();
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x0008D818 File Offset: 0x0008BA18
		private object GetToolTip(TableRecordData tableRecord, HexPosition position)
		{
			TablesHeap tablesHeap = tableRecord.TablesHeap;
			if ((int)tableRecord.Token.Table >= tablesHeap.MDTables.Count)
			{
				return null;
			}
			MDTable mdtable = tablesHeap.MDTables[(int)tableRecord.Token.Table];
			int offset = (int)(position - tableRecord.Span.Span.Start).ToUInt64();
			ColumnInfo column = mdtable.Columns.FirstOrDefault((ColumnInfo a) => a.Offset <= offset && offset < a.Offset + a.Size);
			if (column == null)
			{
				return null;
			}
			DotNetMetadataHeaders mdHeaders = tablesHeap.Metadata;
			ToolTipCreator toolTipCreator = this.toolTipCreatorFactory.Create();
			HexToolTipContentCreator contentCreator = toolTipCreator.ToolTipContentCreator;
			contentCreator.Image = ImageReferenceUtils.GetImageReference(tableRecord.Token.Table);
			contentCreator.Writer.WriteFieldAndValue(tableRecord, position);
			HexPosition pos = tableRecord.Span.Span.Start + column.Offset;
			ColumnSize columnSize = column.ColumnSize;
			if (columnSize != ColumnSize.Strings)
			{
				if (columnSize == ColumnSize.GUID)
				{
					Guid? g = DotNetHexFileStructureInfoProvider.GetGuid(mdHeaders.GUIDStream, column, pos);
					if (g != null)
					{
						contentCreator.Writer.WriteSpace();
						contentCreator.Writer.Write("(", "Punctuation");
						contentCreator.Writer.Write(g.Value.ToString(), "Text");
						contentCreator.Writer.Write(")", "Punctuation");
					}
				}
			}
			else
			{
				string s = DotNetHexFileStructureInfoProvider.GetString(mdHeaders.StringsStream, column, pos);
				if (s != null)
				{
					contentCreator.Writer.WriteSpace();
					contentCreator.Writer.Write("(", "Punctuation");
					contentCreator.Writer.WriteString(s);
					contentCreator.Writer.Write(")", "Punctuation");
				}
			}
			return toolTipCreator.Create();
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x0008DA20 File Offset: 0x0008BC20
		private static string GetString(StringsHeap heap, ColumnInfo column, HexPosition position)
		{
			if (heap == null)
			{
				return null;
			}
			uint value = (column.Size == 2) ? ((uint)heap.Span.Buffer.ReadUInt16(position)) : heap.Span.Buffer.ReadUInt32(position);
			if (value == 0U)
			{
				return null;
			}
			return heap.Read(value, 1024);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x0008DA78 File Offset: 0x0008BC78
		private static Guid? GetGuid(GUIDHeap heap, ColumnInfo column, HexPosition position)
		{
			if (heap == null)
			{
				return null;
			}
			uint index = (column.Size == 2) ? ((uint)heap.Span.Buffer.ReadUInt16(position)) : heap.Span.Buffer.ReadUInt32(position);
			return heap.Read(index);
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x0008DAD0 File Offset: 0x0008BCD0
		public override object GetReference(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			DotNetMethodBody body = structure as DotNetMethodBody;
			if (body != null)
			{
				return this.GetReference(file, body, position);
			}
			return null;
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x0008DAF4 File Offset: 0x0008BCF4
		private object GetReference(HexBufferFile file, DotNetMethodBody body, HexPosition position)
		{
			if (body.Instructions.Data.Span.Span.Contains(position))
			{
				return new HexMethodReference(file, body.Tokens[0], new uint?((uint)(position - body.Instructions.Data.Span.Span.Start).ToUInt64()));
			}
			return new HexMethodReference(file, body.Tokens[0], null);
		}

		// Token: 0x04000D61 RID: 3425
		private readonly ToolTipCreatorFactory toolTipCreatorFactory;
	}
}
