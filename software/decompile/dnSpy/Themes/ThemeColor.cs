using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000026 RID: 38
	internal sealed class ThemeColor : IThemeColor
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000C6D1 File Offset: 0x0000A8D1
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000C6D9 File Offset: 0x0000A8D9
		public string Name { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000C6E2 File Offset: 0x0000A8E2
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000C6EA File Offset: 0x0000A8EA
		public Brush Foreground { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000C6F3 File Offset: 0x0000A8F3
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000C6FB File Offset: 0x0000A8FB
		public Brush Background { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000C704 File Offset: 0x0000A904
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000C70C File Offset: 0x0000A90C
		public Brush Color3 { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000C715 File Offset: 0x0000A915
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000C71D File Offset: 0x0000A91D
		public Brush Color4 { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000C726 File Offset: 0x0000A926
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000C72E File Offset: 0x0000A92E
		public FontStyle? FontStyle { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000C737 File Offset: 0x0000A937
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000C73F File Offset: 0x0000A93F
		public FontWeight? FontWeight { get; set; }

		// Token: 0x0600014D RID: 333 RVA: 0x0000C748 File Offset: 0x0000A948
		public Brush GetBrushByIndex(int index)
		{
			switch (index)
			{
			case 0:
				return this.Foreground;
			case 1:
				return this.Background;
			case 2:
				return this.Color3;
			case 3:
				return this.Color4;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}
}
