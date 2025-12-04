using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003EA RID: 1002
	internal sealed class DeclSecurityTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002206 RID: 8710 RVA: 0x0008ACEA File Offset: 0x00088EEA
		public DeclSecurityTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0008ACF4 File Offset: 0x00088EF4
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, DeclSecurityTableRecordDataFactory.actionFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2A RID: 3370
		private static readonly ReadOnlyCollection<FlagInfo> actionFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(31UL, "Action"),
			new FlagInfo(31UL, 0UL, "ActionNil"),
			new FlagInfo(31UL, 1UL, "Request"),
			new FlagInfo(31UL, 2UL, "Demand"),
			new FlagInfo(31UL, 3UL, "Assert"),
			new FlagInfo(31UL, 4UL, "Deny"),
			new FlagInfo(31UL, 5UL, "PermitOnly"),
			new FlagInfo(31UL, 6UL, "LinktimeCheck"),
			new FlagInfo(31UL, 7UL, "InheritanceCheck"),
			new FlagInfo(31UL, 8UL, "RequestMinimum"),
			new FlagInfo(31UL, 9UL, "RequestOptional"),
			new FlagInfo(31UL, 10UL, "RequestRefuse"),
			new FlagInfo(31UL, 11UL, "PrejitGrant"),
			new FlagInfo(31UL, 12UL, "PrejitDenied"),
			new FlagInfo(31UL, 13UL, "NonCasDemand"),
			new FlagInfo(31UL, 14UL, "NonCasLinkDemand"),
			new FlagInfo(31UL, 15UL, "NonCasInheritance")
		});
	}
}
