using System;
using System.Resources;
using System.Runtime.Serialization;
using System.Text;

namespace System.Xml.Xsl
{
	// Token: 0x020003FE RID: 1022
	internal class XslTransformException : XsltException
	{
		// Token: 0x06002A4A RID: 10826 RVA: 0x0014709D File Offset: 0x00145C9D
		public XslTransformException(Exception inner, string res, params string[] args) : base(XslTransformException.CreateMessage(res, args), inner)
		{
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x001402A5 File Offset: 0x0013EEA5
		public XslTransformException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x001470AD File Offset: 0x00145CAD
		public XslTransformException(string message) : base(XslTransformException.CreateMessage(message, null), null)
		{
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x001470BD File Offset: 0x00145CBD
		internal XslTransformException(string res, params string[] args) : this(null, res, args)
		{
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x001470C8 File Offset: 0x00145CC8
		internal static string CreateMessage(string res, params string[] args)
		{
			string text = null;
			try
			{
				if (args == null)
				{
					text = res;
				}
				else
				{
					text = string.Format(res, args);
				}
			}
			catch (MissingManifestResourceException)
			{
			}
			if (text != null)
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(res);
			if (args != null && args.Length != 0)
			{
				stringBuilder.Append('(');
				stringBuilder.Append(args[0]);
				for (int i = 1; i < args.Length; i++)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(args[i]);
				}
				stringBuilder.Append(')');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x00147158 File Offset: 0x00145D58
		internal virtual string FormatDetailedMessage()
		{
			return this.Message;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x00147160 File Offset: 0x00145D60
		public override string ToString()
		{
			string text = base.GetType().FullName;
			string text2 = this.FormatDetailedMessage();
			if (text2 != null && text2.Length > 0)
			{
				text = text + ": " + text2;
			}
			if (base.InnerException != null)
			{
				text = string.Concat(new string[]
				{
					text,
					" ---> ",
					base.InnerException.ToString(),
					Environment.NewLine,
					"   ",
					XslTransformException.CreateMessage(SR.Xml_EndOfInnerExceptionStack, Array.Empty<string>())
				});
			}
			if (this.StackTrace != null)
			{
				text = text + Environment.NewLine + this.StackTrace;
			}
			return text;
		}
	}
}
