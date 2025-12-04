using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200064E RID: 1614
	[AttributeUsage(AttributeTargets.Assembly)]
	[Nullable(0)]
	[NullableContext(2)]
	public sealed class XmlSerializerVersionAttribute : Attribute
	{
		// Token: 0x06004396 RID: 17302 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlSerializerVersionAttribute()
		{
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x001D8500 File Offset: 0x001D7100
		public XmlSerializerVersionAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x001D850F File Offset: 0x001D710F
		// (set) Token: 0x06004399 RID: 17305 RVA: 0x001D8517 File Offset: 0x001D7117
		public string ParentAssemblyId
		{
			get
			{
				return this._mvid;
			}
			set
			{
				this._mvid = value;
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x001D8520 File Offset: 0x001D7120
		// (set) Token: 0x0600439B RID: 17307 RVA: 0x001D8528 File Offset: 0x001D7128
		public string Version
		{
			get
			{
				return this._serializerVersion;
			}
			set
			{
				this._serializerVersion = value;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x001D8531 File Offset: 0x001D7131
		// (set) Token: 0x0600439D RID: 17309 RVA: 0x001D8539 File Offset: 0x001D7139
		public string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x0600439E RID: 17310 RVA: 0x001D8542 File Offset: 0x001D7142
		// (set) Token: 0x0600439F RID: 17311 RVA: 0x001D854A File Offset: 0x001D714A
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0400239B RID: 9115
		private string _mvid;

		// Token: 0x0400239C RID: 9116
		private string _serializerVersion;

		// Token: 0x0400239D RID: 9117
		private string _ns;

		// Token: 0x0400239E RID: 9118
		private Type _type;
	}
}
