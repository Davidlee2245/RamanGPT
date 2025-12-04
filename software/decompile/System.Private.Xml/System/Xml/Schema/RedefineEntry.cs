using System;

namespace System.Xml.Schema
{
	// Token: 0x02000333 RID: 819
	internal class RedefineEntry
	{
		// Token: 0x0600208F RID: 8335 RVA: 0x00112F56 File Offset: 0x00111B56
		public RedefineEntry(XmlSchemaRedefine external, XmlSchema schema)
		{
			this.redefine = external;
			this.schemaToUpdate = schema;
		}

		// Token: 0x04001127 RID: 4391
		internal XmlSchemaRedefine redefine;

		// Token: 0x04001128 RID: 4392
		internal XmlSchema schemaToUpdate;
	}
}
