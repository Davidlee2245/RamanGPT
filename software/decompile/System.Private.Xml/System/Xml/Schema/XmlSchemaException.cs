using System;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000374 RID: 884
	[Nullable(0)]
	[NullableContext(2)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XmlSchemaException : SystemException
	{
		// Token: 0x06002416 RID: 9238 RVA: 0x001268BC File Offset: 0x001254BC
		[NullableContext(1)]
		protected XmlSchemaException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._res = (string)info.GetValue("res", typeof(string));
			this._args = (string[])info.GetValue("args", typeof(string[]));
			this._sourceUri = (string)info.GetValue("sourceUri", typeof(string));
			this._lineNumber = (int)info.GetValue("lineNumber", typeof(int));
			this._linePosition = (int)info.GetValue("linePosition", typeof(int));
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "version")
				{
					text = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this._message = XmlSchemaException.CreateMessage(this._res, this._args);
				return;
			}
			this._message = null;
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x001269D0 File Offset: 0x001255D0
		[NullableContext(1)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this._res);
			info.AddValue("args", this._args);
			info.AddValue("sourceUri", this._sourceUri);
			info.AddValue("lineNumber", this._lineNumber);
			info.AddValue("linePosition", this._linePosition);
			info.AddValue("version", "2.0");
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x00126A4A File Offset: 0x0012564A
		public XmlSchemaException() : this(null)
		{
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x00126A53 File Offset: 0x00125653
		public XmlSchemaException(string message) : this(message, null, 0, 0)
		{
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x00126A5F File Offset: 0x0012565F
		public XmlSchemaException(string message, Exception innerException) : this(message, innerException, 0, 0)
		{
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x00126A6B File Offset: 0x0012566B
		public XmlSchemaException(string message, Exception innerException, int lineNumber, int linePosition) : this((message == null) ? SR.Sch_DefaultException : SR.Xml_UserException, new string[]
		{
			message
		}, innerException, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x00126A92 File Offset: 0x00125692
		internal XmlSchemaException(string res, string[] args) : this(res, args, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x00126AA1 File Offset: 0x001256A1
		internal XmlSchemaException(string res, string arg) : this(res, new string[]
		{
			arg
		}, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00126AB9 File Offset: 0x001256B9
		internal XmlSchemaException(string res, string arg, string sourceUri, int lineNumber, int linePosition) : this(res, new string[]
		{
			arg
		}, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x00126AD3 File Offset: 0x001256D3
		internal XmlSchemaException(string res, string sourceUri, int lineNumber, int linePosition) : this(res, null, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x00126AE3 File Offset: 0x001256E3
		internal XmlSchemaException(string res, string[] args, string sourceUri, int lineNumber, int linePosition) : this(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x00126AF4 File Offset: 0x001256F4
		internal XmlSchemaException(string res, XmlSchemaObject source) : this(res, null, source)
		{
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x00126AFF File Offset: 0x001256FF
		internal XmlSchemaException(string res, string arg, XmlSchemaObject source) : this(res, new string[]
		{
			arg
		}, source)
		{
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x00126B13 File Offset: 0x00125713
		internal XmlSchemaException(string res, string[] args, XmlSchemaObject source) : this(res, args, null, source.SourceUri, source.LineNumber, source.LinePosition, source)
		{
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x00126B34 File Offset: 0x00125734
		internal XmlSchemaException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source) : base(XmlSchemaException.CreateMessage(res, args), innerException)
		{
			base.HResult = -2146231999;
			this._res = res;
			this._args = args;
			this._sourceUri = sourceUri;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
			this._sourceSchemaObject = source;
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x00126B88 File Offset: 0x00125788
		internal static string CreateMessage(string res, string[] args)
		{
			string result;
			try
			{
				if (args == null)
				{
					result = res;
				}
				else
				{
					result = string.Format(res ?? string.Empty, args);
				}
			}
			catch (MissingManifestResourceException)
			{
				result = "UNKNOWN(" + res + ")";
			}
			return result;
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x00126BD8 File Offset: 0x001257D8
		internal string GetRes
		{
			get
			{
				return this._res;
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x00126BE0 File Offset: 0x001257E0
		internal string[] Args
		{
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002428 RID: 9256 RVA: 0x00126BE8 File Offset: 0x001257E8
		public string SourceUri
		{
			get
			{
				return this._sourceUri;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x00126BF0 File Offset: 0x001257F0
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x00126BF8 File Offset: 0x001257F8
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x00126C00 File Offset: 0x00125800
		public XmlSchemaObject SourceSchemaObject
		{
			get
			{
				return this._sourceSchemaObject;
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00126C08 File Offset: 0x00125808
		internal void SetSource(string sourceUri, int lineNumber, int linePosition)
		{
			this._sourceUri = sourceUri;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x00126C1F File Offset: 0x0012581F
		internal void SetSchemaObject(XmlSchemaObject source)
		{
			this._sourceSchemaObject = source;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00126C28 File Offset: 0x00125828
		internal void SetSource(XmlSchemaObject source)
		{
			this._sourceSchemaObject = source;
			this._sourceUri = source.SourceUri;
			this._lineNumber = source.LineNumber;
			this._linePosition = source.LinePosition;
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x00126C55 File Offset: 0x00125855
		[Nullable(1)]
		public override string Message
		{
			[NullableContext(1)]
			get
			{
				if (this._message != null)
				{
					return this._message;
				}
				return base.Message;
			}
		}

		// Token: 0x040013D4 RID: 5076
		private readonly string _res;

		// Token: 0x040013D5 RID: 5077
		private readonly string[] _args;

		// Token: 0x040013D6 RID: 5078
		private string _sourceUri;

		// Token: 0x040013D7 RID: 5079
		private int _lineNumber;

		// Token: 0x040013D8 RID: 5080
		private int _linePosition;

		// Token: 0x040013D9 RID: 5081
		private XmlSchemaObject _sourceSchemaObject;

		// Token: 0x040013DA RID: 5082
		private readonly string _message;
	}
}
