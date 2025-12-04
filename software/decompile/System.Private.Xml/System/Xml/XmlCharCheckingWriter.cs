using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000149 RID: 329
	internal class XmlCharCheckingWriter : XmlWrappingWriter
	{
		// Token: 0x06000ED6 RID: 3798 RVA: 0x000A6351 File Offset: 0x000A4F51
		internal XmlCharCheckingWriter(XmlWriter baseWriter, bool checkValues, bool checkNames, bool replaceNewLines, string newLineChars) : base(baseWriter)
		{
			this._checkValues = checkValues;
			this._checkNames = checkNames;
			this._replaceNewLines = replaceNewLines;
			this._newLineChars = newLineChars;
			if (checkValues)
			{
				this._xmlCharType = XmlCharType.Instance;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x000A6388 File Offset: 0x000A4F88
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings xmlWriterSettings = this.writer.Settings;
				xmlWriterSettings = ((xmlWriterSettings != null) ? xmlWriterSettings.Clone() : new XmlWriterSettings());
				if (this._checkValues)
				{
					xmlWriterSettings.CheckCharacters = true;
				}
				if (this._replaceNewLines)
				{
					xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
					xmlWriterSettings.NewLineChars = this._newLineChars;
				}
				xmlWriterSettings.ReadOnly = true;
				return xmlWriterSettings;
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000A63E4 File Offset: 0x000A4FE4
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this._checkNames)
			{
				this.ValidateQName(name);
			}
			if (this._checkValues)
			{
				int invCharPos;
				if (pubid != null && (invCharPos = this._xmlCharType.IsPublicId(pubid)) >= 0)
				{
					throw XmlConvert.CreateInvalidCharException(pubid, invCharPos);
				}
				if (sysid != null)
				{
					this.CheckCharacters(sysid);
				}
				if (subset != null)
				{
					this.CheckCharacters(subset);
				}
			}
			if (this._replaceNewLines)
			{
				sysid = this.ReplaceNewLines(sysid);
				pubid = this.ReplaceNewLines(pubid);
				subset = this.ReplaceNewLines(subset);
			}
			this.writer.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x000A6470 File Offset: 0x000A5070
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this._checkNames)
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.ValidateNCName(localName);
				if (prefix != null && prefix.Length > 0)
				{
					this.ValidateNCName(prefix);
				}
			}
			this.writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000A64C4 File Offset: 0x000A50C4
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this._checkNames)
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.ValidateNCName(localName);
				if (prefix != null && prefix.Length > 0)
				{
					this.ValidateNCName(prefix);
				}
			}
			this.writer.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x000A6518 File Offset: 0x000A5118
		public override void WriteCData(string text)
		{
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
				}
				if (this._replaceNewLines)
				{
					text = this.ReplaceNewLines(text);
				}
				int num;
				while ((num = text.IndexOf("]]>", StringComparison.Ordinal)) >= 0)
				{
					this.writer.WriteCData(text.Substring(0, num + 2));
					text = text.Substring(num + 2);
				}
			}
			this.writer.WriteCData(text);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000A6587 File Offset: 0x000A5187
		public override void WriteComment(string text)
		{
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
					text = this.InterleaveInvalidChars(text, '-', '-');
				}
				if (this._replaceNewLines)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			this.writer.WriteComment(text);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x000A65C8 File Offset: 0x000A51C8
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this._checkNames)
			{
				this.ValidateNCName(name);
			}
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
					text = this.InterleaveInvalidChars(text, '?', '>');
				}
				if (this._replaceNewLines)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			this.writer.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x000A6621 File Offset: 0x000A5221
		public override void WriteEntityRef(string name)
		{
			if (this._checkNames)
			{
				this.ValidateQName(name);
			}
			this.writer.WriteEntityRef(name);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000A6640 File Offset: 0x000A5240
		public override void WriteWhitespace(string ws)
		{
			if (ws == null)
			{
				ws = string.Empty;
			}
			int invCharIndex;
			if (this._checkNames && (invCharIndex = this._xmlCharType.IsOnlyWhitespaceWithPos(ws)) != -1)
			{
				string xml_InvalidWhitespaceCharacter = SR.Xml_InvalidWhitespaceCharacter;
				object[] args = XmlException.BuildCharExceptionArgs(ws, invCharIndex);
				throw new ArgumentException(SR.Format(xml_InvalidWhitespaceCharacter, args));
			}
			if (this._replaceNewLines)
			{
				ws = this.ReplaceNewLines(ws);
			}
			this.writer.WriteWhitespace(ws);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000A66A6 File Offset: 0x000A52A6
		public override void WriteString(string text)
		{
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
				}
				if (this._replaceNewLines && this.WriteState != WriteState.Attribute)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			this.writer.WriteString(text);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000A66E0 File Offset: 0x000A52E0
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.writer.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000A66F0 File Offset: 0x000A52F0
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._checkValues)
			{
				this.CheckCharacters(buffer, index, count);
			}
			if (this._replaceNewLines && this.WriteState != WriteState.Attribute)
			{
				string text = this.ReplaceNewLines(buffer, index, count);
				if (text != null)
				{
					this.WriteString(text);
					return;
				}
			}
			this.writer.WriteChars(buffer, index, count);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000A6781 File Offset: 0x000A5381
		public override void WriteNmToken(string name)
		{
			if (this._checkNames)
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				XmlConvert.VerifyNMTOKEN(name);
			}
			this.writer.WriteNmToken(name);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000A67B4 File Offset: 0x000A53B4
		public override void WriteName(string name)
		{
			if (this._checkNames)
			{
				XmlConvert.VerifyQName(name, ExceptionType.XmlException);
			}
			this.writer.WriteName(name);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000A67D2 File Offset: 0x000A53D2
		public override void WriteQualifiedName(string localName, string ns)
		{
			if (this._checkNames)
			{
				this.ValidateNCName(localName);
			}
			this.writer.WriteQualifiedName(localName, ns);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000A67F0 File Offset: 0x000A53F0
		private void CheckCharacters(string str)
		{
			XmlConvert.VerifyCharData(str, ExceptionType.ArgumentException);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000A67F9 File Offset: 0x000A53F9
		private void CheckCharacters(char[] data, int offset, int len)
		{
			XmlConvert.VerifyCharData(data, offset, len, ExceptionType.ArgumentException);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000A6804 File Offset: 0x000A5404
		private void ValidateNCName(string ncname)
		{
			if (ncname.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			int num = ValidateNames.ParseNCName(ncname, 0);
			if (num != ncname.Length)
			{
				string resourceFormat = (num == 0) ? SR.Xml_BadStartNameChar : SR.Xml_BadNameChar;
				object[] args = XmlException.BuildCharExceptionArgs(ncname, num);
				throw new ArgumentException(SR.Format(resourceFormat, args));
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x000A6858 File Offset: 0x000A5458
		private void ValidateQName(string name)
		{
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Xml_EmptyName);
			}
			int num2;
			int num = ValidateNames.ParseQName(name, 0, out num2);
			if (num != name.Length)
			{
				string text = (num == 0 || (num2 > -1 && num == num2 + 1)) ? SR.Xml_BadStartNameChar : SR.Xml_BadNameChar;
				string format = text;
				object[] args = XmlException.BuildCharExceptionArgs(name, num);
				throw new ArgumentException(string.Format(format, args));
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x000A68BC File Offset: 0x000A54BC
		[return: NotNullIfNotNull("str")]
		private string ReplaceNewLines(string str)
		{
			if (str == null)
			{
				return null;
			}
			StringBuilder stringBuilder = null;
			int num = 0;
			int i;
			for (i = 0; i < str.Length; i++)
			{
				char c;
				if ((c = str[i]) < ' ')
				{
					if (c == '\n')
					{
						if (this._newLineChars == "\n")
						{
							goto IL_F7;
						}
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(str.Length + 5);
						}
						stringBuilder.Append(str, num, i - num);
					}
					else
					{
						if (c != '\r')
						{
							goto IL_F7;
						}
						if (i + 1 < str.Length && str[i + 1] == '\n')
						{
							if (this._newLineChars == "\r\n")
							{
								i++;
								goto IL_F7;
							}
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder(str.Length + 5);
							}
							stringBuilder.Append(str, num, i - num);
							i++;
						}
						else
						{
							if (this._newLineChars == "\r")
							{
								goto IL_F7;
							}
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder(str.Length + 5);
							}
							stringBuilder.Append(str, num, i - num);
						}
					}
					stringBuilder.Append(this._newLineChars);
					num = i + 1;
				}
				IL_F7:;
			}
			if (stringBuilder == null)
			{
				return str;
			}
			stringBuilder.Append(str, num, i - num);
			return stringBuilder.ToString();
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x000A69E8 File Offset: 0x000A55E8
		private string ReplaceNewLines(char[] data, int offset, int len)
		{
			if (data == null)
			{
				return null;
			}
			StringBuilder stringBuilder = null;
			int num = offset;
			int num2 = offset + len;
			int i;
			for (i = offset; i < num2; i++)
			{
				char c;
				if ((c = data[i]) < ' ')
				{
					if (c == '\n')
					{
						if (this._newLineChars == "\n")
						{
							goto IL_DF;
						}
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(len + 5);
						}
						stringBuilder.Append(data, num, i - num);
					}
					else
					{
						if (c != '\r')
						{
							goto IL_DF;
						}
						if (i + 1 < num2 && data[i + 1] == '\n')
						{
							if (this._newLineChars == "\r\n")
							{
								i++;
								goto IL_DF;
							}
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder(len + 5);
							}
							stringBuilder.Append(data, num, i - num);
							i++;
						}
						else
						{
							if (this._newLineChars == "\r")
							{
								goto IL_DF;
							}
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder(len + 5);
							}
							stringBuilder.Append(data, num, i - num);
						}
					}
					stringBuilder.Append(this._newLineChars);
					num = i + 1;
				}
				IL_DF:;
			}
			if (stringBuilder == null)
			{
				return null;
			}
			stringBuilder.Append(data, num, i - num);
			return stringBuilder.ToString();
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000A6AF8 File Offset: 0x000A56F8
		private string InterleaveInvalidChars(string text, char invChar1, char invChar2)
		{
			StringBuilder stringBuilder = null;
			int num = 0;
			int i;
			for (i = 0; i < text.Length; i++)
			{
				if (text[i] == invChar2 && i > 0 && text[i - 1] == invChar1)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(text.Length + 5);
					}
					stringBuilder.Append(text, num, i - num);
					stringBuilder.Append(' ');
					num = i;
				}
			}
			if (stringBuilder != null)
			{
				stringBuilder.Append(text, num, i - num);
				if (i > 0 && text[i - 1] == invChar1)
				{
					stringBuilder.Append(' ');
				}
				return stringBuilder.ToString();
			}
			if (i != 0 && text[i - 1] == invChar1)
			{
				return text + " ";
			}
			return text;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x000A6BA8 File Offset: 0x000A57A8
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			if (this._checkNames)
			{
				this.ValidateQName(name);
			}
			if (this._checkValues)
			{
				int invCharPos;
				if (pubid != null && (invCharPos = this._xmlCharType.IsPublicId(pubid)) >= 0)
				{
					throw XmlConvert.CreateInvalidCharException(pubid, invCharPos);
				}
				if (sysid != null)
				{
					this.CheckCharacters(sysid);
				}
				if (subset != null)
				{
					this.CheckCharacters(subset);
				}
			}
			if (this._replaceNewLines)
			{
				sysid = this.ReplaceNewLines(sysid);
				pubid = this.ReplaceNewLines(pubid);
				subset = this.ReplaceNewLines(subset);
			}
			return this.writer.WriteDocTypeAsync(name, pubid, sysid, subset);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000A6C34 File Offset: 0x000A5834
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			if (this._checkNames)
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.ValidateNCName(localName);
				if (prefix != null && prefix.Length > 0)
				{
					this.ValidateNCName(prefix);
				}
			}
			return this.writer.WriteStartElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x000A6C88 File Offset: 0x000A5888
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			if (this._checkNames)
			{
				if (localName == null || localName.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyLocalName);
				}
				this.ValidateNCName(localName);
				if (prefix != null && prefix.Length > 0)
				{
					this.ValidateNCName(prefix);
				}
			}
			return this.writer.WriteStartAttributeAsync(prefix, localName, ns);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000A6CDC File Offset: 0x000A58DC
		public override Task WriteCDataAsync(string text)
		{
			XmlCharCheckingWriter.<WriteCDataAsync>d__32 <WriteCDataAsync>d__;
			<WriteCDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteCDataAsync>d__.<>4__this = this;
			<WriteCDataAsync>d__.text = text;
			<WriteCDataAsync>d__.<>1__state = -1;
			<WriteCDataAsync>d__.<>t__builder.Start<XmlCharCheckingWriter.<WriteCDataAsync>d__32>(ref <WriteCDataAsync>d__);
			return <WriteCDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x000A6D27 File Offset: 0x000A5927
		public override Task WriteCommentAsync(string text)
		{
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
					text = this.InterleaveInvalidChars(text, '-', '-');
				}
				if (this._replaceNewLines)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			return this.writer.WriteCommentAsync(text);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x000A6D68 File Offset: 0x000A5968
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			if (this._checkNames)
			{
				this.ValidateNCName(name);
			}
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
					text = this.InterleaveInvalidChars(text, '?', '>');
				}
				if (this._replaceNewLines)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			return this.writer.WriteProcessingInstructionAsync(name, text);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000A6DC1 File Offset: 0x000A59C1
		public override Task WriteEntityRefAsync(string name)
		{
			if (this._checkNames)
			{
				this.ValidateQName(name);
			}
			return this.writer.WriteEntityRefAsync(name);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000A6DE0 File Offset: 0x000A59E0
		public override Task WriteWhitespaceAsync(string ws)
		{
			if (ws == null)
			{
				ws = string.Empty;
			}
			int invCharIndex;
			if (this._checkNames && (invCharIndex = this._xmlCharType.IsOnlyWhitespaceWithPos(ws)) != -1)
			{
				string xml_InvalidWhitespaceCharacter = SR.Xml_InvalidWhitespaceCharacter;
				object[] args = XmlException.BuildCharExceptionArgs(ws, invCharIndex);
				throw new ArgumentException(SR.Format(xml_InvalidWhitespaceCharacter, args));
			}
			if (this._replaceNewLines)
			{
				ws = this.ReplaceNewLines(ws);
			}
			return this.writer.WriteWhitespaceAsync(ws);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000A6E46 File Offset: 0x000A5A46
		public override Task WriteStringAsync(string text)
		{
			if (text != null)
			{
				if (this._checkValues)
				{
					this.CheckCharacters(text);
				}
				if (this._replaceNewLines && this.WriteState != WriteState.Attribute)
				{
					text = this.ReplaceNewLines(text);
				}
			}
			return this.writer.WriteStringAsync(text);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000A6E80 File Offset: 0x000A5A80
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.writer.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000A6E90 File Offset: 0x000A5A90
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._checkValues)
			{
				this.CheckCharacters(buffer, index, count);
			}
			if (this._replaceNewLines && this.WriteState != WriteState.Attribute)
			{
				string text = this.ReplaceNewLines(buffer, index, count);
				if (text != null)
				{
					return this.WriteStringAsync(text);
				}
			}
			return this.writer.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000A6F21 File Offset: 0x000A5B21
		public override Task WriteNmTokenAsync(string name)
		{
			if (this._checkNames)
			{
				if (name == null || name.Length == 0)
				{
					throw new ArgumentException(SR.Xml_EmptyName);
				}
				XmlConvert.VerifyNMTOKEN(name);
			}
			return this.writer.WriteNmTokenAsync(name);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000A6F54 File Offset: 0x000A5B54
		public override Task WriteNameAsync(string name)
		{
			if (this._checkNames)
			{
				XmlConvert.VerifyQName(name, ExceptionType.XmlException);
			}
			return this.writer.WriteNameAsync(name);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000A6F72 File Offset: 0x000A5B72
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			if (this._checkNames)
			{
				this.ValidateNCName(localName);
			}
			return this.writer.WriteQualifiedNameAsync(localName, ns);
		}

		// Token: 0x0400060F RID: 1551
		private readonly bool _checkValues;

		// Token: 0x04000610 RID: 1552
		private readonly bool _checkNames;

		// Token: 0x04000611 RID: 1553
		private readonly bool _replaceNewLines;

		// Token: 0x04000612 RID: 1554
		private readonly string _newLineChars;

		// Token: 0x04000613 RID: 1555
		private XmlCharType _xmlCharType;
	}
}
