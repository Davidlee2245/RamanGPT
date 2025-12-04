using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026C RID: 620
	internal abstract class MetadataBase : Metadata
	{
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0005C051 File Offset: 0x0005A251
		public override bool IsStandalonePortablePdb
		{
			get
			{
				return this.isStandalonePortablePdb;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x0005C059 File Offset: 0x0005A259
		public override ImageCor20Header ImageCor20Header
		{
			get
			{
				return this.cor20Header;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0005C061 File Offset: 0x0005A261
		public override uint Version
		{
			get
			{
				return (uint)((int)this.mdHeader.MajorVersion << 16 | (int)this.mdHeader.MinorVersion);
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x0005C07D File Offset: 0x0005A27D
		public override string VersionString
		{
			get
			{
				return this.mdHeader.VersionString;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0005C08A File Offset: 0x0005A28A
		public override IPEImage PEImage
		{
			get
			{
				return this.peImage;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x0005C092 File Offset: 0x0005A292
		public override MetadataHeader MetadataHeader
		{
			get
			{
				return this.mdHeader;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0005C09A File Offset: 0x0005A29A
		public override StringsStream StringsStream
		{
			get
			{
				return this.stringsStream;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x0005C0A2 File Offset: 0x0005A2A2
		public override USStream USStream
		{
			get
			{
				return this.usStream;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x0005C0AA File Offset: 0x0005A2AA
		public override BlobStream BlobStream
		{
			get
			{
				return this.blobStream;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x0005C0B2 File Offset: 0x0005A2B2
		public override GuidStream GuidStream
		{
			get
			{
				return this.guidStream;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0005C0BA File Offset: 0x0005A2BA
		public override TablesStream TablesStream
		{
			get
			{
				return this.tablesStream;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x0005C0C2 File Offset: 0x0005A2C2
		public override PdbStream PdbStream
		{
			get
			{
				return this.pdbStream;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0005C0CA File Offset: 0x0005A2CA
		public override IList<DotNetStream> AllStreams
		{
			get
			{
				return this.allStreams;
			}
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x0005C0D4 File Offset: 0x0005A2D4
		protected MetadataBase(IPEImage peImage, ImageCor20Header cor20Header, MetadataHeader mdHeader)
		{
			try
			{
				this.allStreams = new List<DotNetStream>();
				this.peImage = peImage;
				this.cor20Header = cor20Header;
				this.mdHeader = mdHeader;
				this.isStandalonePortablePdb = false;
			}
			catch
			{
				if (peImage != null)
				{
					peImage.Dispose();
				}
				throw;
			}
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0005C12C File Offset: 0x0005A32C
		internal MetadataBase(MetadataHeader mdHeader, bool isStandalonePortablePdb)
		{
			this.allStreams = new List<DotNetStream>();
			this.peImage = null;
			this.cor20Header = null;
			this.mdHeader = mdHeader;
			this.isStandalonePortablePdb = isStandalonePortablePdb;
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x0005C15C File Offset: 0x0005A35C
		public void Initialize(DataReaderFactory mdReaderFactory)
		{
			this.mdReaderFactoryToDisposeLater = mdReaderFactory;
			uint metadataBaseOffset;
			if (this.peImage != null)
			{
				metadataBaseOffset = (uint)this.peImage.ToFileOffset(this.cor20Header.Metadata.VirtualAddress);
				mdReaderFactory = this.peImage.DataReaderFactory;
			}
			else
			{
				metadataBaseOffset = 0U;
			}
			this.InitializeInternal(mdReaderFactory, metadataBaseOffset);
			if (this.tablesStream == null)
			{
				throw new BadImageFormatException("Missing MD stream");
			}
			if (this.isStandalonePortablePdb && this.pdbStream == null)
			{
				throw new BadImageFormatException("Missing #Pdb stream");
			}
			this.InitializeNonExistentHeaps();
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x0005C1E4 File Offset: 0x0005A3E4
		protected void InitializeNonExistentHeaps()
		{
			if (this.stringsStream == null)
			{
				this.stringsStream = new StringsStream();
			}
			if (this.usStream == null)
			{
				this.usStream = new USStream();
			}
			if (this.blobStream == null)
			{
				this.blobStream = new BlobStream();
			}
			if (this.guidStream == null)
			{
				this.guidStream = new GuidStream();
			}
		}

		// Token: 0x06001E01 RID: 7681
		protected abstract void InitializeInternal(DataReaderFactory mdReaderFactory, uint metadataBaseOffset);

		// Token: 0x06001E02 RID: 7682 RVA: 0x0005C23D File Offset: 0x0005A43D
		public override RidList GetTypeDefRidList()
		{
			return RidList.Create(1U, this.tablesStream.TypeDefTable.Rows);
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x0005C255 File Offset: 0x0005A455
		public override RidList GetExportedTypeRidList()
		{
			return RidList.Create(1U, this.tablesStream.ExportedTypeTable.Rows);
		}

		// Token: 0x06001E04 RID: 7684
		protected abstract uint BinarySearch(MDTable tableSource, int keyColIndex, uint key);

		// Token: 0x06001E05 RID: 7685 RVA: 0x0005C270 File Offset: 0x0005A470
		protected RidList FindAllRows(MDTable tableSource, int keyColIndex, uint key)
		{
			uint num = this.BinarySearch(tableSource, keyColIndex, key);
			if (tableSource.IsInvalidRID(num))
			{
				return RidList.Empty;
			}
			uint num2 = num + 1U;
			ColumnInfo column = tableSource.TableInfo.Columns[keyColIndex];
			while (num > 1U)
			{
				uint num3;
				if (!this.tablesStream.TryReadColumn24(tableSource, num - 1U, column, out num3) || key != num3)
				{
					IL_6A:
					uint num4;
					while (num2 <= tableSource.Rows && this.tablesStream.TryReadColumn24(tableSource, num2, column, out num4) && key == num4)
					{
						num2 += 1U;
					}
					return RidList.Create(num, num2 - num);
				}
				num -= 1U;
			}
			goto IL_6A;
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x0005C2F9 File Offset: 0x0005A4F9
		protected virtual RidList FindAllRowsUnsorted(MDTable tableSource, int keyColIndex, uint key)
		{
			return this.FindAllRows(tableSource, keyColIndex, key);
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x0005C304 File Offset: 0x0005A504
		public override RidList GetInterfaceImplRidList(uint typeDefRid)
		{
			return this.FindAllRowsUnsorted(this.tablesStream.InterfaceImplTable, 0, typeDefRid);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x0005C31C File Offset: 0x0005A51C
		public override RidList GetGenericParamRidList(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.TypeOrMethodDef.Encode(new MDToken(table, rid), out key))
			{
				return RidList.Empty;
			}
			return this.FindAllRowsUnsorted(this.tablesStream.GenericParamTable, 2, key);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x0005C357 File Offset: 0x0005A557
		public override RidList GetGenericParamConstraintRidList(uint genericParamRid)
		{
			return this.FindAllRowsUnsorted(this.tablesStream.GenericParamConstraintTable, 0, genericParamRid);
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x0005C36C File Offset: 0x0005A56C
		public override RidList GetCustomAttributeRidList(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasCustomAttribute.Encode(new MDToken(table, rid), out key))
			{
				return RidList.Empty;
			}
			return this.FindAllRowsUnsorted(this.tablesStream.CustomAttributeTable, 0, key);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0005C3A8 File Offset: 0x0005A5A8
		public override RidList GetDeclSecurityRidList(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasDeclSecurity.Encode(new MDToken(table, rid), out key))
			{
				return RidList.Empty;
			}
			return this.FindAllRowsUnsorted(this.tablesStream.DeclSecurityTable, 1, key);
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x0005C3E4 File Offset: 0x0005A5E4
		public override RidList GetMethodSemanticsRidList(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasSemantic.Encode(new MDToken(table, rid), out key))
			{
				return RidList.Empty;
			}
			return this.FindAllRowsUnsorted(this.tablesStream.MethodSemanticsTable, 2, key);
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0005C41F File Offset: 0x0005A61F
		public override RidList GetMethodImplRidList(uint typeDefRid)
		{
			return this.FindAllRowsUnsorted(this.tablesStream.MethodImplTable, 0, typeDefRid);
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0005C434 File Offset: 0x0005A634
		public override uint GetClassLayoutRid(uint typeDefRid)
		{
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.ClassLayoutTable, 2, typeDefRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x0005C468 File Offset: 0x0005A668
		public override uint GetFieldLayoutRid(uint fieldRid)
		{
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.FieldLayoutTable, 1, fieldRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x0005C49C File Offset: 0x0005A69C
		public override uint GetFieldMarshalRid(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasFieldMarshal.Encode(new MDToken(table, rid), out key))
			{
				return 0U;
			}
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.FieldMarshalTable, 0, key);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x0005C4E8 File Offset: 0x0005A6E8
		public override uint GetFieldRVARid(uint fieldRid)
		{
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.FieldRVATable, 1, fieldRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x0005C51C File Offset: 0x0005A71C
		public override uint GetImplMapRid(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.MemberForwarded.Encode(new MDToken(table, rid), out key))
			{
				return 0U;
			}
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.ImplMapTable, 1, key);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x0005C568 File Offset: 0x0005A768
		public override uint GetNestedClassRid(uint typeDefRid)
		{
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.NestedClassTable, 0, typeDefRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x0005C59C File Offset: 0x0005A79C
		public override uint GetEventMapRid(uint typeDefRid)
		{
			if (this.eventMapSortedTable == null)
			{
				Interlocked.CompareExchange<MetadataBase.SortedTable>(ref this.eventMapSortedTable, new MetadataBase.SortedTable(this.tablesStream.EventMapTable, 0), null);
			}
			RidList ridList = this.eventMapSortedTable.FindAllRows(typeDefRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x0005C5F0 File Offset: 0x0005A7F0
		public override uint GetPropertyMapRid(uint typeDefRid)
		{
			if (this.propertyMapSortedTable == null)
			{
				Interlocked.CompareExchange<MetadataBase.SortedTable>(ref this.propertyMapSortedTable, new MetadataBase.SortedTable(this.tablesStream.PropertyMapTable, 0), null);
			}
			RidList ridList = this.propertyMapSortedTable.FindAllRows(typeDefRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x0005C644 File Offset: 0x0005A844
		public override uint GetConstantRid(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasConstant.Encode(new MDToken(table, rid), out key))
			{
				return 0U;
			}
			RidList ridList = this.FindAllRowsUnsorted(this.tablesStream.ConstantTable, 2, key);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x0005C690 File Offset: 0x0005A890
		public override uint GetOwnerTypeOfField(uint fieldRid)
		{
			if (this.fieldRidToTypeDefRid == null)
			{
				this.InitializeInverseFieldOwnerRidList();
			}
			uint num = fieldRid - 1U;
			if ((ulong)num >= (ulong)((long)this.fieldRidToTypeDefRid.Length))
			{
				return 0U;
			}
			return this.fieldRidToTypeDefRid[(int)num];
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x0005C6C8 File Offset: 0x0005A8C8
		private void InitializeInverseFieldOwnerRidList()
		{
			if (this.fieldRidToTypeDefRid != null)
			{
				return;
			}
			uint[] array = new uint[this.tablesStream.FieldTable.Rows];
			RidList typeDefRidList = this.GetTypeDefRidList();
			for (int i = 0; i < typeDefRidList.Count; i++)
			{
				uint num = typeDefRidList[i];
				RidList fieldRidList = this.GetFieldRidList(num);
				for (int j = 0; j < fieldRidList.Count; j++)
				{
					uint num2 = fieldRidList[j] - 1U;
					if (array[(int)num2] == 0U)
					{
						array[(int)num2] = num;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.fieldRidToTypeDefRid, array, null);
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x0005C75C File Offset: 0x0005A95C
		public override uint GetOwnerTypeOfMethod(uint methodRid)
		{
			if (this.methodRidToTypeDefRid == null)
			{
				this.InitializeInverseMethodOwnerRidList();
			}
			uint num = methodRid - 1U;
			if ((ulong)num >= (ulong)((long)this.methodRidToTypeDefRid.Length))
			{
				return 0U;
			}
			return this.methodRidToTypeDefRid[(int)num];
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x0005C794 File Offset: 0x0005A994
		private void InitializeInverseMethodOwnerRidList()
		{
			if (this.methodRidToTypeDefRid != null)
			{
				return;
			}
			uint[] array = new uint[this.tablesStream.MethodTable.Rows];
			RidList typeDefRidList = this.GetTypeDefRidList();
			for (int i = 0; i < typeDefRidList.Count; i++)
			{
				uint num = typeDefRidList[i];
				RidList methodRidList = this.GetMethodRidList(num);
				for (int j = 0; j < methodRidList.Count; j++)
				{
					uint num2 = methodRidList[j] - 1U;
					if (array[(int)num2] == 0U)
					{
						array[(int)num2] = num;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.methodRidToTypeDefRid, array, null);
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x0005C828 File Offset: 0x0005AA28
		public override uint GetOwnerTypeOfEvent(uint eventRid)
		{
			if (this.eventRidToTypeDefRid == null)
			{
				this.InitializeInverseEventOwnerRidList();
			}
			uint num = eventRid - 1U;
			if ((ulong)num >= (ulong)((long)this.eventRidToTypeDefRid.Length))
			{
				return 0U;
			}
			return this.eventRidToTypeDefRid[(int)num];
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x0005C860 File Offset: 0x0005AA60
		private void InitializeInverseEventOwnerRidList()
		{
			if (this.eventRidToTypeDefRid != null)
			{
				return;
			}
			uint[] array = new uint[this.tablesStream.EventTable.Rows];
			RidList typeDefRidList = this.GetTypeDefRidList();
			for (int i = 0; i < typeDefRidList.Count; i++)
			{
				uint num = typeDefRidList[i];
				RidList eventRidList = this.GetEventRidList(this.GetEventMapRid(num));
				for (int j = 0; j < eventRidList.Count; j++)
				{
					uint num2 = eventRidList[j] - 1U;
					if (array[(int)num2] == 0U)
					{
						array[(int)num2] = num;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.eventRidToTypeDefRid, array, null);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0005C8FC File Offset: 0x0005AAFC
		public override uint GetOwnerTypeOfProperty(uint propertyRid)
		{
			if (this.propertyRidToTypeDefRid == null)
			{
				this.InitializeInversePropertyOwnerRidList();
			}
			uint num = propertyRid - 1U;
			if ((ulong)num >= (ulong)((long)this.propertyRidToTypeDefRid.Length))
			{
				return 0U;
			}
			return this.propertyRidToTypeDefRid[(int)num];
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x0005C934 File Offset: 0x0005AB34
		private void InitializeInversePropertyOwnerRidList()
		{
			if (this.propertyRidToTypeDefRid != null)
			{
				return;
			}
			uint[] array = new uint[this.tablesStream.PropertyTable.Rows];
			RidList typeDefRidList = this.GetTypeDefRidList();
			for (int i = 0; i < typeDefRidList.Count; i++)
			{
				uint num = typeDefRidList[i];
				RidList propertyRidList = this.GetPropertyRidList(this.GetPropertyMapRid(num));
				for (int j = 0; j < propertyRidList.Count; j++)
				{
					uint num2 = propertyRidList[j] - 1U;
					if (array[(int)num2] == 0U)
					{
						array[(int)num2] = num;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.propertyRidToTypeDefRid, array, null);
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0005C9D0 File Offset: 0x0005ABD0
		public override uint GetOwnerOfGenericParam(uint gpRid)
		{
			if (this.gpRidToOwnerRid == null)
			{
				this.InitializeInverseGenericParamOwnerRidList();
			}
			uint num = gpRid - 1U;
			if ((ulong)num >= (ulong)((long)this.gpRidToOwnerRid.Length))
			{
				return 0U;
			}
			return this.gpRidToOwnerRid[(int)num];
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x0005CA08 File Offset: 0x0005AC08
		private void InitializeInverseGenericParamOwnerRidList()
		{
			if (this.gpRidToOwnerRid != null)
			{
				return;
			}
			MDTable genericParamTable = this.tablesStream.GenericParamTable;
			uint[] array = new uint[genericParamTable.Rows];
			ColumnInfo column = genericParamTable.TableInfo.Columns[2];
			Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
			for (uint num = 1U; num <= genericParamTable.Rows; num += 1U)
			{
				uint key;
				if (this.tablesStream.TryReadColumn24(genericParamTable, num, column, out key))
				{
					dictionary[key] = true;
				}
			}
			List<uint> list = new List<uint>(dictionary.Keys);
			list.Sort();
			for (int i = 0; i < list.Count; i++)
			{
				uint token;
				if (CodedToken.TypeOrMethodDef.Decode(list[i], out token))
				{
					RidList genericParamRidList = this.GetGenericParamRidList(MDToken.ToTable(token), MDToken.ToRID(token));
					for (int j = 0; j < genericParamRidList.Count; j++)
					{
						uint num2 = genericParamRidList[j] - 1U;
						if (array[(int)num2] == 0U)
						{
							array[(int)num2] = list[i];
						}
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.gpRidToOwnerRid, array, null);
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x0005CB18 File Offset: 0x0005AD18
		public override uint GetOwnerOfGenericParamConstraint(uint gpcRid)
		{
			if (this.gpcRidToOwnerRid == null)
			{
				this.InitializeInverseGenericParamConstraintOwnerRidList();
			}
			uint num = gpcRid - 1U;
			if ((ulong)num >= (ulong)((long)this.gpcRidToOwnerRid.Length))
			{
				return 0U;
			}
			return this.gpcRidToOwnerRid[(int)num];
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x0005CB50 File Offset: 0x0005AD50
		private void InitializeInverseGenericParamConstraintOwnerRidList()
		{
			if (this.gpcRidToOwnerRid != null)
			{
				return;
			}
			MDTable genericParamConstraintTable = this.tablesStream.GenericParamConstraintTable;
			uint[] array = new uint[genericParamConstraintTable.Rows];
			ColumnInfo column = genericParamConstraintTable.TableInfo.Columns[0];
			Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
			for (uint num = 1U; num <= genericParamConstraintTable.Rows; num += 1U)
			{
				uint key;
				if (this.tablesStream.TryReadColumn24(genericParamConstraintTable, num, column, out key))
				{
					dictionary[key] = true;
				}
			}
			List<uint> list = new List<uint>(dictionary.Keys);
			list.Sort();
			for (int i = 0; i < list.Count; i++)
			{
				uint num2 = list[i];
				RidList genericParamConstraintRidList = this.GetGenericParamConstraintRidList(num2);
				for (int j = 0; j < genericParamConstraintRidList.Count; j++)
				{
					uint num3 = genericParamConstraintRidList[j] - 1U;
					if (array[(int)num3] == 0U)
					{
						array[(int)num3] = num2;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.gpcRidToOwnerRid, array, null);
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x0005CC40 File Offset: 0x0005AE40
		public override uint GetOwnerOfParam(uint paramRid)
		{
			if (this.paramRidToOwnerRid == null)
			{
				this.InitializeInverseParamOwnerRidList();
			}
			uint num = paramRid - 1U;
			if ((ulong)num >= (ulong)((long)this.paramRidToOwnerRid.Length))
			{
				return 0U;
			}
			return this.paramRidToOwnerRid[(int)num];
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x0005CC78 File Offset: 0x0005AE78
		private void InitializeInverseParamOwnerRidList()
		{
			if (this.paramRidToOwnerRid != null)
			{
				return;
			}
			uint[] array = new uint[this.tablesStream.ParamTable.Rows];
			MDTable methodTable = this.tablesStream.MethodTable;
			for (uint num = 1U; num <= methodTable.Rows; num += 1U)
			{
				RidList paramRidList = this.GetParamRidList(num);
				for (int i = 0; i < paramRidList.Count; i++)
				{
					uint num2 = paramRidList[i] - 1U;
					if (array[(int)num2] == 0U)
					{
						array[(int)num2] = num;
					}
				}
			}
			Interlocked.CompareExchange<uint[]>(ref this.paramRidToOwnerRid, array, null);
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x0005CD08 File Offset: 0x0005AF08
		public override RidList GetNestedClassRidList(uint typeDefRid)
		{
			if (this.typeDefRidToNestedClasses == null)
			{
				this.InitializeNestedClassesDictionary();
			}
			List<uint> rids;
			if (this.typeDefRidToNestedClasses.TryGetValue(typeDefRid, out rids))
			{
				return RidList.Create(rids);
			}
			return RidList.Empty;
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x0005CD40 File Offset: 0x0005AF40
		private void InitializeNestedClassesDictionary()
		{
			MDTable nestedClassTable = this.tablesStream.NestedClassTable;
			MDTable typeDefTable = this.tablesStream.TypeDefTable;
			Dictionary<uint, bool> dictionary = null;
			RidList typeDefRidList = this.GetTypeDefRidList();
			if (typeDefRidList.Count != (int)typeDefTable.Rows)
			{
				dictionary = new Dictionary<uint, bool>(typeDefRidList.Count);
				for (int i = 0; i < typeDefRidList.Count; i++)
				{
					dictionary[typeDefRidList[i]] = true;
				}
			}
			Dictionary<uint, bool> dictionary2 = new Dictionary<uint, bool>((int)nestedClassTable.Rows);
			List<uint> list = new List<uint>((int)nestedClassTable.Rows);
			for (uint num = 1U; num <= nestedClassTable.Rows; num += 1U)
			{
				RawNestedClassRow rawNestedClassRow;
				if ((dictionary == null || dictionary.ContainsKey(num)) && this.tablesStream.TryReadNestedClassRow(num, out rawNestedClassRow) && typeDefTable.IsValidRID(rawNestedClassRow.NestedClass) && typeDefTable.IsValidRID(rawNestedClassRow.EnclosingClass) && !dictionary2.ContainsKey(rawNestedClassRow.NestedClass))
				{
					dictionary2[rawNestedClassRow.NestedClass] = true;
					list.Add(rawNestedClassRow.NestedClass);
				}
			}
			Dictionary<uint, List<uint>> dictionary3 = new Dictionary<uint, List<uint>>();
			int count = list.Count;
			for (int j = 0; j < count; j++)
			{
				uint num2 = list[j];
				RawNestedClassRow rawNestedClassRow2;
				if (this.tablesStream.TryReadNestedClassRow(this.GetNestedClassRid(num2), out rawNestedClassRow2))
				{
					List<uint> list2;
					if (!dictionary3.TryGetValue(rawNestedClassRow2.EnclosingClass, out list2))
					{
						list2 = (dictionary3[rawNestedClassRow2.EnclosingClass] = new List<uint>());
					}
					list2.Add(num2);
				}
			}
			List<uint> list3 = new List<uint>((int)((ulong)typeDefTable.Rows - (ulong)((long)dictionary2.Count)));
			for (uint num3 = 1U; num3 <= typeDefTable.Rows; num3 += 1U)
			{
				if ((dictionary == null || dictionary.ContainsKey(num3)) && !dictionary2.ContainsKey(num3))
				{
					list3.Add(num3);
				}
			}
			Interlocked.CompareExchange<StrongBox<RidList>>(ref this.nonNestedTypes, new StrongBox<RidList>(RidList.Create(list3)), null);
			Interlocked.CompareExchange<Dictionary<uint, List<uint>>>(ref this.typeDefRidToNestedClasses, dictionary3, null);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x0005CF32 File Offset: 0x0005B132
		public override RidList GetNonNestedClassRidList()
		{
			if (this.typeDefRidToNestedClasses == null)
			{
				this.InitializeNestedClassesDictionary();
			}
			return this.nonNestedTypes.Value;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x0005CF4D File Offset: 0x0005B14D
		public override RidList GetLocalScopeRidList(uint methodRid)
		{
			return this.FindAllRows(this.tablesStream.LocalScopeTable, 0, methodRid);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x0005CF64 File Offset: 0x0005B164
		public override uint GetStateMachineMethodRid(uint methodRid)
		{
			RidList ridList = this.FindAllRows(this.tablesStream.StateMachineMethodTable, 0, methodRid);
			if (ridList.Count != 0)
			{
				return ridList[0];
			}
			return 0U;
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x0005CF98 File Offset: 0x0005B198
		public override RidList GetCustomDebugInformationRidList(Table table, uint rid)
		{
			uint key;
			if (!CodedToken.HasCustomDebugInformation.Encode(new MDToken(table, rid), out key))
			{
				return RidList.Empty;
			}
			return this.FindAllRows(this.tablesStream.CustomDebugInformationTable, 0, key);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x0005CFD3 File Offset: 0x0005B1D3
		public override void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x0005CFE4 File Offset: 0x0005B1E4
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			IPEImage ipeimage = this.peImage;
			if (ipeimage != null)
			{
				ipeimage.Dispose();
			}
			StringsStream stringsStream = this.stringsStream;
			if (stringsStream != null)
			{
				stringsStream.Dispose();
			}
			USStream usstream = this.usStream;
			if (usstream != null)
			{
				usstream.Dispose();
			}
			BlobStream blobStream = this.blobStream;
			if (blobStream != null)
			{
				blobStream.Dispose();
			}
			GuidStream guidStream = this.guidStream;
			if (guidStream != null)
			{
				guidStream.Dispose();
			}
			TablesStream tablesStream = this.tablesStream;
			if (tablesStream != null)
			{
				tablesStream.Dispose();
			}
			IList<DotNetStream> list = this.allStreams;
			if (list != null)
			{
				foreach (DotNetStream dotNetStream in list)
				{
					if (dotNetStream != null)
					{
						dotNetStream.Dispose();
					}
				}
			}
			DataReaderFactory dataReaderFactory = this.mdReaderFactoryToDisposeLater;
			if (dataReaderFactory != null)
			{
				dataReaderFactory.Dispose();
			}
			this.peImage = null;
			this.cor20Header = null;
			this.mdHeader = null;
			this.stringsStream = null;
			this.usStream = null;
			this.blobStream = null;
			this.guidStream = null;
			this.tablesStream = null;
			this.allStreams = null;
			this.fieldRidToTypeDefRid = null;
			this.methodRidToTypeDefRid = null;
			this.typeDefRidToNestedClasses = null;
			this.mdReaderFactoryToDisposeLater = null;
		}

		// Token: 0x04000BC8 RID: 3016
		protected IPEImage peImage;

		// Token: 0x04000BC9 RID: 3017
		protected ImageCor20Header cor20Header;

		// Token: 0x04000BCA RID: 3018
		protected MetadataHeader mdHeader;

		// Token: 0x04000BCB RID: 3019
		protected StringsStream stringsStream;

		// Token: 0x04000BCC RID: 3020
		protected USStream usStream;

		// Token: 0x04000BCD RID: 3021
		protected BlobStream blobStream;

		// Token: 0x04000BCE RID: 3022
		protected GuidStream guidStream;

		// Token: 0x04000BCF RID: 3023
		protected TablesStream tablesStream;

		// Token: 0x04000BD0 RID: 3024
		protected PdbStream pdbStream;

		// Token: 0x04000BD1 RID: 3025
		protected IList<DotNetStream> allStreams;

		// Token: 0x04000BD2 RID: 3026
		protected readonly bool isStandalonePortablePdb;

		// Token: 0x04000BD3 RID: 3027
		private uint[] fieldRidToTypeDefRid;

		// Token: 0x04000BD4 RID: 3028
		private uint[] methodRidToTypeDefRid;

		// Token: 0x04000BD5 RID: 3029
		private uint[] eventRidToTypeDefRid;

		// Token: 0x04000BD6 RID: 3030
		private uint[] propertyRidToTypeDefRid;

		// Token: 0x04000BD7 RID: 3031
		private uint[] gpRidToOwnerRid;

		// Token: 0x04000BD8 RID: 3032
		private uint[] gpcRidToOwnerRid;

		// Token: 0x04000BD9 RID: 3033
		private uint[] paramRidToOwnerRid;

		// Token: 0x04000BDA RID: 3034
		private Dictionary<uint, List<uint>> typeDefRidToNestedClasses;

		// Token: 0x04000BDB RID: 3035
		private StrongBox<RidList> nonNestedTypes;

		// Token: 0x04000BDC RID: 3036
		private DataReaderFactory mdReaderFactoryToDisposeLater;

		// Token: 0x04000BDD RID: 3037
		private MetadataBase.SortedTable eventMapSortedTable;

		// Token: 0x04000BDE RID: 3038
		private MetadataBase.SortedTable propertyMapSortedTable;

		// Token: 0x0200034B RID: 843
		protected sealed class SortedTable
		{
			// Token: 0x0600236A RID: 9066 RVA: 0x0006E1AE File Offset: 0x0006C3AE
			public SortedTable(MDTable mdTable, int keyColIndex)
			{
				this.InitializeKeys(mdTable, keyColIndex);
				Array.Sort<MetadataBase.SortedTable.RowInfo>(this.rows);
			}

			// Token: 0x0600236B RID: 9067 RVA: 0x0006E1CC File Offset: 0x0006C3CC
			private void InitializeKeys(MDTable mdTable, int keyColIndex)
			{
				ColumnInfo columnInfo = mdTable.TableInfo.Columns[keyColIndex];
				this.rows = new MetadataBase.SortedTable.RowInfo[mdTable.Rows + 1U];
				if (mdTable.Rows == 0U)
				{
					return;
				}
				DataReader dataReader = mdTable.DataReader;
				dataReader.Position = (uint)columnInfo.Offset;
				uint num = (uint)(mdTable.TableInfo.RowSize - columnInfo.Size);
				for (uint num2 = 1U; num2 <= mdTable.Rows; num2 += 1U)
				{
					this.rows[(int)num2] = new MetadataBase.SortedTable.RowInfo(num2, columnInfo.Unsafe_Read24(ref dataReader));
					if (num2 < mdTable.Rows)
					{
						dataReader.Position += num;
					}
				}
			}

			// Token: 0x0600236C RID: 9068 RVA: 0x0006E270 File Offset: 0x0006C470
			private int BinarySearch(uint key)
			{
				int num = 1;
				int num2 = this.rows.Length - 1;
				while (num <= num2 && num2 != -1)
				{
					int num3 = (num + num2) / 2;
					uint key2 = this.rows[num3].key;
					if (key == key2)
					{
						return num3;
					}
					if (key2 > key)
					{
						num2 = num3 - 1;
					}
					else
					{
						num = num3 + 1;
					}
				}
				return 0;
			}

			// Token: 0x0600236D RID: 9069 RVA: 0x0006E2C4 File Offset: 0x0006C4C4
			public RidList FindAllRows(uint key)
			{
				int i = this.BinarySearch(key);
				if (i == 0)
				{
					return RidList.Empty;
				}
				int num = i + 1;
				while (i > 1)
				{
					if (key != this.rows[i - 1].key)
					{
						IL_4F:
						while (num < this.rows.Length && key == this.rows[num].key)
						{
							num++;
						}
						List<uint> list = new List<uint>(num - i);
						for (int j = i; j < num; j++)
						{
							list.Add(this.rows[j].rid);
						}
						return RidList.Create(list);
					}
					i--;
				}
				goto IL_4F;
			}

			// Token: 0x040011DB RID: 4571
			private MetadataBase.SortedTable.RowInfo[] rows;

			// Token: 0x02000362 RID: 866
			[DebuggerDisplay("{rid} {key}")]
			private readonly struct RowInfo : IComparable<MetadataBase.SortedTable.RowInfo>
			{
				// Token: 0x0600238A RID: 9098 RVA: 0x0006E653 File Offset: 0x0006C853
				public RowInfo(uint rid, uint key)
				{
					this.rid = rid;
					this.key = key;
				}

				// Token: 0x0600238B RID: 9099 RVA: 0x0006E664 File Offset: 0x0006C864
				public int CompareTo(MetadataBase.SortedTable.RowInfo other)
				{
					if (this.key < other.key)
					{
						return -1;
					}
					if (this.key > other.key)
					{
						return 1;
					}
					return this.rid.CompareTo(other.rid);
				}

				// Token: 0x0400120C RID: 4620
				public readonly uint rid;

				// Token: 0x0400120D RID: 4621
				public readonly uint key;
			}
		}
	}
}
