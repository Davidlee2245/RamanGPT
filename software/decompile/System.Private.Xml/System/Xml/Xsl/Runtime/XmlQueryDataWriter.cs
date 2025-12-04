using System;
using System.IO;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000519 RID: 1305
	internal class XmlQueryDataWriter : BinaryWriter
	{
		// Token: 0x060033AF RID: 13231 RVA: 0x0017422B File Offset: 0x00172E2B
		public XmlQueryDataWriter(Stream output) : base(output)
		{
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x00174234 File Offset: 0x00172E34
		public void WriteStringQ(string value)
		{
			this.Write(value != null);
			if (value != null)
			{
				this.Write(value);
			}
		}
	}
}
