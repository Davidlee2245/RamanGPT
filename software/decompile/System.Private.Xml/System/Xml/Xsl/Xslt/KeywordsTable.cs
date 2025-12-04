using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000418 RID: 1048
	internal class KeywordsTable
	{
		// Token: 0x06002ADB RID: 10971 RVA: 0x00148E7C File Offset: 0x00147A7C
		public KeywordsTable(XmlNameTable nt)
		{
			this.NameTable = nt;
			this.AnalyzeString = nt.Add("analyze-string");
			this.ApplyImports = nt.Add("apply-imports");
			this.ApplyTemplates = nt.Add("apply-templates");
			this.Assembly = nt.Add("assembly");
			this.Attribute = nt.Add("attribute");
			this.AttributeSet = nt.Add("attribute-set");
			this.CallTemplate = nt.Add("call-template");
			this.CaseOrder = nt.Add("case-order");
			this.CDataSectionElements = nt.Add("cdata-section-elements");
			this.Character = nt.Add("character");
			this.CharacterMap = nt.Add("character-map");
			this.Choose = nt.Add("choose");
			this.Comment = nt.Add("comment");
			this.Copy = nt.Add("copy");
			this.CopyOf = nt.Add("copy-of");
			this.Count = nt.Add("count");
			this.DataType = nt.Add("data-type");
			this.DecimalFormat = nt.Add("decimal-format");
			this.DecimalSeparator = nt.Add("decimal-separator");
			this.DefaultCollation = nt.Add("default-collation");
			this.DefaultValidation = nt.Add("default-validation");
			this.Digit = nt.Add("digit");
			this.DisableOutputEscaping = nt.Add("disable-output-escaping");
			this.DocTypePublic = nt.Add("doctype-public");
			this.DocTypeSystem = nt.Add("doctype-system");
			this.Document = nt.Add("document");
			this.Element = nt.Add("element");
			this.Elements = nt.Add("elements");
			this.Encoding = nt.Add("encoding");
			this.ExcludeResultPrefixes = nt.Add("exclude-result-prefixes");
			this.ExtensionElementPrefixes = nt.Add("extension-element-prefixes");
			this.Fallback = nt.Add("fallback");
			this.ForEach = nt.Add("for-each");
			this.ForEachGroup = nt.Add("for-each-group");
			this.Format = nt.Add("format");
			this.From = nt.Add("from");
			this.Function = nt.Add("function");
			this.GroupingSeparator = nt.Add("grouping-separator");
			this.GroupingSize = nt.Add("grouping-size");
			this.Href = nt.Add("href");
			this.Id = nt.Add("id");
			this.If = nt.Add("if");
			this.ImplementsPrefix = nt.Add("implements-prefix");
			this.Import = nt.Add("import");
			this.ImportSchema = nt.Add("import-schema");
			this.Include = nt.Add("include");
			this.Indent = nt.Add("indent");
			this.Infinity = nt.Add("infinity");
			this.Key = nt.Add("key");
			this.Lang = nt.Add("lang");
			this.Language = nt.Add("language");
			this.LetterValue = nt.Add("letter-value");
			this.Level = nt.Add("level");
			this.Match = nt.Add("match");
			this.MatchingSubstring = nt.Add("matching-substring");
			this.MediaType = nt.Add("media-type");
			this.Message = nt.Add("message");
			this.Method = nt.Add("method");
			this.MinusSign = nt.Add("minus-sign");
			this.Mode = nt.Add("mode");
			this.Name = nt.Add("name");
			this.Namespace = nt.Add("namespace");
			this.NamespaceAlias = nt.Add("namespace-alias");
			this.NaN = nt.Add("NaN");
			this.NextMatch = nt.Add("next-match");
			this.NonMatchingSubstring = nt.Add("non-matching-substring");
			this.Number = nt.Add("number");
			this.OmitXmlDeclaration = nt.Add("omit-xml-declaration");
			this.Otherwise = nt.Add("otherwise");
			this.Order = nt.Add("order");
			this.Output = nt.Add("output");
			this.OutputCharacter = nt.Add("output-character");
			this.OutputVersion = nt.Add("output-version");
			this.Param = nt.Add("param");
			this.PatternSeparator = nt.Add("pattern-separator");
			this.Percent = nt.Add("percent");
			this.PerformSort = nt.Add("perform-sort");
			this.PerMille = nt.Add("per-mille");
			this.PreserveSpace = nt.Add("preserve-space");
			this.Priority = nt.Add("priority");
			this.ProcessingInstruction = nt.Add("processing-instruction");
			this.Required = nt.Add("required");
			this.ResultDocument = nt.Add("result-document");
			this.ResultPrefix = nt.Add("result-prefix");
			this.Script = nt.Add("script");
			this.Select = nt.Add("select");
			this.Separator = nt.Add("separator");
			this.Sequence = nt.Add("sequence");
			this.Sort = nt.Add("sort");
			this.Space = nt.Add("space");
			this.Standalone = nt.Add("standalone");
			this.StripSpace = nt.Add("strip-space");
			this.Stylesheet = nt.Add("stylesheet");
			this.StylesheetPrefix = nt.Add("stylesheet-prefix");
			this.Template = nt.Add("template");
			this.Terminate = nt.Add("terminate");
			this.Test = nt.Add("test");
			this.Text = nt.Add("text");
			this.Transform = nt.Add("transform");
			this.UrnMsxsl = nt.Add("urn:schemas-microsoft-com:xslt");
			this.UriXml = nt.Add("http://www.w3.org/XML/1998/namespace");
			this.UriXsl = nt.Add("http://www.w3.org/1999/XSL/Transform");
			this.UriWdXsl = nt.Add("http://www.w3.org/TR/WD-xsl");
			this.Use = nt.Add("use");
			this.UseAttributeSets = nt.Add("use-attribute-sets");
			this.UseWhen = nt.Add("use-when");
			this.Using = nt.Add("using");
			this.Value = nt.Add("value");
			this.ValueOf = nt.Add("value-of");
			this.Variable = nt.Add("variable");
			this.Version = nt.Add("version");
			this.When = nt.Add("when");
			this.WithParam = nt.Add("with-param");
			this.Xml = nt.Add("xml");
			this.Xmlns = nt.Add("xmlns");
			this.XPathDefaultNamespace = nt.Add("xpath-default-namespace");
			this.ZeroDigit = nt.Add("zero-digit");
		}

		// Token: 0x040017AF RID: 6063
		public XmlNameTable NameTable;

		// Token: 0x040017B0 RID: 6064
		public string AnalyzeString;

		// Token: 0x040017B1 RID: 6065
		public string ApplyImports;

		// Token: 0x040017B2 RID: 6066
		public string ApplyTemplates;

		// Token: 0x040017B3 RID: 6067
		public string Assembly;

		// Token: 0x040017B4 RID: 6068
		public string Attribute;

		// Token: 0x040017B5 RID: 6069
		public string AttributeSet;

		// Token: 0x040017B6 RID: 6070
		public string CallTemplate;

		// Token: 0x040017B7 RID: 6071
		public string CaseOrder;

		// Token: 0x040017B8 RID: 6072
		public string CDataSectionElements;

		// Token: 0x040017B9 RID: 6073
		public string Character;

		// Token: 0x040017BA RID: 6074
		public string CharacterMap;

		// Token: 0x040017BB RID: 6075
		public string Choose;

		// Token: 0x040017BC RID: 6076
		public string Comment;

		// Token: 0x040017BD RID: 6077
		public string Copy;

		// Token: 0x040017BE RID: 6078
		public string CopyOf;

		// Token: 0x040017BF RID: 6079
		public string Count;

		// Token: 0x040017C0 RID: 6080
		public string DataType;

		// Token: 0x040017C1 RID: 6081
		public string DecimalFormat;

		// Token: 0x040017C2 RID: 6082
		public string DecimalSeparator;

		// Token: 0x040017C3 RID: 6083
		public string DefaultCollation;

		// Token: 0x040017C4 RID: 6084
		public string DefaultValidation;

		// Token: 0x040017C5 RID: 6085
		public string Digit;

		// Token: 0x040017C6 RID: 6086
		public string DisableOutputEscaping;

		// Token: 0x040017C7 RID: 6087
		public string DocTypePublic;

		// Token: 0x040017C8 RID: 6088
		public string DocTypeSystem;

		// Token: 0x040017C9 RID: 6089
		public string Document;

		// Token: 0x040017CA RID: 6090
		public string Element;

		// Token: 0x040017CB RID: 6091
		public string Elements;

		// Token: 0x040017CC RID: 6092
		public string Encoding;

		// Token: 0x040017CD RID: 6093
		public string ExcludeResultPrefixes;

		// Token: 0x040017CE RID: 6094
		public string ExtensionElementPrefixes;

		// Token: 0x040017CF RID: 6095
		public string Fallback;

		// Token: 0x040017D0 RID: 6096
		public string ForEach;

		// Token: 0x040017D1 RID: 6097
		public string ForEachGroup;

		// Token: 0x040017D2 RID: 6098
		public string Format;

		// Token: 0x040017D3 RID: 6099
		public string From;

		// Token: 0x040017D4 RID: 6100
		public string Function;

		// Token: 0x040017D5 RID: 6101
		public string GroupingSeparator;

		// Token: 0x040017D6 RID: 6102
		public string GroupingSize;

		// Token: 0x040017D7 RID: 6103
		public string Href;

		// Token: 0x040017D8 RID: 6104
		public string Id;

		// Token: 0x040017D9 RID: 6105
		public string If;

		// Token: 0x040017DA RID: 6106
		public string ImplementsPrefix;

		// Token: 0x040017DB RID: 6107
		public string Import;

		// Token: 0x040017DC RID: 6108
		public string ImportSchema;

		// Token: 0x040017DD RID: 6109
		public string Include;

		// Token: 0x040017DE RID: 6110
		public string Indent;

		// Token: 0x040017DF RID: 6111
		public string Infinity;

		// Token: 0x040017E0 RID: 6112
		public string Key;

		// Token: 0x040017E1 RID: 6113
		public string Lang;

		// Token: 0x040017E2 RID: 6114
		public string Language;

		// Token: 0x040017E3 RID: 6115
		public string LetterValue;

		// Token: 0x040017E4 RID: 6116
		public string Level;

		// Token: 0x040017E5 RID: 6117
		public string Match;

		// Token: 0x040017E6 RID: 6118
		public string MatchingSubstring;

		// Token: 0x040017E7 RID: 6119
		public string MediaType;

		// Token: 0x040017E8 RID: 6120
		public string Message;

		// Token: 0x040017E9 RID: 6121
		public string Method;

		// Token: 0x040017EA RID: 6122
		public string MinusSign;

		// Token: 0x040017EB RID: 6123
		public string Mode;

		// Token: 0x040017EC RID: 6124
		public string Name;

		// Token: 0x040017ED RID: 6125
		public string Namespace;

		// Token: 0x040017EE RID: 6126
		public string NamespaceAlias;

		// Token: 0x040017EF RID: 6127
		public string NaN;

		// Token: 0x040017F0 RID: 6128
		public string NextMatch;

		// Token: 0x040017F1 RID: 6129
		public string NonMatchingSubstring;

		// Token: 0x040017F2 RID: 6130
		public string Number;

		// Token: 0x040017F3 RID: 6131
		public string OmitXmlDeclaration;

		// Token: 0x040017F4 RID: 6132
		public string Order;

		// Token: 0x040017F5 RID: 6133
		public string Otherwise;

		// Token: 0x040017F6 RID: 6134
		public string Output;

		// Token: 0x040017F7 RID: 6135
		public string OutputCharacter;

		// Token: 0x040017F8 RID: 6136
		public string OutputVersion;

		// Token: 0x040017F9 RID: 6137
		public string Param;

		// Token: 0x040017FA RID: 6138
		public string PatternSeparator;

		// Token: 0x040017FB RID: 6139
		public string Percent;

		// Token: 0x040017FC RID: 6140
		public string PerformSort;

		// Token: 0x040017FD RID: 6141
		public string PerMille;

		// Token: 0x040017FE RID: 6142
		public string PreserveSpace;

		// Token: 0x040017FF RID: 6143
		public string Priority;

		// Token: 0x04001800 RID: 6144
		public string ProcessingInstruction;

		// Token: 0x04001801 RID: 6145
		public string Required;

		// Token: 0x04001802 RID: 6146
		public string ResultDocument;

		// Token: 0x04001803 RID: 6147
		public string ResultPrefix;

		// Token: 0x04001804 RID: 6148
		public string Script;

		// Token: 0x04001805 RID: 6149
		public string Select;

		// Token: 0x04001806 RID: 6150
		public string Separator;

		// Token: 0x04001807 RID: 6151
		public string Sequence;

		// Token: 0x04001808 RID: 6152
		public string Sort;

		// Token: 0x04001809 RID: 6153
		public string Space;

		// Token: 0x0400180A RID: 6154
		public string Standalone;

		// Token: 0x0400180B RID: 6155
		public string StripSpace;

		// Token: 0x0400180C RID: 6156
		public string Stylesheet;

		// Token: 0x0400180D RID: 6157
		public string StylesheetPrefix;

		// Token: 0x0400180E RID: 6158
		public string Template;

		// Token: 0x0400180F RID: 6159
		public string Terminate;

		// Token: 0x04001810 RID: 6160
		public string Test;

		// Token: 0x04001811 RID: 6161
		public string Text;

		// Token: 0x04001812 RID: 6162
		public string Transform;

		// Token: 0x04001813 RID: 6163
		public string UrnMsxsl;

		// Token: 0x04001814 RID: 6164
		public string UriXml;

		// Token: 0x04001815 RID: 6165
		public string UriXsl;

		// Token: 0x04001816 RID: 6166
		public string UriWdXsl;

		// Token: 0x04001817 RID: 6167
		public string Use;

		// Token: 0x04001818 RID: 6168
		public string UseAttributeSets;

		// Token: 0x04001819 RID: 6169
		public string UseWhen;

		// Token: 0x0400181A RID: 6170
		public string Using;

		// Token: 0x0400181B RID: 6171
		public string Value;

		// Token: 0x0400181C RID: 6172
		public string ValueOf;

		// Token: 0x0400181D RID: 6173
		public string Variable;

		// Token: 0x0400181E RID: 6174
		public string Version;

		// Token: 0x0400181F RID: 6175
		public string When;

		// Token: 0x04001820 RID: 6176
		public string WithParam;

		// Token: 0x04001821 RID: 6177
		public string Xml;

		// Token: 0x04001822 RID: 6178
		public string Xmlns;

		// Token: 0x04001823 RID: 6179
		public string XPathDefaultNamespace;

		// Token: 0x04001824 RID: 6180
		public string ZeroDigit;
	}
}
