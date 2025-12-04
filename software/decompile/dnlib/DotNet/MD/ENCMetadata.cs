using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;
using dnlib.Threading;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000262 RID: 610
	internal sealed class ENCMetadata : MetadataBase
	{
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x0005AE63 File Offset: 0x00059063
		public override bool IsCompressed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0005AE66 File Offset: 0x00059066
		public ENCMetadata(IPEImage peImage, ImageCor20Header cor20Header, MetadataHeader mdHeader, CLRRuntimeReaderKind runtime) : base(peImage, cor20Header, mdHeader)
		{
			this.runtime = runtime;
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0005AE8F File Offset: 0x0005908F
		internal ENCMetadata(MetadataHeader mdHeader, bool isStandalonePortablePdb, CLRRuntimeReaderKind runtime) : base(mdHeader, isStandalonePortablePdb)
		{
			this.runtime = runtime;
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0005AEB8 File Offset: 0x000590B8
		protected override void InitializeInternal(DataReaderFactory mdReaderFactory, uint metadataBaseOffset)
		{
			DotNetStream dotNetStream = null;
			try
			{
				if (this.runtime == CLRRuntimeReaderKind.Mono)
				{
					List<DotNetStream> list = new List<DotNetStream>(this.allStreams);
					int i = this.mdHeader.StreamHeaders.Count - 1;
					while (i >= 0)
					{
						StreamHeader streamHeader = this.mdHeader.StreamHeaders[i];
						string text = streamHeader.Name;
						if (text == null)
						{
							goto IL_257;
						}
						uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num <= 617129517U)
						{
							if (num != 368124450U)
							{
								if (num != 491825896U)
								{
									if (num != 617129517U)
									{
										goto IL_257;
									}
									if (!(text == "#-"))
									{
										goto IL_257;
									}
								}
								else
								{
									if (!(text == "#Strings"))
									{
										goto IL_257;
									}
									if (this.stringsStream == null)
									{
										this.stringsStream = new StringsStream(mdReaderFactory, metadataBaseOffset, streamHeader);
										list.Add(this.stringsStream);
										goto IL_269;
									}
									goto IL_257;
								}
							}
							else
							{
								if (!(text == "#US"))
								{
									goto IL_257;
								}
								if (this.usStream == null)
								{
									this.usStream = new USStream(mdReaderFactory, metadataBaseOffset, streamHeader);
									list.Add(this.usStream);
									goto IL_269;
								}
								goto IL_257;
							}
						}
						else if (num <= 1422005491U)
						{
							if (num != 1372122372U)
							{
								if (num != 1422005491U)
								{
									goto IL_257;
								}
								if (!(text == "#GUID"))
								{
									goto IL_257;
								}
								if (this.guidStream == null)
								{
									this.guidStream = new GuidStream(mdReaderFactory, metadataBaseOffset, streamHeader);
									list.Add(this.guidStream);
									goto IL_269;
								}
								goto IL_257;
							}
							else if (!(text == "#~"))
							{
								goto IL_257;
							}
						}
						else if (num != 1638201209U)
						{
							if (num != 2979271308U)
							{
								goto IL_257;
							}
							if (!(text == "#Pdb"))
							{
								goto IL_257;
							}
							if (this.isStandalonePortablePdb && this.pdbStream == null)
							{
								this.pdbStream = new PdbStream(mdReaderFactory, metadataBaseOffset, streamHeader);
								list.Add(this.pdbStream);
								goto IL_269;
							}
							goto IL_257;
						}
						else
						{
							if (!(text == "#Blob"))
							{
								goto IL_257;
							}
							if (this.blobStream == null)
							{
								this.blobStream = new BlobStream(mdReaderFactory, metadataBaseOffset, streamHeader);
								list.Add(this.blobStream);
								goto IL_269;
							}
							goto IL_257;
						}
						if (this.tablesStream != null)
						{
							goto IL_257;
						}
						this.tablesStream = new TablesStream(mdReaderFactory, metadataBaseOffset, streamHeader, this.runtime);
						list.Add(this.tablesStream);
						IL_269:
						i--;
						continue;
						IL_257:
						dotNetStream = new CustomDotNetStream(mdReaderFactory, metadataBaseOffset, streamHeader);
						list.Add(dotNetStream);
						dotNetStream = null;
						goto IL_269;
					}
					list.Reverse();
					this.allStreams = list;
				}
				else
				{
					foreach (StreamHeader streamHeader2 in this.mdHeader.StreamHeaders)
					{
						string text = streamHeader2.Name.ToUpperInvariant();
						if (text != null)
						{
							uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
							if (num <= 617129517U)
							{
								if (num != 368124450U)
								{
									if (num != 485378073U)
									{
										if (num != 617129517U)
										{
											goto IL_4F7;
										}
										if (!(text == "#-"))
										{
											goto IL_4F7;
										}
									}
									else
									{
										if (!(text == "#BLOB"))
										{
											goto IL_4F7;
										}
										if (this.blobStream == null)
										{
											this.blobStream = new BlobStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
											this.allStreams.Add(this.blobStream);
											continue;
										}
										goto IL_4F7;
									}
								}
								else
								{
									if (!(text == "#US"))
									{
										goto IL_4F7;
									}
									if (this.usStream == null)
									{
										this.usStream = new USStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
										this.allStreams.Add(this.usStream);
										continue;
									}
									goto IL_4F7;
								}
							}
							else if (num <= 1422005491U)
							{
								if (num != 1372122372U)
								{
									if (num != 1422005491U)
									{
										goto IL_4F7;
									}
									if (!(text == "#GUID"))
									{
										goto IL_4F7;
									}
									if (this.guidStream == null)
									{
										this.guidStream = new GuidStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
										this.allStreams.Add(this.guidStream);
										continue;
									}
									goto IL_4F7;
								}
								else if (!(text == "#~"))
								{
									goto IL_4F7;
								}
							}
							else if (num != 2447610380U)
							{
								if (num != 3982554728U)
								{
									goto IL_4F7;
								}
								if (!(text == "#STRINGS"))
								{
									goto IL_4F7;
								}
								if (this.stringsStream == null)
								{
									this.stringsStream = new StringsStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
									this.allStreams.Add(this.stringsStream);
									continue;
								}
								goto IL_4F7;
							}
							else
							{
								if (!(text == "#PDB"))
								{
									goto IL_4F7;
								}
								if (this.isStandalonePortablePdb && this.pdbStream == null && streamHeader2.Name == "#Pdb")
								{
									this.pdbStream = new PdbStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
									this.allStreams.Add(this.pdbStream);
									continue;
								}
								goto IL_4F7;
							}
							if (this.tablesStream == null)
							{
								this.tablesStream = new TablesStream(mdReaderFactory, metadataBaseOffset, streamHeader2, this.runtime);
								this.allStreams.Add(this.tablesStream);
								continue;
							}
						}
						IL_4F7:
						dotNetStream = new CustomDotNetStream(mdReaderFactory, metadataBaseOffset, streamHeader2);
						this.allStreams.Add(dotNetStream);
						dotNetStream = null;
					}
				}
			}
			finally
			{
				if (dotNetStream != null)
				{
					dotNetStream.Dispose();
				}
			}
			if (this.tablesStream == null)
			{
				throw new BadImageFormatException("Missing MD stream");
			}
			if (this.pdbStream != null)
			{
				this.tablesStream.Initialize(this.pdbStream.TypeSystemTableRows);
			}
			else
			{
				this.tablesStream.Initialize(null);
			}
			this.hasFieldPtr = !this.tablesStream.FieldPtrTable.IsEmpty;
			this.hasMethodPtr = !this.tablesStream.MethodPtrTable.IsEmpty;
			this.hasParamPtr = !this.tablesStream.ParamPtrTable.IsEmpty;
			this.hasEventPtr = !this.tablesStream.EventPtrTable.IsEmpty;
			this.hasPropertyPtr = !this.tablesStream.PropertyPtrTable.IsEmpty;
			this.hasDeletedRows = this.tablesStream.HasDelete;
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0005B4FC File Offset: 0x000596FC
		public override RidList GetTypeDefRidList()
		{
			if (!this.hasDeletedRows)
			{
				return base.GetTypeDefRidList();
			}
			uint rows = this.tablesStream.TypeDefTable.Rows;
			List<uint> list = new List<uint>((int)rows);
			for (uint num = 1U; num <= rows; num += 1U)
			{
				RawTypeDefRow rawTypeDefRow;
				if (this.tablesStream.TryReadTypeDefRow(num, out rawTypeDefRow) && !this.stringsStream.ReadNoNull(rawTypeDefRow.Name).StartsWith(ENCMetadata.DeletedName))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0005B57C File Offset: 0x0005977C
		public override RidList GetExportedTypeRidList()
		{
			if (!this.hasDeletedRows)
			{
				return base.GetExportedTypeRidList();
			}
			uint rows = this.tablesStream.ExportedTypeTable.Rows;
			List<uint> list = new List<uint>((int)rows);
			for (uint num = 1U; num <= rows; num += 1U)
			{
				RawExportedTypeRow rawExportedTypeRow;
				if (this.tablesStream.TryReadExportedTypeRow(num, out rawExportedTypeRow) && !this.stringsStream.ReadNoNull(rawExportedTypeRow.TypeName).StartsWith(ENCMetadata.DeletedName))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0005B5FC File Offset: 0x000597FC
		private uint ToFieldRid(uint listRid)
		{
			if (!this.hasFieldPtr)
			{
				return listRid;
			}
			uint result;
			if (!this.tablesStream.TryReadColumn24(this.tablesStream.FieldPtrTable, listRid, 0, out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0005B634 File Offset: 0x00059834
		private uint ToMethodRid(uint listRid)
		{
			if (!this.hasMethodPtr)
			{
				return listRid;
			}
			uint result;
			if (!this.tablesStream.TryReadColumn24(this.tablesStream.MethodPtrTable, listRid, 0, out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0005B66C File Offset: 0x0005986C
		private uint ToParamRid(uint listRid)
		{
			if (!this.hasParamPtr)
			{
				return listRid;
			}
			uint result;
			if (!this.tablesStream.TryReadColumn24(this.tablesStream.ParamPtrTable, listRid, 0, out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0005B6A4 File Offset: 0x000598A4
		private uint ToEventRid(uint listRid)
		{
			if (!this.hasEventPtr)
			{
				return listRid;
			}
			uint result;
			if (!this.tablesStream.TryReadColumn24(this.tablesStream.EventPtrTable, listRid, 0, out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0005B6DC File Offset: 0x000598DC
		private uint ToPropertyRid(uint listRid)
		{
			if (!this.hasPropertyPtr)
			{
				return listRid;
			}
			uint result;
			if (!this.tablesStream.TryReadColumn24(this.tablesStream.PropertyPtrTable, listRid, 0, out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0005B714 File Offset: 0x00059914
		public override RidList GetFieldRidList(uint typeDefRid)
		{
			RidList ridList = this.GetRidList(this.tablesStream.TypeDefTable, typeDefRid, 4, this.tablesStream.FieldTable);
			if (ridList.Count == 0 || (!this.hasFieldPtr && !this.hasDeletedRows))
			{
				return ridList;
			}
			MDTable fieldTable = this.tablesStream.FieldTable;
			List<uint> list = new List<uint>(ridList.Count);
			for (int i = 0; i < ridList.Count; i++)
			{
				uint num = this.ToFieldRid(ridList[i]);
				RawFieldRow rawFieldRow;
				if (!fieldTable.IsInvalidRID(num) && (!this.hasDeletedRows || (this.tablesStream.TryReadFieldRow(num, out rawFieldRow) && ((rawFieldRow.Flags & 1024) == 0 || !this.stringsStream.ReadNoNull(rawFieldRow.Name).StartsWith(ENCMetadata.DeletedName)))))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0005B7FC File Offset: 0x000599FC
		public override RidList GetMethodRidList(uint typeDefRid)
		{
			RidList ridList = this.GetRidList(this.tablesStream.TypeDefTable, typeDefRid, 5, this.tablesStream.MethodTable);
			if (ridList.Count == 0 || (!this.hasMethodPtr && !this.hasDeletedRows))
			{
				return ridList;
			}
			MDTable methodTable = this.tablesStream.MethodTable;
			List<uint> list = new List<uint>(ridList.Count);
			for (int i = 0; i < ridList.Count; i++)
			{
				uint num = this.ToMethodRid(ridList[i]);
				RawMethodRow rawMethodRow;
				if (!methodTable.IsInvalidRID(num) && (!this.hasDeletedRows || (this.tablesStream.TryReadMethodRow(num, out rawMethodRow) && ((rawMethodRow.Flags & 4096) == 0 || !this.stringsStream.ReadNoNull(rawMethodRow.Name).StartsWith(ENCMetadata.DeletedName)))))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0005B8E4 File Offset: 0x00059AE4
		public override RidList GetParamRidList(uint methodRid)
		{
			RidList ridList = this.GetRidList(this.tablesStream.MethodTable, methodRid, 5, this.tablesStream.ParamTable);
			if (ridList.Count == 0 || !this.hasParamPtr)
			{
				return ridList;
			}
			MDTable paramTable = this.tablesStream.ParamTable;
			List<uint> list = new List<uint>(ridList.Count);
			for (int i = 0; i < ridList.Count; i++)
			{
				uint num = this.ToParamRid(ridList[i]);
				if (!paramTable.IsInvalidRID(num))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0005B978 File Offset: 0x00059B78
		public override RidList GetEventRidList(uint eventMapRid)
		{
			RidList ridList = this.GetRidList(this.tablesStream.EventMapTable, eventMapRid, 1, this.tablesStream.EventTable);
			if (ridList.Count == 0 || (!this.hasEventPtr && !this.hasDeletedRows))
			{
				return ridList;
			}
			MDTable eventTable = this.tablesStream.EventTable;
			List<uint> list = new List<uint>(ridList.Count);
			for (int i = 0; i < ridList.Count; i++)
			{
				uint num = this.ToEventRid(ridList[i]);
				RawEventRow rawEventRow;
				if (!eventTable.IsInvalidRID(num) && (!this.hasDeletedRows || (this.tablesStream.TryReadEventRow(num, out rawEventRow) && ((rawEventRow.EventFlags & 1024) == 0 || !this.stringsStream.ReadNoNull(rawEventRow.Name).StartsWith(ENCMetadata.DeletedName)))))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0005BA60 File Offset: 0x00059C60
		public override RidList GetPropertyRidList(uint propertyMapRid)
		{
			RidList ridList = this.GetRidList(this.tablesStream.PropertyMapTable, propertyMapRid, 1, this.tablesStream.PropertyTable);
			if (ridList.Count == 0 || (!this.hasPropertyPtr && !this.hasDeletedRows))
			{
				return ridList;
			}
			MDTable propertyTable = this.tablesStream.PropertyTable;
			List<uint> list = new List<uint>(ridList.Count);
			for (int i = 0; i < ridList.Count; i++)
			{
				uint num = this.ToPropertyRid(ridList[i]);
				RawPropertyRow rawPropertyRow;
				if (!propertyTable.IsInvalidRID(num) && (!this.hasDeletedRows || (this.tablesStream.TryReadPropertyRow(num, out rawPropertyRow) && ((rawPropertyRow.PropFlags & 1024) == 0 || !this.stringsStream.ReadNoNull(rawPropertyRow.Name).StartsWith(ENCMetadata.DeletedName)))))
				{
					list.Add(num);
				}
			}
			return RidList.Create(list);
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0005BB48 File Offset: 0x00059D48
		private RidList GetRidList(MDTable tableSource, uint tableSourceRid, int colIndex, MDTable tableDest)
		{
			ColumnInfo column = tableSource.TableInfo.Columns[colIndex];
			uint num;
			if (!this.tablesStream.TryReadColumn24(tableSource, tableSourceRid, column, out num))
			{
				return RidList.Empty;
			}
			uint num2;
			bool flag = this.tablesStream.TryReadColumn24(tableSource, tableSourceRid + 1U, column, out num2);
			uint num3 = tableDest.Rows + 1U;
			if (num == 0U || num >= num3)
			{
				return RidList.Empty;
			}
			uint num4 = (flag && num2 != 0U) ? num2 : num3;
			if (num4 < num)
			{
				num4 = num;
			}
			if (num4 > num3)
			{
				num4 = num3;
			}
			return RidList.Create(num, num4 - num);
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0005BBD0 File Offset: 0x00059DD0
		protected override uint BinarySearch(MDTable tableSource, int keyColIndex, uint key)
		{
			ColumnInfo column = tableSource.TableInfo.Columns[keyColIndex];
			uint num = 1U;
			uint num2 = tableSource.Rows;
			while (num <= num2)
			{
				uint num3 = (num + num2) / 2U;
				uint num4;
				if (!this.tablesStream.TryReadColumn24(tableSource, num3, column, out num4))
				{
					break;
				}
				if (key == num4)
				{
					return num3;
				}
				if (num4 > key)
				{
					num2 = num3 - 1U;
				}
				else
				{
					num = num3 + 1U;
				}
			}
			if (tableSource.Table == Table.GenericParam && !this.tablesStream.IsSorted(tableSource))
			{
				return this.LinearSearch(tableSource, keyColIndex, key);
			}
			return 0U;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0005BC4C File Offset: 0x00059E4C
		private uint LinearSearch(MDTable tableSource, int keyColIndex, uint key)
		{
			if (tableSource == null)
			{
				return 0U;
			}
			ColumnInfo column = tableSource.TableInfo.Columns[keyColIndex];
			uint num = 1U;
			uint num2;
			while (num <= tableSource.Rows && this.tablesStream.TryReadColumn24(tableSource, num, column, out num2))
			{
				if (key == num2)
				{
					return num;
				}
				num += 1U;
			}
			return 0U;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0005BC98 File Offset: 0x00059E98
		protected override RidList FindAllRowsUnsorted(MDTable tableSource, int keyColIndex, uint key)
		{
			if (this.tablesStream.IsSorted(tableSource))
			{
				return base.FindAllRows(tableSource, keyColIndex, key);
			}
			this.theLock.EnterWriteLock();
			MetadataBase.SortedTable sortedTable;
			try
			{
				if (!this.sortedTables.TryGetValue(tableSource.Table, out sortedTable))
				{
					sortedTable = (this.sortedTables[tableSource.Table] = new MetadataBase.SortedTable(tableSource, keyColIndex));
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return sortedTable.FindAllRows(key);
		}

		// Token: 0x04000B89 RID: 2953
		private static readonly UTF8String DeletedName = "_Deleted";

		// Token: 0x04000B8A RID: 2954
		private bool hasMethodPtr;

		// Token: 0x04000B8B RID: 2955
		private bool hasFieldPtr;

		// Token: 0x04000B8C RID: 2956
		private bool hasParamPtr;

		// Token: 0x04000B8D RID: 2957
		private bool hasEventPtr;

		// Token: 0x04000B8E RID: 2958
		private bool hasPropertyPtr;

		// Token: 0x04000B8F RID: 2959
		private bool hasDeletedRows;

		// Token: 0x04000B90 RID: 2960
		private readonly CLRRuntimeReaderKind runtime;

		// Token: 0x04000B91 RID: 2961
		private readonly Dictionary<Table, MetadataBase.SortedTable> sortedTables = new Dictionary<Table, MetadataBase.SortedTable>();

		// Token: 0x04000B92 RID: 2962
		private readonly Lock theLock = Lock.Create();
	}
}
