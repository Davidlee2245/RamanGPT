using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200059F RID: 1439
	internal class TempAssemblyCacheKey
	{
		// Token: 0x06003B9F RID: 15263 RVA: 0x00196168 File Offset: 0x00194D68
		internal TempAssemblyCacheKey(string ns, object type)
		{
			this._type = type;
			this._ns = ns;
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x00196180 File Offset: 0x00194D80
		public override bool Equals(object o)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = o as TempAssemblyCacheKey;
			return tempAssemblyCacheKey != null && tempAssemblyCacheKey._type == this._type && tempAssemblyCacheKey._ns == this._ns;
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x001961BA File Offset: 0x00194DBA
		public override int GetHashCode()
		{
			return ((this._ns != null) ? this._ns.GetHashCode() : 0) ^ ((this._type != null) ? this._type.GetHashCode() : 0);
		}

		// Token: 0x040020E7 RID: 8423
		private readonly string _ns;

		// Token: 0x040020E8 RID: 8424
		private readonly object _type;
	}
}
