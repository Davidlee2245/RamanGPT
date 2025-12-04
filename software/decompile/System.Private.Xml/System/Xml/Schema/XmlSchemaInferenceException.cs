using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003D9 RID: 985
	[NullableContext(1)]
	[Nullable(0)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XmlSchemaInferenceException : XmlSchemaException
	{
		// Token: 0x0600289F RID: 10399 RVA: 0x0012A25F File Offset: 0x00128E5F
		protected XmlSchemaInferenceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0012A269 File Offset: 0x00128E69
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x00126A4A File Offset: 0x0012564A
		public XmlSchemaInferenceException() : base(null)
		{
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x00126A53 File Offset: 0x00125653
		public XmlSchemaInferenceException(string message) : base(message, null, 0, 0)
		{
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x00126A5F File Offset: 0x0012565F
		public XmlSchemaInferenceException(string message, [Nullable(2)] Exception innerException) : base(message, innerException, 0, 0)
		{
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x0012A273 File Offset: 0x00128E73
		public XmlSchemaInferenceException(string message, [Nullable(2)] Exception innerException, int lineNumber, int linePosition) : base(message, innerException, lineNumber, linePosition)
		{
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x00126AA1 File Offset: 0x001256A1
		internal XmlSchemaInferenceException(string res, string arg) : base(res, new string[]
		{
			arg
		}, null, null, 0, 0, null)
		{
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x0013F61B File Offset: 0x0013E21B
		internal XmlSchemaInferenceException(string res, int lineNumber, int linePosition) : base(res, null, null, null, lineNumber, linePosition, null)
		{
		}
	}
}
