using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005C8 RID: 1480
	internal interface INameScope
	{
		// Token: 0x17000F37 RID: 3895
		object this[string name, string ns]
		{
			get;
			set;
		}
	}
}
