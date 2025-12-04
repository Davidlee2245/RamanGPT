using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005C7 RID: 1479
	internal class NameKey
	{
		// Token: 0x06003CC8 RID: 15560 RVA: 0x00199214 File Offset: 0x00197E14
		internal NameKey(string name, string ns)
		{
			this._name = name;
			this._ns = ns;
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x0019922C File Offset: 0x00197E2C
		public override bool Equals(object other)
		{
			if (!(other is NameKey))
			{
				return false;
			}
			NameKey nameKey = (NameKey)other;
			return this._name == nameKey._name && this._ns == nameKey._ns;
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x00199270 File Offset: 0x00197E70
		public override int GetHashCode()
		{
			return ((this._ns == null) ? "<null>".GetHashCode() : this._ns.GetHashCode()) ^ ((this._name == null) ? 0 : this._name.GetHashCode());
		}

		// Token: 0x04002168 RID: 8552
		private readonly string _ns;

		// Token: 0x04002169 RID: 8553
		private readonly string _name;
	}
}
