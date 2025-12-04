using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000646 RID: 1606
	[Nullable(0)]
	[NullableContext(2)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class XmlSerializerAssemblyAttribute : Attribute
	{
		// Token: 0x0600432B RID: 17195 RVA: 0x001D6EDC File Offset: 0x001D5ADC
		public XmlSerializerAssemblyAttribute() : this(null, null)
		{
		}

		// Token: 0x0600432C RID: 17196 RVA: 0x001D6EE6 File Offset: 0x001D5AE6
		public XmlSerializerAssemblyAttribute(string assemblyName) : this(assemblyName, null)
		{
		}

		// Token: 0x0600432D RID: 17197 RVA: 0x001D6EF0 File Offset: 0x001D5AF0
		public XmlSerializerAssemblyAttribute(string assemblyName, string codeBase)
		{
			this._assemblyName = assemblyName;
			this._codeBase = codeBase;
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x0600432E RID: 17198 RVA: 0x001D6F06 File Offset: 0x001D5B06
		// (set) Token: 0x0600432F RID: 17199 RVA: 0x001D6F0E File Offset: 0x001D5B0E
		public string CodeBase
		{
			get
			{
				return this._codeBase;
			}
			set
			{
				this._codeBase = value;
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06004330 RID: 17200 RVA: 0x001D6F17 File Offset: 0x001D5B17
		// (set) Token: 0x06004331 RID: 17201 RVA: 0x001D6F1F File Offset: 0x001D5B1F
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
			set
			{
				this._assemblyName = value;
			}
		}

		// Token: 0x04002381 RID: 9089
		private string _assemblyName;

		// Token: 0x04002382 RID: 9090
		private string _codeBase;
	}
}
