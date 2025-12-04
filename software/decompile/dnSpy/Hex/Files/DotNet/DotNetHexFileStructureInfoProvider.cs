using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;
using dnSpy.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C2 RID: 962
	internal sealed class DotNetHexFileStructureInfoProvider : HexFileStructureInfoProvider
	{
		// Token: 0x060020F5 RID: 8437 RVA: 0x00082EC4 File Offset: 0x000810C4
		public override HexIndexes[] GetSubStructureIndexes(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			DotNetMethodBody body = structure as DotNetMethodBody;
			if (body != null)
			{
				if (body.Kind == DotNetMethodBodyKind.Tiny)
				{
					return Array.Empty<HexIndexes>();
				}
				FatMethodBody fatBody = body as FatMethodBody;
				if (fatBody != null)
				{
					if (fatBody.EHTable == null)
					{
						return DotNetHexFileStructureInfoProvider.subStructFatWithoutEH;
					}
					return DotNetHexFileStructureInfoProvider.subStructFatWithEH;
				}
			}
			if (structure is DotNetEmbeddedResource)
			{
				return Array.Empty<HexIndexes>();
			}
			MultiResourceDataHeaderData multiResource = structure as MultiResourceDataHeaderData;
			if (multiResource != null)
			{
				if (multiResource is MultiResourceSimplDataHeaderData || multiResource is MultiResourceStringDataHeaderData)
				{
					return DotNetHexFileStructureInfoProvider.multiResourceFields2;
				}
				if (multiResource is MultiResourceArrayDataHeaderData)
				{
					return DotNetHexFileStructureInfoProvider.multiResourceFields3;
				}
			}
			StringsHeapRecordData stringsHeapRecordData = structure as StringsHeapRecordData;
			if (((stringsHeapRecordData != null) ? stringsHeapRecordData.Terminator : null) != null)
			{
				return DotNetHexFileStructureInfoProvider.stringsRecordIndexes;
			}
			USHeapRecordData usRec = structure as USHeapRecordData;
			if (usRec != null)
			{
				if (usRec.TerminalByte != null)
				{
					return DotNetHexFileStructureInfoProvider.usRecordIndexes3;
				}
				return DotNetHexFileStructureInfoProvider.usRecordIndexes2;
			}
			else
			{
				if (structure is BlobHeapRecordData)
				{
					return DotNetHexFileStructureInfoProvider.blobRecordIndexes2;
				}
				return null;
			}
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x00082F8C File Offset: 0x0008118C
		public override HexSpan? GetFieldReferenceSpan(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			MultiResourceUnicodeNameAndOffsetData resourceNameOffs = structure as MultiResourceUnicodeNameAndOffsetData;
			if (resourceNameOffs != null)
			{
				return this.GetFieldReferenceSpan(file, resourceNameOffs, position);
			}
			DotNetCor20Data cor20 = structure as DotNetCor20Data;
			if (cor20 != null)
			{
				return this.GetFieldReferenceSpan(file, cor20, position);
			}
			DotNetMultiFileResourceHeaderData multiResourceHeader = structure as DotNetMultiFileResourceHeaderData;
			if (multiResourceHeader != null)
			{
				return this.GetFieldReferenceSpan(file, multiResourceHeader, position);
			}
			DotNetMetadataHeaderData mdHeader = structure as DotNetMetadataHeaderData;
			if (mdHeader != null)
			{
				return this.GetFieldReferenceSpan(file, mdHeader, position);
			}
			FatMethodBody fatBody = structure as FatMethodBody;
			if (fatBody != null)
			{
				return this.GetFieldReferenceSpan(file, fatBody, position);
			}
			TableRecordData record = structure as TableRecordData;
			if (record != null)
			{
				return this.GetFieldReferenceSpan(file, record, position);
			}
			return null;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x00083024 File Offset: 0x00081224
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, MultiResourceUnicodeNameAndOffsetData resourceNameOffs, HexPosition position)
		{
			if (!resourceNameOffs.DataOffset.Data.Span.Span.Contains(position))
			{
				return null;
			}
			uint offs = resourceNameOffs.DataOffset.Data.ReadValue();
			HexPosition pos = resourceNameOffs.ResourceProvider.DataSectionPosition + offs;
			if (pos >= file.Span.End)
			{
				return null;
			}
			return new HexSpan?(new HexSpan(pos, 0UL));
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000830B8 File Offset: 0x000812B8
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, DotNetCor20Data cor20, HexPosition position)
		{
			HexSpan? hexSpan;
			HexSpan? span = hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.Metadata.Data, position);
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.Resources.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.StrongNameSignature.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.CodeManagerTable.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.VTableFixups.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.ExportAddressTableJumps.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = DataDirectoryDataUtils.TryGetSpan(file, cor20.ManagedNativeHeader.Data, position));
			if (hexSpan != null)
			{
				return span;
			}
			if (!cor20.EntryPointTokenOrRVA.Data.Span.Span.Contains(position))
			{
				return null;
			}
			uint value = cor20.EntryPointTokenOrRVA.Data.ReadValue();
			if (value == 0U)
			{
				return null;
			}
			if ((cor20.Flags.Data.ReadValue() & 16U) == 0U)
			{
				return DotNetHexFileStructureInfoProvider.TryGetTokenSpan(file, value);
			}
			PeHeaders peHeaders = file.GetHeaders<PeHeaders>();
			if (peHeaders == null)
			{
				return null;
			}
			return new HexSpan?(new HexSpan(peHeaders.RvaToBufferPosition(value), 0UL));
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x0008323C File Offset: 0x0008143C
		private static HexSpan? TryGetTokenSpan(HexBufferFile file, uint token)
		{
			DotNetHeaders headers = file.GetHeaders<DotNetHeaders>();
			TablesHeap tablesHeap;
			if (headers == null)
			{
				tablesHeap = null;
			}
			else
			{
				DotNetMetadataHeaders metadataHeaders = headers.MetadataHeaders;
				tablesHeap = ((metadataHeaders != null) ? metadataHeaders.TablesStream : null);
			}
			TablesHeap tablesStream = tablesHeap;
			if (tablesStream == null)
			{
				return null;
			}
			MDToken mdToken = new MDToken(token);
			if ((ulong)mdToken.Table >= (ulong)((long)tablesStream.MDTables.Count))
			{
				return null;
			}
			MDTable mdTable = tablesStream.MDTables[(int)mdToken.Table];
			if (!mdTable.IsValidRID(mdToken.Rid))
			{
				return null;
			}
			return new HexSpan?(new HexSpan(mdTable.Span.Start + (mdToken.Rid - 1U) * mdTable.RowSize, (ulong)mdTable.RowSize));
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00083304 File Offset: 0x00081504
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, DotNetMultiFileResourceHeaderData multiResourceHeader, HexPosition position)
		{
			if (!multiResourceHeader.NamePositions.Data.Span.Span.Contains(position))
			{
				return null;
			}
			uint offset = ((UInt32Data)multiResourceHeader.NamePositions.Data.GetFieldByPosition(position).Data).ReadValue();
			HexPosition pos = multiResourceHeader.Span.Span.End + offset;
			if (pos >= file.Span.End)
			{
				return null;
			}
			return new HexSpan?(new HexSpan(pos, 0UL));
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000833B0 File Offset: 0x000815B0
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, DotNetMetadataHeaderData header, HexPosition position)
		{
			if (!header.StreamHeaders.Data.Span.Span.Contains(position))
			{
				return null;
			}
			DotNetStorageStream stream = (DotNetStorageStream)header.StreamHeaders.Data.GetFieldByPosition(position).Data;
			if (!stream.Offset.Data.Span.Span.Contains(position))
			{
				return null;
			}
			uint offset = stream.Offset.Data.ReadValue();
			uint size = stream.Size.Data.ReadValue();
			HexPosition pos = header.Span.Span.Start + offset;
			if (pos >= file.Span.End)
			{
				return null;
			}
			DotNetMetadataHeaders mdHeaders = file.GetHeaders<DotNetMetadataHeaders>();
			if (mdHeaders == null)
			{
				return new HexSpan?(new HexSpan(pos, 0UL));
			}
			if (pos >= mdHeaders.MetadataSpan.End)
			{
				return null;
			}
			HexPosition end = pos + size;
			if (end > mdHeaders.MetadataSpan.End)
			{
				return new HexSpan?(new HexSpan(pos, 0UL));
			}
			return new HexSpan?(HexSpan.FromBounds(pos, end));
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x00083528 File Offset: 0x00081728
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, FatMethodBody fatBody, HexPosition position)
		{
			StructField<ExceptionHandlerTable> ehTable = fatBody.EHTable;
			if (ehTable == null)
			{
				return null;
			}
			if (!ehTable.Data.Span.Span.Contains(position))
			{
				return null;
			}
			if (ehTable.Data.IsSmall)
			{
				SmallExceptionHandlerTable smallTable = (SmallExceptionHandlerTable)ehTable.Data;
				if (!smallTable.Clauses.Data.Span.Span.Contains(position))
				{
					return null;
				}
				BufferField fieldByPosition = smallTable.Clauses.Data.GetFieldByPosition(position);
				SmallExceptionClause clause = (SmallExceptionClause)((fieldByPosition != null) ? fieldByPosition.Data : null);
				if (clause == null)
				{
					return null;
				}
				HexSpan? hexSpan;
				HexSpan? span = hexSpan = this.TryGetSpan(fatBody, position, clause.TryOffset.Data, clause.TryLength.Data);
				if (hexSpan != null)
				{
					return span;
				}
				span = (hexSpan = this.TryGetSpan(fatBody, position, clause.HandlerOffset.Data, clause.HandlerLength.Data));
				if (hexSpan != null)
				{
					return span;
				}
				if (clause.ClassTokenOrFilterOffset.Data.Span.Span.Contains(position))
				{
					if (clause.Flags.Data.ReadValue() == 0)
					{
						return DotNetHexFileStructureInfoProvider.TryGetTokenSpan(file, clause.ClassTokenOrFilterOffset.Data.ReadValue());
					}
					return this.TryGetSpan(fatBody, clause.ClassTokenOrFilterOffset.Data.ReadValue(), 1U);
				}
			}
			else
			{
				FatExceptionHandlerTable fatTable = (FatExceptionHandlerTable)ehTable.Data;
				if (!fatTable.Clauses.Data.Span.Span.Contains(position))
				{
					return null;
				}
				BufferField fieldByPosition2 = fatTable.Clauses.Data.GetFieldByPosition(position);
				FatExceptionClause clause2 = (FatExceptionClause)((fieldByPosition2 != null) ? fieldByPosition2.Data : null);
				if (clause2 == null)
				{
					return null;
				}
				HexSpan? hexSpan;
				HexSpan? span2 = hexSpan = this.TryGetSpan(fatBody, position, clause2.TryOffset.Data, clause2.TryLength.Data);
				if (hexSpan != null)
				{
					return span2;
				}
				span2 = (hexSpan = this.TryGetSpan(fatBody, position, clause2.HandlerOffset.Data, clause2.HandlerLength.Data));
				if (hexSpan != null)
				{
					return span2;
				}
				if (clause2.ClassTokenOrFilterOffset.Data.Span.Span.Contains(position))
				{
					if (clause2.Flags.Data.ReadValue() == 0U)
					{
						return DotNetHexFileStructureInfoProvider.TryGetTokenSpan(file, clause2.ClassTokenOrFilterOffset.Data.ReadValue());
					}
					return this.TryGetSpan(fatBody, clause2.ClassTokenOrFilterOffset.Data.ReadValue(), 1U);
				}
			}
			return null;
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00083800 File Offset: 0x00081A00
		private HexSpan? TryGetSpan(FatMethodBody fatBody, HexPosition position, UInt16Data offsetData, ByteData lengthData)
		{
			if (!offsetData.Span.Span.Contains(position))
			{
				return null;
			}
			return this.TryGetSpan(fatBody, (uint)offsetData.ReadValue(), (uint)lengthData.ReadValue());
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x00083844 File Offset: 0x00081A44
		private HexSpan? TryGetSpan(FatMethodBody fatBody, HexPosition position, UInt32Data offsetData, UInt32Data lengthData)
		{
			if (!offsetData.Span.Span.Contains(position))
			{
				return null;
			}
			return this.TryGetSpan(fatBody, offsetData.ReadValue(), lengthData.ReadValue());
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00083888 File Offset: 0x00081A88
		private HexSpan? TryGetSpan(FatMethodBody fatBody, uint offset, uint length)
		{
			HexPosition pos = fatBody.Instructions.Data.Span.Span.Start + offset;
			HexPosition end = pos + length;
			if (end > fatBody.Instructions.Data.Span.Span.End)
			{
				return null;
			}
			return new HexSpan?(HexSpan.FromBounds(pos, end));
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x00083910 File Offset: 0x00081B10
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, TableRecordData record, HexPosition position)
		{
			if (record.Token.Table != Table.ManifestResource)
			{
				return null;
			}
			if ((position - record.Span.Span.Start).ToUInt64() >= 4UL)
			{
				return null;
			}
			MDTable mdTable = record.TablesHeap.MDTables[40];
			if (!mdTable.IsValidRID(record.Token.Rid))
			{
				return null;
			}
			HexPosition recordPos = mdTable.Span.Start + (record.Token.Rid - 1U) * mdTable.RowSize;
			HexBuffer buffer = file.Buffer;
			uint offset = buffer.ReadUInt32(recordPos);
			uint implementation = (mdTable.TableInfo.Columns[3].Size == 2) ? ((uint)buffer.ReadUInt16(recordPos + mdTable.RowSize - 2)) : buffer.ReadUInt32(recordPos + mdTable.RowSize - 4);
			MDToken implementationToken;
			if (!CodedToken.Implementation.Decode(implementation, out implementationToken))
			{
				return null;
			}
			if (implementationToken.Rid != 0U)
			{
				return null;
			}
			DotNetHeaders headers = file.GetHeaders<DotNetHeaders>();
			DotNetResourceProvider resources = (headers != null) ? headers.ResourceProvider : null;
			if (resources == null)
			{
				return null;
			}
			if (offset >= resources.ResourcesSpan.Length)
			{
				return null;
			}
			HexPosition pos = resources.ResourcesSpan.Start + offset;
			uint size = (pos + 4 > resources.ResourcesSpan.End) ? 0U : buffer.ReadUInt32(pos);
			HexPosition end = pos + 4 + size;
			if (end > resources.ResourcesSpan.End)
			{
				return new HexSpan?(new HexSpan(pos, 0UL));
			}
			return new HexSpan?(HexSpan.FromBounds(pos, end));
		}

		// Token: 0x04000C7B RID: 3195
		private static readonly HexIndexes[] subStructFatWithEH = new HexIndexes[]
		{
			new HexIndexes(0, 4),
			new HexIndexes(4, 1),
			new HexIndexes(6, 1)
		};

		// Token: 0x04000C7C RID: 3196
		private static readonly HexIndexes[] subStructFatWithoutEH = new HexIndexes[]
		{
			new HexIndexes(0, 4),
			new HexIndexes(4, 1)
		};

		// Token: 0x04000C7D RID: 3197
		private static readonly HexIndexes[] multiResourceFields2 = new HexIndexes[]
		{
			new HexIndexes(0, 1),
			new HexIndexes(1, 1)
		};

		// Token: 0x04000C7E RID: 3198
		private static readonly HexIndexes[] multiResourceFields3 = new HexIndexes[]
		{
			new HexIndexes(0, 2),
			new HexIndexes(2, 1)
		};

		// Token: 0x04000C7F RID: 3199
		private static readonly HexIndexes[] stringsRecordIndexes = new HexIndexes[]
		{
			new HexIndexes(0, 1),
			new HexIndexes(1, 1)
		};

		// Token: 0x04000C80 RID: 3200
		private static readonly HexIndexes[] usRecordIndexes2 = new HexIndexes[]
		{
			new HexIndexes(0, 1),
			new HexIndexes(1, 1)
		};

		// Token: 0x04000C81 RID: 3201
		private static readonly HexIndexes[] usRecordIndexes3 = new HexIndexes[]
		{
			new HexIndexes(0, 1),
			new HexIndexes(1, 1),
			new HexIndexes(2, 1)
		};

		// Token: 0x04000C82 RID: 3202
		private static readonly HexIndexes[] blobRecordIndexes2 = new HexIndexes[]
		{
			new HexIndexes(0, 1),
			new HexIndexes(1, 1)
		};
	}
}
