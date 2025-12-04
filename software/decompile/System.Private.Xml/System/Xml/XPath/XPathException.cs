using System;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Xml.XPath
{
	// Token: 0x02000575 RID: 1397
	[Nullable(0)]
	[NullableContext(1)]
	[TypeForwardedFrom("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class XPathException : SystemException
	{
		// Token: 0x0600399F RID: 14751 RVA: 0x0018F214 File Offset: 0x0018DE14
		protected XPathException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._res = (string)info.GetValue("res", typeof(string));
			this._args = (string[])info.GetValue("args", typeof(string[]));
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
				this._message = XPathException.CreateMessage(this._res, this._args);
				return;
			}
			this._message = null;
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x0018F2C5 File Offset: 0x0018DEC5
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this._res);
			info.AddValue("args", this._args);
			info.AddValue("version", "2.0");
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x0018F301 File Offset: 0x0018DF01
		public XPathException() : this(string.Empty, null)
		{
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0018F30F File Offset: 0x0018DF0F
		[NullableContext(2)]
		public XPathException(string message) : this(message, null)
		{
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0018F319 File Offset: 0x0018DF19
		[NullableContext(2)]
		public XPathException(string message, Exception innerException) : this(SR.Xml_UserException, new string[]
		{
			message
		}, innerException)
		{
		}

		// Token: 0x060039A4 RID: 14756 RVA: 0x0018F331 File Offset: 0x0018DF31
		internal static XPathException Create(string res)
		{
			return new XPathException(res, null);
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x0018F33A File Offset: 0x0018DF3A
		internal static XPathException Create(string res, string arg)
		{
			return new XPathException(res, new string[]
			{
				arg
			});
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0018F34C File Offset: 0x0018DF4C
		internal static XPathException Create(string res, string arg, string arg2)
		{
			return new XPathException(res, new string[]
			{
				arg,
				arg2
			});
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x0018F362 File Offset: 0x0018DF62
		internal static XPathException Create(string res, string arg, Exception innerException)
		{
			return new XPathException(res, new string[]
			{
				arg
			}, innerException);
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x0018F375 File Offset: 0x0018DF75
		private XPathException(string res, string[] args) : this(res, args, null)
		{
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x0018F380 File Offset: 0x0018DF80
		private XPathException(string res, string[] args, Exception inner) : base(XPathException.CreateMessage(res, args), inner)
		{
			base.HResult = -2146231997;
			this._res = res;
			this._args = args;
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x0018F3AC File Offset: 0x0018DFAC
		private static string CreateMessage(string res, string[] args)
		{
			string result;
			try
			{
				string text = (args == null) ? res : string.Format(res, args);
				if (text == null)
				{
					text = "UNKNOWN(" + res + ")";
				}
				result = text;
			}
			catch (MissingManifestResourceException)
			{
				result = "UNKNOWN(" + res + ")";
			}
			return result;
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x060039AB RID: 14763 RVA: 0x0018F408 File Offset: 0x0018E008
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

		// Token: 0x04002041 RID: 8257
		private readonly string _res;

		// Token: 0x04002042 RID: 8258
		private readonly string[] _args;

		// Token: 0x04002043 RID: 8259
		private readonly string _message;
	}
}
