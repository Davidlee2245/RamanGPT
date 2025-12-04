using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200038F RID: 911
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaInclude : XmlSchemaExternal
	{
		// Token: 0x06002489 RID: 9353 RVA: 0x00127014 File Offset: 0x00125C14
		public XmlSchemaInclude()
		{
			base.Compositor = Compositor.Include;
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x0600248A RID: 9354 RVA: 0x00127023 File Offset: 0x00125C23
		// (set) Token: 0x0600248B RID: 9355 RVA: 0x0012702B File Offset: 0x00125C2B
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		public XmlSchemaAnnotation Annotation
		{
			get
			{
				return this._annotation;
			}
			set
			{
				this._annotation = value;
			}
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0012702B File Offset: 0x00125C2B
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this._annotation = annotation;
		}

		// Token: 0x04001408 RID: 5128
		private XmlSchemaAnnotation _annotation;
	}
}
