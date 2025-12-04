using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml.Xsl.Xslt;

namespace System.Xml.Xsl
{
	// Token: 0x020003FF RID: 1023
	[Serializable]
	internal class XslLoadException : XslTransformException
	{
		// Token: 0x06002A51 RID: 10833 RVA: 0x001470BD File Offset: 0x00145CBD
		internal XslLoadException(string res, params string[] args) : base(null, res, args)
		{
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x00147204 File Offset: 0x00145E04
		internal XslLoadException(Exception inner, ISourceLineInfo lineInfo) : base(inner, SR.Xslt_CompileError2, null)
		{
			this.SetSourceLineInfo(lineInfo);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x0014721C File Offset: 0x00145E1C
		internal XslLoadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			bool flag = (bool)info.GetValue("hasLineInfo", typeof(bool));
			if (flag)
			{
				string uriString = (string)info.GetValue("Uri", typeof(string));
				int startLine = (int)info.GetValue("StartLine", typeof(int));
				int startPos = (int)info.GetValue("StartPos", typeof(int));
				int endLine = (int)info.GetValue("EndLine", typeof(int));
				int endPos = (int)info.GetValue("EndPos", typeof(int));
				this._lineInfo = new SourceLineInfo(uriString, startLine, startPos, endLine, endPos);
			}
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x001472F0 File Offset: 0x00145EF0
		internal XslLoadException(CompilerError error) : base(SR.Xml_UserException, new string[]
		{
			error.ErrorText
		})
		{
			int line = error.Line;
			int num = error.Column;
			if (line == 0)
			{
				num = 0;
			}
			else if (num == 0)
			{
				num = 1;
			}
			this.SetSourceLineInfo(new SourceLineInfo(error.FileName, line, num, line, num));
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x00147346 File Offset: 0x00145F46
		internal void SetSourceLineInfo(ISourceLineInfo lineInfo)
		{
			this._lineInfo = lineInfo;
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x00147350 File Offset: 0x00145F50
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("hasLineInfo", this._lineInfo != null);
			if (this._lineInfo != null)
			{
				info.AddValue("Uri", this._lineInfo.Uri, typeof(string));
				info.AddValue("StartLine", this._lineInfo.Start.Line, typeof(int));
				info.AddValue("StartPos", this._lineInfo.Start.Pos, typeof(int));
				info.AddValue("EndLine", this._lineInfo.End.Line, typeof(int));
				info.AddValue("EndPos", this._lineInfo.End.Pos, typeof(int));
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x00147458 File Offset: 0x00146058
		public override string SourceUri
		{
			get
			{
				if (this._lineInfo == null)
				{
					return null;
				}
				return this._lineInfo.Uri;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002A58 RID: 10840 RVA: 0x00147470 File Offset: 0x00146070
		public override int LineNumber
		{
			get
			{
				if (this._lineInfo == null)
				{
					return 0;
				}
				return this._lineInfo.Start.Line;
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002A59 RID: 10841 RVA: 0x0014749C File Offset: 0x0014609C
		public override int LinePosition
		{
			get
			{
				if (this._lineInfo == null)
				{
					return 0;
				}
				return this._lineInfo.Start.Pos;
			}
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x001474C8 File Offset: 0x001460C8
		private static string AppendLineInfoMessage(string message, ISourceLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				string fileName = SourceLineInfo.GetFileName(lineInfo.Uri);
				string text = XslTransformException.CreateMessage(SR.Xml_ErrorFilePosition, new string[]
				{
					fileName,
					lineInfo.Start.Line.ToString(CultureInfo.InvariantCulture),
					lineInfo.Start.Pos.ToString(CultureInfo.InvariantCulture)
				});
				if (text != null && text.Length > 0)
				{
					if (message.Length > 0 && !XmlCharType.Instance.IsWhiteSpace(message[message.Length - 1]))
					{
						message += " ";
					}
					message += text;
				}
			}
			return message;
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x00147582 File Offset: 0x00146182
		internal static string CreateMessage(ISourceLineInfo lineInfo, string res, params string[] args)
		{
			return XslLoadException.AppendLineInfoMessage(XslTransformException.CreateMessage(res, args), lineInfo);
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x00147591 File Offset: 0x00146191
		internal override string FormatDetailedMessage()
		{
			return XslLoadException.AppendLineInfoMessage(this.Message, this._lineInfo);
		}

		// Token: 0x0400172E RID: 5934
		private ISourceLineInfo _lineInfo;
	}
}
