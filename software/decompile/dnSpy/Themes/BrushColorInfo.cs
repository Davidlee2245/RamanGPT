using System;
using System.Collections.Generic;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000021 RID: 33
	internal sealed class BrushColorInfo : ColorInfo
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00004C24 File Offset: 0x00002E24
		public BrushColorInfo(ColorType colorType, string description) : base(colorType, description)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004C2E File Offset: 0x00002E2E
		public override IEnumerable<ValueTuple<object, object>> GetResourceKeyValues(ThemeColor hlColor)
		{
			if (this.ForegroundResourceKey != null)
			{
				yield return new ValueTuple<object, object>(this.ForegroundResourceKey, hlColor.Foreground);
			}
			if (this.BackgroundResourceKey != null)
			{
				yield return new ValueTuple<object, object>(this.BackgroundResourceKey, hlColor.Background);
			}
			yield break;
		}

		// Token: 0x0400004B RID: 75
		public object BackgroundResourceKey;

		// Token: 0x0400004C RID: 76
		public object ForegroundResourceKey;
	}
}
