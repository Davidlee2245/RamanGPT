using System;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200013E RID: 318
	internal class XmlAsyncCheckWriter : XmlWriter
	{
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x000A33DD File Offset: 0x000A1FDD
		internal XmlWriter CoreWriter
		{
			get
			{
				return this._coreWriter;
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000A33E5 File Offset: 0x000A1FE5
		public XmlAsyncCheckWriter(XmlWriter writer)
		{
			this._coreWriter = writer;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x000A33FF File Offset: 0x000A1FFF
		private void CheckAsync()
		{
			if (!this._lastTask.IsCompleted)
			{
				throw new InvalidOperationException(SR.Xml_AsyncIsRunningException);
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000A341C File Offset: 0x000A201C
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings xmlWriterSettings = this._coreWriter.Settings;
				if (xmlWriterSettings != null)
				{
					xmlWriterSettings = xmlWriterSettings.Clone();
				}
				else
				{
					xmlWriterSettings = new XmlWriterSettings();
				}
				xmlWriterSettings.Async = true;
				xmlWriterSettings.ReadOnly = true;
				return xmlWriterSettings;
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000A3456 File Offset: 0x000A2056
		public override void WriteStartDocument()
		{
			this.CheckAsync();
			this._coreWriter.WriteStartDocument();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x000A3469 File Offset: 0x000A2069
		public override void WriteStartDocument(bool standalone)
		{
			this.CheckAsync();
			this._coreWriter.WriteStartDocument(standalone);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x000A347D File Offset: 0x000A207D
		public override void WriteEndDocument()
		{
			this.CheckAsync();
			this._coreWriter.WriteEndDocument();
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x000A3490 File Offset: 0x000A2090
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			this._coreWriter.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000A34A8 File Offset: 0x000A20A8
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this._coreWriter.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000A34BE File Offset: 0x000A20BE
		public override void WriteEndElement()
		{
			this.CheckAsync();
			this._coreWriter.WriteEndElement();
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000A34D1 File Offset: 0x000A20D1
		public override void WriteFullEndElement()
		{
			this.CheckAsync();
			this._coreWriter.WriteFullEndElement();
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000A34E4 File Offset: 0x000A20E4
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this._coreWriter.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x000A34FA File Offset: 0x000A20FA
		public override void WriteEndAttribute()
		{
			this.CheckAsync();
			this._coreWriter.WriteEndAttribute();
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x000A350D File Offset: 0x000A210D
		public override void WriteCData(string text)
		{
			this.CheckAsync();
			this._coreWriter.WriteCData(text);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000A3521 File Offset: 0x000A2121
		public override void WriteComment(string text)
		{
			this.CheckAsync();
			this._coreWriter.WriteComment(text);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000A3535 File Offset: 0x000A2135
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.CheckAsync();
			this._coreWriter.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x000A354A File Offset: 0x000A214A
		public override void WriteEntityRef(string name)
		{
			this.CheckAsync();
			this._coreWriter.WriteEntityRef(name);
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x000A355E File Offset: 0x000A215E
		public override void WriteCharEntity(char ch)
		{
			this.CheckAsync();
			this._coreWriter.WriteCharEntity(ch);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x000A3572 File Offset: 0x000A2172
		public override void WriteWhitespace(string ws)
		{
			this.CheckAsync();
			this._coreWriter.WriteWhitespace(ws);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000A3586 File Offset: 0x000A2186
		public override void WriteString(string text)
		{
			this.CheckAsync();
			this._coreWriter.WriteString(text);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000A359A File Offset: 0x000A219A
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.CheckAsync();
			this._coreWriter.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000A35AF File Offset: 0x000A21AF
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this._coreWriter.WriteChars(buffer, index, count);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000A35C5 File Offset: 0x000A21C5
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this._coreWriter.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000A35DB File Offset: 0x000A21DB
		public override void WriteRaw(string data)
		{
			this.CheckAsync();
			this._coreWriter.WriteRaw(data);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x000A35EF File Offset: 0x000A21EF
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this._coreWriter.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000A3605 File Offset: 0x000A2205
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this._coreWriter.WriteBinHex(buffer, index, count);
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x000A361B File Offset: 0x000A221B
		public override WriteState WriteState
		{
			get
			{
				this.CheckAsync();
				return this._coreWriter.WriteState;
			}
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000A362E File Offset: 0x000A222E
		public override void Close()
		{
			this.CheckAsync();
			this._coreWriter.Close();
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x000A3641 File Offset: 0x000A2241
		public override void Flush()
		{
			this.CheckAsync();
			this._coreWriter.Flush();
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000A3654 File Offset: 0x000A2254
		public override string LookupPrefix(string ns)
		{
			this.CheckAsync();
			return this._coreWriter.LookupPrefix(ns);
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000A3668 File Offset: 0x000A2268
		public override XmlSpace XmlSpace
		{
			get
			{
				this.CheckAsync();
				return this._coreWriter.XmlSpace;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000A367B File Offset: 0x000A227B
		public override string XmlLang
		{
			get
			{
				this.CheckAsync();
				return this._coreWriter.XmlLang;
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x000A368E File Offset: 0x000A228E
		public override void WriteNmToken(string name)
		{
			this.CheckAsync();
			this._coreWriter.WriteNmToken(name);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000A36A2 File Offset: 0x000A22A2
		public override void WriteName(string name)
		{
			this.CheckAsync();
			this._coreWriter.WriteName(name);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000A36B6 File Offset: 0x000A22B6
		public override void WriteQualifiedName(string localName, string ns)
		{
			this.CheckAsync();
			this._coreWriter.WriteQualifiedName(localName, ns);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000A36CB File Offset: 0x000A22CB
		public override void WriteValue(object value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000A36DF File Offset: 0x000A22DF
		public override void WriteValue(string value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000A36F3 File Offset: 0x000A22F3
		public override void WriteValue(bool value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000A3707 File Offset: 0x000A2307
		public override void WriteValue(DateTime value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000A371B File Offset: 0x000A231B
		public override void WriteValue(DateTimeOffset value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x000A372F File Offset: 0x000A232F
		public override void WriteValue(double value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000A3743 File Offset: 0x000A2343
		public override void WriteValue(float value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000A3757 File Offset: 0x000A2357
		public override void WriteValue(decimal value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x000A376B File Offset: 0x000A236B
		public override void WriteValue(int value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x000A377F File Offset: 0x000A237F
		public override void WriteValue(long value)
		{
			this.CheckAsync();
			this._coreWriter.WriteValue(value);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000A3793 File Offset: 0x000A2393
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this._coreWriter.WriteAttributes(reader, defattr);
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x000A37A8 File Offset: 0x000A23A8
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this._coreWriter.WriteNode(reader, defattr);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000A37BD File Offset: 0x000A23BD
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			this._coreWriter.WriteNode(navigator, defattr);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000A37D2 File Offset: 0x000A23D2
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.CheckAsync();
				this._coreWriter.Dispose();
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000A37E8 File Offset: 0x000A23E8
		public override Task WriteStartDocumentAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteStartDocumentAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000A3810 File Offset: 0x000A2410
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteStartDocumentAsync(standalone);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000A3838 File Offset: 0x000A2438
		public override Task WriteEndDocumentAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteEndDocumentAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000A3860 File Offset: 0x000A2460
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteDocTypeAsync(name, pubid, sysid, subset);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000A388C File Offset: 0x000A248C
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteStartElementAsync(prefix, localName, ns);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000A38B8 File Offset: 0x000A24B8
		public override Task WriteEndElementAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteEndElementAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000A38E0 File Offset: 0x000A24E0
		public override Task WriteFullEndElementAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteFullEndElementAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000A3908 File Offset: 0x000A2508
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteStartAttributeAsync(prefix, localName, ns);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000A3934 File Offset: 0x000A2534
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteEndAttributeAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000A395C File Offset: 0x000A255C
		public override Task WriteCDataAsync(string text)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteCDataAsync(text);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000A3984 File Offset: 0x000A2584
		public override Task WriteCommentAsync(string text)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteCommentAsync(text);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000A39AC File Offset: 0x000A25AC
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteProcessingInstructionAsync(name, text);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000A39D8 File Offset: 0x000A25D8
		public override Task WriteEntityRefAsync(string name)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteEntityRefAsync(name);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x000A3A00 File Offset: 0x000A2600
		public override Task WriteCharEntityAsync(char ch)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteCharEntityAsync(ch);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000A3A28 File Offset: 0x000A2628
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteWhitespaceAsync(ws);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000A3A50 File Offset: 0x000A2650
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteStringAsync(text);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x000A3A78 File Offset: 0x000A2678
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteSurrogateCharEntityAsync(lowChar, highChar);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000A3AA4 File Offset: 0x000A26A4
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteCharsAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000A3AD0 File Offset: 0x000A26D0
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteRawAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x000A3AFC File Offset: 0x000A26FC
		public override Task WriteRawAsync(string data)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteRawAsync(data);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x000A3B24 File Offset: 0x000A2724
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteBase64Async(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x000A3B50 File Offset: 0x000A2750
		public override Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteBinHexAsync(buffer, index, count);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x000A3B7C File Offset: 0x000A277C
		public override Task FlushAsync()
		{
			this.CheckAsync();
			Task task = this._coreWriter.FlushAsync();
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000A3BA4 File Offset: 0x000A27A4
		public override Task WriteNmTokenAsync(string name)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteNmTokenAsync(name);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000A3BCC File Offset: 0x000A27CC
		public override Task WriteNameAsync(string name)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteNameAsync(name);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x000A3BF4 File Offset: 0x000A27F4
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteQualifiedNameAsync(localName, ns);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000A3C20 File Offset: 0x000A2820
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteAttributesAsync(reader, defattr);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x000A3C4C File Offset: 0x000A284C
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteNodeAsync(reader, defattr);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000A3C78 File Offset: 0x000A2878
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			Task task = this._coreWriter.WriteNodeAsync(navigator, defattr);
			this._lastTask = task;
			return task;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000A3CA1 File Offset: 0x000A28A1
		protected override ValueTask DisposeAsyncCore()
		{
			this.CheckAsync();
			return this._coreWriter.DisposeAsync();
		}

		// Token: 0x040005D1 RID: 1489
		private readonly XmlWriter _coreWriter;

		// Token: 0x040005D2 RID: 1490
		private Task _lastTask = Task.CompletedTask;
	}
}
