using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000387 RID: 903
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XmlSchemaGroupBase : XmlSchemaParticle
	{
		// Token: 0x06002465 RID: 9317 RVA: 0x001249D3 File Offset: 0x001235D3
		internal XmlSchemaGroupBase()
		{
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002466 RID: 9318
		[XmlIgnore]
		public abstract XmlSchemaObjectCollection Items { get; }

		// Token: 0x06002467 RID: 9319
		internal abstract void SetItems(XmlSchemaObjectCollection newItems);
	}
}
