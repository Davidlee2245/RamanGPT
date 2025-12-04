using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200064C RID: 1612
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSerializerFactory
	{
		// Token: 0x06004382 RID: 17282 RVA: 0x001D8284 File Offset: 0x001D6E84
		[NullableContext(2)]
		[return: Nullable(1)]
		public XmlSerializer CreateSerializer([Nullable(1)] Type type, XmlAttributeOverrides overrides, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes, XmlRootAttribute root, string defaultNamespace)
		{
			return this.CreateSerializer(type, overrides, extraTypes, root, defaultNamespace, null);
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x001D8294 File Offset: 0x001D6E94
		public XmlSerializer CreateSerializer(Type type, [Nullable(2)] XmlRootAttribute root)
		{
			return this.CreateSerializer(type, null, Array.Empty<Type>(), root, null, null);
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x001D82A6 File Offset: 0x001D6EA6
		public XmlSerializer CreateSerializer(Type type, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes)
		{
			return this.CreateSerializer(type, null, extraTypes, null, null, null);
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x001D82B4 File Offset: 0x001D6EB4
		public XmlSerializer CreateSerializer(Type type, [Nullable(2)] XmlAttributeOverrides overrides)
		{
			return this.CreateSerializer(type, overrides, Array.Empty<Type>(), null, null, null);
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x001D82C6 File Offset: 0x001D6EC6
		public XmlSerializer CreateSerializer(XmlTypeMapping xmlTypeMapping)
		{
			return new XmlSerializer(xmlTypeMapping);
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x001D82CE File Offset: 0x001D6ECE
		public XmlSerializer CreateSerializer(Type type)
		{
			return this.CreateSerializer(type, null);
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x001D82D8 File Offset: 0x001D6ED8
		public XmlSerializer CreateSerializer(Type type, [Nullable(2)] string defaultNamespace)
		{
			return new XmlSerializer(type, defaultNamespace);
		}

		// Token: 0x06004389 RID: 17289 RVA: 0x001D82E1 File Offset: 0x001D6EE1
		[NullableContext(2)]
		[return: Nullable(1)]
		public XmlSerializer CreateSerializer([Nullable(1)] Type type, XmlAttributeOverrides overrides, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location)
		{
			return new XmlSerializer(type, overrides, extraTypes, root, defaultNamespace, location);
		}
	}
}
