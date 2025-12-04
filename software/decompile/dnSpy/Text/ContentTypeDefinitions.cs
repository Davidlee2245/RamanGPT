using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000033 RID: 51
	internal static class ContentTypeDefinitions
	{
		// Token: 0x04000082 RID: 130
		[Export]
		[Name("any")]
		private static readonly ContentTypeDefinition AnyContentTypeDefinition;

		// Token: 0x04000083 RID: 131
		[Export]
		[Name("inert")]
		[BaseDefinition("any")]
		private static readonly ContentTypeDefinition InertContentTypeDefinition;

		// Token: 0x04000084 RID: 132
		[Export]
		[Name("text")]
		[BaseDefinition("any")]
		private static readonly ContentTypeDefinition TextContentTypeDefinition;

		// Token: 0x04000085 RID: 133
		[Export]
		[Name("plaintext")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition PlainTextContentTypeDefinition;

		// Token: 0x04000086 RID: 134
		[Export]
		[Name("xml")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition XmlContentTypeDefinition;

		// Token: 0x04000087 RID: 135
		[Export]
		[Name("XAML")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition XamlContentTypeDefinition;

		// Token: 0x04000088 RID: 136
		[Export]
		[Name("BAML")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition BamlContentTypeDefinition;

		// Token: 0x04000089 RID: 137
		[Export]
		[Name("intellisense")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition IntellisenseContentTypeDefinition;

		// Token: 0x0400008A RID: 138
		[Export]
		[Name("sighelp")]
		[BaseDefinition("intellisense")]
		private static readonly ContentTypeDefinition SignatureHelpContentTypeDefinition;

		// Token: 0x0400008B RID: 139
		[Export]
		[Name("code")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition CodeContentTypeDefinition;

		// Token: 0x0400008C RID: 140
		[Export]
		[Name("C#-code")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition CSharpContentTypeDefinition;

		// Token: 0x0400008D RID: 141
		[Export]
		[Name("VB-code")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition VisualBasicContentTypeDefinition;

		// Token: 0x0400008E RID: 142
		[Export]
		[Name("MSIL")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition ILContentTypeDefinition;

		// Token: 0x0400008F RID: 143
		[Export]
		[Name("Assembler")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition AssemblerContentTypeDefinition;

		// Token: 0x04000090 RID: 144
		[Export]
		[Name("Roslyn Languages")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition RoslynCodeContentTypeDefinition;

		// Token: 0x04000091 RID: 145
		[Export]
		[Name("CSharp")]
		[BaseDefinition("C#-code")]
		[BaseDefinition("Roslyn Languages")]
		private static readonly ContentTypeDefinition CSharpRoslynContentTypeDefinition;

		// Token: 0x04000092 RID: 146
		[Export]
		[Name("Basic")]
		[BaseDefinition("VB-code")]
		[BaseDefinition("Roslyn Languages")]
		private static readonly ContentTypeDefinition VisualBasicRoslynContentTypeDefinition;

		// Token: 0x04000093 RID: 147
		[Export]
		[Name("Decompiled Code")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition DecompiledCodeContentTypeDefinition;

		// Token: 0x04000094 RID: 148
		[Export]
		[Name("REPL")]
		[BaseDefinition("code")]
		private static readonly ContentTypeDefinition ReplContentTypeDefinition;

		// Token: 0x04000095 RID: 149
		[Export]
		[Name("Output")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition OutputContentTypeDefinition;

		// Token: 0x04000096 RID: 150
		[Export]
		[Name("About dnSpy")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition AboutDnSpyContentTypeDefinition;
	}
}
