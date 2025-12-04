using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000623 RID: 1571
	internal class ImportStructWorkItem
	{
		// Token: 0x06003FD5 RID: 16341 RVA: 0x001AC02F File Offset: 0x001AAC2F
		internal ImportStructWorkItem(StructModel model, StructMapping mapping)
		{
			this._model = model;
			this._mapping = mapping;
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x001AC045 File Offset: 0x001AAC45
		internal StructModel Model
		{
			get
			{
				return this._model;
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06003FD7 RID: 16343 RVA: 0x001AC04D File Offset: 0x001AAC4D
		internal StructMapping Mapping
		{
			get
			{
				return this._mapping;
			}
		}

		// Token: 0x0400229D RID: 8861
		private readonly StructModel _model;

		// Token: 0x0400229E RID: 8862
		private readonly StructMapping _mapping;
	}
}
