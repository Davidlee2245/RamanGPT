using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Xsl
{
	// Token: 0x020003DB RID: 987
	[Nullable(0)]
	[NullableContext(1)]
	public abstract class XsltMessageEncounteredEventArgs : EventArgs
	{
		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060028CB RID: 10443
		public abstract string Message { get; }
	}
}
