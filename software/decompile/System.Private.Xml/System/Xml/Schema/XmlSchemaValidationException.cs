using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AF RID: 943
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Nullable(0)]
	[NullableContext(2)]
	[Serializable]
	public class XmlSchemaValidationException : XmlSchemaException
	{
		// Token: 0x060025AF RID: 9647 RVA: 0x0012A25F File Offset: 0x00128E5F
		[NullableContext(1)]
		protected XmlSchemaValidationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x0012A269 File Offset: 0x00128E69
		[NullableContext(1)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x00126A4A File Offset: 0x0012564A
		public XmlSchemaValidationException() : base(null)
		{
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x00126A53 File Offset: 0x00125653
		public XmlSchemaValidationException(string message) : base(message, null, 0, 0)
		{
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00126A5F File Offset: 0x0012565F
		public XmlSchemaValidationException(string message, Exception innerException) : base(message, innerException, 0, 0)
		{
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x0012A273 File Offset: 0x00128E73
		public XmlSchemaValidationException(string message, Exception innerException, int lineNumber, int linePosition) : base(message, innerException, lineNumber, linePosition)
		{
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x00126AB9 File Offset: 0x001256B9
		internal XmlSchemaValidationException(string res, string arg, string sourceUri, int lineNumber, int linePosition) : base(res, new string[]
		{
			arg
		}, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00126AE3 File Offset: 0x001256E3
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition) : base(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x0012A280 File Offset: 0x00128E80
		internal XmlSchemaValidationException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition) : base(res, args, innerException, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x0012A292 File Offset: 0x00128E92
		internal XmlSchemaValidationException(string res, string[] args, object sourceNode) : base(res, args, null, null, 0, 0, null)
		{
			this._sourceNodeObject = sourceNode;
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x0012A2A8 File Offset: 0x00128EA8
		public object SourceObject
		{
			get
			{
				return this._sourceNodeObject;
			}
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x0012A2B0 File Offset: 0x00128EB0
		protected internal void SetSourceObject(object sourceObject)
		{
			this._sourceNodeObject = sourceObject;
		}

		// Token: 0x04001476 RID: 5238
		private object _sourceNodeObject;
	}
}
