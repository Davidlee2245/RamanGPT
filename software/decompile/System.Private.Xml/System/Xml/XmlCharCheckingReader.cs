using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000140 RID: 320
	internal class XmlCharCheckingReader : XmlWrappingReader
	{
		// Token: 0x06000EA4 RID: 3748 RVA: 0x000A423C File Offset: 0x000A2E3C
		internal XmlCharCheckingReader(XmlReader reader, bool checkCharacters, bool ignoreWhitespace, bool ignoreComments, bool ignorePis, DtdProcessing dtdProcessing) : base(reader)
		{
			this._state = XmlCharCheckingReader.State.Initial;
			this._checkCharacters = checkCharacters;
			this._ignoreWhitespace = ignoreWhitespace;
			this._ignoreComments = ignoreComments;
			this._ignorePis = ignorePis;
			this._dtdProcessing = dtdProcessing;
			this._lastNodeType = XmlNodeType.None;
			if (checkCharacters)
			{
				this._xmlCharType = XmlCharType.Instance;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x000A4294 File Offset: 0x000A2E94
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = this.reader.Settings;
				if (xmlReaderSettings == null)
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				else
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				if (this._checkCharacters)
				{
					xmlReaderSettings.CheckCharacters = true;
				}
				if (this._ignoreWhitespace)
				{
					xmlReaderSettings.IgnoreWhitespace = true;
				}
				if (this._ignoreComments)
				{
					xmlReaderSettings.IgnoreComments = true;
				}
				if (this._ignorePis)
				{
					xmlReaderSettings.IgnoreProcessingInstructions = true;
				}
				if (this._dtdProcessing != (DtdProcessing)(-1))
				{
					xmlReaderSettings.DtdProcessing = this._dtdProcessing;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000A4318 File Offset: 0x000A2F18
		public override bool MoveToAttribute(string name)
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x000A4335 File Offset: 0x000A2F35
		public override bool MoveToAttribute(string name, string ns)
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000A4353 File Offset: 0x000A2F53
		public override void MoveToAttribute(int i)
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000A4370 File Offset: 0x000A2F70
		public override bool MoveToFirstAttribute()
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000A438C File Offset: 0x000A2F8C
		public override bool MoveToNextAttribute()
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000A43A8 File Offset: 0x000A2FA8
		public override bool MoveToElement()
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.MoveToElement();
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000A43C4 File Offset: 0x000A2FC4
		public override bool Read()
		{
			switch (this._state)
			{
			case XmlCharCheckingReader.State.Initial:
				this._state = XmlCharCheckingReader.State.Interactive;
				if (this.reader.ReadState != ReadState.Initial)
				{
					goto IL_55;
				}
				break;
			case XmlCharCheckingReader.State.InReadBinary:
				this.FinishReadBinary();
				this._state = XmlCharCheckingReader.State.Interactive;
				break;
			case XmlCharCheckingReader.State.Error:
				return false;
			case XmlCharCheckingReader.State.Interactive:
				break;
			default:
				return false;
			}
			if (!this.reader.Read())
			{
				return false;
			}
			IL_55:
			XmlNodeType nodeType = this.reader.NodeType;
			if (!this._checkCharacters)
			{
				switch (nodeType)
				{
				case XmlNodeType.ProcessingInstruction:
					if (this._ignorePis)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.Comment:
					if (this._ignoreComments)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.DocumentType:
					if (this._dtdProcessing == DtdProcessing.Prohibit)
					{
						this.Throw(SR.Xml_DtdIsProhibitedEx, string.Empty);
					}
					else if (this._dtdProcessing == DtdProcessing.Ignore)
					{
						return this.Read();
					}
					break;
				case XmlNodeType.Whitespace:
					if (this._ignoreWhitespace)
					{
						return this.Read();
					}
					break;
				}
				return true;
			}
			switch (nodeType)
			{
			case XmlNodeType.Element:
				if (this._checkCharacters)
				{
					this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
					if (this.reader.MoveToFirstAttribute())
					{
						do
						{
							this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
							this.CheckCharacters(this.reader.Value);
						}
						while (this.reader.MoveToNextAttribute());
						this.reader.MoveToElement();
					}
				}
				break;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				if (this._checkCharacters)
				{
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.EntityReference:
				if (this._checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
				}
				break;
			case XmlNodeType.ProcessingInstruction:
				if (this._ignorePis)
				{
					return this.Read();
				}
				if (this._checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.Comment:
				if (this._ignoreComments)
				{
					return this.Read();
				}
				if (this._checkCharacters)
				{
					this.CheckCharacters(this.reader.Value);
				}
				break;
			case XmlNodeType.DocumentType:
				if (this._dtdProcessing == DtdProcessing.Prohibit)
				{
					this.Throw(SR.Xml_DtdIsProhibitedEx, string.Empty);
				}
				else if (this._dtdProcessing == DtdProcessing.Ignore)
				{
					return this.Read();
				}
				if (this._checkCharacters)
				{
					this.ValidateQName(this.reader.Name);
					this.CheckCharacters(this.reader.Value);
					string attribute = this.reader.GetAttribute("SYSTEM");
					if (attribute != null)
					{
						this.CheckCharacters(attribute);
					}
					attribute = this.reader.GetAttribute("PUBLIC");
					int invCharIndex;
					if (attribute != null && (invCharIndex = this._xmlCharType.IsPublicId(attribute)) >= 0)
					{
						this.Throw(SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(attribute, invCharIndex));
					}
				}
				break;
			case XmlNodeType.Whitespace:
				if (this._ignoreWhitespace)
				{
					return this.Read();
				}
				if (this._checkCharacters)
				{
					this.CheckWhitespace(this.reader.Value);
				}
				break;
			case XmlNodeType.SignificantWhitespace:
				if (this._checkCharacters)
				{
					this.CheckWhitespace(this.reader.Value);
				}
				break;
			case XmlNodeType.EndElement:
				if (this._checkCharacters)
				{
					this.ValidateQName(this.reader.Prefix, this.reader.LocalName);
				}
				break;
			}
			this._lastNodeType = nodeType;
			return true;
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000A4758 File Offset: 0x000A3358
		public override ReadState ReadState
		{
			get
			{
				switch (this._state)
				{
				case XmlCharCheckingReader.State.Initial:
					if (this.reader.ReadState != ReadState.Closed)
					{
						return ReadState.Initial;
					}
					return ReadState.Closed;
				case XmlCharCheckingReader.State.Error:
					return ReadState.Error;
				}
				return this.reader.ReadState;
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000A47A3 File Offset: 0x000A33A3
		public override bool ReadAttributeValue()
		{
			if (this._state == XmlCharCheckingReader.State.InReadBinary)
			{
				this.FinishReadBinary();
			}
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x000A47C0 File Offset: 0x000A33C0
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this._checkCharacters)
				{
					this._readBinaryHelper = null;
					this._state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadContentAsBase64(buffer, index, count);
				}
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			else if (this._readBinaryHelper == null)
			{
				return base.ReadContentAsBase64(buffer, index, count);
			}
			this._state = XmlCharCheckingReader.State.Interactive;
			int result = this._readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this._state = XmlCharCheckingReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000A4850 File Offset: 0x000A3450
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this._checkCharacters)
				{
					this._readBinaryHelper = null;
					this._state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadContentAsBinHex(buffer, index, count);
				}
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			else if (this._readBinaryHelper == null)
			{
				return base.ReadContentAsBinHex(buffer, index, count);
			}
			this._state = XmlCharCheckingReader.State.Interactive;
			int result = this._readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this._state = XmlCharCheckingReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x000A48E0 File Offset: 0x000A34E0
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this._checkCharacters)
				{
					this._readBinaryHelper = null;
					this._state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadElementContentAsBase64(buffer, index, count);
				}
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			else if (this._readBinaryHelper == null)
			{
				return base.ReadElementContentAsBase64(buffer, index, count);
			}
			this._state = XmlCharCheckingReader.State.Interactive;
			int result = this._readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this._state = XmlCharCheckingReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000A49AC File Offset: 0x000A35AC
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (buffer.Length - index < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XmlCharCheckingReader.State.InReadBinary)
			{
				if (base.CanReadBinaryContent && !this._checkCharacters)
				{
					this._readBinaryHelper = null;
					this._state = XmlCharCheckingReader.State.InReadBinary;
					return base.ReadElementContentAsBinHex(buffer, index, count);
				}
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
			}
			else if (this._readBinaryHelper == null)
			{
				return base.ReadElementContentAsBinHex(buffer, index, count);
			}
			this._state = XmlCharCheckingReader.State.Interactive;
			int result = this._readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this._state = XmlCharCheckingReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000A4A78 File Offset: 0x000A3678
		private void Throw(string res, string arg)
		{
			this._state = XmlCharCheckingReader.State.Error;
			throw new XmlException(res, arg, null);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x000A4A89 File Offset: 0x000A3689
		private void Throw(string res, string[] args)
		{
			this._state = XmlCharCheckingReader.State.Error;
			throw new XmlException(res, args, null);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x000A4A9C File Offset: 0x000A369C
		private void CheckWhitespace(string value)
		{
			int invCharIndex;
			if ((invCharIndex = this._xmlCharType.IsOnlyWhitespaceWithPos(value)) != -1)
			{
				this.Throw(SR.Xml_InvalidWhitespaceCharacter, XmlException.BuildCharExceptionArgs(value, invCharIndex));
			}
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x000A4ACC File Offset: 0x000A36CC
		private void ValidateQName(string name)
		{
			string text;
			string text2;
			ValidateNames.ParseQNameThrow(name, out text, out text2);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x000A4AE4 File Offset: 0x000A36E4
		private void ValidateQName(string prefix, string localName)
		{
			try
			{
				if (prefix.Length > 0)
				{
					ValidateNames.ParseNCNameThrow(prefix);
				}
				ValidateNames.ParseNCNameThrow(localName);
			}
			catch
			{
				this._state = XmlCharCheckingReader.State.Error;
				throw;
			}
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x000A4B24 File Offset: 0x000A3724
		private void CheckCharacters(string value)
		{
			XmlConvert.VerifyCharData(value, ExceptionType.ArgumentException, ExceptionType.XmlException);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x000A4B2E File Offset: 0x000A372E
		private void FinishReadBinary()
		{
			this._state = XmlCharCheckingReader.State.Interactive;
			if (this._readBinaryHelper != null)
			{
				this._readBinaryHelper.Finish();
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000A4B4C File Offset: 0x000A374C
		public override Task<bool> ReadAsync()
		{
			XmlCharCheckingReader.<ReadAsync>d__36 <ReadAsync>d__;
			<ReadAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ReadAsync>d__.<>4__this = this;
			<ReadAsync>d__.<>1__state = -1;
			<ReadAsync>d__.<>t__builder.Start<XmlCharCheckingReader.<ReadAsync>d__36>(ref <ReadAsync>d__);
			return <ReadAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000A4B90 File Offset: 0x000A3790
		public override Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlCharCheckingReader.<ReadContentAsBase64Async>d__37 <ReadContentAsBase64Async>d__;
			<ReadContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBase64Async>d__.<>4__this = this;
			<ReadContentAsBase64Async>d__.buffer = buffer;
			<ReadContentAsBase64Async>d__.index = index;
			<ReadContentAsBase64Async>d__.count = count;
			<ReadContentAsBase64Async>d__.<>1__state = -1;
			<ReadContentAsBase64Async>d__.<>t__builder.Start<XmlCharCheckingReader.<ReadContentAsBase64Async>d__37>(ref <ReadContentAsBase64Async>d__);
			return <ReadContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000A4BEC File Offset: 0x000A37EC
		public override Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlCharCheckingReader.<ReadContentAsBinHexAsync>d__38 <ReadContentAsBinHexAsync>d__;
			<ReadContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadContentAsBinHexAsync>d__.<>4__this = this;
			<ReadContentAsBinHexAsync>d__.buffer = buffer;
			<ReadContentAsBinHexAsync>d__.index = index;
			<ReadContentAsBinHexAsync>d__.count = count;
			<ReadContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadContentAsBinHexAsync>d__.<>t__builder.Start<XmlCharCheckingReader.<ReadContentAsBinHexAsync>d__38>(ref <ReadContentAsBinHexAsync>d__);
			return <ReadContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x000A4C48 File Offset: 0x000A3848
		public override Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			XmlCharCheckingReader.<ReadElementContentAsBase64Async>d__39 <ReadElementContentAsBase64Async>d__;
			<ReadElementContentAsBase64Async>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBase64Async>d__.<>4__this = this;
			<ReadElementContentAsBase64Async>d__.buffer = buffer;
			<ReadElementContentAsBase64Async>d__.index = index;
			<ReadElementContentAsBase64Async>d__.count = count;
			<ReadElementContentAsBase64Async>d__.<>1__state = -1;
			<ReadElementContentAsBase64Async>d__.<>t__builder.Start<XmlCharCheckingReader.<ReadElementContentAsBase64Async>d__39>(ref <ReadElementContentAsBase64Async>d__);
			return <ReadElementContentAsBase64Async>d__.<>t__builder.Task;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000A4CA4 File Offset: 0x000A38A4
		public override Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			XmlCharCheckingReader.<ReadElementContentAsBinHexAsync>d__40 <ReadElementContentAsBinHexAsync>d__;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ReadElementContentAsBinHexAsync>d__.<>4__this = this;
			<ReadElementContentAsBinHexAsync>d__.buffer = buffer;
			<ReadElementContentAsBinHexAsync>d__.index = index;
			<ReadElementContentAsBinHexAsync>d__.count = count;
			<ReadElementContentAsBinHexAsync>d__.<>1__state = -1;
			<ReadElementContentAsBinHexAsync>d__.<>t__builder.Start<XmlCharCheckingReader.<ReadElementContentAsBinHexAsync>d__40>(ref <ReadElementContentAsBinHexAsync>d__);
			return <ReadElementContentAsBinHexAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000A4D00 File Offset: 0x000A3900
		private Task FinishReadBinaryAsync()
		{
			XmlCharCheckingReader.<FinishReadBinaryAsync>d__41 <FinishReadBinaryAsync>d__;
			<FinishReadBinaryAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<FinishReadBinaryAsync>d__.<>4__this = this;
			<FinishReadBinaryAsync>d__.<>1__state = -1;
			<FinishReadBinaryAsync>d__.<>t__builder.Start<XmlCharCheckingReader.<FinishReadBinaryAsync>d__41>(ref <FinishReadBinaryAsync>d__);
			return <FinishReadBinaryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x040005D9 RID: 1497
		private XmlCharCheckingReader.State _state;

		// Token: 0x040005DA RID: 1498
		private readonly bool _checkCharacters;

		// Token: 0x040005DB RID: 1499
		private readonly bool _ignoreWhitespace;

		// Token: 0x040005DC RID: 1500
		private readonly bool _ignoreComments;

		// Token: 0x040005DD RID: 1501
		private readonly bool _ignorePis;

		// Token: 0x040005DE RID: 1502
		private readonly DtdProcessing _dtdProcessing;

		// Token: 0x040005DF RID: 1503
		private XmlNodeType _lastNodeType;

		// Token: 0x040005E0 RID: 1504
		private XmlCharType _xmlCharType;

		// Token: 0x040005E1 RID: 1505
		private ReadContentAsBinaryHelper _readBinaryHelper;

		// Token: 0x02000141 RID: 321
		private enum State
		{
			// Token: 0x040005E3 RID: 1507
			Initial,
			// Token: 0x040005E4 RID: 1508
			InReadBinary,
			// Token: 0x040005E5 RID: 1509
			Error,
			// Token: 0x040005E6 RID: 1510
			Interactive
		}
	}
}
