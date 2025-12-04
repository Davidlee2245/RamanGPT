using System;
using System.Collections.Generic;
using System.Text;

namespace System.Xaml
{
	// Token: 0x02000044 RID: 68
	internal class XamlMarkupExtensionWriter : XamlWriter
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00021DB6 File Offset: 0x00020BB6
		public XamlMarkupExtensionWriter(XamlXmlWriter xamlXmlWriter)
		{
			this.Initialize(xamlXmlWriter);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00021DC5 File Offset: 0x00020BC5
		public XamlMarkupExtensionWriter(XamlXmlWriter xamlXmlWriter, XamlMarkupExtensionWriterSettings meSettings)
		{
			this.meSettings = meSettings;
			this.Initialize(xamlXmlWriter);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00021DDC File Offset: 0x00020BDC
		private void Initialize(XamlXmlWriter xamlXmlWriter)
		{
			this.xamlXmlWriter = xamlXmlWriter;
			this.settings = xamlXmlWriter.Settings;
			this.meSettings = (this.meSettings ?? new XamlMarkupExtensionWriterSettings());
			this.currentState = XamlMarkupExtensionWriter.Start.State;
			this.sb = new StringBuilder();
			this.nodes = new Stack<XamlMarkupExtensionWriter.Node>();
			this.failed = false;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00021E39 File Offset: 0x00020C39
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00021E42 File Offset: 0x00020C42
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this.xamlXmlWriter.SchemaContext;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00021E4F File Offset: 0x00020C4F
		public void Reset()
		{
			this.currentState = XamlMarkupExtensionWriter.Start.State;
			this.sb = new StringBuilder();
			this.nodes.Clear();
			this.failed = false;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00021E79 File Offset: 0x00020C79
		public string MarkupExtensionString
		{
			get
			{
				if (this.nodes.Count == 0)
				{
					return this.sb.ToString();
				}
				return null;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00021E95 File Offset: 0x00020C95
		public bool Failed
		{
			get
			{
				return this.failed;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00021EA0 File Offset: 0x00020CA0
		private string LookupPrefix(XamlType type)
		{
			string text2;
			string text = this.xamlXmlWriter.LookupPrefix(type.GetXamlNamespaces(), out text2);
			if (text == null && !this.meSettings.ContinueWritingWhenPrefixIsNotFound)
			{
				this.failed = true;
				return string.Empty;
			}
			return text;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00021EE0 File Offset: 0x00020CE0
		private string LookupPrefix(XamlMember property)
		{
			string text2;
			string text = this.xamlXmlWriter.LookupPrefix(property.GetXamlNamespaces(), out text2);
			if (text == null && !this.meSettings.ContinueWritingWhenPrefixIsNotFound)
			{
				this.failed = true;
				return string.Empty;
			}
			return text;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00021F20 File Offset: 0x00020D20
		private void CheckMemberForUniqueness(XamlMarkupExtensionWriter.Node objectNode, XamlMember property)
		{
			if (!this.settings.AssumeValidInput)
			{
				if (objectNode.Members == null)
				{
					objectNode.Members = new XamlPropertySet();
				}
				else if (objectNode.Members.Contains(property))
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterDuplicateMember", new object[]
					{
						property.Name
					}));
				}
				objectNode.Members.Add(property);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00021F88 File Offset: 0x00020D88
		public override void WriteStartObject(XamlType type)
		{
			this.currentState.WriteStartObject(this, type);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00021F97 File Offset: 0x00020D97
		public override void WriteGetObject()
		{
			this.currentState.WriteGetObject(this);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00021FA5 File Offset: 0x00020DA5
		public override void WriteEndObject()
		{
			this.currentState.WriteEndObject(this);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00021FB3 File Offset: 0x00020DB3
		public override void WriteStartMember(XamlMember property)
		{
			this.currentState.WriteStartMember(this, property);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00021FC2 File Offset: 0x00020DC2
		public override void WriteEndMember()
		{
			this.currentState.WriteEndMember(this);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00021FD0 File Offset: 0x00020DD0
		public override void WriteNamespace(NamespaceDeclaration namespaceDeclaration)
		{
			this.currentState.WriteNamespace(this, namespaceDeclaration);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00021FE0 File Offset: 0x00020DE0
		public override void WriteValue(object value)
		{
			string text = value as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("XamlMarkupExtensionWriterCannotWriteNonstringValue"));
			}
			this.currentState.WriteValue(this, text);
		}

		// Token: 0x0400025C RID: 604
		private StringBuilder sb;

		// Token: 0x0400025D RID: 605
		private Stack<XamlMarkupExtensionWriter.Node> nodes;

		// Token: 0x0400025E RID: 606
		private XamlMarkupExtensionWriter.WriterState currentState;

		// Token: 0x0400025F RID: 607
		private XamlXmlWriter xamlXmlWriter;

		// Token: 0x04000260 RID: 608
		private XamlXmlWriterSettings settings;

		// Token: 0x04000261 RID: 609
		private XamlMarkupExtensionWriterSettings meSettings;

		// Token: 0x04000262 RID: 610
		private bool failed;

		// Token: 0x020000F0 RID: 240
		private class Node
		{
			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0003DBD4 File Offset: 0x0003C9D4
			// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0003DBDC File Offset: 0x0003C9DC
			public XamlMember XamlProperty { get; set; }

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0003DBE5 File Offset: 0x0003C9E5
			// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0003DBED File Offset: 0x0003C9ED
			public XamlPropertySet Members { get; set; }

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0003DBF6 File Offset: 0x0003C9F6
			// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0003DBFE File Offset: 0x0003C9FE
			public XamlNodeType NodeType { get; set; }

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0003DC07 File Offset: 0x0003CA07
			// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0003DC0F File Offset: 0x0003CA0F
			public XamlType XamlType { get; set; }
		}

		// Token: 0x020000F1 RID: 241
		private abstract class WriterState
		{
			// Token: 0x06000B4E RID: 2894 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteStartObject(XamlMarkupExtensionWriter writer, XamlType type)
			{
				writer.failed = true;
			}

			// Token: 0x06000B4F RID: 2895 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteGetObject(XamlMarkupExtensionWriter writer)
			{
				writer.failed = true;
			}

			// Token: 0x06000B50 RID: 2896 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteEndObject(XamlMarkupExtensionWriter writer)
			{
				writer.failed = true;
			}

			// Token: 0x06000B51 RID: 2897 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteStartMember(XamlMarkupExtensionWriter writer, XamlMember property)
			{
				writer.failed = true;
			}

			// Token: 0x06000B52 RID: 2898 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteEndMember(XamlMarkupExtensionWriter writer)
			{
				writer.failed = true;
			}

			// Token: 0x06000B53 RID: 2899 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteValue(XamlMarkupExtensionWriter writer, string value)
			{
				writer.failed = true;
			}

			// Token: 0x06000B54 RID: 2900 RVA: 0x0003DC18 File Offset: 0x0003CA18
			public virtual void WriteNamespace(XamlMarkupExtensionWriter writer, NamespaceDeclaration namespaceDeclaration)
			{
				writer.failed = true;
			}

			// Token: 0x06000B55 RID: 2901 RVA: 0x0003DC21 File Offset: 0x0003CA21
			protected static bool ContainCharacterToEscape(string s)
			{
				return s.IndexOfAny(XamlMarkupExtensionWriter.WriterState.specialChars) >= 0;
			}

			// Token: 0x06000B56 RID: 2902 RVA: 0x0003DC34 File Offset: 0x0003CA34
			protected static string FormatStringInCorrectSyntax(string s)
			{
				StringBuilder stringBuilder = new StringBuilder("\"");
				for (int i = 0; i < s.Length; i++)
				{
					if (s[i] == '\\' || s[i] == '"')
					{
						stringBuilder.Append("\\");
					}
					stringBuilder.Append(s[i]);
				}
				stringBuilder.Append("\"");
				return stringBuilder.ToString();
			}

			// Token: 0x06000B57 RID: 2903 RVA: 0x0003DC9F File Offset: 0x0003CA9F
			protected void WritePrefix(XamlMarkupExtensionWriter writer, string prefix)
			{
				if (!string.IsNullOrEmpty(prefix))
				{
					writer.sb.Append(prefix);
					writer.sb.Append(":");
				}
			}

			// Token: 0x06000B58 RID: 2904 RVA: 0x0003DCC7 File Offset: 0x0003CAC7
			public void WriteString(XamlMarkupExtensionWriter writer, string value)
			{
				if (XamlMarkupExtensionWriter.WriterState.ContainCharacterToEscape(value) || value.Length == 0)
				{
					value = XamlMarkupExtensionWriter.WriterState.FormatStringInCorrectSyntax(value);
				}
				writer.sb.Append(value);
			}

			// Token: 0x04000512 RID: 1298
			private static char[] specialChars = new char[]
			{
				'\'',
				'"',
				',',
				'=',
				'{',
				'}',
				'\\',
				' '
			};
		}

		// Token: 0x020000F2 RID: 242
		private class Start : XamlMarkupExtensionWriter.WriterState
		{
			// Token: 0x06000B5B RID: 2907 RVA: 0x0003DD06 File Offset: 0x0003CB06
			private Start()
			{
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0003DD0E File Offset: 0x0003CB0E
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.Start.state;
				}
			}

			// Token: 0x06000B5D RID: 2909 RVA: 0x0003DD18 File Offset: 0x0003CB18
			public override void WriteStartObject(XamlMarkupExtensionWriter writer, XamlType type)
			{
				writer.Reset();
				string prefix = writer.LookupPrefix(type);
				writer.sb.Append("{");
				base.WritePrefix(writer, prefix);
				writer.sb.Append(XamlXmlWriter.GetTypeName(type));
				writer.nodes.Push(new XamlMarkupExtensionWriter.Node
				{
					NodeType = XamlNodeType.StartObject,
					XamlType = type
				});
				writer.currentState = XamlMarkupExtensionWriter.InObjectBeforeMember.State;
			}

			// Token: 0x04000513 RID: 1299
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.Start();
		}

		// Token: 0x020000F3 RID: 243
		private abstract class InObject : XamlMarkupExtensionWriter.WriterState
		{
			// Token: 0x17000340 RID: 832
			// (get) Token: 0x06000B60 RID: 2912
			public abstract string Delimiter { get; }

			// Token: 0x06000B61 RID: 2913 RVA: 0x0003DD94 File Offset: 0x0003CB94
			public override void WriteEndObject(XamlMarkupExtensionWriter writer)
			{
				if (writer.nodes.Count == 0)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				if (writer.nodes.Pop().NodeType != XamlNodeType.StartObject)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				writer.sb.Append("}");
				if (writer.nodes.Count == 0)
				{
					writer.currentState = XamlMarkupExtensionWriter.Start.State;
					return;
				}
				XamlMarkupExtensionWriter.Node node = writer.nodes.Peek();
				if (node.NodeType != XamlNodeType.StartMember)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				if (node.XamlProperty == XamlLanguage.PositionalParameters)
				{
					writer.currentState = XamlMarkupExtensionWriter.InPositionalParametersAfterValue.State;
					return;
				}
				writer.currentState = XamlMarkupExtensionWriter.InMemberAfterValueOrEndObject.State;
			}

			// Token: 0x06000B62 RID: 2914 RVA: 0x0003DE58 File Offset: 0x0003CC58
			protected void UpdateStack(XamlMarkupExtensionWriter writer, XamlMember property)
			{
				if (writer.nodes.Count == 0)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				XamlMarkupExtensionWriter.Node node = writer.nodes.Peek();
				if (node.NodeType != XamlNodeType.StartObject)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				writer.CheckMemberForUniqueness(node, property);
				writer.nodes.Push(new XamlMarkupExtensionWriter.Node
				{
					NodeType = XamlNodeType.StartMember,
					XamlType = node.XamlType,
					XamlProperty = property
				});
			}

			// Token: 0x06000B63 RID: 2915 RVA: 0x0003DEDC File Offset: 0x0003CCDC
			protected void WriteNonPositionalParameterMember(XamlMarkupExtensionWriter writer, XamlMember property)
			{
				if (XamlXmlWriter.IsImplicit(property) || (property.IsDirective && (property.Type.IsCollection || property.Type.IsDictionary)))
				{
					writer.failed = true;
					return;
				}
				if (property.IsDirective)
				{
					writer.sb.Append(this.Delimiter);
					base.WritePrefix(writer, writer.LookupPrefix(property));
					writer.sb.Append(property.Name);
				}
				else if (property.IsAttachable)
				{
					writer.sb.Append(this.Delimiter);
					base.WritePrefix(writer, writer.LookupPrefix(property));
					string value = property.DeclaringType.Name + "." + property.Name;
					writer.sb.Append(value);
				}
				else
				{
					writer.sb.Append(this.Delimiter);
					writer.sb.Append(property.Name);
				}
				writer.sb.Append("=");
				writer.currentState = XamlMarkupExtensionWriter.InMember.State;
			}
		}

		// Token: 0x020000F4 RID: 244
		private class InObjectBeforeMember : XamlMarkupExtensionWriter.InObject
		{
			// Token: 0x06000B64 RID: 2916 RVA: 0x0003DFEA File Offset: 0x0003CDEA
			private InObjectBeforeMember()
			{
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0003DFF2 File Offset: 0x0003CDF2
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InObjectBeforeMember.state;
				}
			}

			// Token: 0x17000342 RID: 834
			// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0003DFF9 File Offset: 0x0003CDF9
			public override string Delimiter
			{
				get
				{
					return " ";
				}
			}

			// Token: 0x06000B67 RID: 2919 RVA: 0x0003E000 File Offset: 0x0003CE00
			public override void WriteStartMember(XamlMarkupExtensionWriter writer, XamlMember property)
			{
				base.UpdateStack(writer, property);
				if (property == XamlLanguage.PositionalParameters)
				{
					writer.currentState = XamlMarkupExtensionWriter.InPositionalParametersBeforeValue.State;
					return;
				}
				base.WriteNonPositionalParameterMember(writer, property);
			}

			// Token: 0x04000514 RID: 1300
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InObjectBeforeMember();
		}

		// Token: 0x020000F5 RID: 245
		private class InObjectAfterMember : XamlMarkupExtensionWriter.InObject
		{
			// Token: 0x06000B69 RID: 2921 RVA: 0x0003DFEA File Offset: 0x0003CDEA
			private InObjectAfterMember()
			{
			}

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0003E037 File Offset: 0x0003CE37
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InObjectAfterMember.state;
				}
			}

			// Token: 0x17000344 RID: 836
			// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0003E03E File Offset: 0x0003CE3E
			public override string Delimiter
			{
				get
				{
					return ", ";
				}
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x0003E045 File Offset: 0x0003CE45
			public override void WriteStartMember(XamlMarkupExtensionWriter writer, XamlMember property)
			{
				base.UpdateStack(writer, property);
				base.WriteNonPositionalParameterMember(writer, property);
			}

			// Token: 0x04000515 RID: 1301
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InObjectAfterMember();
		}

		// Token: 0x020000F6 RID: 246
		private abstract class InPositionalParameters : XamlMarkupExtensionWriter.WriterState
		{
			// Token: 0x17000345 RID: 837
			// (get) Token: 0x06000B6F RID: 2927
			public abstract string Delimiter { get; }

			// Token: 0x06000B70 RID: 2928 RVA: 0x0003E063 File Offset: 0x0003CE63
			public override void WriteValue(XamlMarkupExtensionWriter writer, string value)
			{
				writer.sb.Append(this.Delimiter);
				base.WriteString(writer, value);
				writer.currentState = XamlMarkupExtensionWriter.InPositionalParametersAfterValue.State;
			}

			// Token: 0x06000B71 RID: 2929 RVA: 0x0003E08A File Offset: 0x0003CE8A
			public override void WriteStartObject(XamlMarkupExtensionWriter writer, XamlType type)
			{
				writer.sb.Append(this.Delimiter);
				writer.currentState = XamlMarkupExtensionWriter.InMember.State;
				writer.currentState.WriteStartObject(writer, type);
			}
		}

		// Token: 0x020000F7 RID: 247
		private class InPositionalParametersBeforeValue : XamlMarkupExtensionWriter.InPositionalParameters
		{
			// Token: 0x06000B72 RID: 2930 RVA: 0x0003E0B6 File Offset: 0x0003CEB6
			private InPositionalParametersBeforeValue()
			{
			}

			// Token: 0x17000346 RID: 838
			// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0003E0BE File Offset: 0x0003CEBE
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InPositionalParametersBeforeValue.state;
				}
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0003DFF9 File Offset: 0x0003CDF9
			public override string Delimiter
			{
				get
				{
					return " ";
				}
			}

			// Token: 0x04000516 RID: 1302
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InPositionalParametersBeforeValue();
		}

		// Token: 0x020000F8 RID: 248
		private class InPositionalParametersAfterValue : XamlMarkupExtensionWriter.InPositionalParameters
		{
			// Token: 0x06000B76 RID: 2934 RVA: 0x0003E0B6 File Offset: 0x0003CEB6
			private InPositionalParametersAfterValue()
			{
			}

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0003E0D1 File Offset: 0x0003CED1
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InPositionalParametersAfterValue.state;
				}
			}

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0003E03E File Offset: 0x0003CE3E
			public override string Delimiter
			{
				get
				{
					return ", ";
				}
			}

			// Token: 0x06000B79 RID: 2937 RVA: 0x0003E0D8 File Offset: 0x0003CED8
			public override void WriteEndMember(XamlMarkupExtensionWriter writer)
			{
				XamlMarkupExtensionWriter.Node node = writer.nodes.Pop();
				if (node.NodeType != XamlNodeType.StartMember || node.XamlProperty != XamlLanguage.PositionalParameters)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				writer.currentState = XamlMarkupExtensionWriter.InObjectAfterMember.State;
			}

			// Token: 0x04000517 RID: 1303
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InPositionalParametersAfterValue();
		}

		// Token: 0x020000F9 RID: 249
		private class InMember : XamlMarkupExtensionWriter.WriterState
		{
			// Token: 0x06000B7B RID: 2939 RVA: 0x0003DD06 File Offset: 0x0003CB06
			private InMember()
			{
			}

			// Token: 0x1700034A RID: 842
			// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0003E133 File Offset: 0x0003CF33
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InMember.state;
				}
			}

			// Token: 0x06000B7D RID: 2941 RVA: 0x0003E13A File Offset: 0x0003CF3A
			public override void WriteValue(XamlMarkupExtensionWriter writer, string value)
			{
				base.WriteString(writer, value);
				writer.currentState = XamlMarkupExtensionWriter.InMemberAfterValueOrEndObject.State;
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x0003E150 File Offset: 0x0003CF50
			public override void WriteStartObject(XamlMarkupExtensionWriter writer, XamlType type)
			{
				if (!type.IsMarkupExtension)
				{
					writer.failed = true;
					return;
				}
				string prefix = writer.LookupPrefix(type);
				writer.sb.Append("{");
				base.WritePrefix(writer, prefix);
				writer.sb.Append(XamlXmlWriter.GetTypeName(type));
				writer.nodes.Push(new XamlMarkupExtensionWriter.Node
				{
					NodeType = XamlNodeType.StartObject,
					XamlType = type
				});
				writer.currentState = XamlMarkupExtensionWriter.InObjectBeforeMember.State;
			}

			// Token: 0x04000518 RID: 1304
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InMember();
		}

		// Token: 0x020000FA RID: 250
		private class InMemberAfterValueOrEndObject : XamlMarkupExtensionWriter.WriterState
		{
			// Token: 0x06000B80 RID: 2944 RVA: 0x0003DD06 File Offset: 0x0003CB06
			private InMemberAfterValueOrEndObject()
			{
			}

			// Token: 0x1700034B RID: 843
			// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0003E1D5 File Offset: 0x0003CFD5
			public static XamlMarkupExtensionWriter.WriterState State
			{
				get
				{
					return XamlMarkupExtensionWriter.InMemberAfterValueOrEndObject.state;
				}
			}

			// Token: 0x06000B82 RID: 2946 RVA: 0x0003E1DC File Offset: 0x0003CFDC
			public override void WriteEndMember(XamlMarkupExtensionWriter writer)
			{
				if (writer.nodes.Count == 0)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				if (writer.nodes.Pop().NodeType != XamlNodeType.StartMember)
				{
					throw new InvalidOperationException(SR.Get("XamlMarkupExtensionWriterInputInvalid"));
				}
				writer.currentState = XamlMarkupExtensionWriter.InObjectAfterMember.State;
			}

			// Token: 0x04000519 RID: 1305
			private static XamlMarkupExtensionWriter.WriterState state = new XamlMarkupExtensionWriter.InMemberAfterValueOrEndObject();
		}
	}
}
