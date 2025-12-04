using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using MS.Internal.Xaml.Parser;

namespace System.Xaml
{
	// Token: 0x02000050 RID: 80
	public class XamlXmlWriter : XamlWriter
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x0002748C File Offset: 0x0002628C
		public XamlXmlWriter(Stream stream, XamlSchemaContext schemaContext) : this(stream, schemaContext, null)
		{
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00027498 File Offset: 0x00026298
		public XamlXmlWriter(Stream stream, XamlSchemaContext schemaContext, XamlXmlWriterSettings settings)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (settings != null && settings.CloseOutput)
			{
				this.InitializeXamlXmlWriter(XmlWriter.Create(stream, new XmlWriterSettings
				{
					CloseOutput = true
				}), schemaContext, settings);
				return;
			}
			this.InitializeXamlXmlWriter(XmlWriter.Create(stream), schemaContext, settings);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000274ED File Offset: 0x000262ED
		public XamlXmlWriter(TextWriter textWriter, XamlSchemaContext schemaContext) : this(textWriter, schemaContext, null)
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000274F8 File Offset: 0x000262F8
		public XamlXmlWriter(TextWriter textWriter, XamlSchemaContext schemaContext, XamlXmlWriterSettings settings)
		{
			if (textWriter == null)
			{
				throw new ArgumentNullException("textWriter");
			}
			if (settings != null && settings.CloseOutput)
			{
				this.InitializeXamlXmlWriter(XmlWriter.Create(textWriter, new XmlWriterSettings
				{
					CloseOutput = true
				}), schemaContext, settings);
				return;
			}
			this.InitializeXamlXmlWriter(XmlWriter.Create(textWriter), schemaContext, settings);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0002754D File Offset: 0x0002634D
		public XamlXmlWriter(XmlWriter xmlWriter, XamlSchemaContext schemaContext) : this(xmlWriter, schemaContext, null)
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00027558 File Offset: 0x00026358
		public XamlXmlWriter(XmlWriter xmlWriter, XamlSchemaContext schemaContext, XamlXmlWriterSettings settings)
		{
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			this.InitializeXamlXmlWriter(xmlWriter, schemaContext, settings);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00027578 File Offset: 0x00026378
		private void InitializeXamlXmlWriter(XmlWriter xmlWriter, XamlSchemaContext schemaContext, XamlXmlWriterSettings settings)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.schemaContext = schemaContext;
			this.output = xmlWriter;
			this.settings = ((settings == null) ? new XamlXmlWriterSettings() : settings.Copy());
			this.currentState = XamlXmlWriter.Start.State;
			this.namespaceScopes = new Stack<XamlXmlWriter.Frame>();
			this.namespaceScopes.Push(new XamlXmlWriter.Frame
			{
				AllocatingNodeType = XamlNodeType.StartObject
			});
			this.prefixAssignmentHistory = new Dictionary<string, string>
			{
				{
					"xml",
					"http://www.w3.org/XML/1998/namespace"
				}
			};
			this.meNodesStack = new Stack<List<XamlNode>>();
			this.meWriter = new XamlMarkupExtensionWriter(this);
			this.ppStateInfo = new XamlXmlWriter.PositionalParameterStateInfo(this);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00027624 File Offset: 0x00026424
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !base.IsDisposed)
				{
					if (this.settings.CloseOutput)
					{
						this.output.Close();
					}
					else
					{
						this.Flush();
					}
					((IDisposable)this.meWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)this.output).Dispose();
				base.Dispose(disposing);
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0002768C File Offset: 0x0002648C
		public void Flush()
		{
			this.output.Flush();
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0002769C File Offset: 0x0002649C
		public override void WriteGetObject()
		{
			this.CheckIsDisposed();
			XamlType type = null;
			XamlXmlWriter.Frame frame = this.namespaceScopes.Peek();
			if (frame.AllocatingNodeType == XamlNodeType.StartMember)
			{
				type = frame.Member.Type;
			}
			this.currentState.WriteObject(this, type, true);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000276E0 File Offset: 0x000264E0
		public override void WriteStartObject(XamlType type)
		{
			this.CheckIsDisposed();
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!type.IsNameValid)
			{
				throw new ArgumentException(SR.Get("TypeHasInvalidXamlName", new object[]
				{
					type.Name
				}), "type");
			}
			this.currentState.WriteObject(this, type, false);
			if (type.TypeArguments != null)
			{
				this.WriteTypeArguments(type);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00027750 File Offset: 0x00026550
		public override void WriteEndObject()
		{
			this.CheckIsDisposed();
			this.currentState.WriteEndObject(this);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00027764 File Offset: 0x00026564
		public override void WriteStartMember(XamlMember property)
		{
			this.CheckIsDisposed();
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			if (!property.IsNameValid)
			{
				throw new ArgumentException(SR.Get("MemberHasInvalidXamlName", new object[]
				{
					property.Name
				}), "property");
			}
			this.currentState.WriteStartMember(this, property);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000277C4 File Offset: 0x000265C4
		public override void WriteEndMember()
		{
			this.CheckIsDisposed();
			this.currentState.WriteEndMember(this);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000277D8 File Offset: 0x000265D8
		public override void WriteValue(object value)
		{
			this.CheckIsDisposed();
			if (value == null)
			{
				this.WriteStartObject(XamlLanguage.Null);
				this.WriteEndObject();
				return;
			}
			string text = value as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("XamlXmlWriterCannotWriteNonstringValue"), "value");
			}
			this.currentState.WriteValue(this, text);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0002782C File Offset: 0x0002662C
		public override void WriteNamespace(NamespaceDeclaration namespaceDeclaration)
		{
			this.CheckIsDisposed();
			if (namespaceDeclaration == null)
			{
				throw new ArgumentNullException("namespaceDeclaration");
			}
			if (namespaceDeclaration.Prefix == null)
			{
				throw new ArgumentException(SR.Get("NamespaceDeclarationPrefixCannotBeNull"), "namespaceDeclaration");
			}
			if (namespaceDeclaration.Namespace == null)
			{
				throw new ArgumentException(SR.Get("NamespaceDeclarationNamespaceCannotBeNull"), "namespaceDeclaration");
			}
			if (namespaceDeclaration.Prefix == "xml")
			{
				throw new ArgumentException(SR.Get("NamespaceDeclarationCannotBeXml"), "namespaceDeclaration");
			}
			this.currentState.WriteNamespace(this, namespaceDeclaration);
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x000278BB File Offset: 0x000266BB
		public XamlXmlWriterSettings Settings
		{
			get
			{
				return this.settings.Copy();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000278C8 File Offset: 0x000266C8
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this.schemaContext;
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000278D0 File Offset: 0x000266D0
		private void CheckIsDisposed()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlXmlWriter");
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000278E5 File Offset: 0x000266E5
		private static bool StringStartsWithCurly(string s)
		{
			return !string.IsNullOrEmpty(s) && s[0] == '{';
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000278FF File Offset: 0x000266FF
		internal static bool IsImplicit(XamlMember xamlMember)
		{
			return xamlMember.IsDirective && (xamlMember == XamlLanguage.Items || xamlMember == XamlLanguage.Initialization || xamlMember == XamlLanguage.PositionalParameters || xamlMember == XamlLanguage.UnknownContent);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0002793F File Offset: 0x0002673F
		internal static bool HasSignificantWhitespace(string s)
		{
			return !string.IsNullOrEmpty(s) && (XamlXmlWriter.ContainsLeadingSpace(s) || XamlXmlWriter.ContainsTrailingSpace(s) || XamlXmlWriter.ContainsConsecutiveInnerSpaces(s) || XamlXmlWriter.ContainsWhitespaceThatIsNotSpace(s));
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0002796B File Offset: 0x0002676B
		internal static bool ContainsLeadingSpace(string s)
		{
			return s[0] == ' ';
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00027978 File Offset: 0x00026778
		internal static bool ContainsTrailingSpace(string s)
		{
			return s[s.Length - 1] == ' ';
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0002798C File Offset: 0x0002678C
		internal static bool ContainsConsecutiveInnerSpaces(string s)
		{
			for (int i = 1; i < s.Length - 1; i++)
			{
				if (s[i] == ' ' && s[i + 1] == ' ')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000279C8 File Offset: 0x000267C8
		internal static bool ContainsWhitespaceThatIsNotSpace(string s)
		{
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == '\t' || s[i] == '\n' || s[i] == '\r')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00027A0A File Offset: 0x0002680A
		private static void WriteXmlSpace(XamlXmlWriter writer)
		{
			writer.output.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00027A2C File Offset: 0x0002682C
		private static XamlType GetContainingXamlType(XamlXmlWriter writer)
		{
			Stack<XamlXmlWriter.Frame>.Enumerator enumerator = writer.namespaceScopes.GetEnumerator();
			XamlType result = null;
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.AllocatingNodeType == XamlNodeType.StartMember && enumerator.Current.Member != XamlLanguage.Items)
				{
					result = ((enumerator.Current.Member == null || enumerator.Current.Member.IsUnknown) ? null : enumerator.Current.Member.Type);
					break;
				}
				if (enumerator.Current.AllocatingNodeType == XamlNodeType.StartObject)
				{
					result = enumerator.Current.Type;
					break;
				}
			}
			return result;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00027ADC File Offset: 0x000268DC
		private void AssignNamespacePrefix(string ns, string prefix)
		{
			this.namespaceScopes.Peek().AssignNamespacePrefix(ns, prefix);
			string a;
			if (this.prefixAssignmentHistory.TryGetValue(prefix, out a))
			{
				if (a != ns)
				{
					this.prefixAssignmentHistory[prefix] = null;
					return;
				}
			}
			else
			{
				this.prefixAssignmentHistory.Add(prefix, ns);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00027B30 File Offset: 0x00026930
		private bool IsShadowed(string ns, string prefix)
		{
			using (Stack<XamlXmlWriter.Frame>.Enumerator enumerator = this.namespaceScopes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string a;
					if (enumerator.Current.TryLookupNamespace(prefix, out a))
					{
						return a != ns;
					}
				}
			}
			throw new InvalidOperationException(SR.Get("PrefixNotInFrames", new object[]
			{
				prefix
			}));
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00027BAC File Offset: 0x000269AC
		private string FindPrefix(IList<string> namespaces, out string chosenNamespace)
		{
			string text = this.LookupPrefix(namespaces, out chosenNamespace);
			if (text == null)
			{
				chosenNamespace = namespaces[0];
				text = this.DefinePrefix(chosenNamespace);
				this.AssignNamespacePrefix(chosenNamespace, text);
			}
			else if (this.IsShadowed(chosenNamespace, text))
			{
				text = this.DefinePrefix(chosenNamespace);
				this.AssignNamespacePrefix(chosenNamespace, text);
			}
			return text;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00027C00 File Offset: 0x00026A00
		internal string LookupPrefix(IList<string> namespaces, out string chosenNamespace)
		{
			chosenNamespace = null;
			foreach (XamlXmlWriter.Frame frame in this.namespaceScopes)
			{
				foreach (string text in namespaces)
				{
					string result;
					if (frame.TryLookupPrefix(text, out result))
					{
						chosenNamespace = text;
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00027C9C File Offset: 0x00026A9C
		private bool IsPrefixEverUsedForAnotherNamespace(string prefix, string ns)
		{
			string b;
			return this.prefixAssignmentHistory.TryGetValue(prefix, out b) && ns != b;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00027CC4 File Offset: 0x00026AC4
		private string DefinePrefix(string ns)
		{
			if (!this.IsPrefixEverUsedForAnotherNamespace(string.Empty, ns))
			{
				return string.Empty;
			}
			string preferredPrefix = this.SchemaContext.GetPreferredPrefix(ns);
			string text = preferredPrefix;
			int num = 0;
			while (this.IsPrefixEverUsedForAnotherNamespace(text, ns))
			{
				num++;
				text = preferredPrefix + num.ToString(TypeConverterHelper.InvariantEnglishUS);
			}
			if (!string.IsNullOrEmpty(text))
			{
				XmlConvert.VerifyNCName(text);
			}
			return text;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00027D2C File Offset: 0x00026B2C
		private void CheckMemberForUniqueness(XamlMember property)
		{
			if (!this.settings.AssumeValidInput)
			{
				XamlXmlWriter.Frame frame = this.namespaceScopes.Peek();
				if (frame.AllocatingNodeType != XamlNodeType.StartObject && frame.AllocatingNodeType != XamlNodeType.GetObject)
				{
					XamlXmlWriter.Frame item = this.namespaceScopes.Pop();
					frame = this.namespaceScopes.Peek();
					this.namespaceScopes.Push(item);
				}
				if (frame.Members == null)
				{
					frame.Members = new XamlPropertySet();
				}
				else if (frame.Members.Contains(property))
				{
					throw new XamlXmlWriterException(SR.Get("XamlXmlWriterDuplicateMember", new object[]
					{
						property.Name
					}));
				}
				frame.Members.Add(property);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00027DDC File Offset: 0x00026BDC
		private void WriteDeferredNamespaces(XamlNodeType nodeType)
		{
			XamlXmlWriter.Frame frame = this.namespaceScopes.Peek();
			if (frame.AllocatingNodeType != nodeType)
			{
				XamlXmlWriter.Frame item = this.namespaceScopes.Pop();
				frame = this.namespaceScopes.Peek();
				this.namespaceScopes.Push(item);
			}
			foreach (KeyValuePair<string, string> keyValuePair in frame.GetSortedPrefixMap())
			{
				this.output.WriteAttributeString("xmlns", keyValuePair.Key, null, keyValuePair.Value);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00027E80 File Offset: 0x00026C80
		private void WriteTypeArguments(XamlType type)
		{
			if (this.TypeArgumentsContainNamespaceThatNeedsDefinition(type))
			{
				this.WriteUndefinedNamespaces(type);
			}
			this.WriteStartMember(XamlLanguage.TypeArguments);
			this.WriteValue(this.BuildTypeArgumentsString(type.TypeArguments));
			this.WriteEndMember();
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00027EB8 File Offset: 0x00026CB8
		private void WriteUndefinedNamespaces(XamlType type)
		{
			IList<string> xamlNamespaces = type.GetXamlNamespaces();
			string ns;
			string text = this.LookupPrefix(xamlNamespaces, out ns);
			if (text == null)
			{
				ns = xamlNamespaces[0];
				text = this.DefinePrefix(ns);
				this.currentState.WriteNamespace(this, new NamespaceDeclaration(ns, text));
			}
			else if (this.IsShadowed(ns, text))
			{
				text = this.DefinePrefix(ns);
				this.currentState.WriteNamespace(this, new NamespaceDeclaration(ns, text));
			}
			if (type.TypeArguments != null)
			{
				foreach (XamlType type2 in type.TypeArguments)
				{
					this.WriteUndefinedNamespaces(type2);
				}
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00027F70 File Offset: 0x00026D70
		private bool TypeArgumentsContainNamespaceThatNeedsDefinition(XamlType type)
		{
			string ns;
			string text = this.LookupPrefix(type.GetXamlNamespaces(), out ns);
			if (text == null || this.IsShadowed(ns, text))
			{
				return true;
			}
			if (type.TypeArguments != null)
			{
				foreach (XamlType type2 in type.TypeArguments)
				{
					if (this.TypeArgumentsContainNamespaceThatNeedsDefinition(type2))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00027FF0 File Offset: 0x00026DF0
		private string BuildTypeArgumentsString(IList<XamlType> typeArguments)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (XamlType typeArgument in typeArguments)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(this.ConvertXamlTypeToString(typeArgument));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00028060 File Offset: 0x00026E60
		private string ConvertXamlTypeToString(XamlType typeArgument)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.ConvertXamlTypeToStringHelper(typeArgument, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00028084 File Offset: 0x00026E84
		private void ConvertXamlTypeToStringHelper(XamlType type, StringBuilder builder)
		{
			string text2;
			string text = this.LookupPrefix(type.GetXamlNamespaces(), out text2);
			string typeName = XamlXmlWriter.GetTypeName(type);
			string text3 = string.IsNullOrEmpty(text) ? typeName : (text + ":" + typeName);
			string text4;
			text3 = GenericTypeNameScanner.StripSubscript(text3, out text4);
			builder.Append(text3);
			if (type.TypeArguments != null)
			{
				bool flag = false;
				builder.Append("(");
				foreach (XamlType type2 in type.TypeArguments)
				{
					if (flag)
					{
						builder.Append(", ");
					}
					this.ConvertXamlTypeToStringHelper(type2, builder);
					flag = true;
				}
				builder.Append(")");
			}
			if (text4 != null)
			{
				builder.Append(text4);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0002815C File Offset: 0x00026F5C
		internal static string GetTypeName(XamlType type)
		{
			string result = type.Name;
			if (type.IsMarkupExtension && type.Name.EndsWith("Extension", false, TypeConverterHelper.InvariantEnglishUS))
			{
				result = type.Name.Substring(0, type.Name.Length - "Extension".Length);
			}
			return result;
		}

		// Token: 0x04000290 RID: 656
		private XamlXmlWriter.WriterState currentState;

		// Token: 0x04000291 RID: 657
		private XmlWriter output;

		// Token: 0x04000292 RID: 658
		private XamlXmlWriterSettings settings;

		// Token: 0x04000293 RID: 659
		private Stack<XamlXmlWriter.Frame> namespaceScopes;

		// Token: 0x04000294 RID: 660
		private Stack<List<XamlNode>> meNodesStack;

		// Token: 0x04000295 RID: 661
		private XamlMarkupExtensionWriter meWriter;

		// Token: 0x04000296 RID: 662
		private XamlXmlWriter.PositionalParameterStateInfo ppStateInfo;

		// Token: 0x04000297 RID: 663
		private string deferredValue;

		// Token: 0x04000298 RID: 664
		private bool deferredValueIsME;

		// Token: 0x04000299 RID: 665
		private bool isFirstElementOfWhitespaceSignificantCollection;

		// Token: 0x0400029A RID: 666
		private XamlSchemaContext schemaContext;

		// Token: 0x0400029B RID: 667
		private Dictionary<string, string> prefixAssignmentHistory;

		// Token: 0x02000114 RID: 276
		private class Frame
		{
			// Token: 0x17000371 RID: 881
			// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0004202B File Offset: 0x00040E2B
			// (set) Token: 0x06000C5B RID: 3163 RVA: 0x00042033 File Offset: 0x00040E33
			public XamlType Type { get; set; }

			// Token: 0x17000372 RID: 882
			// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0004203C File Offset: 0x00040E3C
			// (set) Token: 0x06000C5D RID: 3165 RVA: 0x00042044 File Offset: 0x00040E44
			public XamlMember Member { get; set; }

			// Token: 0x17000373 RID: 883
			// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0004204D File Offset: 0x00040E4D
			// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00042055 File Offset: 0x00040E55
			public XamlPropertySet Members { get; set; }

			// Token: 0x17000374 RID: 884
			// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0004205E File Offset: 0x00040E5E
			// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00042066 File Offset: 0x00040E66
			public XamlNodeType AllocatingNodeType { get; set; }

			// Token: 0x17000375 RID: 885
			// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0004206F File Offset: 0x00040E6F
			// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00042077 File Offset: 0x00040E77
			public bool IsObjectFromMember { get; set; }

			// Token: 0x17000376 RID: 886
			// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00042080 File Offset: 0x00040E80
			// (set) Token: 0x06000C65 RID: 3173 RVA: 0x00042088 File Offset: 0x00040E88
			public bool IsContent { get; set; }

			// Token: 0x06000C66 RID: 3174 RVA: 0x00042091 File Offset: 0x00040E91
			public bool TryLookupPrefix(string ns, out string prefix)
			{
				if (ns == "http://www.w3.org/XML/1998/namespace")
				{
					prefix = "xml";
					return true;
				}
				return this.namespaceMap.TryGetValue(ns, out prefix);
			}

			// Token: 0x06000C67 RID: 3175 RVA: 0x000420B6 File Offset: 0x00040EB6
			public bool TryLookupNamespace(string prefix, out string ns)
			{
				if (prefix == "xml")
				{
					ns = "http://www.w3.org/XML/1998/namespace";
					return true;
				}
				return this.prefixMap.TryGetValue(prefix, out ns);
			}

			// Token: 0x06000C68 RID: 3176 RVA: 0x000420DC File Offset: 0x00040EDC
			public void AssignNamespacePrefix(string ns, string prefix)
			{
				if (this.prefixMap.ContainsKey(prefix))
				{
					throw new XamlXmlWriterException(SR.Get("XamlXmlWriterPrefixAlreadyDefinedInCurrentScope", new object[]
					{
						prefix
					}));
				}
				if (this.namespaceMap.ContainsKey(ns))
				{
					throw new XamlXmlWriterException(SR.Get("XamlXmlWriterNamespaceAlreadyHasPrefixInCurrentScope", new object[]
					{
						ns
					}));
				}
				this.prefixMap[prefix] = ns;
				this.namespaceMap[ns] = prefix;
			}

			// Token: 0x06000C69 RID: 3177 RVA: 0x00042153 File Offset: 0x00040F53
			public bool IsEmpty()
			{
				return this.namespaceMap.Count == 0;
			}

			// Token: 0x06000C6A RID: 3178 RVA: 0x00042164 File Offset: 0x00040F64
			public List<KeyValuePair<string, string>> GetSortedPrefixMap()
			{
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				foreach (KeyValuePair<string, string> item in this.prefixMap)
				{
					list.Add(item);
				}
				list.Sort(new Comparison<KeyValuePair<string, string>>(XamlXmlWriter.Frame.CompareByKey));
				return list;
			}

			// Token: 0x06000C6B RID: 3179 RVA: 0x000421D0 File Offset: 0x00040FD0
			private static int CompareByKey(KeyValuePair<string, string> x, KeyValuePair<string, string> y)
			{
				return string.Compare(x.Key, y.Key, false, TypeConverterHelper.InvariantEnglishUS);
			}

			// Token: 0x04000550 RID: 1360
			private Dictionary<string, string> namespaceMap = new Dictionary<string, string>();

			// Token: 0x04000551 RID: 1361
			private Dictionary<string, string> prefixMap = new Dictionary<string, string>();
		}

		// Token: 0x02000115 RID: 277
		private abstract class WriterState
		{
			// Token: 0x06000C6D RID: 3181 RVA: 0x00042209 File Offset: 0x00041009
			public virtual void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteObject"
				}));
			}

			// Token: 0x06000C6E RID: 3182 RVA: 0x00042228 File Offset: 0x00041028
			public virtual void WriteEndObject(XamlXmlWriter writer)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteEndObject"
				}));
			}

			// Token: 0x06000C6F RID: 3183 RVA: 0x00042247 File Offset: 0x00041047
			public virtual void WriteStartMember(XamlXmlWriter writer, XamlMember property)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteStartMember"
				}));
			}

			// Token: 0x06000C70 RID: 3184 RVA: 0x00042266 File Offset: 0x00041066
			public virtual void WriteEndMember(XamlXmlWriter writer)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteEndMember"
				}));
			}

			// Token: 0x06000C71 RID: 3185 RVA: 0x00042285 File Offset: 0x00041085
			public virtual void WriteValue(XamlXmlWriter writer, string value)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteValue"
				}));
			}

			// Token: 0x06000C72 RID: 3186 RVA: 0x000422A4 File Offset: 0x000410A4
			public virtual void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteNamespace"
				}));
			}

			// Token: 0x06000C73 RID: 3187 RVA: 0x000422C4 File Offset: 0x000410C4
			protected static void WriteMemberAsElement(XamlXmlWriter writer)
			{
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Peek();
				XamlType type = frame.Type;
				XamlMember member = frame.Member;
				XamlType type2 = member.IsAttachable ? member.DeclaringType : type;
				string ns;
				string prefix = (member.IsAttachable || member.IsDirective) ? writer.FindPrefix(member.GetXamlNamespaces(), out ns) : writer.FindPrefix(type.GetXamlNamespaces(), out ns);
				string localName = member.IsDirective ? member.Name : (XamlXmlWriter.GetTypeName(type2) + "." + member.Name);
				writer.output.WriteStartElement(prefix, localName, ns);
			}

			// Token: 0x06000C74 RID: 3188 RVA: 0x00042364 File Offset: 0x00041164
			protected static void WriteMemberAsAttribute(XamlXmlWriter writer)
			{
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Peek();
				XamlType type = frame.Type;
				XamlMember member = frame.Member;
				string text = member.Name;
				if (member.IsDirective)
				{
					string ns;
					string prefix = writer.FindPrefix(member.GetXamlNamespaces(), out ns);
					XamlXmlWriter.WriterState.WriteStartAttribute(writer, prefix, text, ns);
					return;
				}
				if (member.IsAttachable)
				{
					string ns2;
					string prefix2 = writer.FindPrefix(member.GetXamlNamespaces(), out ns2);
					if (member.DeclaringType == type)
					{
						text = member.Name;
					}
					else
					{
						text = XamlXmlWriter.GetTypeName(member.DeclaringType) + "." + member.Name;
					}
					XamlXmlWriter.WriterState.WriteStartAttribute(writer, prefix2, text, ns2);
					return;
				}
				writer.output.WriteStartAttribute(text);
			}

			// Token: 0x06000C75 RID: 3189 RVA: 0x00042418 File Offset: 0x00041218
			protected static void WriteStartElementForObject(XamlXmlWriter writer, XamlType type)
			{
				string typeName = XamlXmlWriter.GetTypeName(type);
				string ns;
				string prefix = writer.FindPrefix(type.GetXamlNamespaces(), out ns);
				writer.output.WriteStartElement(prefix, typeName, ns);
			}

			// Token: 0x06000C76 RID: 3190 RVA: 0x00042449 File Offset: 0x00041249
			private static void WriteStartAttribute(XamlXmlWriter writer, string prefix, string local, string ns)
			{
				if (string.IsNullOrEmpty(prefix))
				{
					writer.output.WriteStartAttribute(local);
					return;
				}
				writer.output.WriteStartAttribute(prefix, local, ns);
			}

			// Token: 0x06000C77 RID: 3191 RVA: 0x00042470 File Offset: 0x00041270
			protected internal void WriteNode(XamlXmlWriter writer, XamlNode node)
			{
				switch (node.NodeType)
				{
				case XamlNodeType.None:
					return;
				case XamlNodeType.StartObject:
					writer.currentState.WriteObject(writer, node.XamlType, false);
					return;
				case XamlNodeType.GetObject:
				{
					XamlType type = null;
					XamlXmlWriter.Frame frame = writer.namespaceScopes.Peek();
					if (frame.AllocatingNodeType == XamlNodeType.StartMember)
					{
						type = frame.Member.Type;
					}
					writer.currentState.WriteObject(writer, type, true);
					return;
				}
				case XamlNodeType.EndObject:
					writer.currentState.WriteEndObject(writer);
					return;
				case XamlNodeType.StartMember:
					writer.currentState.WriteStartMember(writer, node.Member);
					return;
				case XamlNodeType.EndMember:
					writer.currentState.WriteEndMember(writer);
					return;
				case XamlNodeType.Value:
					writer.currentState.WriteValue(writer, node.Value as string);
					return;
				case XamlNodeType.NamespaceDeclaration:
					writer.currentState.WriteNamespace(writer, node.NamespaceDeclaration);
					return;
				default:
					throw new NotSupportedException(SR.Get("MissingCaseXamlNodes"));
				}
			}
		}

		// Token: 0x02000116 RID: 278
		private class Start : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C79 RID: 3193 RVA: 0x00042562 File Offset: 0x00041362
			private Start()
			{
			}

			// Token: 0x17000377 RID: 887
			// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0004256A File Offset: 0x0004136A
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.Start.state;
				}
			}

			// Token: 0x06000C7B RID: 3195 RVA: 0x00042571 File Offset: 0x00041371
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.AssignNamespacePrefix(namespaceDeclaration.Namespace, namespaceDeclaration.Prefix);
			}

			// Token: 0x06000C7C RID: 3196 RVA: 0x00042588 File Offset: 0x00041388
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.namespaceScopes.Peek().Type = type;
				writer.namespaceScopes.Peek().IsObjectFromMember = isObjectFromMember;
				if (isObjectFromMember)
				{
					throw new XamlXmlWriterException(SR.Get("XamlXmlWriterWriteObjectNotSupportedInCurrentState"));
				}
				XamlXmlWriter.WriterState.WriteStartElementForObject(writer, type);
				writer.currentState = XamlXmlWriter.InRecordTryAttributes.State;
			}

			// Token: 0x04000558 RID: 1368
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.Start();
		}

		// Token: 0x02000117 RID: 279
		private class End : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C7E RID: 3198 RVA: 0x00042562 File Offset: 0x00041362
			private End()
			{
			}

			// Token: 0x17000378 RID: 888
			// (get) Token: 0x06000C7F RID: 3199 RVA: 0x000425E8 File Offset: 0x000413E8
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.End.state;
				}
			}

			// Token: 0x04000559 RID: 1369
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.End();
		}

		// Token: 0x02000118 RID: 280
		private class InRecord : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C81 RID: 3201 RVA: 0x00042562 File Offset: 0x00041362
			private InRecord()
			{
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000425FB File Offset: 0x000413FB
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InRecord.state;
				}
			}

			// Token: 0x06000C83 RID: 3203 RVA: 0x00042604 File Offset: 0x00041404
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				if (writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.StartMember)
				{
					writer.namespaceScopes.Push(new XamlXmlWriter.Frame
					{
						AllocatingNodeType = XamlNodeType.StartMember,
						Type = writer.namespaceScopes.Peek().Type
					});
				}
				writer.AssignNamespacePrefix(namespaceDeclaration.Namespace, namespaceDeclaration.Prefix);
			}

			// Token: 0x06000C84 RID: 3204 RVA: 0x00042664 File Offset: 0x00041464
			public override void WriteStartMember(XamlXmlWriter writer, XamlMember property)
			{
				writer.CheckMemberForUniqueness(property);
				if (writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.StartMember)
				{
					writer.namespaceScopes.Push(new XamlXmlWriter.Frame
					{
						AllocatingNodeType = XamlNodeType.StartMember,
						Type = writer.namespaceScopes.Peek().Type
					});
				}
				writer.namespaceScopes.Peek().Member = property;
				XamlType type = writer.namespaceScopes.Peek().Type;
				if ((property == XamlLanguage.Items && type != null && type.IsWhitespaceSignificantCollection) || property == XamlLanguage.UnknownContent)
				{
					writer.isFirstElementOfWhitespaceSignificantCollection = true;
				}
				XamlType type2 = writer.namespaceScopes.Peek().Type;
				if (XamlXmlWriter.IsImplicit(property))
				{
					if (!writer.namespaceScopes.Peek().IsEmpty())
					{
						throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
						{
							"WriteStartMember"
						}));
					}
				}
				else if (property == type2.ContentProperty)
				{
					if (!writer.namespaceScopes.Peek().IsEmpty())
					{
						throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
						{
							"WriteStartMember"
						}));
					}
					writer.currentState = XamlXmlWriter.TryContentProperty.State;
					return;
				}
				else
				{
					XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
					writer.WriteDeferredNamespaces(XamlNodeType.StartMember);
				}
				if (!(property == XamlLanguage.PositionalParameters))
				{
					writer.currentState = XamlXmlWriter.InMember.State;
					return;
				}
				writer.namespaceScopes.Pop();
				if (type2 != null && type2.ConstructionRequiresArguments)
				{
					throw new XamlXmlWriterException(SR.Get("ExpandPositionalParametersinTypeWithNoDefaultConstructor"));
				}
				writer.ppStateInfo.ReturnState = XamlXmlWriter.InRecord.State;
				writer.currentState = XamlXmlWriter.ExpandPositionalParameters.State;
			}

			// Token: 0x06000C85 RID: 3205 RVA: 0x00042810 File Offset: 0x00041610
			public override void WriteEndObject(XamlXmlWriter writer)
			{
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Pop();
				if (frame.AllocatingNodeType != XamlNodeType.StartObject && frame.AllocatingNodeType != XamlNodeType.GetObject)
				{
					throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
					{
						"WriteEndObject"
					}));
				}
				if (!frame.IsObjectFromMember)
				{
					writer.output.WriteEndElement();
				}
				if (writer.namespaceScopes.Count > 0)
				{
					writer.currentState = XamlXmlWriter.InMemberAfterEndObject.State;
					return;
				}
				writer.Flush();
				writer.currentState = XamlXmlWriter.End.State;
			}

			// Token: 0x0400055A RID: 1370
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InRecord();
		}

		// Token: 0x02000119 RID: 281
		private class InRecordTryAttributes : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C87 RID: 3207 RVA: 0x00042562 File Offset: 0x00041362
			private InRecordTryAttributes()
			{
			}

			// Token: 0x1700037A RID: 890
			// (get) Token: 0x06000C88 RID: 3208 RVA: 0x000428A3 File Offset: 0x000416A3
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InRecordTryAttributes.state;
				}
			}

			// Token: 0x06000C89 RID: 3209 RVA: 0x000428AA File Offset: 0x000416AA
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.currentState = XamlXmlWriter.InRecord.State;
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000C8A RID: 3210 RVA: 0x000428CC File Offset: 0x000416CC
			public override void WriteStartMember(XamlXmlWriter writer, XamlMember property)
			{
				XamlType type = writer.namespaceScopes.Peek().Type;
				if ((property == XamlLanguage.Items && type != null && type.IsWhitespaceSignificantCollection) || property == XamlLanguage.UnknownContent)
				{
					writer.isFirstElementOfWhitespaceSignificantCollection = true;
				}
				if (property.IsAttachable || property.IsDirective)
				{
					string ns;
					string text = writer.LookupPrefix(property.GetXamlNamespaces(), out ns);
					if (text == null || writer.IsShadowed(ns, text))
					{
						writer.currentState = XamlXmlWriter.InRecord.State;
						writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
						writer.currentState.WriteStartMember(writer, property);
						return;
					}
				}
				writer.CheckMemberForUniqueness(property);
				writer.namespaceScopes.Push(new XamlXmlWriter.Frame
				{
					AllocatingNodeType = XamlNodeType.StartMember,
					Type = writer.namespaceScopes.Peek().Type,
					Member = property
				});
				XamlType type2 = writer.namespaceScopes.Peek().Type;
				if (property == XamlLanguage.PositionalParameters)
				{
					writer.namespaceScopes.Pop();
					if (type2 != null && type2.ConstructionRequiresArguments)
					{
						throw new XamlXmlWriterException(SR.Get("ExpandPositionalParametersinTypeWithNoDefaultConstructor"));
					}
					writer.ppStateInfo.ReturnState = XamlXmlWriter.InRecordTryAttributes.State;
					writer.currentState = XamlXmlWriter.ExpandPositionalParameters.State;
					return;
				}
				else
				{
					if (XamlXmlWriter.IsImplicit(property))
					{
						writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
						writer.currentState = XamlXmlWriter.InMember.State;
						return;
					}
					if (property == type2.ContentProperty)
					{
						writer.currentState = XamlXmlWriter.TryContentPropertyInTryAttributesState.State;
						return;
					}
					if (property.IsDirective && property.Type != null && (property.Type.IsCollection || property.Type.IsDictionary))
					{
						writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
						XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
						writer.currentState = XamlXmlWriter.InMember.State;
						return;
					}
					writer.currentState = XamlXmlWriter.InMemberTryAttributes.State;
					return;
				}
			}

			// Token: 0x06000C8B RID: 3211 RVA: 0x00042A93 File Offset: 0x00041893
			public override void WriteEndObject(XamlXmlWriter writer)
			{
				writer.currentState = XamlXmlWriter.InRecord.State;
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				writer.currentState.WriteEndObject(writer);
			}

			// Token: 0x0400055B RID: 1371
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InRecordTryAttributes();
		}

		// Token: 0x0200011A RID: 282
		private class InMember : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C8D RID: 3213 RVA: 0x00042562 File Offset: 0x00041362
			private InMember()
			{
			}

			// Token: 0x1700037B RID: 891
			// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00042ABF File Offset: 0x000418BF
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMember.state;
				}
			}

			// Token: 0x06000C8F RID: 3215 RVA: 0x00042AC8 File Offset: 0x000418C8
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				if (writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.StartObject && writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.GetObject)
				{
					writer.namespaceScopes.Push(new XamlXmlWriter.Frame
					{
						AllocatingNodeType = XamlNodeType.StartObject
					});
				}
				writer.AssignNamespacePrefix(namespaceDeclaration.Namespace, namespaceDeclaration.Prefix);
			}

			// Token: 0x06000C90 RID: 3216 RVA: 0x00042B24 File Offset: 0x00041924
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Peek();
				if (frame.AllocatingNodeType != XamlNodeType.StartMember)
				{
					throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
					{
						"WriteValue"
					}));
				}
				if (frame.Member.DeclaringType == XamlLanguage.XData)
				{
					writer.output.WriteRaw(value);
					writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
				}
				else if (XamlXmlWriter.HasSignificantWhitespace(value))
				{
					XamlType containingXamlType = XamlXmlWriter.GetContainingXamlType(writer);
					if (containingXamlType != null && !containingXamlType.IsWhitespaceSignificantCollection)
					{
						this.WriteXmlSpaceOrThrow(writer, value);
						writer.output.WriteValue(value);
						writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
					}
					else if (XamlXmlWriter.ContainsConsecutiveInnerSpaces(value) || XamlXmlWriter.ContainsWhitespaceThatIsNotSpace(value))
					{
						if (!writer.isFirstElementOfWhitespaceSignificantCollection)
						{
							throw new InvalidOperationException(SR.Get("WhiteSpaceInCollection", new object[]
							{
								value,
								containingXamlType.Name
							}));
						}
						this.WriteXmlSpaceOrThrow(writer, value);
						writer.output.WriteValue(value);
						writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
					}
					else
					{
						if (XamlXmlWriter.ContainsLeadingSpace(value) && writer.isFirstElementOfWhitespaceSignificantCollection)
						{
							this.WriteXmlSpaceOrThrow(writer, value);
							writer.output.WriteValue(value);
							writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
						}
						if (XamlXmlWriter.ContainsTrailingSpace(value))
						{
							writer.deferredValue = value;
							writer.currentState = XamlXmlWriter.InMemberAfterValueWithSignificantWhitespace.State;
						}
						else
						{
							writer.output.WriteValue(value);
							writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
						}
					}
				}
				else
				{
					writer.output.WriteValue(value);
					writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
				}
				if (writer.currentState != XamlXmlWriter.InMemberAfterValueWithSignificantWhitespace.State)
				{
					writer.isFirstElementOfWhitespaceSignificantCollection = false;
				}
			}

			// Token: 0x06000C91 RID: 3217 RVA: 0x00042CCC File Offset: 0x00041ACC
			private void WriteXmlSpaceOrThrow(XamlXmlWriter writer, string value)
			{
				XamlXmlWriter.Frame frame = this.FindFrameWithXmlSpacePreserve(writer);
				if (frame.AllocatingNodeType == XamlNodeType.StartMember)
				{
					throw new XamlXmlWriterException(SR.Get("CannotWriteXmlSpacePreserveOnMember", new object[]
					{
						frame.Member,
						value
					}));
				}
				XamlXmlWriter.WriteXmlSpace(writer);
			}

			// Token: 0x06000C92 RID: 3218 RVA: 0x00042D14 File Offset: 0x00041B14
			private XamlXmlWriter.Frame FindFrameWithXmlSpacePreserve(XamlXmlWriter writer)
			{
				Stack<XamlXmlWriter.Frame>.Enumerator enumerator = writer.namespaceScopes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					XamlXmlWriter.Frame frame = enumerator.Current;
					if (frame.AllocatingNodeType != XamlNodeType.GetObject && (frame.AllocatingNodeType != XamlNodeType.StartMember || (!frame.IsContent && !XamlXmlWriter.IsImplicit(frame.Member))))
					{
						break;
					}
				}
				return enumerator.Current;
			}

			// Token: 0x06000C93 RID: 3219 RVA: 0x00042D70 File Offset: 0x00041B70
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				if (writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.StartObject && writer.namespaceScopes.Peek().AllocatingNodeType != XamlNodeType.GetObject)
				{
					writer.namespaceScopes.Push(new XamlXmlWriter.Frame
					{
						AllocatingNodeType = (isObjectFromMember ? XamlNodeType.GetObject : XamlNodeType.StartObject)
					});
				}
				writer.namespaceScopes.Peek().Type = type;
				writer.namespaceScopes.Peek().IsObjectFromMember = isObjectFromMember;
				writer.isFirstElementOfWhitespaceSignificantCollection = false;
				if (!isObjectFromMember)
				{
					XamlXmlWriter.WriterState.WriteStartElementForObject(writer, type);
					writer.currentState = XamlXmlWriter.InRecordTryAttributes.State;
					return;
				}
				if (!writer.namespaceScopes.Peek().IsEmpty())
				{
					throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteObjectNotSupportedInCurrentState"));
				}
				XamlXmlWriter.Frame item = writer.namespaceScopes.Pop();
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Peek();
				writer.namespaceScopes.Push(item);
				if (frame.AllocatingNodeType == XamlNodeType.StartMember)
				{
					XamlType type2 = frame.Member.Type;
					if (type2 != null && !type2.IsCollection && !type2.IsDictionary)
					{
						throw new InvalidOperationException(SR.Get("XamlXmlWriterIsObjectFromMemberSetForArraysOrNonCollections"));
					}
				}
				writer.currentState = XamlXmlWriter.InRecord.State;
			}

			// Token: 0x0400055C RID: 1372
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMember();
		}

		// Token: 0x0200011B RID: 283
		private class InMemberAfterValue : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C95 RID: 3221 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberAfterValue()
			{
			}

			// Token: 0x1700037C RID: 892
			// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00042E9D File Offset: 0x00041C9D
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberAfterValue.state;
				}
			}

			// Token: 0x06000C97 RID: 3223 RVA: 0x00042EA4 File Offset: 0x00041CA4
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000C98 RID: 3224 RVA: 0x00042EC0 File Offset: 0x00041CC0
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				XamlXmlWriter.Frame frame = writer.namespaceScopes.Pop();
				if (!XamlXmlWriter.IsImplicit(frame.Member) && !frame.IsContent)
				{
					writer.output.WriteEndElement();
				}
				writer.currentState = XamlXmlWriter.InRecord.State;
			}

			// Token: 0x06000C99 RID: 3225 RVA: 0x00042F04 File Offset: 0x00041D04
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x0400055D RID: 1373
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberAfterValue();
		}

		// Token: 0x0200011C RID: 284
		private class InMemberAfterValueWithSignificantWhitespace : XamlXmlWriter.WriterState
		{
			// Token: 0x06000C9B RID: 3227 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberAfterValueWithSignificantWhitespace()
			{
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x06000C9C RID: 3228 RVA: 0x00042F2B File Offset: 0x00041D2B
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberAfterValueWithSignificantWhitespace.state;
				}
			}

			// Token: 0x06000C9D RID: 3229 RVA: 0x00042F32 File Offset: 0x00041D32
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000C9E RID: 3230 RVA: 0x00042F4C File Offset: 0x00041D4C
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				if (writer.isFirstElementOfWhitespaceSignificantCollection)
				{
					XamlXmlWriter.WriteXmlSpace(writer);
					writer.output.WriteValue(writer.deferredValue);
					writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
					writer.currentState.WriteEndMember(writer);
					writer.isFirstElementOfWhitespaceSignificantCollection = false;
					return;
				}
				XamlType containingXamlType = XamlXmlWriter.GetContainingXamlType(writer);
				throw new InvalidOperationException(SR.Get("WhiteSpaceInCollection", new object[]
				{
					writer.deferredValue,
					containingXamlType.Name
				}));
			}

			// Token: 0x06000C9F RID: 3231 RVA: 0x00042FC5 File Offset: 0x00041DC5
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.output.WriteValue(writer.deferredValue);
				writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x0400055E RID: 1374
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberAfterValueWithSignificantWhitespace();
		}

		// Token: 0x0200011D RID: 285
		private class InMemberAfterEndObject : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CA1 RID: 3233 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberAfterEndObject()
			{
			}

			// Token: 0x1700037E RID: 894
			// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00042FFD File Offset: 0x00041DFD
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberAfterEndObject.state;
				}
			}

			// Token: 0x06000CA3 RID: 3235 RVA: 0x00042EA4 File Offset: 0x00041CA4
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000CA4 RID: 3236 RVA: 0x00043004 File Offset: 0x00041E04
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteValue(writer, value);
			}

			// Token: 0x06000CA5 RID: 3237 RVA: 0x0004301E File Offset: 0x00041E1E
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				writer.currentState = XamlXmlWriter.InMemberAfterValue.State;
				writer.currentState.WriteEndMember(writer);
			}

			// Token: 0x06000CA6 RID: 3238 RVA: 0x00042F04 File Offset: 0x00041D04
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x0400055F RID: 1375
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberAfterEndObject();
		}

		// Token: 0x0200011E RID: 286
		private class InMemberAttributedMember : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CA8 RID: 3240 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberAttributedMember()
			{
			}

			// Token: 0x1700037F RID: 895
			// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00043043 File Offset: 0x00041E43
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberAttributedMember.state;
				}
			}

			// Token: 0x06000CAA RID: 3242 RVA: 0x0004304C File Offset: 0x00041E4C
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				XamlXmlWriter.WriterState.WriteMemberAsAttribute(writer);
				if (!writer.deferredValueIsME && XamlXmlWriter.StringStartsWithCurly(writer.deferredValue))
				{
					writer.output.WriteValue("{}" + writer.deferredValue);
				}
				else
				{
					writer.output.WriteValue(writer.deferredValue);
				}
				writer.namespaceScopes.Pop();
				writer.output.WriteEndAttribute();
				writer.currentState = XamlXmlWriter.InRecordTryAttributes.State;
			}

			// Token: 0x04000560 RID: 1376
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberAttributedMember();
		}

		// Token: 0x0200011F RID: 287
		private class InMemberTryAttributes : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CAC RID: 3244 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberTryAttributes()
			{
			}

			// Token: 0x17000380 RID: 896
			// (get) Token: 0x06000CAD RID: 3245 RVA: 0x000430D0 File Offset: 0x00041ED0
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberTryAttributes.state;
				}
			}

			// Token: 0x06000CAE RID: 3246 RVA: 0x000430D7 File Offset: 0x00041ED7
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000CAF RID: 3247 RVA: 0x000430FE File Offset: 0x00041EFE
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				writer.deferredValue = value;
				writer.deferredValueIsME = false;
				writer.currentState = XamlXmlWriter.InMemberTryAttributesAfterValue.State;
				writer.isFirstElementOfWhitespaceSignificantCollection = false;
			}

			// Token: 0x06000CB0 RID: 3248 RVA: 0x00043120 File Offset: 0x00041F20
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				if (type != null && type.IsMarkupExtension && !type.IsGeneric)
				{
					writer.meWriter.Reset();
					writer.meNodesStack.Push(new List<XamlNode>());
					writer.currentState = XamlXmlWriter.TryCurlyForm.State;
					writer.currentState.WriteObject(writer, type, isObjectFromMember);
				}
				else
				{
					writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
					XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
					writer.currentState = XamlXmlWriter.InMember.State;
					writer.currentState.WriteObject(writer, type, isObjectFromMember);
				}
				writer.isFirstElementOfWhitespaceSignificantCollection = false;
			}

			// Token: 0x04000561 RID: 1377
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberTryAttributes();
		}

		// Token: 0x02000120 RID: 288
		private class InMemberTryAttributesAfterValue : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CB2 RID: 3250 RVA: 0x00042562 File Offset: 0x00041362
			private InMemberTryAttributesAfterValue()
			{
			}

			// Token: 0x17000381 RID: 897
			// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x000431B5 File Offset: 0x00041FB5
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.InMemberTryAttributesAfterValue.state;
				}
			}

			// Token: 0x06000CB4 RID: 3252 RVA: 0x000431BC File Offset: 0x00041FBC
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
				writer.output.WriteValue(writer.deferredValue);
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000CB5 RID: 3253 RVA: 0x000431F4 File Offset: 0x00041FF4
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				writer.currentState = XamlXmlWriter.InMemberAttributedMember.State;
				writer.currentState.WriteEndMember(writer);
			}

			// Token: 0x06000CB6 RID: 3254 RVA: 0x0004320D File Offset: 0x0004200D
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
				writer.output.WriteValue(writer.deferredValue);
				writer.isFirstElementOfWhitespaceSignificantCollection = false;
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x04000562 RID: 1378
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.InMemberTryAttributesAfterValue();
		}

		// Token: 0x02000121 RID: 289
		private class TryContentProperty : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CB8 RID: 3256 RVA: 0x00042562 File Offset: 0x00041362
			private TryContentProperty()
			{
			}

			// Token: 0x17000382 RID: 898
			// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x00043259 File Offset: 0x00042059
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.TryContentProperty.state;
				}
			}

			// Token: 0x06000CBA RID: 3258 RVA: 0x00043260 File Offset: 0x00042060
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.namespaceScopes.Peek().IsContent = true;
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000CBB RID: 3259 RVA: 0x0004328C File Offset: 0x0004208C
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				XamlMember member = writer.namespaceScopes.Peek().Member;
				if (XamlLanguage.String.CanAssignTo(member.Type))
				{
					writer.namespaceScopes.Peek().IsContent = true;
				}
				else
				{
					writer.namespaceScopes.Peek().IsContent = false;
					XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
				}
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteValue(writer, value);
			}

			// Token: 0x06000CBC RID: 3260 RVA: 0x000432FE File Offset: 0x000420FE
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.namespaceScopes.Peek().IsContent = true;
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x04000563 RID: 1379
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.TryContentProperty();
		}

		// Token: 0x02000122 RID: 290
		private class TryContentPropertyInTryAttributesState : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CBE RID: 3262 RVA: 0x00042562 File Offset: 0x00041362
			private TryContentPropertyInTryAttributesState()
			{
			}

			// Token: 0x17000383 RID: 899
			// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00043336 File Offset: 0x00042136
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.TryContentPropertyInTryAttributesState.state;
				}
			}

			// Token: 0x06000CC0 RID: 3264 RVA: 0x0004333D File Offset: 0x0004213D
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.namespaceScopes.Peek().IsContent = true;
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteNamespace(writer, namespaceDeclaration);
			}

			// Token: 0x06000CC1 RID: 3265 RVA: 0x00043370 File Offset: 0x00042170
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				XamlMember member = writer.namespaceScopes.Peek().Member;
				if (XamlLanguage.String.CanAssignTo(member.Type) && !string.IsNullOrEmpty(value))
				{
					writer.namespaceScopes.Peek().IsContent = true;
					writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
					writer.currentState = XamlXmlWriter.InMember.State;
					writer.currentState.WriteValue(writer, value);
					return;
				}
				writer.namespaceScopes.Peek().IsContent = false;
				writer.currentState = XamlXmlWriter.InMemberTryAttributes.State;
				writer.currentState.WriteValue(writer, value);
			}

			// Token: 0x06000CC2 RID: 3266 RVA: 0x00043402 File Offset: 0x00042202
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				writer.namespaceScopes.Peek().IsContent = true;
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				writer.currentState = XamlXmlWriter.InMember.State;
				writer.currentState.WriteObject(writer, type, isObjectFromMember);
			}

			// Token: 0x04000564 RID: 1380
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.TryContentPropertyInTryAttributesState();
		}

		// Token: 0x02000123 RID: 291
		private class TryCurlyForm : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CC4 RID: 3268 RVA: 0x00042562 File Offset: 0x00041362
			private TryCurlyForm()
			{
			}

			// Token: 0x17000384 RID: 900
			// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00043441 File Offset: 0x00042241
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.TryCurlyForm.state;
				}
			}

			// Token: 0x06000CC6 RID: 3270 RVA: 0x00043448 File Offset: 0x00042248
			private void WriteNodesInXmlForm(XamlXmlWriter writer)
			{
				writer.WriteDeferredNamespaces(XamlNodeType.StartObject);
				XamlXmlWriter.WriterState.WriteMemberAsElement(writer);
				writer.currentState = XamlXmlWriter.InMember.State;
				foreach (XamlNode node in writer.meNodesStack.Pop())
				{
					writer.currentState.WriteNode(writer, node);
				}
			}

			// Token: 0x06000CC7 RID: 3271 RVA: 0x000434C0 File Offset: 0x000422C0
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				if (!isObjectFromMember)
				{
					writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.StartObject, type));
					writer.meWriter.WriteStartObject(type);
				}
				else
				{
					writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.GetObject));
					writer.meWriter.WriteGetObject();
				}
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
			}

			// Token: 0x06000CC8 RID: 3272 RVA: 0x0004352C File Offset: 0x0004232C
			public override void WriteEndObject(XamlXmlWriter writer)
			{
				writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.EndObject));
				writer.meWriter.WriteEndObject();
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
				if (writer.meWriter.MarkupExtensionString != null)
				{
					writer.meNodesStack.Pop();
					writer.deferredValue = writer.meWriter.MarkupExtensionString;
					writer.deferredValueIsME = true;
					writer.currentState = XamlXmlWriter.InMemberTryAttributesAfterValue.State;
				}
			}

			// Token: 0x06000CC9 RID: 3273 RVA: 0x000435AA File Offset: 0x000423AA
			public override void WriteStartMember(XamlXmlWriter writer, XamlMember property)
			{
				writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.StartMember, property));
				writer.meWriter.WriteStartMember(property);
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
			}

			// Token: 0x06000CCA RID: 3274 RVA: 0x000435E3 File Offset: 0x000423E3
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.EndMember));
				writer.meWriter.WriteEndMember();
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
			}

			// Token: 0x06000CCB RID: 3275 RVA: 0x0004361A File Offset: 0x0004241A
			public override void WriteNamespace(XamlXmlWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.NamespaceDeclaration, namespaceDeclaration));
				writer.meWriter.WriteNamespace(namespaceDeclaration);
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
			}

			// Token: 0x06000CCC RID: 3276 RVA: 0x00043653 File Offset: 0x00042453
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				writer.meNodesStack.Peek().Add(new XamlNode(XamlNodeType.Value, value));
				writer.meWriter.WriteValue(value);
				if (writer.meWriter.Failed)
				{
					this.WriteNodesInXmlForm(writer);
				}
			}

			// Token: 0x04000565 RID: 1381
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.TryCurlyForm();
		}

		// Token: 0x02000124 RID: 292
		private class ExpandPositionalParameters : XamlXmlWriter.WriterState
		{
			// Token: 0x06000CCE RID: 3278 RVA: 0x00042562 File Offset: 0x00041362
			private ExpandPositionalParameters()
			{
			}

			// Token: 0x17000385 RID: 901
			// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00043698 File Offset: 0x00042498
			public static XamlXmlWriter.WriterState State
			{
				get
				{
					return XamlXmlWriter.ExpandPositionalParameters.state;
				}
			}

			// Token: 0x06000CD0 RID: 3280 RVA: 0x000436A0 File Offset: 0x000424A0
			private void ExpandPositionalParametersIntoProperties(XamlXmlWriter writer)
			{
				XamlType type = writer.namespaceScopes.Peek().Type;
				if (type.UnderlyingType == null)
				{
					throw new XamlXmlWriterException(SR.Get("ExpandPositionalParametersWithoutUnderlyingType", new object[]
					{
						type.GetQualifiedName()
					}));
				}
				int count = writer.ppStateInfo.NodesList.Count;
				ParameterInfo[] parametersInfo = this.GetParametersInfo(type, count);
				List<XamlMember> allPropertiesWithCAA = this.GetAllPropertiesWithCAA(type);
				if (parametersInfo.Length != allPropertiesWithCAA.Count)
				{
					throw new XamlXmlWriterException(SR.Get("ConstructorNotFoundForGivenPositionalParameters"));
				}
				for (int i = 0; i < parametersInfo.Length; i++)
				{
					ParameterInfo parameterInfo = parametersInfo[i];
					XamlMember xamlMember = null;
					foreach (XamlMember xamlMember2 in allPropertiesWithCAA)
					{
						if (xamlMember2.Type.UnderlyingType == parameterInfo.ParameterType && XamlObjectReader.GetConstructorArgument(xamlMember2) == parameterInfo.Name)
						{
							xamlMember = xamlMember2;
							break;
						}
					}
					if (xamlMember == null)
					{
						throw new XamlXmlWriterException(SR.Get("ConstructorNotFoundForGivenPositionalParameters"));
					}
					XamlMember member = type.GetMember(xamlMember.Name);
					if (member.IsReadOnly)
					{
						throw new XamlXmlWriterException(SR.Get("ExpandPositionalParametersWithReadOnlyProperties"));
					}
					writer.ppStateInfo.NodesList[i].Insert(0, new XamlNode(XamlNodeType.StartMember, member));
					writer.ppStateInfo.NodesList[i].Add(new XamlNode(XamlNodeType.EndMember));
				}
			}

			// Token: 0x06000CD1 RID: 3281 RVA: 0x0004383C File Offset: 0x0004263C
			private ParameterInfo[] GetParametersInfo(XamlType objectXamlType, int numOfParameters)
			{
				IList<XamlType> positionalParameters = objectXamlType.GetPositionalParameters(numOfParameters);
				if (positionalParameters == null)
				{
					throw new XamlXmlWriterException(SR.Get("ConstructorNotFoundForGivenPositionalParameters"));
				}
				Type[] array = new Type[numOfParameters];
				int num = 0;
				foreach (XamlType xamlType in positionalParameters)
				{
					Type underlyingType = xamlType.UnderlyingType;
					if (!(underlyingType != null))
					{
						throw new XamlXmlWriterException(SR.Get("ConstructorNotFoundForGivenPositionalParameters"));
					}
					array[num++] = underlyingType;
				}
				ConstructorInfo constructor = objectXamlType.GetConstructor(array);
				if (constructor == null)
				{
					throw new XamlXmlWriterException(SR.Get("ConstructorNotFoundForGivenPositionalParameters"));
				}
				return constructor.GetParameters();
			}

			// Token: 0x06000CD2 RID: 3282 RVA: 0x000438EC File Offset: 0x000426EC
			private List<XamlMember> GetAllPropertiesWithCAA(XamlType objectXamlType)
			{
				IEnumerable<XamlMember> allMembers = objectXamlType.GetAllMembers();
				ICollection<XamlMember> allExcludedReadOnlyMembers = objectXamlType.GetAllExcludedReadOnlyMembers();
				List<XamlMember> list = new List<XamlMember>();
				foreach (XamlMember xamlMember in allMembers)
				{
					if (!string.IsNullOrEmpty(XamlObjectReader.GetConstructorArgument(xamlMember)))
					{
						list.Add(xamlMember);
					}
				}
				foreach (XamlMember xamlMember2 in allExcludedReadOnlyMembers)
				{
					if (!string.IsNullOrEmpty(XamlObjectReader.GetConstructorArgument(xamlMember2)))
					{
						list.Add(xamlMember2);
					}
				}
				return list;
			}

			// Token: 0x06000CD3 RID: 3283 RVA: 0x0004399C File Offset: 0x0004279C
			private void WriteNodes(XamlXmlWriter writer)
			{
				List<List<XamlNode>> nodesList = writer.ppStateInfo.NodesList;
				writer.ppStateInfo.Reset();
				writer.currentState = writer.ppStateInfo.ReturnState;
				foreach (List<XamlNode> list in nodesList)
				{
					foreach (XamlNode node in list)
					{
						writer.currentState.WriteNode(writer, node);
					}
				}
			}

			// Token: 0x06000CD4 RID: 3284 RVA: 0x00043A4C File Offset: 0x0004284C
			private void ThrowIfFailed(bool fail, string operation)
			{
				if (fail)
				{
					throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
					{
						operation
					}));
				}
			}

			// Token: 0x06000CD5 RID: 3285 RVA: 0x00043A6C File Offset: 0x0004286C
			public override void WriteObject(XamlXmlWriter writer, XamlType type, bool isObjectFromMember)
			{
				if (!isObjectFromMember)
				{
					writer.ppStateInfo.Writer.WriteStartObject(type);
					this.ThrowIfFailed(writer.ppStateInfo.Writer.Failed, "WriteStartObject");
					XamlNode item = new XamlNode(XamlNodeType.StartObject, type);
					if (writer.ppStateInfo.CurrentDepth == 0)
					{
						writer.ppStateInfo.NodesList.Add(new List<XamlNode>
						{
							item
						});
					}
					else
					{
						writer.ppStateInfo.NodesList[writer.ppStateInfo.NodesList.Count - 1].Add(item);
					}
					XamlXmlWriter.PositionalParameterStateInfo ppStateInfo = writer.ppStateInfo;
					int currentDepth = ppStateInfo.CurrentDepth;
					ppStateInfo.CurrentDepth = currentDepth + 1;
					return;
				}
				throw new InvalidOperationException(SR.Get("XamlXmlWriterWriteNotSupportedInCurrentState", new object[]
				{
					"WriteGetObject"
				}));
			}

			// Token: 0x06000CD6 RID: 3286 RVA: 0x00043B3C File Offset: 0x0004293C
			public override void WriteEndObject(XamlXmlWriter writer)
			{
				writer.ppStateInfo.Writer.WriteEndObject();
				this.ThrowIfFailed(writer.ppStateInfo.Writer.Failed, "WriteEndObject");
				XamlNode item = new XamlNode(XamlNodeType.EndObject);
				writer.ppStateInfo.NodesList[writer.ppStateInfo.NodesList.Count - 1].Add(item);
				XamlXmlWriter.PositionalParameterStateInfo ppStateInfo = writer.ppStateInfo;
				int currentDepth = ppStateInfo.CurrentDepth;
				ppStateInfo.CurrentDepth = currentDepth - 1;
			}

			// Token: 0x06000CD7 RID: 3287 RVA: 0x00043BBC File Offset: 0x000429BC
			public override void WriteStartMember(XamlXmlWriter writer, XamlMember property)
			{
				writer.ppStateInfo.Writer.WriteStartMember(property);
				this.ThrowIfFailed(writer.ppStateInfo.Writer.Failed, "WriteStartMember");
				XamlNode item = new XamlNode(XamlNodeType.StartMember, property);
				if (writer.ppStateInfo.CurrentDepth == 0)
				{
					writer.ppStateInfo.NodesList.Add(new List<XamlNode>
					{
						item
					});
					return;
				}
				writer.ppStateInfo.NodesList[writer.ppStateInfo.NodesList.Count - 1].Add(item);
			}

			// Token: 0x06000CD8 RID: 3288 RVA: 0x00043C50 File Offset: 0x00042A50
			public override void WriteEndMember(XamlXmlWriter writer)
			{
				writer.ppStateInfo.Writer.WriteEndMember();
				this.ThrowIfFailed(writer.ppStateInfo.Writer.Failed, "WriteEndMember");
				if (writer.ppStateInfo.CurrentDepth == 0)
				{
					this.ExpandPositionalParametersIntoProperties(writer);
					this.WriteNodes(writer);
				}
			}

			// Token: 0x06000CD9 RID: 3289 RVA: 0x00043CA4 File Offset: 0x00042AA4
			public override void WriteValue(XamlXmlWriter writer, string value)
			{
				writer.ppStateInfo.Writer.WriteValue(value);
				this.ThrowIfFailed(writer.ppStateInfo.Writer.Failed, "WriteValue");
				XamlNode item = new XamlNode(XamlNodeType.Value, value);
				if (writer.ppStateInfo.CurrentDepth == 0)
				{
					writer.ppStateInfo.NodesList.Add(new List<XamlNode>
					{
						item
					});
					return;
				}
				writer.ppStateInfo.NodesList[writer.ppStateInfo.NodesList.Count - 1].Add(item);
			}

			// Token: 0x04000566 RID: 1382
			private static XamlXmlWriter.WriterState state = new XamlXmlWriter.ExpandPositionalParameters();
		}

		// Token: 0x02000125 RID: 293
		private class PositionalParameterStateInfo
		{
			// Token: 0x06000CDB RID: 3291 RVA: 0x00043D44 File Offset: 0x00042B44
			public PositionalParameterStateInfo(XamlXmlWriter xamlXmlWriter)
			{
				this.Writer = new XamlMarkupExtensionWriter(xamlXmlWriter, new XamlMarkupExtensionWriterSettings
				{
					ContinueWritingWhenPrefixIsNotFound = true
				});
				this.Reset();
			}

			// Token: 0x17000386 RID: 902
			// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00043D6A File Offset: 0x00042B6A
			// (set) Token: 0x06000CDD RID: 3293 RVA: 0x00043D72 File Offset: 0x00042B72
			public List<List<XamlNode>> NodesList { get; set; }

			// Token: 0x17000387 RID: 903
			// (get) Token: 0x06000CDE RID: 3294 RVA: 0x00043D7B File Offset: 0x00042B7B
			// (set) Token: 0x06000CDF RID: 3295 RVA: 0x00043D83 File Offset: 0x00042B83
			public XamlMarkupExtensionWriter Writer { get; set; }

			// Token: 0x17000388 RID: 904
			// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00043D8C File Offset: 0x00042B8C
			// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x00043D94 File Offset: 0x00042B94
			public int CurrentDepth { get; set; }

			// Token: 0x17000389 RID: 905
			// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00043D9D File Offset: 0x00042B9D
			// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00043DA5 File Offset: 0x00042BA5
			public XamlXmlWriter.WriterState ReturnState { get; set; }

			// Token: 0x06000CE4 RID: 3300 RVA: 0x00043DAE File Offset: 0x00042BAE
			public void Reset()
			{
				this.NodesList = new List<List<XamlNode>>();
				this.Writer.Reset();
				this.Writer.WriteStartObject(XamlLanguage.MarkupExtension);
				this.Writer.WriteStartMember(XamlLanguage.PositionalParameters);
				this.CurrentDepth = 0;
			}
		}
	}
}
