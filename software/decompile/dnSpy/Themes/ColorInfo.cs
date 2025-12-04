using System;
using System.Collections.Generic;
using System.Diagnostics;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x0200001F RID: 31
	[DebuggerDisplay("{ColorType}, Children={Children.Length}")]
	internal abstract class ColorInfo
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00004B98 File Offset: 0x00002D98
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00004BA0 File Offset: 0x00002DA0
		public ColorInfo[] Children
		{
			get
			{
				return this.children;
			}
			set
			{
				this.children = (value ?? Array.Empty<ColorInfo>());
				ColorInfo[] array = this.children;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Parent = this;
				}
			}
		}

		// Token: 0x06000114 RID: 276
		public abstract IEnumerable<ValueTuple<object, object>> GetResourceKeyValues(ThemeColor hlColor);

		// Token: 0x06000115 RID: 277 RVA: 0x00004BDB File Offset: 0x00002DDB
		protected ColorInfo(ColorType colorType, string description)
		{
			this.ColorType = colorType;
			this.Description = description;
		}

		// Token: 0x04000041 RID: 65
		public readonly ColorType ColorType;

		// Token: 0x04000042 RID: 66
		public readonly string Description;

		// Token: 0x04000043 RID: 67
		public string DefaultForeground;

		// Token: 0x04000044 RID: 68
		public string DefaultBackground;

		// Token: 0x04000045 RID: 69
		public string DefaultColor3;

		// Token: 0x04000046 RID: 70
		public string DefaultColor4;

		// Token: 0x04000047 RID: 71
		public ColorInfo Parent;

		// Token: 0x04000048 RID: 72
		private ColorInfo[] children = Array.Empty<ColorInfo>();
	}
}
