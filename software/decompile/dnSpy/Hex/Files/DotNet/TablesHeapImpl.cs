using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003FA RID: 1018
	internal sealed class TablesHeapImpl : TablesHeap, IDotNetHeap
	{
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x0008C24B File Offset: 0x0008A44B
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x0008C253 File Offset: 0x0008A453
		public override ReadOnlyCollection<MDTable> MDTables
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.mdTablesReadOnly;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x0008C269 File Offset: 0x0008A469
		public override HexSpan HeaderSpan
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.headerSpan;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x0008C27F File Offset: 0x0008A47F
		public override HexSpan TablesSpan
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.tablesSpan;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600223E RID: 8766 RVA: 0x0008C295 File Offset: 0x0008A495
		public override TablesHeaderData Header
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.tablesHeaderData;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x0008C2AB File Offset: 0x0008A4AB
		public override byte MajorVersion
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.majorVersion;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002240 RID: 8768 RVA: 0x0008C2C1 File Offset: 0x0008A4C1
		public override byte MinorVersion
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.minorVersion;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x0008C2D7 File Offset: 0x0008A4D7
		public override MDStreamFlags Flags
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.flags;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x0008C2ED File Offset: 0x0008A4ED
		public override ulong ValidMask
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.validMask;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0008C303 File Offset: 0x0008A503
		public override ulong SortedMask
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.sortedMask;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x0008C319 File Offset: 0x0008A519
		internal static int MinimumSize
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x0008C31D File Offset: 0x0008A51D
		public TablesHeapImpl(HexBufferSpan span, TablesHeapType tablesHeapType) : base(span, tablesHeapType)
		{
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x0008C328 File Offset: 0x0008A528
		private void Initialize()
		{
			if (this.initialized)
			{
				return;
			}
			this.initialized = true;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition pos = base.Span.Span.Start;
			this.reserved1 = buffer.ReadUInt32(pos);
			this.majorVersion = buffer.ReadByte(pos + 4);
			this.minorVersion = buffer.ReadByte(pos + 5);
			this.flags = (MDStreamFlags)buffer.ReadByte(pos + 6);
			this.log2Rid = buffer.ReadByte(pos + 7);
			this.validMask = buffer.ReadUInt64(pos + 8);
			this.sortedMask = buffer.ReadUInt64(pos + 16);
			pos += 24;
			DotNetTableSizes dnTableSizes = new DotNetTableSizes();
			int maxPresentTables;
			TableInfo[] tableInfos = dnTableSizes.CreateTables(this.majorVersion, this.minorVersion, out maxPresentTables);
			uint[] rowsCount = new uint[tableInfos.Length];
			ulong valid = this.validMask;
			uint[] sizes = new uint[64];
			int rowsFieldCount = 0;
			for (int i = 0; i < 64; i++)
			{
				uint rows;
				if ((valid & 1UL) == 0UL || !base.Span.Span.Contains(pos + 3))
				{
					rows = 0U;
				}
				else
				{
					rowsFieldCount++;
					rows = buffer.ReadUInt32(pos);
					pos += 4;
				}
				if (i >= maxPresentTables)
				{
					rows = 0U;
				}
				rows &= 16777215U;
				sizes[i] = rows;
				if (i < rowsCount.Length)
				{
					rowsCount[i] = rows;
				}
				valid >>= 1;
			}
			bool hasExtraData = false;
			if ((this.flags & MDStreamFlags.ExtraData) != (MDStreamFlags)0 && base.Span.Span.Contains(pos + 3))
			{
				hasExtraData = true;
				this.extraData = buffer.ReadUInt32(pos);
				pos += 4;
			}
			this.headerSpan = HexSpan.FromBounds(base.Span.Span.Start, pos);
			dnTableSizes.InitializeSizes((this.flags & MDStreamFlags.BigStrings) > (MDStreamFlags)0, (this.flags & MDStreamFlags.BigGUID) > (MDStreamFlags)0, (this.flags & MDStreamFlags.BigBlob) > (MDStreamFlags)0, sizes);
			this.mdTables = new MDTable[tableInfos.Length];
			this.mdTablesReadOnly = new ReadOnlyCollection<MDTable>(this.mdTables);
			this.tableRecordDataFactories = new TableRecordDataFactory[tableInfos.Length];
			HexPosition tablesStartPos = pos;
			bool bad = !base.Span.Span.Contains(pos);
			for (int j = 0; j < rowsCount.Length; j++)
			{
				uint rows2 = rowsCount[j];
				MDTable mdTable = new MDTable(pos, (Table)j, rows2, tableInfos[j]);
				if (bad || mdTable.Span.End > base.Span.End.Position)
				{
					mdTable = new MDTable(pos, (Table)j, 0U, tableInfos[j]);
					bad = true;
				}
				pos = mdTable.Span.End;
				this.mdTables[j] = mdTable;
				this.tableRecordDataFactories[j] = this.CreateFactory(mdTable);
			}
			this.tablesSpan = HexSpan.FromBounds(HexPosition.Min(base.Span.End.Position, tablesStartPos), HexPosition.Min(base.Span.End.Position, pos));
			this.tablesHeaderData = new TablesHeaderDataImpl(new HexBufferSpan(buffer, this.headerSpan), hasExtraData, rowsFieldCount);
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x0008C6DC File Offset: 0x0008A8DC
		private TableRecordDataFactory CreateFactory(MDTable mdTable)
		{
			Table table = mdTable.Table;
			if (table <= Table.Constant)
			{
				switch (table)
				{
				case Table.TypeDef:
					return new TypeDefTableRecordDataFactory(this, mdTable);
				case Table.FieldPtr:
				case Table.MethodPtr:
				case Table.ParamPtr:
					break;
				case Table.Field:
					return new FieldTableRecordDataFactory(this, mdTable);
				case Table.Method:
					return new MethodTableRecordDataFactory(this, mdTable);
				case Table.Param:
					return new ParamTableRecordDataFactory(this, mdTable);
				default:
					if (table == Table.Constant)
					{
						return new ConstantTableRecordDataFactory(this, mdTable);
					}
					break;
				}
			}
			else
			{
				if (table == Table.DeclSecurity)
				{
					return new DeclSecurityTableRecordDataFactory(this, mdTable);
				}
				switch (table)
				{
				case Table.Event:
					return new EventTableRecordDataFactory(this, mdTable);
				case Table.PropertyMap:
				case Table.PropertyPtr:
				case Table.MethodImpl:
				case Table.ModuleRef:
				case Table.TypeSpec:
				case Table.AssemblyProcessor:
				case Table.AssemblyOS:
				case Table.AssemblyRefProcessor:
				case Table.AssemblyRefOS:
				case Table.NestedClass:
					break;
				case Table.Property:
					return new PropertyTableRecordDataFactory(this, mdTable);
				case Table.MethodSemantics:
					return new MethodSemanticsTableRecordDataFactory(this, mdTable);
				case Table.ImplMap:
					return new ImplMapTableRecordDataFactory(this, mdTable);
				case Table.FieldRVA:
					return new FieldRVATableRecordDataFactory(this, mdTable);
				case Table.ENCLog:
					return new ENCLogTableRecordDataFactory(this, mdTable);
				case Table.ENCMap:
					return new ENCMapTableRecordDataFactory(this, mdTable);
				case Table.Assembly:
					return new AssemblyTableRecordDataFactory(this, mdTable);
				case Table.AssemblyRef:
					return new AssemblyRefTableRecordDataFactory(this, mdTable);
				case Table.File:
					return new FileTableRecordDataFactory(this, mdTable);
				case Table.ExportedType:
					return new ExportedTypeTableRecordDataFactory(this, mdTable);
				case Table.ManifestResource:
					return new ManifestResourceTableRecordDataFactory(this, mdTable);
				case Table.GenericParam:
					return new GenericParamTableRecordDataFactory(this, mdTable);
				default:
					if (table == Table.LocalVariable)
					{
						return new LocalVariableTableRecordDataFactory(this, mdTable);
					}
					break;
				}
			}
			return new TableRecordDataFactory(this, mdTable);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x0008C848 File Offset: 0x0008AA48
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!base.Span.Span.Contains(position))
			{
				return null;
			}
			if (this.HeaderSpan.Contains(position))
			{
				return this.Header;
			}
			MDTable mdTable = this.GetTable(position);
			if (mdTable != null)
			{
				return this.GetRecord(mdTable, position);
			}
			return null;
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x0008C8A0 File Offset: 0x0008AAA0
		private TableRecordData GetRecord(MDTable mdTable, HexPosition position)
		{
			if (!mdTable.Span.Contains(position))
			{
				return null;
			}
			int index = (int)((position - mdTable.Span.Start).ToUInt64() / (ulong)mdTable.TableInfo.RowSize);
			return this.GetRecord(new MDToken(mdTable.Table, index + 1));
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x0008C900 File Offset: 0x0008AB00
		public override TableRecordData GetRecord(MDToken token)
		{
			if (!this.initialized)
			{
				this.Initialize();
			}
			int tableIndex = (int)token.Table;
			if (tableIndex >= this.tableRecordDataFactories.Length)
			{
				return null;
			}
			return this.tableRecordDataFactories[tableIndex].Create(token.Rid);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x0008C944 File Offset: 0x0008AB44
		private MDTable GetTable(HexPosition position)
		{
			if (!this.initialized)
			{
				this.Initialize();
			}
			MDTable[] array = this.mdTables;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				MDTable mdTable = array[index];
				if (position < mdTable.Span.Start)
				{
					hi = index - 1;
				}
				else
				{
					if (!(position >= mdTable.Span.End))
					{
						return mdTable;
					}
					lo = index + 1;
				}
			}
			return null;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0008C9BF File Offset: 0x0008ABBF
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000D41 RID: 3393
		private DotNetMetadataHeaders metadata;

		// Token: 0x04000D42 RID: 3394
		private bool initialized;

		// Token: 0x04000D43 RID: 3395
		private HexSpan headerSpan;

		// Token: 0x04000D44 RID: 3396
		private HexSpan tablesSpan;

		// Token: 0x04000D45 RID: 3397
		private TablesHeaderData tablesHeaderData;

		// Token: 0x04000D46 RID: 3398
		private uint reserved1;

		// Token: 0x04000D47 RID: 3399
		private byte majorVersion;

		// Token: 0x04000D48 RID: 3400
		private byte minorVersion;

		// Token: 0x04000D49 RID: 3401
		private MDStreamFlags flags;

		// Token: 0x04000D4A RID: 3402
		private byte log2Rid;

		// Token: 0x04000D4B RID: 3403
		private ulong validMask;

		// Token: 0x04000D4C RID: 3404
		private ulong sortedMask;

		// Token: 0x04000D4D RID: 3405
		private uint extraData;

		// Token: 0x04000D4E RID: 3406
		private MDTable[] mdTables;

		// Token: 0x04000D4F RID: 3407
		private ReadOnlyCollection<MDTable> mdTablesReadOnly;

		// Token: 0x04000D50 RID: 3408
		private TableRecordDataFactory[] tableRecordDataFactories;
	}
}
