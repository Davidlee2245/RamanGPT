using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000515 RID: 1301
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlQueryItemSequence : XmlQuerySequence<XPathItem>
	{
		// Token: 0x06003380 RID: 13184 RVA: 0x00173932 File Offset: 0x00172532
		public static XmlQueryItemSequence CreateOrReuse(XmlQueryItemSequence seq)
		{
			if (seq != null)
			{
				seq.Clear();
				return seq;
			}
			return new XmlQueryItemSequence();
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x00173944 File Offset: 0x00172544
		public static XmlQueryItemSequence CreateOrReuse(XmlQueryItemSequence seq, XPathItem item)
		{
			if (seq != null)
			{
				seq.Clear();
				seq.Add(item);
				return seq;
			}
			return new XmlQueryItemSequence(item);
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x0017395E File Offset: 0x0017255E
		public XmlQueryItemSequence()
		{
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00173966 File Offset: 0x00172566
		public XmlQueryItemSequence(int capacity) : base(capacity)
		{
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x0017396F File Offset: 0x0017256F
		public XmlQueryItemSequence(XPathItem item) : base(1)
		{
			this.AddClone(item);
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x0017397F File Offset: 0x0017257F
		public void AddClone(XPathItem item)
		{
			if (item.IsNode)
			{
				base.Add(((XPathNavigator)item).Clone());
				return;
			}
			base.Add(item);
		}

		// Token: 0x04001CF9 RID: 7417
		public new static readonly XmlQueryItemSequence Empty = new XmlQueryItemSequence();
	}
}
