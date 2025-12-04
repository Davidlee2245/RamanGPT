using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200038E RID: 910
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaImport : XmlSchemaExternal
	{
		// Token: 0x06002483 RID: 9347 RVA: 0x00126FE3 File Offset: 0x00125BE3
		public XmlSchemaImport()
		{
			base.Compositor = Compositor.Import;
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x00126FF2 File Offset: 0x00125BF2
		// (set) Token: 0x06002485 RID: 9349 RVA: 0x00126FFA File Offset: 0x00125BFA
		[XmlAttribute("namespace", DataType = "anyURI")]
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

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002486 RID: 9350 RVA: 0x00127003 File Offset: 0x00125C03
		// (set) Token: 0x06002487 RID: 9351 RVA: 0x0012700B File Offset: 0x00125C0B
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

		// Token: 0x06002488 RID: 9352 RVA: 0x0012700B File Offset: 0x00125C0B
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this._annotation = annotation;
		}

		// Token: 0x04001406 RID: 5126
		private string _ns;

		// Token: 0x04001407 RID: 5127
		private XmlSchemaAnnotation _annotation;
	}
}
