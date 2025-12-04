using System;
using System.Collections.Generic;
using System.Windows.Media;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000020 RID: 32
	internal sealed class ColorColorInfo : ColorInfo
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00004BFC File Offset: 0x00002DFC
		public ColorColorInfo(ColorType colorType, string description) : base(colorType, description)
		{
			this.ForegroundResourceKey = null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004C0D File Offset: 0x00002E0D
		public override IEnumerable<ValueTuple<object, object>> GetResourceKeyValues(ThemeColor hlColor)
		{
			if (this.ForegroundResourceKey != null)
			{
				yield return new ValueTuple<object, object>(this.ForegroundResourceKey, ((SolidColorBrush)hlColor.Foreground).Color);
			}
			if (this.BackgroundResourceKey != null)
			{
				yield return new ValueTuple<object, object>(this.BackgroundResourceKey, ((SolidColorBrush)hlColor.Background).Color);
			}
			yield break;
		}

		// Token: 0x04000049 RID: 73
		public object BackgroundResourceKey;

		// Token: 0x0400004A RID: 74
		public object ForegroundResourceKey;
	}
}
