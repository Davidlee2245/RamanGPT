using System;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000326 RID: 806
	internal sealed class DecimalUInt64ValueFormatter : HexValueFormatter
	{
		// Token: 0x06001C3D RID: 7229 RVA: 0x0006FAAD File Offset: 0x0006DCAD
		public DecimalUInt64ValueFormatter() : base(8, DecimalUInt64ValueFormatter.MAX_LENGTH, HexValuesDisplayFormat.DecimalUInt64)
		{
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x0006FABD File Offset: 0x0006DCBD
		public override int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags)
		{
			return base.FormatDecimalUInt64(dest, flags, hexBytes.TryReadUInt64(valueIndex));
		}

		// Token: 0x04000A7E RID: 2686
		private static readonly int MAX_LENGTH = ulong.MaxValue.ToString(HexValueFormatter.culture).Length;
	}
}
