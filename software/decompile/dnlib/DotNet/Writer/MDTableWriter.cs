using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000183 RID: 387
	public static class MDTableWriter
	{
		// Token: 0x06001462 RID: 5218 RVA: 0x00037A60 File Offset: 0x00035C60
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawModuleRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			ColumnInfo columnInfo3 = columns[3];
			ColumnInfo columnInfo4 = columns[4];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawModuleRow rawModuleRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawModuleRow.Generation);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawModuleRow.Name));
				columnInfo2.Write24(writer, rawModuleRow.Mvid);
				columnInfo3.Write24(writer, rawModuleRow.EncId);
				columnInfo4.Write24(writer, rawModuleRow.EncBaseId);
			}
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x00037AFC File Offset: 0x00035CFC
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawTypeRefRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawTypeRefRow rawTypeRefRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawTypeRefRow.ResolutionScope);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawTypeRefRow.Name));
				columnInfo3.Write24(writer, stringsHeap.GetOffset(rawTypeRefRow.Namespace));
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x00037B80 File Offset: 0x00035D80
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawTypeDefRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			ColumnInfo columnInfo3 = columns[3];
			ColumnInfo columnInfo4 = columns[4];
			ColumnInfo columnInfo5 = columns[5];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawTypeDefRow rawTypeDefRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawTypeDefRow.Flags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawTypeDefRow.Name));
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawTypeDefRow.Namespace));
				columnInfo3.Write24(writer, rawTypeDefRow.Extends);
				columnInfo4.Write24(writer, rawTypeDefRow.FieldList);
				columnInfo5.Write24(writer, rawTypeDefRow.MethodList);
			}
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x00037C38 File Offset: 0x00035E38
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFieldPtrRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawFieldPtrRow rawFieldPtrRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawFieldPtrRow.Field);
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x00037C7C File Offset: 0x00035E7C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFieldRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawFieldRow rawFieldRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawFieldRow.Flags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawFieldRow.Name));
				columnInfo2.Write24(writer, rawFieldRow.Signature);
			}
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x00037CF0 File Offset: 0x00035EF0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodPtrRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodPtrRow rawMethodPtrRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawMethodPtrRow.Method);
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00037D34 File Offset: 0x00035F34
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[3];
			ColumnInfo columnInfo2 = columns[4];
			ColumnInfo columnInfo3 = columns[5];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodRow rawMethodRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawMethodRow.RVA);
				writer.WriteUInt16(rawMethodRow.ImplFlags);
				writer.WriteUInt16(rawMethodRow.Flags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawMethodRow.Name));
				columnInfo2.Write24(writer, rawMethodRow.Signature);
				columnInfo3.Write24(writer, rawMethodRow.ParamList);
			}
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00037DD8 File Offset: 0x00035FD8
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawParamPtrRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawParamPtrRow rawParamPtrRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawParamPtrRow.Param);
			}
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00037E1C File Offset: 0x0003601C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawParamRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawParamRow rawParamRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawParamRow.Flags);
				writer.WriteUInt16(rawParamRow.Sequence);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawParamRow.Name));
			}
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00037E84 File Offset: 0x00036084
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawInterfaceImplRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawInterfaceImplRow rawInterfaceImplRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawInterfaceImplRow.Class);
				columnInfo2.Write24(writer, rawInterfaceImplRow.Interface);
			}
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x00037ED8 File Offset: 0x000360D8
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMemberRefRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawMemberRefRow rawMemberRefRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawMemberRefRow.Class);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawMemberRefRow.Name));
				columnInfo3.Write24(writer, rawMemberRefRow.Signature);
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00037F54 File Offset: 0x00036154
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawConstantRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[2];
			ColumnInfo columnInfo2 = columns[3];
			for (int i = 0; i < table.Rows; i++)
			{
				RawConstantRow rawConstantRow = table[(uint)(i + 1)];
				writer.WriteByte(rawConstantRow.Type);
				writer.WriteByte(rawConstantRow.Padding);
				columnInfo.Write24(writer, rawConstantRow.Parent);
				columnInfo2.Write24(writer, rawConstantRow.Value);
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00037FC0 File Offset: 0x000361C0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawCustomAttributeRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawCustomAttributeRow rawCustomAttributeRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawCustomAttributeRow.Parent);
				columnInfo2.Write24(writer, rawCustomAttributeRow.Type);
				columnInfo3.Write24(writer, rawCustomAttributeRow.Value);
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0003802C File Offset: 0x0003622C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFieldMarshalRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawFieldMarshalRow rawFieldMarshalRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawFieldMarshalRow.Parent);
				columnInfo2.Write24(writer, rawFieldMarshalRow.NativeType);
			}
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00038080 File Offset: 0x00036280
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawDeclSecurityRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawDeclSecurityRow rawDeclSecurityRow = table[(uint)(i + 1)];
				writer.WriteInt16(rawDeclSecurityRow.Action);
				columnInfo.Write24(writer, rawDeclSecurityRow.Parent);
				columnInfo2.Write24(writer, rawDeclSecurityRow.PermissionSet);
			}
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000380E0 File Offset: 0x000362E0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawClassLayoutRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawClassLayoutRow rawClassLayoutRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawClassLayoutRow.PackingSize);
				writer.WriteUInt32(rawClassLayoutRow.ClassSize);
				columnInfo.Write24(writer, rawClassLayoutRow.Parent);
			}
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0003813C File Offset: 0x0003633C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFieldLayoutRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawFieldLayoutRow rawFieldLayoutRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawFieldLayoutRow.OffSet);
				columnInfo.Write24(writer, rawFieldLayoutRow.Field);
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0003818C File Offset: 0x0003638C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawStandAloneSigRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawStandAloneSigRow rawStandAloneSigRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawStandAloneSigRow.Signature);
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000381D0 File Offset: 0x000363D0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawEventMapRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawEventMapRow rawEventMapRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawEventMapRow.Parent);
				columnInfo2.Write24(writer, rawEventMapRow.EventList);
			}
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00038224 File Offset: 0x00036424
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawEventPtrRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawEventPtrRow rawEventPtrRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawEventPtrRow.Event);
			}
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00038268 File Offset: 0x00036468
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawEventRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawEventRow rawEventRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawEventRow.EventFlags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawEventRow.Name));
				columnInfo2.Write24(writer, rawEventRow.EventType);
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x000382DC File Offset: 0x000364DC
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawPropertyMapRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawPropertyMapRow rawPropertyMapRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawPropertyMapRow.Parent);
				columnInfo2.Write24(writer, rawPropertyMapRow.PropertyList);
			}
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00038330 File Offset: 0x00036530
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawPropertyPtrRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawPropertyPtrRow rawPropertyPtrRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawPropertyPtrRow.Property);
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00038374 File Offset: 0x00036574
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawPropertyRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawPropertyRow rawPropertyRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawPropertyRow.PropFlags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawPropertyRow.Name));
				columnInfo2.Write24(writer, rawPropertyRow.Type);
			}
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000383E8 File Offset: 0x000365E8
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodSemanticsRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodSemanticsRow rawMethodSemanticsRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawMethodSemanticsRow.Semantic);
				columnInfo.Write24(writer, rawMethodSemanticsRow.Method);
				columnInfo2.Write24(writer, rawMethodSemanticsRow.Association);
			}
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00038448 File Offset: 0x00036648
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodImplRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodImplRow rawMethodImplRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawMethodImplRow.Class);
				columnInfo2.Write24(writer, rawMethodImplRow.MethodBody);
				columnInfo3.Write24(writer, rawMethodImplRow.MethodDeclaration);
			}
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x000384B4 File Offset: 0x000366B4
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawModuleRefRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawModuleRefRow rawModuleRefRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawModuleRefRow.Name));
			}
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00038504 File Offset: 0x00036704
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawTypeSpecRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[0];
			for (int i = 0; i < table.Rows; i++)
			{
				RawTypeSpecRow rawTypeSpecRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawTypeSpecRow.Signature);
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00038548 File Offset: 0x00036748
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawImplMapRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			ColumnInfo columnInfo3 = columns[3];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawImplMapRow rawImplMapRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawImplMapRow.MappingFlags);
				columnInfo.Write24(writer, rawImplMapRow.MemberForwarded);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawImplMapRow.ImportName));
				columnInfo3.Write24(writer, rawImplMapRow.ImportScope);
			}
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x000385D0 File Offset: 0x000367D0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFieldRVARow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawFieldRVARow rawFieldRVARow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawFieldRVARow.RVA);
				columnInfo.Write24(writer, rawFieldRVARow.Field);
			}
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00038620 File Offset: 0x00036820
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawENCLogRow> table)
		{
			for (int i = 0; i < table.Rows; i++)
			{
				RawENCLogRow rawENCLogRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawENCLogRow.Token);
				writer.WriteUInt32(rawENCLogRow.FuncCode);
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x00038660 File Offset: 0x00036860
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawENCMapRow> table)
		{
			for (int i = 0; i < table.Rows; i++)
			{
				RawENCMapRow rawENCMapRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawENCMapRow.Token);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00038694 File Offset: 0x00036894
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[6];
			ColumnInfo columnInfo2 = columns[7];
			ColumnInfo columnInfo3 = columns[8];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyRow rawAssemblyRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawAssemblyRow.HashAlgId);
				writer.WriteUInt16(rawAssemblyRow.MajorVersion);
				writer.WriteUInt16(rawAssemblyRow.MinorVersion);
				writer.WriteUInt16(rawAssemblyRow.BuildNumber);
				writer.WriteUInt16(rawAssemblyRow.RevisionNumber);
				writer.WriteUInt32(rawAssemblyRow.Flags);
				columnInfo.Write24(writer, rawAssemblyRow.PublicKey);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawAssemblyRow.Name));
				columnInfo3.Write24(writer, stringsHeap.GetOffset(rawAssemblyRow.Locale));
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0003876C File Offset: 0x0003696C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyProcessorRow> table)
		{
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyProcessorRow rawAssemblyProcessorRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawAssemblyProcessorRow.Processor);
			}
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x000387A0 File Offset: 0x000369A0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyOSRow> table)
		{
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyOSRow rawAssemblyOSRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawAssemblyOSRow.OSPlatformId);
				writer.WriteUInt32(rawAssemblyOSRow.OSMajorVersion);
				writer.WriteUInt32(rawAssemblyOSRow.OSMinorVersion);
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000387EC File Offset: 0x000369EC
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyRefRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[5];
			ColumnInfo columnInfo2 = columns[6];
			ColumnInfo columnInfo3 = columns[7];
			ColumnInfo columnInfo4 = columns[8];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyRefRow rawAssemblyRefRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawAssemblyRefRow.MajorVersion);
				writer.WriteUInt16(rawAssemblyRefRow.MinorVersion);
				writer.WriteUInt16(rawAssemblyRefRow.BuildNumber);
				writer.WriteUInt16(rawAssemblyRefRow.RevisionNumber);
				writer.WriteUInt32(rawAssemblyRefRow.Flags);
				columnInfo.Write24(writer, rawAssemblyRefRow.PublicKeyOrToken);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawAssemblyRefRow.Name));
				columnInfo3.Write24(writer, stringsHeap.GetOffset(rawAssemblyRefRow.Locale));
				columnInfo4.Write24(writer, rawAssemblyRefRow.HashValue);
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x000388CC File Offset: 0x00036ACC
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyRefProcessorRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyRefProcessorRow rawAssemblyRefProcessorRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawAssemblyRefProcessorRow.Processor);
				columnInfo.Write24(writer, rawAssemblyRefProcessorRow.AssemblyRef);
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0003891C File Offset: 0x00036B1C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawAssemblyRefOSRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[3];
			for (int i = 0; i < table.Rows; i++)
			{
				RawAssemblyRefOSRow rawAssemblyRefOSRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawAssemblyRefOSRow.OSPlatformId);
				writer.WriteUInt32(rawAssemblyRefOSRow.OSMajorVersion);
				writer.WriteUInt32(rawAssemblyRefOSRow.OSMinorVersion);
				columnInfo.Write24(writer, rawAssemblyRefOSRow.AssemblyRef);
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00038984 File Offset: 0x00036B84
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawFileRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[1];
			ColumnInfo columnInfo2 = columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawFileRow rawFileRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawFileRow.Flags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawFileRow.Name));
				columnInfo2.Write24(writer, rawFileRow.HashValue);
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000389F8 File Offset: 0x00036BF8
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawExportedTypeRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[2];
			ColumnInfo columnInfo2 = columns[3];
			ColumnInfo columnInfo3 = columns[4];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawExportedTypeRow rawExportedTypeRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawExportedTypeRow.Flags);
				writer.WriteUInt32(rawExportedTypeRow.TypeDefId);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawExportedTypeRow.TypeName));
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawExportedTypeRow.TypeNamespace));
				columnInfo3.Write24(writer, rawExportedTypeRow.Implementation);
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00038A94 File Offset: 0x00036C94
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawManifestResourceRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[2];
			ColumnInfo columnInfo2 = columns[3];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawManifestResourceRow rawManifestResourceRow = table[(uint)(i + 1)];
				writer.WriteUInt32(rawManifestResourceRow.Offset);
				writer.WriteUInt32(rawManifestResourceRow.Flags);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawManifestResourceRow.Name));
				columnInfo2.Write24(writer, rawManifestResourceRow.Implementation);
			}
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00038B14 File Offset: 0x00036D14
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawNestedClassRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawNestedClassRow rawNestedClassRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawNestedClassRow.NestedClass);
				columnInfo2.Write24(writer, rawNestedClassRow.EnclosingClass);
			}
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00038B68 File Offset: 0x00036D68
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawGenericParamRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[2];
			ColumnInfo columnInfo2 = columns[3];
			StringsHeap stringsHeap = metadata.StringsHeap;
			if (columns.Length >= 5)
			{
				ColumnInfo columnInfo3 = columns[4];
				for (int i = 0; i < table.Rows; i++)
				{
					RawGenericParamRow rawGenericParamRow = table[(uint)(i + 1)];
					writer.WriteUInt16(rawGenericParamRow.Number);
					writer.WriteUInt16(rawGenericParamRow.Flags);
					columnInfo.Write24(writer, rawGenericParamRow.Owner);
					columnInfo2.Write24(writer, stringsHeap.GetOffset(rawGenericParamRow.Name));
					columnInfo3.Write24(writer, rawGenericParamRow.Kind);
				}
				return;
			}
			for (int j = 0; j < table.Rows; j++)
			{
				RawGenericParamRow rawGenericParamRow2 = table[(uint)(j + 1)];
				writer.WriteUInt16(rawGenericParamRow2.Number);
				writer.WriteUInt16(rawGenericParamRow2.Flags);
				columnInfo.Write24(writer, rawGenericParamRow2.Owner);
				columnInfo2.Write24(writer, stringsHeap.GetOffset(rawGenericParamRow2.Name));
			}
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00038C68 File Offset: 0x00036E68
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodSpecRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodSpecRow rawMethodSpecRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawMethodSpecRow.Method);
				columnInfo2.Write24(writer, rawMethodSpecRow.Instantiation);
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00038CBC File Offset: 0x00036EBC
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawGenericParamConstraintRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawGenericParamConstraintRow rawGenericParamConstraintRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawGenericParamConstraintRow.Owner);
				columnInfo2.Write24(writer, rawGenericParamConstraintRow.Constraint);
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00038D10 File Offset: 0x00036F10
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawDocumentRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			ColumnInfo columnInfo4 = columns[3];
			for (int i = 0; i < table.Rows; i++)
			{
				RawDocumentRow rawDocumentRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawDocumentRow.Name);
				columnInfo2.Write24(writer, rawDocumentRow.HashAlgorithm);
				columnInfo3.Write24(writer, rawDocumentRow.Hash);
				columnInfo4.Write24(writer, rawDocumentRow.Language);
			}
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00038D90 File Offset: 0x00036F90
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawMethodDebugInformationRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawMethodDebugInformationRow rawMethodDebugInformationRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawMethodDebugInformationRow.Document);
				columnInfo2.Write24(writer, rawMethodDebugInformationRow.SequencePoints);
			}
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00038DE4 File Offset: 0x00036FE4
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawLocalScopeRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			ColumnInfo columnInfo4 = columns[3];
			for (int i = 0; i < table.Rows; i++)
			{
				RawLocalScopeRow rawLocalScopeRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawLocalScopeRow.Method);
				columnInfo2.Write24(writer, rawLocalScopeRow.ImportScope);
				columnInfo3.Write24(writer, rawLocalScopeRow.VariableList);
				columnInfo4.Write24(writer, rawLocalScopeRow.ConstantList);
				writer.WriteUInt32(rawLocalScopeRow.StartOffset);
				writer.WriteUInt32(rawLocalScopeRow.Length);
			}
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00038E80 File Offset: 0x00037080
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawLocalVariableRow> table)
		{
			ColumnInfo columnInfo = table.TableInfo.Columns[2];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawLocalVariableRow rawLocalVariableRow = table[(uint)(i + 1)];
				writer.WriteUInt16(rawLocalVariableRow.Attributes);
				writer.WriteUInt16(rawLocalVariableRow.Index);
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawLocalVariableRow.Name));
			}
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00038EE8 File Offset: 0x000370E8
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawLocalConstantRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			StringsHeap stringsHeap = metadata.StringsHeap;
			for (int i = 0; i < table.Rows; i++)
			{
				RawLocalConstantRow rawLocalConstantRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, stringsHeap.GetOffset(rawLocalConstantRow.Name));
				columnInfo2.Write24(writer, rawLocalConstantRow.Signature);
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00038F4C File Offset: 0x0003714C
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawImportScopeRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawImportScopeRow rawImportScopeRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawImportScopeRow.Parent);
				columnInfo2.Write24(writer, rawImportScopeRow.Imports);
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00038FA0 File Offset: 0x000371A0
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawStateMachineMethodRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			for (int i = 0; i < table.Rows; i++)
			{
				RawStateMachineMethodRow rawStateMachineMethodRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawStateMachineMethodRow.MoveNextMethod);
				columnInfo2.Write24(writer, rawStateMachineMethodRow.KickoffMethod);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00038FF4 File Offset: 0x000371F4
		public static void Write(this DataWriter writer, Metadata metadata, MDTable<RawCustomDebugInformationRow> table)
		{
			ColumnInfo[] columns = table.TableInfo.Columns;
			ColumnInfo columnInfo = columns[0];
			ColumnInfo columnInfo2 = columns[1];
			ColumnInfo columnInfo3 = columns[2];
			for (int i = 0; i < table.Rows; i++)
			{
				RawCustomDebugInformationRow rawCustomDebugInformationRow = table[(uint)(i + 1)];
				columnInfo.Write24(writer, rawCustomDebugInformationRow.Parent);
				columnInfo2.Write24(writer, rawCustomDebugInformationRow.Kind);
				columnInfo3.Write24(writer, rawCustomDebugInformationRow.Value);
			}
		}
	}
}
