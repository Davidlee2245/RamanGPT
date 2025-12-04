using System;
using System.IO;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000518 RID: 1304
	internal class XmlQueryDataReader : BinaryReader
	{
		// Token: 0x060033AC RID: 13228 RVA: 0x001741DC File Offset: 0x00172DDC
		public XmlQueryDataReader(Stream input) : base(input)
		{
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x001741E5 File Offset: 0x00172DE5
		public string ReadStringQ()
		{
			if (!this.ReadBoolean())
			{
				return null;
			}
			return this.ReadString();
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x001741F8 File Offset: 0x00172DF8
		public sbyte ReadSByte(sbyte minValue, sbyte maxValue)
		{
			sbyte b = this.ReadSByte();
			if (b < minValue)
			{
				throw new ArgumentOutOfRangeException("minValue");
			}
			if (maxValue < b)
			{
				throw new ArgumentOutOfRangeException("maxValue");
			}
			return b;
		}
	}
}
