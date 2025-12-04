using System;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E8 RID: 1256
	internal static class SettingsConstants
	{
		// Token: 0x04000FBD RID: 4029
		[TupleElementNames(new string[]
		{
			"displayFormat",
			"text"
		})]
		public static readonly ValueTuple<HexValuesDisplayFormat, string>[] ValueFormatList = new ValueTuple<HexValuesDisplayFormat, string>[]
		{
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexByte, "Byte (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalByte, "Byte (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt16, "UInt16 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt16, "UInt16 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt16BigEndian, "UInt16 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt16BigEndian, "UInt16 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt32, "UInt32 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt32, "UInt32 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt32BigEndian, "UInt32 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt32BigEndian, "UInt32 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt64, "UInt64 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt64, "UInt64 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexUInt64BigEndian, "UInt64 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalUInt64BigEndian, "UInt64 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexSByte, "SByte (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalSByte, "SByte (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt16, "Int16 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt16, "Int16 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt16BigEndian, "Int16 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt16BigEndian, "Int16 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt32, "Int32 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt32, "Int32 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt32BigEndian, "Int32 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt32BigEndian, "Int32 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt64, "Int64 (hex)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt64, "Int64 (decimal)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.HexInt64BigEndian, "Int64 (hex, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DecimalInt64BigEndian, "Int64 (decimal, big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.Single, "Single"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.SingleBigEndian, "Single (big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.Double, "Double"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.DoubleBigEndian, "Double (big endian)"),
			new ValueTuple<HexValuesDisplayFormat, string>(HexValuesDisplayFormat.Bit8, "8 Bits")
		};
	}
}
