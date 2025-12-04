using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200025D RID: 605
	internal sealed class CompressedMetadata : MetadataBase
	{
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000596F9 File Offset: 0x000578F9
		public override bool IsCompressed
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x000596FC File Offset: 0x000578FC
		public CompressedMetadata(IPEImage peImage, ImageCor20Header cor20Header, MetadataHeader mdHeader, CLRRuntimeReaderKind runtime) : base(peImage, cor20Header, mdHeader)
		{
			this.runtime = runtime;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0005970F File Offset: 0x0005790F
		internal CompressedMetadata(MetadataHeader mdHeader, bool isStandalonePortablePdb, CLRRuntimeReaderKind runtime) : base(mdHeader, isStandalonePortablePdb)
		{
			this.runtime = runtime;
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00059720 File Offset: 0x00057920
		protected override void InitializeInternal(DataReaderFactory mdReaderFactory, uint metadataBaseOffset)
		{
			DotNetStream dotNetStream = null;
			List<DotNetStream> list = new List<DotNetStream>(this.allStreams);
			try
			{
				int i = this.mdHeader.StreamHeaders.Count - 1;
				while (i >= 0)
				{
					StreamHeader streamHeader = this.mdHeader.StreamHeaders[i];
					string name = streamHeader.Name;
					if (name == null)
					{
						goto IL_1A4;
					}
					if (!(name == "#Strings"))
					{
						if (!(name == "#US"))
						{
							if (!(name == "#Blob"))
							{
								if (!(name == "#GUID"))
								{
									if (!(name == "#~"))
									{
										if (!(name == "#Pdb"))
										{
											goto IL_1A4;
										}
										if (!this.isStandalonePortablePdb || this.pdbStream != null)
										{
											goto IL_1A4;
										}
										this.pdbStream = new PdbStream(mdReaderFactory, metadataBaseOffset, streamHeader);
										list.Add(this.pdbStream);
									}
									else
									{
										if (this.tablesStream != null)
										{
											goto IL_1A4;
										}
										this.tablesStream = new TablesStream(mdReaderFactory, metadataBaseOffset, streamHeader, this.runtime);
										list.Add(this.tablesStream);
									}
								}
								else
								{
									if (this.guidStream != null)
									{
										goto IL_1A4;
									}
									this.guidStream = new GuidStream(mdReaderFactory, metadataBaseOffset, streamHeader);
									list.Add(this.guidStream);
								}
							}
							else
							{
								if (this.blobStream != null)
								{
									goto IL_1A4;
								}
								this.blobStream = new BlobStream(mdReaderFactory, metadataBaseOffset, streamHeader);
								list.Add(this.blobStream);
							}
						}
						else
						{
							if (this.usStream != null)
							{
								goto IL_1A4;
							}
							this.usStream = new USStream(mdReaderFactory, metadataBaseOffset, streamHeader);
							list.Add(this.usStream);
						}
					}
					else
					{
						if (this.stringsStream != null)
						{
							goto IL_1A4;
						}
						this.stringsStream = new StringsStream(mdReaderFactory, metadataBaseOffset, streamHeader);
						list.Add(this.stringsStream);
					}
					IL_1B6:
					i--;
					continue;
					IL_1A4:
					dotNetStream = new CustomDotNetStream(mdReaderFactory, metadataBaseOffset, streamHeader);
					list.Add(dotNetStream);
					dotNetStream = null;
					goto IL_1B6;
				}
			}
			finally
			{
				if (dotNetStream != null)
				{
					dotNetStream.Dispose();
				}
				list.Reverse();
				this.allStreams = list;
			}
			if (this.tablesStream == null)
			{
				throw new BadImageFormatException("Missing MD stream");
			}
			if (this.pdbStream != null)
			{
				this.tablesStream.Initialize(this.pdbStream.TypeSystemTableRows);
				return;
			}
			this.tablesStream.Initialize(null);
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x00059964 File Offset: 0x00057B64
		public override RidList GetFieldRidList(uint typeDefRid)
		{
			return this.GetRidList(this.tablesStream.TypeDefTable, typeDefRid, 4, this.tablesStream.FieldTable);
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x00059984 File Offset: 0x00057B84
		public override RidList GetMethodRidList(uint typeDefRid)
		{
			return this.GetRidList(this.tablesStream.TypeDefTable, typeDefRid, 5, this.tablesStream.MethodTable);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x000599A4 File Offset: 0x00057BA4
		public override RidList GetParamRidList(uint methodRid)
		{
			return this.GetRidList(this.tablesStream.MethodTable, methodRid, 5, this.tablesStream.ParamTable);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x000599C4 File Offset: 0x00057BC4
		public override RidList GetEventRidList(uint eventMapRid)
		{
			return this.GetRidList(this.tablesStream.EventMapTable, eventMapRid, 1, this.tablesStream.EventTable);
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x000599E4 File Offset: 0x00057BE4
		public override RidList GetPropertyRidList(uint propertyMapRid)
		{
			return this.GetRidList(this.tablesStream.PropertyMapTable, propertyMapRid, 1, this.tablesStream.PropertyTable);
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x00059A04 File Offset: 0x00057C04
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
			uint num4 = (!flag || (num2 == 0U && tableSourceRid + 1U == tableSource.Rows && tableDest.Rows == 65535U)) ? num3 : num2;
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

		// Token: 0x06001D69 RID: 7529 RVA: 0x00059AA8 File Offset: 0x00057CA8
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
			return 0U;
		}

		// Token: 0x04000B7F RID: 2943
		private readonly CLRRuntimeReaderKind runtime;
	}
}
