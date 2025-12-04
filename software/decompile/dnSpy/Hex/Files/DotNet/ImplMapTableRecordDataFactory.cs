using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003EE RID: 1006
	internal sealed class ImplMapTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x06002212 RID: 8722 RVA: 0x0008B079 File Offset: 0x00089279
		public ImplMapTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x0008B083 File Offset: 0x00089283
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt16FlagsData(base.Buffer, position, ImplMapTableRecordDataFactory.implMapFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2E RID: 3374
		private static readonly ReadOnlyCollection<FlagInfo> implMapFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "NoMangle"),
			FlagInfo.CreateEnumName(6UL, "CharSet"),
			new FlagInfo(6UL, 0UL, "CharSetNotSpec"),
			new FlagInfo(6UL, 2UL, "Ansi"),
			new FlagInfo(6UL, 4UL, "Unicode"),
			new FlagInfo(6UL, 6UL, "CharSetAuto"),
			FlagInfo.CreateEnumName(48UL, "BestFit"),
			new FlagInfo(48UL, 0UL, "BestFitUseAssem"),
			new FlagInfo(48UL, 16UL, "BestFitEnabled"),
			new FlagInfo(48UL, 32UL, "BestFitDisabled"),
			new FlagInfo(64UL, "SupportsLastError"),
			FlagInfo.CreateEnumName(1792UL, "CallConv"),
			new FlagInfo(1792UL, 256UL, "Winapi"),
			new FlagInfo(1792UL, 512UL, "Cdecl"),
			new FlagInfo(1792UL, 768UL, "Stdcall"),
			new FlagInfo(1792UL, 1024UL, "Thiscall"),
			new FlagInfo(1792UL, 1280UL, "Fastcall"),
			FlagInfo.CreateEnumName(12288UL, "ThrowOnUnmappableChar"),
			new FlagInfo(12288UL, 0UL, "ThrowOnUnmappableCharUseAssem"),
			new FlagInfo(12288UL, 4096UL, "ThrowOnUnmappableCharEnabled"),
			new FlagInfo(12288UL, 8192UL, "ThrowOnUnmappableCharDisabled")
		});
	}
}
