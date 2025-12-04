using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000408 RID: 1032
	internal class DecimalFormatDecl
	{
		// Token: 0x06002A7D RID: 10877 RVA: 0x00147DC9 File Offset: 0x001469C9
		public DecimalFormatDecl(XmlQualifiedName name, string infinitySymbol, string nanSymbol, string characters)
		{
			this.Name = name;
			this.InfinitySymbol = infinitySymbol;
			this.NanSymbol = nanSymbol;
			this.Characters = characters.ToCharArray();
		}

		// Token: 0x0400176D RID: 5997
		public readonly XmlQualifiedName Name;

		// Token: 0x0400176E RID: 5998
		public readonly string InfinitySymbol;

		// Token: 0x0400176F RID: 5999
		public readonly string NanSymbol;

		// Token: 0x04001770 RID: 6000
		public readonly char[] Characters;

		// Token: 0x04001771 RID: 6001
		public static DecimalFormatDecl Default = new DecimalFormatDecl(new XmlQualifiedName(), "Infinity", "NaN", ".,%‰0#;-");
	}
}
