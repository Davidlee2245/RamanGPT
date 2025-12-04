using System;

namespace System.Xml.Schema
{
	// Token: 0x020003A2 RID: 930
	public sealed class XmlSchemaCompilationSettings
	{
		// Token: 0x06002552 RID: 9554 RVA: 0x00129C49 File Offset: 0x00128849
		public XmlSchemaCompilationSettings()
		{
			this._enableUpaCheck = true;
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002553 RID: 9555 RVA: 0x00129C58 File Offset: 0x00128858
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x00129C60 File Offset: 0x00128860
		public bool EnableUpaCheck
		{
			get
			{
				return this._enableUpaCheck;
			}
			set
			{
				this._enableUpaCheck = value;
			}
		}

		// Token: 0x04001450 RID: 5200
		private bool _enableUpaCheck;
	}
}
