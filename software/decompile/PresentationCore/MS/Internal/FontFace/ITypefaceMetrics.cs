using System;
using System.Collections.Generic;
using System.Windows.Markup;
using System.Windows.Media;

namespace MS.Internal.FontFace
{
	// Token: 0x0200013B RID: 315
	internal interface ITypefaceMetrics
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001057 RID: 4183
		double XHeight { get; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001058 RID: 4184
		double CapsHeight { get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001059 RID: 4185
		double UnderlinePosition { get; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600105A RID: 4186
		double UnderlineThickness { get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600105B RID: 4187
		double StrikethroughPosition { get; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600105C RID: 4188
		double StrikethroughThickness { get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600105D RID: 4189
		bool Symbol { get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600105E RID: 4190
		StyleSimulations StyleSimulations { get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600105F RID: 4191
		IDictionary<XmlLanguage, string> AdjustedFaceNames { get; }
	}
}
