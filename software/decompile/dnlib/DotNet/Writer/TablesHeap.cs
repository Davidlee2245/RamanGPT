using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B4 RID: 436
	public sealed class TablesHeap : IHeap, IChunk
	{
		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x00049FC3 File Offset: 0x000481C3
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x00049FCB File Offset: 0x000481CB
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x00049FD3 File Offset: 0x000481D3
		public string Name
		{
			get
			{
				if (!this.IsENC)
				{
					return "#~";
				}
				return "#-";
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x00049FE8 File Offset: 0x000481E8
		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x00049FEC File Offset: 0x000481EC
		public bool IsENC
		{
			get
			{
				if (this.options.UseENC != null)
				{
					return this.options.UseENC.Value;
				}
				return this.hasDeletedRows || !this.FieldPtrTable.IsEmpty || !this.MethodPtrTable.IsEmpty || !this.ParamPtrTable.IsEmpty || !this.EventPtrTable.IsEmpty || !this.PropertyPtrTable.IsEmpty || (!this.InterfaceImplTable.IsEmpty && !this.InterfaceImplTable.IsSorted) || (!this.ConstantTable.IsEmpty && !this.ConstantTable.IsSorted) || (!this.CustomAttributeTable.IsEmpty && !this.CustomAttributeTable.IsSorted) || (!this.FieldMarshalTable.IsEmpty && !this.FieldMarshalTable.IsSorted) || (!this.DeclSecurityTable.IsEmpty && !this.DeclSecurityTable.IsSorted) || (!this.ClassLayoutTable.IsEmpty && !this.ClassLayoutTable.IsSorted) || (!this.FieldLayoutTable.IsEmpty && !this.FieldLayoutTable.IsSorted) || (!this.EventMapTable.IsEmpty && !this.EventMapTable.IsSorted) || (!this.PropertyMapTable.IsEmpty && !this.PropertyMapTable.IsSorted) || (!this.MethodSemanticsTable.IsEmpty && !this.MethodSemanticsTable.IsSorted) || (!this.MethodImplTable.IsEmpty && !this.MethodImplTable.IsSorted) || (!this.ImplMapTable.IsEmpty && !this.ImplMapTable.IsSorted) || (!this.FieldRVATable.IsEmpty && !this.FieldRVATable.IsSorted) || (!this.NestedClassTable.IsEmpty && !this.NestedClassTable.IsSorted) || (!this.GenericParamTable.IsEmpty && !this.GenericParamTable.IsSorted) || (!this.GenericParamConstraintTable.IsEmpty && !this.GenericParamConstraintTable.IsSorted);
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x0004A23D File Offset: 0x0004843D
		// (set) Token: 0x060017C7 RID: 6087 RVA: 0x0004A245 File Offset: 0x00048445
		public bool HasDeletedRows
		{
			get
			{
				return this.hasDeletedRows;
			}
			set
			{
				this.hasDeletedRows = value;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x0004A24E File Offset: 0x0004844E
		// (set) Token: 0x060017C9 RID: 6089 RVA: 0x0004A256 File Offset: 0x00048456
		public bool BigStrings
		{
			get
			{
				return this.bigStrings;
			}
			set
			{
				this.bigStrings = value;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x0004A25F File Offset: 0x0004845F
		// (set) Token: 0x060017CB RID: 6091 RVA: 0x0004A267 File Offset: 0x00048467
		public bool BigGuid
		{
			get
			{
				return this.bigGuid;
			}
			set
			{
				this.bigGuid = value;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x0004A270 File Offset: 0x00048470
		// (set) Token: 0x060017CD RID: 6093 RVA: 0x0004A278 File Offset: 0x00048478
		public bool BigBlob
		{
			get
			{
				return this.bigBlob;
			}
			set
			{
				this.bigBlob = value;
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0004A284 File Offset: 0x00048484
		public TablesHeap(Metadata metadata, TablesHeapOptions options)
		{
			this.metadata = metadata;
			this.options = (options ?? new TablesHeapOptions());
			this.hasDeletedRows = this.options.HasDeletedRows.GetValueOrDefault();
			this.Tables = new IMDTable[]
			{
				this.ModuleTable,
				this.TypeRefTable,
				this.TypeDefTable,
				this.FieldPtrTable,
				this.FieldTable,
				this.MethodPtrTable,
				this.MethodTable,
				this.ParamPtrTable,
				this.ParamTable,
				this.InterfaceImplTable,
				this.MemberRefTable,
				this.ConstantTable,
				this.CustomAttributeTable,
				this.FieldMarshalTable,
				this.DeclSecurityTable,
				this.ClassLayoutTable,
				this.FieldLayoutTable,
				this.StandAloneSigTable,
				this.EventMapTable,
				this.EventPtrTable,
				this.EventTable,
				this.PropertyMapTable,
				this.PropertyPtrTable,
				this.PropertyTable,
				this.MethodSemanticsTable,
				this.MethodImplTable,
				this.ModuleRefTable,
				this.TypeSpecTable,
				this.ImplMapTable,
				this.FieldRVATable,
				this.ENCLogTable,
				this.ENCMapTable,
				this.AssemblyTable,
				this.AssemblyProcessorTable,
				this.AssemblyOSTable,
				this.AssemblyRefTable,
				this.AssemblyRefProcessorTable,
				this.AssemblyRefOSTable,
				this.FileTable,
				this.ExportedTypeTable,
				this.ManifestResourceTable,
				this.NestedClassTable,
				this.GenericParamTable,
				this.MethodSpecTable,
				this.GenericParamConstraintTable,
				new MDTable<TablesHeap.RawDummyRow>((Table)45, TablesHeap.RawDummyRow.Comparer),
				new MDTable<TablesHeap.RawDummyRow>((Table)46, TablesHeap.RawDummyRow.Comparer),
				new MDTable<TablesHeap.RawDummyRow>((Table)47, TablesHeap.RawDummyRow.Comparer),
				this.DocumentTable,
				this.MethodDebugInformationTable,
				this.LocalScopeTable,
				this.LocalVariableTable,
				this.LocalConstantTable,
				this.ImportScopeTable,
				this.StateMachineMethodTable,
				this.CustomDebugInformationTable
			};
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0004A8BC File Offset: 0x00048ABC
		public void SetReadOnly()
		{
			IMDTable[] tables = this.Tables;
			for (int i = 0; i < tables.Length; i++)
			{
				tables[i].SetReadOnly();
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0004A8E6 File Offset: 0x00048AE6
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0004A8F6 File Offset: 0x00048AF6
		public uint GetFileLength()
		{
			if (this.length == 0U)
			{
				this.CalculateLength();
			}
			return Utils.AlignUp(this.length, 4U);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0004A912 File Offset: 0x00048B12
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0004A91C File Offset: 0x00048B1C
		public void CalculateLength()
		{
			if (this.length != 0U)
			{
				return;
			}
			this.SetReadOnly();
			this.majorVersion = (this.options.MajorVersion ?? 2);
			this.minorVersion = this.options.MinorVersion.GetValueOrDefault();
			if (((int)this.majorVersion << 8 | (int)this.minorVersion) <= 256 && (!this.GenericParamTable.IsEmpty || !this.MethodSpecTable.IsEmpty || !this.GenericParamConstraintTable.IsEmpty))
			{
				throw new ModuleWriterException("Tables heap version <= v1.0 but generic tables are not empty");
			}
			DotNetTableSizes dotNetTableSizes = new DotNetTableSizes();
			TableInfo[] array = dotNetTableSizes.CreateTables(this.majorVersion, this.minorVersion);
			uint[] rowCounts = this.GetRowCounts();
			dotNetTableSizes.InitializeSizes(this.bigStrings, this.bigGuid, this.bigBlob, this.systemTables ?? rowCounts, rowCounts);
			for (int i = 0; i < this.Tables.Length; i++)
			{
				this.Tables[i].TableInfo = array[i];
			}
			this.length = 24U;
			foreach (IMDTable imdtable in this.Tables)
			{
				if (!imdtable.IsEmpty)
				{
					this.length += (uint)(4 + imdtable.TableInfo.RowSize * imdtable.Rows);
				}
			}
			if (this.options.ExtraData != null)
			{
				this.length += 4U;
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0004AA98 File Offset: 0x00048C98
		private uint[] GetRowCounts()
		{
			uint[] array = new uint[this.Tables.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (uint)this.Tables[i].Rows;
			}
			return array;
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0004AAD4 File Offset: 0x00048CD4
		internal void GetSystemTableRows(out ulong mask, uint[] tables)
		{
			if (tables.Length != 64)
			{
				throw new InvalidOperationException();
			}
			ulong validMask = this.GetValidMask();
			ulong num = 1UL;
			mask = 0UL;
			int i = 0;
			while (i < 64)
			{
				if (DotNetTableSizes.IsSystemTable((Table)i))
				{
					if ((validMask & num) != 0UL)
					{
						tables[i] = (uint)this.Tables[i].Rows;
						mask |= num;
					}
					else
					{
						tables[i] = 0U;
					}
				}
				else
				{
					tables[i] = 0U;
				}
				i++;
				num <<= 1;
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0004AB3D File Offset: 0x00048D3D
		internal void SetSystemTableRows(uint[] systemTables)
		{
			this.systemTables = (uint[])systemTables.Clone();
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0004AB50 File Offset: 0x00048D50
		public void WriteTo(DataWriter writer)
		{
			writer.WriteUInt32(this.options.Reserved1.GetValueOrDefault());
			writer.WriteByte(this.majorVersion);
			writer.WriteByte(this.minorVersion);
			writer.WriteByte((byte)this.GetMDStreamFlags());
			writer.WriteByte(this.GetLog2Rid());
			writer.WriteUInt64(this.GetValidMask());
			writer.WriteUInt64(this.GetSortedMask());
			foreach (IMDTable imdtable in this.Tables)
			{
				if (!imdtable.IsEmpty)
				{
					writer.WriteInt32(imdtable.Rows);
				}
			}
			if (this.options.ExtraData != null)
			{
				writer.WriteUInt32(this.options.ExtraData.Value);
			}
			writer.Write(this.metadata, this.ModuleTable);
			writer.Write(this.metadata, this.TypeRefTable);
			writer.Write(this.metadata, this.TypeDefTable);
			writer.Write(this.metadata, this.FieldPtrTable);
			writer.Write(this.metadata, this.FieldTable);
			writer.Write(this.metadata, this.MethodPtrTable);
			writer.Write(this.metadata, this.MethodTable);
			writer.Write(this.metadata, this.ParamPtrTable);
			writer.Write(this.metadata, this.ParamTable);
			writer.Write(this.metadata, this.InterfaceImplTable);
			writer.Write(this.metadata, this.MemberRefTable);
			writer.Write(this.metadata, this.ConstantTable);
			writer.Write(this.metadata, this.CustomAttributeTable);
			writer.Write(this.metadata, this.FieldMarshalTable);
			writer.Write(this.metadata, this.DeclSecurityTable);
			writer.Write(this.metadata, this.ClassLayoutTable);
			writer.Write(this.metadata, this.FieldLayoutTable);
			writer.Write(this.metadata, this.StandAloneSigTable);
			writer.Write(this.metadata, this.EventMapTable);
			writer.Write(this.metadata, this.EventPtrTable);
			writer.Write(this.metadata, this.EventTable);
			writer.Write(this.metadata, this.PropertyMapTable);
			writer.Write(this.metadata, this.PropertyPtrTable);
			writer.Write(this.metadata, this.PropertyTable);
			writer.Write(this.metadata, this.MethodSemanticsTable);
			writer.Write(this.metadata, this.MethodImplTable);
			writer.Write(this.metadata, this.ModuleRefTable);
			writer.Write(this.metadata, this.TypeSpecTable);
			writer.Write(this.metadata, this.ImplMapTable);
			writer.Write(this.metadata, this.FieldRVATable);
			writer.Write(this.metadata, this.ENCLogTable);
			writer.Write(this.metadata, this.ENCMapTable);
			writer.Write(this.metadata, this.AssemblyTable);
			writer.Write(this.metadata, this.AssemblyProcessorTable);
			writer.Write(this.metadata, this.AssemblyOSTable);
			writer.Write(this.metadata, this.AssemblyRefTable);
			writer.Write(this.metadata, this.AssemblyRefProcessorTable);
			writer.Write(this.metadata, this.AssemblyRefOSTable);
			writer.Write(this.metadata, this.FileTable);
			writer.Write(this.metadata, this.ExportedTypeTable);
			writer.Write(this.metadata, this.ManifestResourceTable);
			writer.Write(this.metadata, this.NestedClassTable);
			writer.Write(this.metadata, this.GenericParamTable);
			writer.Write(this.metadata, this.MethodSpecTable);
			writer.Write(this.metadata, this.GenericParamConstraintTable);
			writer.Write(this.metadata, this.DocumentTable);
			writer.Write(this.metadata, this.MethodDebugInformationTable);
			writer.Write(this.metadata, this.LocalScopeTable);
			writer.Write(this.metadata, this.LocalVariableTable);
			writer.Write(this.metadata, this.LocalConstantTable);
			writer.Write(this.metadata, this.ImportScopeTable);
			writer.Write(this.metadata, this.StateMachineMethodTable);
			writer.Write(this.metadata, this.CustomDebugInformationTable);
			writer.WriteZeroes((int)(Utils.AlignUp(this.length, 4U) - this.length));
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0004AFE4 File Offset: 0x000491E4
		private MDStreamFlags GetMDStreamFlags()
		{
			MDStreamFlags mdstreamFlags = (MDStreamFlags)0;
			if (this.bigStrings)
			{
				mdstreamFlags |= MDStreamFlags.BigStrings;
			}
			if (this.bigGuid)
			{
				mdstreamFlags |= MDStreamFlags.BigGUID;
			}
			if (this.bigBlob)
			{
				mdstreamFlags |= MDStreamFlags.BigBlob;
			}
			if (this.options.ExtraData != null)
			{
				mdstreamFlags |= MDStreamFlags.ExtraData;
			}
			if (this.hasDeletedRows)
			{
				mdstreamFlags |= MDStreamFlags.HasDelete;
			}
			return mdstreamFlags;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0004B03F File Offset: 0x0004923F
		private byte GetLog2Rid()
		{
			return 1;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0004B044 File Offset: 0x00049244
		private ulong GetValidMask()
		{
			ulong num = 0UL;
			foreach (IMDTable imdtable in this.Tables)
			{
				if (!imdtable.IsEmpty)
				{
					num |= 1UL << (int)imdtable.Table;
				}
			}
			return num;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0004B088 File Offset: 0x00049288
		private ulong GetSortedMask()
		{
			ulong num = 0UL;
			foreach (IMDTable imdtable in this.Tables)
			{
				if (imdtable.IsSorted)
				{
					num |= 1UL << (int)imdtable.Table;
				}
			}
			return num;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0004B0C9 File Offset: 0x000492C9
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000821 RID: 2081
		private uint length;

		// Token: 0x04000822 RID: 2082
		private byte majorVersion;

		// Token: 0x04000823 RID: 2083
		private byte minorVersion;

		// Token: 0x04000824 RID: 2084
		private bool bigStrings;

		// Token: 0x04000825 RID: 2085
		private bool bigGuid;

		// Token: 0x04000826 RID: 2086
		private bool bigBlob;

		// Token: 0x04000827 RID: 2087
		private bool hasDeletedRows;

		// Token: 0x04000828 RID: 2088
		private readonly Metadata metadata;

		// Token: 0x04000829 RID: 2089
		private readonly TablesHeapOptions options;

		// Token: 0x0400082A RID: 2090
		private FileOffset offset;

		// Token: 0x0400082B RID: 2091
		private RVA rva;

		// Token: 0x0400082C RID: 2092
		public readonly MDTable<RawModuleRow> ModuleTable = new MDTable<RawModuleRow>(Table.Module, RawRowEqualityComparer.Instance);

		// Token: 0x0400082D RID: 2093
		public readonly MDTable<RawTypeRefRow> TypeRefTable = new MDTable<RawTypeRefRow>(Table.TypeRef, RawRowEqualityComparer.Instance);

		// Token: 0x0400082E RID: 2094
		public readonly MDTable<RawTypeDefRow> TypeDefTable = new MDTable<RawTypeDefRow>(Table.TypeDef, RawRowEqualityComparer.Instance);

		// Token: 0x0400082F RID: 2095
		public readonly MDTable<RawFieldPtrRow> FieldPtrTable = new MDTable<RawFieldPtrRow>(Table.FieldPtr, RawRowEqualityComparer.Instance);

		// Token: 0x04000830 RID: 2096
		public readonly MDTable<RawFieldRow> FieldTable = new MDTable<RawFieldRow>(Table.Field, RawRowEqualityComparer.Instance);

		// Token: 0x04000831 RID: 2097
		public readonly MDTable<RawMethodPtrRow> MethodPtrTable = new MDTable<RawMethodPtrRow>(Table.MethodPtr, RawRowEqualityComparer.Instance);

		// Token: 0x04000832 RID: 2098
		public readonly MDTable<RawMethodRow> MethodTable = new MDTable<RawMethodRow>(Table.Method, RawRowEqualityComparer.Instance);

		// Token: 0x04000833 RID: 2099
		public readonly MDTable<RawParamPtrRow> ParamPtrTable = new MDTable<RawParamPtrRow>(Table.ParamPtr, RawRowEqualityComparer.Instance);

		// Token: 0x04000834 RID: 2100
		public readonly MDTable<RawParamRow> ParamTable = new MDTable<RawParamRow>(Table.Param, RawRowEqualityComparer.Instance);

		// Token: 0x04000835 RID: 2101
		public readonly MDTable<RawInterfaceImplRow> InterfaceImplTable = new MDTable<RawInterfaceImplRow>(Table.InterfaceImpl, RawRowEqualityComparer.Instance);

		// Token: 0x04000836 RID: 2102
		public readonly MDTable<RawMemberRefRow> MemberRefTable = new MDTable<RawMemberRefRow>(Table.MemberRef, RawRowEqualityComparer.Instance);

		// Token: 0x04000837 RID: 2103
		public readonly MDTable<RawConstantRow> ConstantTable = new MDTable<RawConstantRow>(Table.Constant, RawRowEqualityComparer.Instance);

		// Token: 0x04000838 RID: 2104
		public readonly MDTable<RawCustomAttributeRow> CustomAttributeTable = new MDTable<RawCustomAttributeRow>(Table.CustomAttribute, RawRowEqualityComparer.Instance);

		// Token: 0x04000839 RID: 2105
		public readonly MDTable<RawFieldMarshalRow> FieldMarshalTable = new MDTable<RawFieldMarshalRow>(Table.FieldMarshal, RawRowEqualityComparer.Instance);

		// Token: 0x0400083A RID: 2106
		public readonly MDTable<RawDeclSecurityRow> DeclSecurityTable = new MDTable<RawDeclSecurityRow>(Table.DeclSecurity, RawRowEqualityComparer.Instance);

		// Token: 0x0400083B RID: 2107
		public readonly MDTable<RawClassLayoutRow> ClassLayoutTable = new MDTable<RawClassLayoutRow>(Table.ClassLayout, RawRowEqualityComparer.Instance);

		// Token: 0x0400083C RID: 2108
		public readonly MDTable<RawFieldLayoutRow> FieldLayoutTable = new MDTable<RawFieldLayoutRow>(Table.FieldLayout, RawRowEqualityComparer.Instance);

		// Token: 0x0400083D RID: 2109
		public readonly MDTable<RawStandAloneSigRow> StandAloneSigTable = new MDTable<RawStandAloneSigRow>(Table.StandAloneSig, RawRowEqualityComparer.Instance);

		// Token: 0x0400083E RID: 2110
		public readonly MDTable<RawEventMapRow> EventMapTable = new MDTable<RawEventMapRow>(Table.EventMap, RawRowEqualityComparer.Instance);

		// Token: 0x0400083F RID: 2111
		public readonly MDTable<RawEventPtrRow> EventPtrTable = new MDTable<RawEventPtrRow>(Table.EventPtr, RawRowEqualityComparer.Instance);

		// Token: 0x04000840 RID: 2112
		public readonly MDTable<RawEventRow> EventTable = new MDTable<RawEventRow>(Table.Event, RawRowEqualityComparer.Instance);

		// Token: 0x04000841 RID: 2113
		public readonly MDTable<RawPropertyMapRow> PropertyMapTable = new MDTable<RawPropertyMapRow>(Table.PropertyMap, RawRowEqualityComparer.Instance);

		// Token: 0x04000842 RID: 2114
		public readonly MDTable<RawPropertyPtrRow> PropertyPtrTable = new MDTable<RawPropertyPtrRow>(Table.PropertyPtr, RawRowEqualityComparer.Instance);

		// Token: 0x04000843 RID: 2115
		public readonly MDTable<RawPropertyRow> PropertyTable = new MDTable<RawPropertyRow>(Table.Property, RawRowEqualityComparer.Instance);

		// Token: 0x04000844 RID: 2116
		public readonly MDTable<RawMethodSemanticsRow> MethodSemanticsTable = new MDTable<RawMethodSemanticsRow>(Table.MethodSemantics, RawRowEqualityComparer.Instance);

		// Token: 0x04000845 RID: 2117
		public readonly MDTable<RawMethodImplRow> MethodImplTable = new MDTable<RawMethodImplRow>(Table.MethodImpl, RawRowEqualityComparer.Instance);

		// Token: 0x04000846 RID: 2118
		public readonly MDTable<RawModuleRefRow> ModuleRefTable = new MDTable<RawModuleRefRow>(Table.ModuleRef, RawRowEqualityComparer.Instance);

		// Token: 0x04000847 RID: 2119
		public readonly MDTable<RawTypeSpecRow> TypeSpecTable = new MDTable<RawTypeSpecRow>(Table.TypeSpec, RawRowEqualityComparer.Instance);

		// Token: 0x04000848 RID: 2120
		public readonly MDTable<RawImplMapRow> ImplMapTable = new MDTable<RawImplMapRow>(Table.ImplMap, RawRowEqualityComparer.Instance);

		// Token: 0x04000849 RID: 2121
		public readonly MDTable<RawFieldRVARow> FieldRVATable = new MDTable<RawFieldRVARow>(Table.FieldRVA, RawRowEqualityComparer.Instance);

		// Token: 0x0400084A RID: 2122
		public readonly MDTable<RawENCLogRow> ENCLogTable = new MDTable<RawENCLogRow>(Table.ENCLog, RawRowEqualityComparer.Instance);

		// Token: 0x0400084B RID: 2123
		public readonly MDTable<RawENCMapRow> ENCMapTable = new MDTable<RawENCMapRow>(Table.ENCMap, RawRowEqualityComparer.Instance);

		// Token: 0x0400084C RID: 2124
		public readonly MDTable<RawAssemblyRow> AssemblyTable = new MDTable<RawAssemblyRow>(Table.Assembly, RawRowEqualityComparer.Instance);

		// Token: 0x0400084D RID: 2125
		public readonly MDTable<RawAssemblyProcessorRow> AssemblyProcessorTable = new MDTable<RawAssemblyProcessorRow>(Table.AssemblyProcessor, RawRowEqualityComparer.Instance);

		// Token: 0x0400084E RID: 2126
		public readonly MDTable<RawAssemblyOSRow> AssemblyOSTable = new MDTable<RawAssemblyOSRow>(Table.AssemblyOS, RawRowEqualityComparer.Instance);

		// Token: 0x0400084F RID: 2127
		public readonly MDTable<RawAssemblyRefRow> AssemblyRefTable = new MDTable<RawAssemblyRefRow>(Table.AssemblyRef, RawRowEqualityComparer.Instance);

		// Token: 0x04000850 RID: 2128
		public readonly MDTable<RawAssemblyRefProcessorRow> AssemblyRefProcessorTable = new MDTable<RawAssemblyRefProcessorRow>(Table.AssemblyRefProcessor, RawRowEqualityComparer.Instance);

		// Token: 0x04000851 RID: 2129
		public readonly MDTable<RawAssemblyRefOSRow> AssemblyRefOSTable = new MDTable<RawAssemblyRefOSRow>(Table.AssemblyRefOS, RawRowEqualityComparer.Instance);

		// Token: 0x04000852 RID: 2130
		public readonly MDTable<RawFileRow> FileTable = new MDTable<RawFileRow>(Table.File, RawRowEqualityComparer.Instance);

		// Token: 0x04000853 RID: 2131
		public readonly MDTable<RawExportedTypeRow> ExportedTypeTable = new MDTable<RawExportedTypeRow>(Table.ExportedType, RawRowEqualityComparer.Instance);

		// Token: 0x04000854 RID: 2132
		public readonly MDTable<RawManifestResourceRow> ManifestResourceTable = new MDTable<RawManifestResourceRow>(Table.ManifestResource, RawRowEqualityComparer.Instance);

		// Token: 0x04000855 RID: 2133
		public readonly MDTable<RawNestedClassRow> NestedClassTable = new MDTable<RawNestedClassRow>(Table.NestedClass, RawRowEqualityComparer.Instance);

		// Token: 0x04000856 RID: 2134
		public readonly MDTable<RawGenericParamRow> GenericParamTable = new MDTable<RawGenericParamRow>(Table.GenericParam, RawRowEqualityComparer.Instance);

		// Token: 0x04000857 RID: 2135
		public readonly MDTable<RawMethodSpecRow> MethodSpecTable = new MDTable<RawMethodSpecRow>(Table.MethodSpec, RawRowEqualityComparer.Instance);

		// Token: 0x04000858 RID: 2136
		public readonly MDTable<RawGenericParamConstraintRow> GenericParamConstraintTable = new MDTable<RawGenericParamConstraintRow>(Table.GenericParamConstraint, RawRowEqualityComparer.Instance);

		// Token: 0x04000859 RID: 2137
		public readonly MDTable<RawDocumentRow> DocumentTable = new MDTable<RawDocumentRow>(Table.Document, RawRowEqualityComparer.Instance);

		// Token: 0x0400085A RID: 2138
		public readonly MDTable<RawMethodDebugInformationRow> MethodDebugInformationTable = new MDTable<RawMethodDebugInformationRow>(Table.MethodDebugInformation, RawRowEqualityComparer.Instance);

		// Token: 0x0400085B RID: 2139
		public readonly MDTable<RawLocalScopeRow> LocalScopeTable = new MDTable<RawLocalScopeRow>(Table.LocalScope, RawRowEqualityComparer.Instance);

		// Token: 0x0400085C RID: 2140
		public readonly MDTable<RawLocalVariableRow> LocalVariableTable = new MDTable<RawLocalVariableRow>(Table.LocalVariable, RawRowEqualityComparer.Instance);

		// Token: 0x0400085D RID: 2141
		public readonly MDTable<RawLocalConstantRow> LocalConstantTable = new MDTable<RawLocalConstantRow>(Table.LocalConstant, RawRowEqualityComparer.Instance);

		// Token: 0x0400085E RID: 2142
		public readonly MDTable<RawImportScopeRow> ImportScopeTable = new MDTable<RawImportScopeRow>(Table.ImportScope, RawRowEqualityComparer.Instance);

		// Token: 0x0400085F RID: 2143
		public readonly MDTable<RawStateMachineMethodRow> StateMachineMethodTable = new MDTable<RawStateMachineMethodRow>(Table.StateMachineMethod, RawRowEqualityComparer.Instance);

		// Token: 0x04000860 RID: 2144
		public readonly MDTable<RawCustomDebugInformationRow> CustomDebugInformationTable = new MDTable<RawCustomDebugInformationRow>(Table.CustomDebugInformation, RawRowEqualityComparer.Instance);

		// Token: 0x04000861 RID: 2145
		public readonly IMDTable[] Tables;

		// Token: 0x04000862 RID: 2146
		private uint[] systemTables;

		// Token: 0x02000338 RID: 824
		private struct RawDummyRow
		{
			// Token: 0x0400119A RID: 4506
			public static readonly IEqualityComparer<TablesHeap.RawDummyRow> Comparer = new TablesHeap.RawDummyRow.RawDummyRowEqualityComparer();

			// Token: 0x02000360 RID: 864
			private sealed class RawDummyRowEqualityComparer : IEqualityComparer<TablesHeap.RawDummyRow>
			{
				// Token: 0x06002382 RID: 9090 RVA: 0x0006E613 File Offset: 0x0006C813
				public bool Equals(TablesHeap.RawDummyRow x, TablesHeap.RawDummyRow y)
				{
					throw new NotSupportedException();
				}

				// Token: 0x06002383 RID: 9091 RVA: 0x0006E61A File Offset: 0x0006C81A
				public int GetHashCode(TablesHeap.RawDummyRow obj)
				{
					throw new NotSupportedException();
				}
			}
		}
	}
}
