using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000250 RID: 592
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlComment : XmlCharacterData
	{
		// Token: 0x06001918 RID: 6424 RVA: 0x000E840A File Offset: 0x000E700A
		protected internal XmlComment([Nullable(2)] string comment, XmlDocument doc) : base(comment, doc)
		{
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000E8990 File Offset: 0x000E7590
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000E8990 File Offset: 0x000E7590
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x000E899D File Offset: 0x000E759D
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Comment;
			}
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000E89A0 File Offset: 0x000E75A0
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateComment(this.Data);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000E89B3 File Offset: 0x000E75B3
		public override void WriteTo(XmlWriter w)
		{
			w.WriteComment(this.Data);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x000E899D File Offset: 0x000E759D
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Comment;
			}
		}
	}
}
