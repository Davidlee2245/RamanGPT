using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E7 RID: 999
	internal sealed class MethodTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x060021FD RID: 8701 RVA: 0x0008A4A6 File Offset: 0x000886A6
		public MethodTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0008A4B0 File Offset: 0x000886B0
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new RvaData(base.Buffer, position);
			}
			if (column.Index == 1)
			{
				return new UInt16FlagsData(base.Buffer, position, MethodTableRecordDataFactory.implAttrFlagInfos);
			}
			if (column.Index == 2)
			{
				return new UInt16FlagsData(base.Buffer, position, MethodTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D26 RID: 3366
		private static readonly ReadOnlyCollection<FlagInfo> implAttrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(3UL, "CodeType"),
			new FlagInfo(3UL, 0UL, "IL"),
			new FlagInfo(3UL, 1UL, "Native"),
			new FlagInfo(3UL, 2UL, "OPTIL"),
			new FlagInfo(3UL, 3UL, "Runtime"),
			FlagInfo.CreateEnumName(4UL, "Managed"),
			new FlagInfo(4UL, 0UL, "Managed"),
			new FlagInfo(4UL, 4UL, "Unmanaged"),
			new FlagInfo(8UL, "NoInlining"),
			new FlagInfo(16UL, "ForwardRef"),
			new FlagInfo(32UL, "Synchronized"),
			new FlagInfo(64UL, "NoOptimization"),
			new FlagInfo(128UL, "PreserveSig"),
			new FlagInfo(256UL, "AggressiveInlining"),
			new FlagInfo(512UL, "AggressiveOptimization"),
			new FlagInfo(1024UL, "SecurityMitigations"),
			new FlagInfo(4096UL, "InternalCall")
		});

		// Token: 0x04000D27 RID: 3367
		private static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			FlagInfo.CreateEnumName(7UL, "MemberAccess"),
			new FlagInfo(7UL, 0UL, "PrivateScope"),
			new FlagInfo(7UL, 1UL, "Private"),
			new FlagInfo(7UL, 2UL, "FamANDAssem"),
			new FlagInfo(7UL, 3UL, "Assem"),
			new FlagInfo(7UL, 4UL, "Family"),
			new FlagInfo(7UL, 5UL, "FamORAssem"),
			new FlagInfo(7UL, 6UL, "Public"),
			new FlagInfo(8UL, "UnmanagedExport"),
			new FlagInfo(16UL, "Static"),
			new FlagInfo(32UL, "Final"),
			new FlagInfo(64UL, "Virtual"),
			new FlagInfo(128UL, "HideBySig"),
			FlagInfo.CreateEnumName(256UL, "VtableLayout"),
			new FlagInfo(256UL, 0UL, "ReuseSlot"),
			new FlagInfo(256UL, 256UL, "NewSlot"),
			new FlagInfo(512UL, "CheckAccessOnOverride"),
			new FlagInfo(1024UL, "Abstract"),
			new FlagInfo(2048UL, "SpecialName"),
			new FlagInfo(4096UL, "RTSpecialName"),
			new FlagInfo(8192UL, "PinvokeImpl"),
			new FlagInfo(16384UL, "HasSecurity"),
			new FlagInfo(32768UL, "RequireSecObject")
		});
	}
}
