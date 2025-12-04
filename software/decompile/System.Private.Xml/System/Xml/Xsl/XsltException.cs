using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.Xsl
{
	// Token: 0x020003E1 RID: 993
	[Nullable(0)]
	[NullableContext(1)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XsltException : SystemException
	{
		// Token: 0x060028ED RID: 10477 RVA: 0x0013FFA0 File Offset: 0x0013EBA0
		protected XsltException(SerializationInfo info, StreamingContext context) : base(info, context)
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
				this._message = XsltException.CreateMessage(this._res, this._args, this._sourceUri, this._lineNumber, this._linePosition);
				return;
			}
			this._message = null;
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x001400C4 File Offset: 0x0013ECC4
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

		// Token: 0x060028EF RID: 10479 RVA: 0x0014013E File Offset: 0x0013ED3E
		public XsltException() : this(string.Empty, null)
		{
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x0014014C File Offset: 0x0013ED4C
		public XsltException(string message) : this(message, null)
		{
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x00140156 File Offset: 0x0013ED56
		public XsltException(string message, [Nullable(2)] Exception innerException) : this(SR.Xml_UserException, new string[]
		{
			message
		}, null, 0, 0, innerException)
		{
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x00140171 File Offset: 0x0013ED71
		internal static XsltException Create(string res, params string[] args)
		{
			return new XsltException(res, args, null, 0, 0, null);
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x0014017E File Offset: 0x0013ED7E
		internal static XsltException Create(string res, string[] args, Exception inner)
		{
			return new XsltException(res, args, null, 0, 0, inner);
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x0014018B File Offset: 0x0013ED8B
		internal XsltException(string res, string[] args, string sourceUri, int lineNumber, int linePosition, Exception inner) : base(XsltException.CreateMessage(res, args, sourceUri, lineNumber, linePosition), inner)
		{
			base.HResult = -2146231998;
			this._res = res;
			this._sourceUri = sourceUri;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060028F5 RID: 10485 RVA: 0x001401CA File Offset: 0x0013EDCA
		[Nullable(2)]
		public virtual string SourceUri
		{
			[NullableContext(2)]
			get
			{
				return this._sourceUri;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060028F6 RID: 10486 RVA: 0x001401D2 File Offset: 0x0013EDD2
		public virtual int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060028F7 RID: 10487 RVA: 0x001401DA File Offset: 0x0013EDDA
		public virtual int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060028F8 RID: 10488 RVA: 0x001401E2 File Offset: 0x0013EDE2
		public override string Message
		{
			get
			{
				return this._message ?? base.Message;
			}
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x001401F4 File Offset: 0x0013EDF4
		private static string CreateMessage(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
		{
			string result;
			try
			{
				string text = XsltException.FormatMessage(res, args);
				if (res != SR.Xslt_CompileError && lineNumber != 0)
				{
					text = text + " " + XsltException.FormatMessage(SR.Xml_ErrorFilePosition, new string[]
					{
						sourceUri,
						lineNumber.ToString(CultureInfo.InvariantCulture),
						linePosition.ToString(CultureInfo.InvariantCulture)
					});
				}
				result = text;
			}
			catch (MissingManifestResourceException)
			{
				result = "UNKNOWN(" + res + ")";
			}
			return result;
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x00140280 File Offset: 0x0013EE80
		[return: NotNullIfNotNull("key")]
		private static string FormatMessage(string key, params string[] args)
		{
			string text = key;
			if (text != null && args != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, text, args);
			}
			return text;
		}

		// Token: 0x04001683 RID: 5763
		private readonly string _res;

		// Token: 0x04001684 RID: 5764
		private readonly string[] _args;

		// Token: 0x04001685 RID: 5765
		private readonly string _sourceUri;

		// Token: 0x04001686 RID: 5766
		private readonly int _lineNumber;

		// Token: 0x04001687 RID: 5767
		private readonly int _linePosition;

		// Token: 0x04001688 RID: 5768
		private readonly string _message;
	}
}
