using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x02000516 RID: 1302
	internal static class StylusPointPropertyUnitHelper
	{
		// Token: 0x06003520 RID: 13600 RVA: 0x0013E800 File Offset: 0x0013CE00
		internal static StylusPointPropertyUnit? FromPointerUnit(uint pointerUnit)
		{
			StylusPointPropertyUnit stylusPointPropertyUnit = StylusPointPropertyUnit.None;
			StylusPointPropertyUnitHelper._pointerUnitMap.TryGetValue(pointerUnit & 15U, out stylusPointPropertyUnit);
			if (!StylusPointPropertyUnitHelper.IsDefined(stylusPointPropertyUnit))
			{
				return null;
			}
			return new StylusPointPropertyUnit?(stylusPointPropertyUnit);
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x0013E838 File Offset: 0x0013CE38
		internal static bool IsDefined(StylusPointPropertyUnit unit)
		{
			return unit >= StylusPointPropertyUnit.None && unit <= StylusPointPropertyUnit.Grams;
		}

		// Token: 0x040022C9 RID: 8905
		private const uint UNIT_MASK = 15U;

		// Token: 0x040022CA RID: 8906
		private static Dictionary<uint, StylusPointPropertyUnit> _pointerUnitMap = new Dictionary<uint, StylusPointPropertyUnit>
		{
			{
				1U,
				StylusPointPropertyUnit.Centimeters
			},
			{
				2U,
				StylusPointPropertyUnit.Radians
			},
			{
				3U,
				StylusPointPropertyUnit.Inches
			},
			{
				4U,
				StylusPointPropertyUnit.Degrees
			}
		};
	}
}
