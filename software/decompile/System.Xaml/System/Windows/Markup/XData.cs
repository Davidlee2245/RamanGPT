using System;
using System.IO;
using System.Xml;

namespace System.Windows.Markup
{
	// Token: 0x020000B3 RID: 179
	[ContentProperty("Text")]
	public sealed class XData
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x000334EB File Offset: 0x000322EB
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x000334F3 File Offset: 0x000322F3
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
				this._reader = null;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x00033504 File Offset: 0x00032304
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x00033537 File Offset: 0x00032337
		public object XmlReader
		{
			get
			{
				if (this._reader == null)
				{
					StringReader input = new StringReader(this.Text);
					this._reader = System.Xml.XmlReader.Create(input);
				}
				return this._reader;
			}
			set
			{
				this._reader = (value as XmlReader);
				this._text = null;
			}
		}

		// Token: 0x040003C7 RID: 967
		private XmlReader _reader;

		// Token: 0x040003C8 RID: 968
		private string _text;
	}
}
