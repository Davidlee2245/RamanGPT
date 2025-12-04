using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Text;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A6 RID: 934
	[Export(typeof(HexFieldFormatterFactory))]
	internal sealed class HexFieldFormatterFactoryImpl : HexFieldFormatterFactory
	{
		// Token: 0x06001FC1 RID: 8129 RVA: 0x0007C6BB File Offset: 0x0007A8BB
		public override HexFieldFormatter Create(HexTextWriter writer, HexFieldFormatterOptions options, HexNumberOptions arrayIndexOptions, HexNumberOptions valueNumberOptions)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			return new HexFieldFormatterImpl(writer, options, new NumberFormatter(arrayIndexOptions), new NumberFormatter(valueNumberOptions));
		}
	}
}
