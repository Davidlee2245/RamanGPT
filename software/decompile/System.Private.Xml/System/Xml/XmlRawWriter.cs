using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200014F RID: 335
	internal abstract class XmlRawWriter : XmlWriter
	{
		// Token: 0x06000F4D RID: 3917 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteStartDocument()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteStartDocument(bool standalone)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteEndDocument()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteEndElement()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteFullEndElement()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000A7D9B File Offset: 0x000A699B
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (this._base64Encoder == null)
			{
				this._base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			this._base64Encoder.Encode(buffer, index, count);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x000877AA File Offset: 0x000863AA
		public override string LookupPrefix(string ns)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x000877AA File Offset: 0x000863AA
		public override WriteState WriteState
		{
			get
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x000877AA File Offset: 0x000863AA
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x000877AA File Offset: 0x000863AA
		public override string XmlLang
		{
			get
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteNmToken(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteName(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteQualifiedName(string localName, string ns)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteCData(string text)
		{
			this.WriteString(text);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000A7DBF File Offset: 0x000A69BF
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(char.ToString(ch));
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000A7DD0 File Offset: 0x000A69D0
		public unsafe override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			IntPtr intPtr = stackalloc byte[(UIntPtr)4];
			*intPtr = (short)lowChar;
			*(intPtr + 2) = (short)highChar;
			Span<char> span = new Span<char>(intPtr, 2);
			ReadOnlySpan<char> value = span;
			this.WriteString(new string(value));
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteWhitespace(string ws)
		{
			this.WriteString(ws);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000A3E3E File Offset: 0x000A2A3E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000A7E03 File Offset: 0x000A6A03
		public override void WriteValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, this._resolver));
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x000A77B2 File Offset: 0x000A63B2
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x000A7E2A File Offset: 0x000A6A2A
		public override void WriteValue(DateTimeOffset value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x000877AA File Offset: 0x000863AA
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x170005ED RID: 1517
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x000A7E38 File Offset: 0x000A6A38
		internal virtual IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this._resolver = value;
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000F6B RID: 3947
		internal abstract void StartElementContent();

		// Token: 0x06000F6C RID: 3948 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void OnRootElement(ConformanceLevel conformanceLevel)
		{
		}

		// Token: 0x06000F6D RID: 3949
		internal abstract void WriteEndElement(string prefix, string localName, string ns);

		// Token: 0x06000F6E RID: 3950 RVA: 0x000A7E41 File Offset: 0x000A6A41
		internal virtual void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000A7E4C File Offset: 0x000A6A4C
		internal virtual void WriteQualifiedName(string prefix, string localName, string ns)
		{
			if (prefix.Length != 0)
			{
				this.WriteString(prefix);
				this.WriteString(":");
			}
			this.WriteString(localName);
		}

		// Token: 0x06000F70 RID: 3952
		internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00070238 File Offset: 0x0006EE38
		internal virtual bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0007F49A File Offset: 0x0007E09A
		internal virtual void WriteStartNamespaceDeclaration(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0007F49A File Offset: 0x0007E09A
		internal virtual void WriteEndNamespaceDeclaration()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000A7E6F File Offset: 0x000A6A6F
		internal virtual void WriteEndBase64()
		{
			this._base64Encoder.Flush();
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000A7E7C File Offset: 0x000A6A7C
		internal virtual void Close(WriteState currentState)
		{
			this.Close();
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteStartDocumentAsync()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteEndDocumentAsync()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000A7E84 File Offset: 0x000A6A84
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteEndElementAsync()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteFullEndElementAsync()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x000A7E8B File Offset: 0x000A6A8B
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			if (this._base64Encoder == null)
			{
				this._base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			return this._base64Encoder.EncodeAsync(buffer, index, count);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteNmTokenAsync(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteNameAsync(string name)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x000A7EAF File Offset: 0x000A6AAF
		public override Task WriteCDataAsync(string text)
		{
			return this.WriteStringAsync(text);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000A7EB8 File Offset: 0x000A6AB8
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.WriteStringAsync(char.ToString(ch));
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x000A7EC8 File Offset: 0x000A6AC8
		public unsafe override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			IntPtr intPtr = stackalloc byte[(UIntPtr)4];
			*intPtr = (short)lowChar;
			*(intPtr + 2) = (short)highChar;
			Span<char> span = new Span<char>(intPtr, 2);
			ReadOnlySpan<char> value = span;
			return this.WriteStringAsync(new string(value));
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000A7EAF File Offset: 0x000A6AAF
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.WriteStringAsync(ws);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000A7EFB File Offset: 0x000A6AFB
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000A7EFB File Offset: 0x000A6AFB
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000A7EAF File Offset: 0x000A6AAF
		public override Task WriteRawAsync(string data)
		{
			return this.WriteStringAsync(data);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x000877AA File Offset: 0x000863AA
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000A7E84 File Offset: 0x000A6A84
		internal virtual Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000A7E84 File Offset: 0x000A6A84
		internal virtual Task WriteXmlDeclarationAsync(string xmldecl)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00077CEF File Offset: 0x000768EF
		internal virtual Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000A7F0B File Offset: 0x000A6B0B
		internal virtual Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			return this.WriteEndElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x000A7F18 File Offset: 0x000A6B18
		internal virtual Task WriteQualifiedNameAsync(string prefix, string localName, string ns)
		{
			XmlRawWriter.<WriteQualifiedNameAsync>d__73 <WriteQualifiedNameAsync>d__;
			<WriteQualifiedNameAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WriteQualifiedNameAsync>d__.<>4__this = this;
			<WriteQualifiedNameAsync>d__.prefix = prefix;
			<WriteQualifiedNameAsync>d__.localName = localName;
			<WriteQualifiedNameAsync>d__.<>1__state = -1;
			<WriteQualifiedNameAsync>d__.<>t__builder.Start<XmlRawWriter.<WriteQualifiedNameAsync>d__73>(ref <WriteQualifiedNameAsync>d__);
			return <WriteQualifiedNameAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00077CEF File Offset: 0x000768EF
		internal virtual Task WriteNamespaceDeclarationAsync(string prefix, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0007F49A File Offset: 0x0007E09A
		internal virtual Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0007F49A File Offset: 0x0007E09A
		internal virtual Task WriteEndNamespaceDeclarationAsync()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000A7F6B File Offset: 0x000A6B6B
		internal virtual Task WriteEndBase64Async()
		{
			return this._base64Encoder.FlushAsync();
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000A7F78 File Offset: 0x000A6B78
		internal virtual ValueTask DisposeAsyncCore(WriteState currentState)
		{
			return this.DisposeAsyncCore();
		}

		// Token: 0x0400064A RID: 1610
		protected XmlRawWriterBase64Encoder _base64Encoder;

		// Token: 0x0400064B RID: 1611
		protected IXmlNamespaceResolver _resolver;
	}
}
