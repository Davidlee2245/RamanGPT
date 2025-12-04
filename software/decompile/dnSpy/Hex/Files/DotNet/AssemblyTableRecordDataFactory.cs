using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003F2 RID: 1010
	internal sealed class AssemblyTableRecordDataFactory : TableRecordDataFactory
	{
		// Token: 0x0600221B RID: 8731 RVA: 0x0008B345 File Offset: 0x00089545
		public AssemblyTableRecordDataFactory(TablesHeap tablesHeap, MDTable mdTable) : base(tablesHeap, mdTable)
		{
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x0008B34F File Offset: 0x0008954F
		protected override BufferData CreateData(HexPosition position, ColumnInfo column)
		{
			if (column.Index == 0)
			{
				return new UInt32EnumData(base.Buffer, position, AssemblyTableRecordDataFactory.hashAlgEnumFields);
			}
			if (column.Index == 5)
			{
				return new UInt32FlagsData(base.Buffer, position, AssemblyTableRecordDataFactory.attrFlagInfos);
			}
			return base.CreateData(position, column);
		}

		// Token: 0x04000D2F RID: 3375
		private static readonly ReadOnlyCollection<EnumFieldInfo> hashAlgEnumFields = new ReadOnlyCollection<EnumFieldInfo>(new EnumFieldInfo[]
		{
			new EnumFieldInfo(0UL, "None"),
			new EnumFieldInfo(32769UL, "MD2"),
			new EnumFieldInfo(32770UL, "MD4"),
			new EnumFieldInfo(32771UL, "MD5"),
			new EnumFieldInfo(32772UL, "SHA1"),
			new EnumFieldInfo(32773UL, "MAC"),
			new EnumFieldInfo(32776UL, "SSL3_SHAMD5"),
			new EnumFieldInfo(32777UL, "HMAC"),
			new EnumFieldInfo(32778UL, "TLS1PRF"),
			new EnumFieldInfo(32779UL, "HASH_REPLACE_OWF"),
			new EnumFieldInfo(32780UL, "SHA_256"),
			new EnumFieldInfo(32781UL, "SHA_384"),
			new EnumFieldInfo(32782UL, "SHA_512")
		});

		// Token: 0x04000D30 RID: 3376
		internal static readonly ReadOnlyCollection<FlagInfo> attrFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "PublicKey"),
			FlagInfo.CreateEnumName(112UL, "ProcessorArch"),
			new FlagInfo(112UL, 0UL, "PA_None"),
			new FlagInfo(112UL, 16UL, "MSIL"),
			new FlagInfo(112UL, 32UL, "x86"),
			new FlagInfo(112UL, 48UL, "IA64"),
			new FlagInfo(112UL, 64UL, "AMD64"),
			new FlagInfo(112UL, 80UL, "ARM"),
			new FlagInfo(112UL, 112UL, "NoPlatform"),
			new FlagInfo(128UL, "PA_Specified"),
			new FlagInfo(256UL, "Retargetable"),
			new FlagInfo(16384UL, "DisableJITcompileOptimizer"),
			new FlagInfo(32768UL, "EnableJITcompileTracking"),
			FlagInfo.CreateEnumName(3584UL, "ContentType"),
			new FlagInfo(3584UL, 0UL, "Default"),
			new FlagInfo(3584UL, 512UL, "WindowsRuntime")
		});
	}
}
