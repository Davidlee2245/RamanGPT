using System;
using System.Globalization;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D0 RID: 1232
	internal class DecimalFormat
	{
		// Token: 0x0600316C RID: 12652 RVA: 0x0016D694 File Offset: 0x0016C294
		internal DecimalFormat(NumberFormatInfo info, char digit, char zeroDigit, char patternSeparator)
		{
			this.info = info;
			this.digit = digit;
			this.zeroDigit = zeroDigit;
			this.patternSeparator = patternSeparator;
		}

		// Token: 0x04001BD5 RID: 7125
		public NumberFormatInfo info;

		// Token: 0x04001BD6 RID: 7126
		public char digit;

		// Token: 0x04001BD7 RID: 7127
		public char zeroDigit;

		// Token: 0x04001BD8 RID: 7128
		public char patternSeparator;
	}
}
