using System;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml
{
	// Token: 0x02000100 RID: 256
	[NullableContext(1)]
	[Nullable(0)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XmlException : SystemException
	{
		// Token: 0x06000C3C RID: 3132 RVA: 0x0009E40C File Offset: 0x0009D00C
		protected XmlException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._res = (string)info.GetValue("res", typeof(string));
			this._args = (string[])info.GetValue("args", typeof(string[]));
			this._lineNumber = (int)info.GetValue("lineNumber", typeof(int));
			this._linePosition = (int)info.GetValue("linePosition", typeof(int));
			this._sourceUri = string.Empty;
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				string name = serializationEntry.Name;
				if (!(name == "sourceUri"))
				{
					if (name == "version")
					{
						text = (string)serializationEntry.Value;
					}
				}
				else
				{
					this._sourceUri = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this._message = XmlException.CreateMessage(this._res, this._args, this._lineNumber, this._linePosition);
				return;
			}
			this._message = null;
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0009E53C File Offset: 0x0009D13C
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this._res);
			info.AddValue("args", this._args);
			info.AddValue("lineNumber", this._lineNumber);
			info.AddValue("linePosition", this._linePosition);
			info.AddValue("sourceUri", this._sourceUri);
			info.AddValue("version", "2.0");
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0009E5B6 File Offset: 0x0009D1B6
		public XmlException() : this(null)
		{
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0009E5BF File Offset: 0x0009D1BF
		[NullableContext(2)]
		public XmlException(string message) : this(message, null, 0, 0)
		{
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0009E5CB File Offset: 0x0009D1CB
		[NullableContext(2)]
		public XmlException(string message, Exception innerException) : this(message, innerException, 0, 0)
		{
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0009E5D7 File Offset: 0x0009D1D7
		[NullableContext(2)]
		public XmlException(string message, Exception innerException, int lineNumber, int linePosition) : this(message, innerException, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0009E5E8 File Offset: 0x0009D1E8
		internal XmlException(string message, Exception innerException, int lineNumber, int linePosition, string sourceUri) : base(XmlException.FormatUserMessage(message, lineNumber, linePosition), innerException)
		{
			base.HResult = -2146232000;
			this._res = ((message == null) ? SR.Xml_DefaultException : SR.Xml_UserException);
			this._args = new string[]
			{
				message
			};
			this._sourceUri = sourceUri;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0009E64C File Offset: 0x0009D24C
		internal XmlException(string res, string[] args) : this(res, args, null, 0, 0, null)
		{
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0009E65A File Offset: 0x0009D25A
		internal XmlException(string res, string arg) : this(res, new string[]
		{
			arg
		}, null, 0, 0, null)
		{
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0009E671 File Offset: 0x0009D271
		internal XmlException(string res, string arg, string sourceUri) : this(res, new string[]
		{
			arg
		}, null, 0, 0, sourceUri)
		{
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0009E688 File Offset: 0x0009D288
		internal XmlException(string res, string arg, IXmlLineInfo lineInfo) : this(res, new string[]
		{
			arg
		}, lineInfo, null)
		{
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0009E69D File Offset: 0x0009D29D
		internal XmlException(string res, string arg, Exception innerException, IXmlLineInfo lineInfo) : this(res, new string[]
		{
			arg
		}, innerException, (lineInfo == null) ? 0 : lineInfo.LineNumber, (lineInfo == null) ? 0 : lineInfo.LinePosition, null)
		{
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0009E6CE File Offset: 0x0009D2CE
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo) : this(res, args, lineInfo, null)
		{
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0009E6DA File Offset: 0x0009D2DA
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo, string sourceUri) : this(res, args, null, (lineInfo == null) ? 0 : lineInfo.LineNumber, (lineInfo == null) ? 0 : lineInfo.LinePosition, sourceUri)
		{
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0009E6FF File Offset: 0x0009D2FF
		internal XmlException(string res, string arg, int lineNumber, int linePosition) : this(res, new string[]
		{
			arg
		}, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0009E717 File Offset: 0x0009D317
		internal XmlException(string res, string arg, int lineNumber, int linePosition, string sourceUri) : this(res, new string[]
		{
			arg
		}, null, lineNumber, linePosition, sourceUri)
		{
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0009E730 File Offset: 0x0009D330
		internal XmlException(string res, string[] args, int lineNumber, int linePosition) : this(res, args, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0009E73F File Offset: 0x0009D33F
		internal XmlException(string res, string[] args, int lineNumber, int linePosition, string sourceUri) : this(res, args, null, lineNumber, linePosition, sourceUri)
		{
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0009E74F File Offset: 0x0009D34F
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition) : this(res, args, innerException, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0009E760 File Offset: 0x0009D360
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition, string sourceUri) : base(XmlException.CreateMessage(res, args, lineNumber, linePosition), innerException)
		{
			base.HResult = -2146232000;
			this._res = res;
			this._args = args;
			this._sourceUri = sourceUri;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0009E7B0 File Offset: 0x0009D3B0
		private static string FormatUserMessage(string message, int lineNumber, int linePosition)
		{
			if (message == null)
			{
				return XmlException.CreateMessage(SR.Xml_DefaultException, null, lineNumber, linePosition);
			}
			if (lineNumber == 0 && linePosition == 0)
			{
				return message;
			}
			return XmlException.CreateMessage(SR.Xml_UserException, new string[]
			{
				message
			}, lineNumber, linePosition);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0009E7E4 File Offset: 0x0009D3E4
		private static string CreateMessage(string res, string[] args, int lineNumber, int linePosition)
		{
			string result;
			try
			{
				string text = (args == null) ? res : string.Format(res, args);
				if (lineNumber != 0)
				{
					string text2 = lineNumber.ToString(CultureInfo.InvariantCulture);
					string text3 = linePosition.ToString(CultureInfo.InvariantCulture);
					string xml_MessageWithErrorPosition = SR.Xml_MessageWithErrorPosition;
					object[] args2 = new string[]
					{
						text,
						text2,
						text3
					};
					text = SR.Format(xml_MessageWithErrorPosition, args2);
				}
				result = text;
			}
			catch (MissingManifestResourceException)
			{
				result = "UNKNOWN(" + res + ")";
			}
			return result;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0009E86C File Offset: 0x0009D46C
		internal static string[] BuildCharExceptionArgs(string data, int invCharIndex)
		{
			return XmlException.BuildCharExceptionArgs(data[invCharIndex], (invCharIndex + 1 < data.Length) ? data[invCharIndex + 1] : '\0');
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0009E891 File Offset: 0x0009D491
		internal static string[] BuildCharExceptionArgs(char[] data, int length, int invCharIndex)
		{
			return XmlException.BuildCharExceptionArgs(data[invCharIndex], (invCharIndex + 1 < length) ? data[invCharIndex + 1] : '\0');
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0009E8AC File Offset: 0x0009D4AC
		internal unsafe static string[] BuildCharExceptionArgs(char invChar, char nextChar)
		{
			string[] array = new string[2];
			if (XmlCharType.IsHighSurrogate((int)invChar) && nextChar != '\0')
			{
				int num = XmlCharType.CombineSurrogateChar((int)nextChar, (int)invChar);
				IntPtr intPtr = stackalloc byte[(UIntPtr)4];
				*intPtr = (short)invChar;
				*(intPtr + 2) = (short)nextChar;
				Span<char> span = new Span<char>(intPtr, 2);
				ReadOnlySpan<char> value = span;
				array[0] = new string(value);
				array[1] = string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", num);
			}
			else
			{
				if (invChar == '\0')
				{
					array[0] = ".";
				}
				else
				{
					array[0] = invChar.ToString();
				}
				array[1] = string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", (int)invChar);
			}
			return array;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0009E940 File Offset: 0x0009D540
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0009E948 File Offset: 0x0009D548
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0009E950 File Offset: 0x0009D550
		[Nullable(2)]
		public string SourceUri
		{
			[NullableContext(2)]
			get
			{
				return this._sourceUri;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0009E958 File Offset: 0x0009D558
		public override string Message
		{
			get
			{
				if (this._message != null)
				{
					return this._message;
				}
				return base.Message;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0009E96F File Offset: 0x0009D56F
		internal string ResString
		{
			get
			{
				return this._res;
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0009E977 File Offset: 0x0009D577
		internal static bool IsCatchableException(Exception e)
		{
			return !(e is OutOfMemoryException) && !(e is NullReferenceException);
		}

		// Token: 0x040004DD RID: 1245
		private readonly string _res;

		// Token: 0x040004DE RID: 1246
		private readonly string[] _args;

		// Token: 0x040004DF RID: 1247
		private readonly int _lineNumber;

		// Token: 0x040004E0 RID: 1248
		private readonly int _linePosition;

		// Token: 0x040004E1 RID: 1249
		private readonly string _sourceUri;

		// Token: 0x040004E2 RID: 1250
		private readonly string _message;
	}
}
