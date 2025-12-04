using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E4 RID: 996
	internal class TableRecordDataFactory
	{
		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x00089ACC File Offset: 0x00087CCC
		protected HexBuffer Buffer
		{
			get
			{
				return this.TablesHeap.Span.Buffer;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x00089AEC File Offset: 0x00087CEC
		protected TablesHeap TablesHeap { get; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x00089AF4 File Offset: 0x00087CF4
		protected MDTable MDTable { get; }

		// Token: 0x060021F2 RID: 8690 RVA: 0x00089AFC File Offset: 0x00087CFC
		public TableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable)
		{
			if (tablesHeap == null)
			{
				throw new ArgumentNullException("tablesHeap");
			}
			this.TablesHeap = tablesHeap;
			if (mdTable == null)
			{
				throw new ArgumentNullException("mdTable");
			}
			this.MDTable = mdTable;
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x00089B30 File Offset: 0x00087D30
		public TableRecordData Create(uint rid)
		{
			if (!this.MDTable.IsValidRID(rid))
			{
				return null;
			}
			HexPosition position = this.MDTable.Span.Start + (rid - 1U) * this.MDTable.RowSize;
			ReadOnlyCollection<ColumnInfo> columns = this.MDTable.TableInfo.Columns;
			BufferField[] fields = new BufferField[columns.Count];
			for (int i = 0; i < fields.Length; i++)
			{
				ColumnInfo column = columns[i];
				HexPosition fieldPos = position + column.Offset;
				StructField field = new StructField(column.Name, this.CreateData(fieldPos, column));
				fields[i] = field;
			}
			HexBufferSpan span = new HexBufferSpan(this.Buffer, new HexSpan(position, (ulong)this.MDTable.RowSize));
			return new TableRecordData(this.MDTable.TableInfo.Name, new MDToken(this.MDTable.Table, rid), span, fields, this.TablesHeap);
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x00089C34 File Offset: 0x00087E34
		protected virtual BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.ColumnSize < ColumnSize.Byte)
			{
				return this.CreateRidData(position, column);
			}
			switch (column.ColumnSize)
			{
			case ColumnSize.Byte:
				if (column.Size != 1)
				{
					throw new InvalidOperationException();
				}
				return new ByteData(this.Buffer, position);
			case ColumnSize.Int16:
				if (column.Size != 2)
				{
					throw new InvalidOperationException();
				}
				return new Int16Data(this.Buffer, position);
			case ColumnSize.UInt16:
				if (column.Size != 2)
				{
					throw new InvalidOperationException();
				}
				return new UInt16Data(this.Buffer, position);
			case ColumnSize.Int32:
				if (column.Size != 4)
				{
					throw new InvalidOperationException();
				}
				return new Int32Data(this.Buffer, position);
			case ColumnSize.UInt32:
				if (column.Size != 4)
				{
					throw new InvalidOperationException();
				}
				return new UInt32Data(this.Buffer, position);
			case ColumnSize.Strings:
				if (column.Size == 2)
				{
					return new StringsHeapData16(this.Buffer, position);
				}
				return new StringsHeapData32(this.Buffer, position);
			case ColumnSize.GUID:
				if (column.Size == 2)
				{
					return new GUIDHeapData16(this.Buffer, position);
				}
				return new GUIDHeapData32(this.Buffer, position);
			case ColumnSize.Blob:
				if (column.Size == 2)
				{
					return new BlobHeapData16(this.Buffer, position);
				}
				return new BlobHeapData32(this.Buffer, position);
			case ColumnSize.TypeDefOrRef:
				return this.CreateCodedTokenData(position, column, CodedToken.TypeDefOrRef);
			case ColumnSize.HasConstant:
				return this.CreateCodedTokenData(position, column, CodedToken.HasConstant);
			case ColumnSize.HasCustomAttribute:
				return this.CreateCodedTokenData(position, column, CodedToken.HasCustomAttribute);
			case ColumnSize.HasFieldMarshal:
				return this.CreateCodedTokenData(position, column, CodedToken.HasFieldMarshal);
			case ColumnSize.HasDeclSecurity:
				return this.CreateCodedTokenData(position, column, CodedToken.HasDeclSecurity);
			case ColumnSize.MemberRefParent:
				return this.CreateCodedTokenData(position, column, CodedToken.MemberRefParent);
			case ColumnSize.HasSemantic:
				return this.CreateCodedTokenData(position, column, CodedToken.HasSemantic);
			case ColumnSize.MethodDefOrRef:
				return this.CreateCodedTokenData(position, column, CodedToken.MethodDefOrRef);
			case ColumnSize.MemberForwarded:
				return this.CreateCodedTokenData(position, column, CodedToken.MemberForwarded);
			case ColumnSize.Implementation:
				return this.CreateCodedTokenData(position, column, CodedToken.Implementation);
			case ColumnSize.CustomAttributeType:
				return this.CreateCodedTokenData(position, column, CodedToken.CustomAttributeType);
			case ColumnSize.ResolutionScope:
				return this.CreateCodedTokenData(position, column, CodedToken.ResolutionScope);
			case ColumnSize.TypeOrMethodDef:
				return this.CreateCodedTokenData(position, column, CodedToken.TypeOrMethodDef);
			case ColumnSize.HasCustomDebugInformation:
				return this.CreateCodedTokenData(position, column, CodedToken.HasCustomDebugInformation);
			default:
				switch (column.Size)
				{
				case 1:
					return new ByteData(this.Buffer, position);
				case 2:
					return new UInt16Data(this.Buffer, position);
				case 4:
					return new UInt32Data(this.Buffer, position);
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x00089EC7 File Offset: 0x000880C7
		private RidData CreateRidData(HexPosition position, ColumnInfo column)
		{
			if (column.Size != 2)
			{
				return new Rid32Data(this.Buffer, position, (Table)column.ColumnSize);
			}
			return new Rid16Data(this.Buffer, position, (Table)column.ColumnSize);
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x00089EF7 File Offset: 0x000880F7
		private CodedTokenData CreateCodedTokenData(HexPosition position, ColumnInfo column, CodedToken codedToken)
		{
			if (column.Size != 2)
			{
				return new CodedToken32Data(this.Buffer, position, codedToken);
			}
			return new CodedToken16Data(this.Buffer, position, codedToken);
		}
	}
}
