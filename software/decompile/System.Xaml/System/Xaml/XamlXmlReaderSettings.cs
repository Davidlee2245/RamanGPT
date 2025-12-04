using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x0200001E RID: 30
	public class XamlXmlReaderSettings : XamlReaderSettings
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0001EE9D File Offset: 0x0001DC9D
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0001EEA5 File Offset: 0x0001DCA5
		public string XmlLang { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0001EEAE File Offset: 0x0001DCAE
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0001EEB6 File Offset: 0x0001DCB6
		public bool XmlSpacePreserve { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0001EEBF File Offset: 0x0001DCBF
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0001EEC7 File Offset: 0x0001DCC7
		public bool SkipXmlCompatibilityProcessing { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0001EED0 File Offset: 0x0001DCD0
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0001EED8 File Offset: 0x0001DCD8
		public bool CloseInput { get; set; }

		// Token: 0x06000133 RID: 307 RVA: 0x0001EEE1 File Offset: 0x0001DCE1
		public XamlXmlReaderSettings()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0001EEEC File Offset: 0x0001DCEC
		public XamlXmlReaderSettings(XamlXmlReaderSettings settings) : base(settings)
		{
			if (settings != null)
			{
				if (settings._xmlnsDictionary != null)
				{
					this._xmlnsDictionary = new Dictionary<string, string>(settings._xmlnsDictionary);
				}
				this.XmlLang = settings.XmlLang;
				this.XmlSpacePreserve = settings.XmlSpacePreserve;
				this.SkipXmlCompatibilityProcessing = settings.SkipXmlCompatibilityProcessing;
				this.CloseInput = settings.CloseInput;
			}
		}

		// Token: 0x040001A9 RID: 425
		internal Dictionary<string, string> _xmlnsDictionary;
	}
}
