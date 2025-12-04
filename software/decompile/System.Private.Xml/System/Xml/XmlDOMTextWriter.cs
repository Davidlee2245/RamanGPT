using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000256 RID: 598
	internal class XmlDOMTextWriter : XmlTextWriter
	{
		// Token: 0x060019F1 RID: 6641 RVA: 0x000EBFE0 File Offset: 0x000EABE0
		public XmlDOMTextWriter(Stream w, Encoding encoding) : base(w, encoding)
		{
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000EBFEA File Offset: 0x000EABEA
		public XmlDOMTextWriter(string filename, Encoding encoding) : base(filename, encoding)
		{
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000EBFF4 File Offset: 0x000EABF4
		public XmlDOMTextWriter(TextWriter w) : base(w)
		{
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x000EBFFD File Offset: 0x000EABFD
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (string.IsNullOrEmpty(ns) && !string.IsNullOrEmpty(prefix))
			{
				prefix = string.Empty;
			}
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x000EC01F File Offset: 0x000EAC1F
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (string.IsNullOrEmpty(ns) && !string.IsNullOrEmpty(prefix))
			{
				prefix = string.Empty;
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}
}
