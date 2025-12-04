using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200062C RID: 1580
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class XmlSchemaProviderAttribute : Attribute
	{
		// Token: 0x0600406E RID: 16494 RVA: 0x001B1FFB File Offset: 0x001B0BFB
		public XmlSchemaProviderAttribute(string methodName)
		{
			this._methodName = methodName;
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600406F RID: 16495 RVA: 0x001B200A File Offset: 0x001B0C0A
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06004070 RID: 16496 RVA: 0x001B2012 File Offset: 0x001B0C12
		// (set) Token: 0x06004071 RID: 16497 RVA: 0x001B201A File Offset: 0x001B0C1A
		public bool IsAny
		{
			get
			{
				return this._any;
			}
			set
			{
				this._any = value;
			}
		}

		// Token: 0x040022BA RID: 8890
		private readonly string _methodName;

		// Token: 0x040022BB RID: 8891
		private bool _any;
	}
}
