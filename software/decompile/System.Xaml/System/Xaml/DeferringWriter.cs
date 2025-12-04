using System;
using MS.Internal.Xaml.Context;

namespace System.Xaml
{
	// Token: 0x02000013 RID: 19
	internal class DeferringWriter : XamlWriter, IXamlLineInfoConsumer
	{
		// Token: 0x06000058 RID: 88 RVA: 0x0001A50A File Offset: 0x0001930A
		public DeferringWriter(ObjectWriterContext context)
		{
			this._context = context;
			this._mode = DeferringMode.Off;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0001A520 File Offset: 0x00019320
		public void Clear()
		{
			this._handled = false;
			this._mode = DeferringMode.Off;
			this._deferredList = null;
			this._deferredTreeDepth = -1;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0001A53E File Offset: 0x0001933E
		public bool Handled
		{
			get
			{
				return this._handled;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0001A546 File Offset: 0x00019346
		public DeferringMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0001A54E File Offset: 0x0001934E
		public XamlNodeList CollectTemplateList()
		{
			XamlNodeList deferredList = this._deferredList;
			this._deferredList = null;
			this._mode = DeferringMode.Off;
			return deferredList;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0001A564 File Offset: 0x00019364
		public override void WriteGetObject()
		{
			this.WriteObject(null, true, "WriteGetObject");
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0001A573 File Offset: 0x00019373
		public override void WriteStartObject(XamlType xamlType)
		{
			this.WriteObject(xamlType, false, "WriteStartObject");
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0001A584 File Offset: 0x00019384
		private void WriteObject(XamlType xamlType, bool fromMember, string methodName)
		{
			this._handled = false;
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateStarting:
				this.StartDeferredList();
				this._mode = DeferringMode.TemplateDeferring;
				break;
			case DeferringMode.TemplateDeferring:
				break;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					methodName
				}));
			default:
				throw new XamlInternalException(SR.Get("MissingCase", new object[]
				{
					this._mode.ToString(),
					methodName
				}));
			}
			if (fromMember)
			{
				this._deferredWriter.WriteGetObject();
			}
			else
			{
				this._deferredWriter.WriteStartObject(xamlType);
			}
			this._deferredTreeDepth++;
			this._handled = true;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0001A640 File Offset: 0x00019440
		public override void WriteEndObject()
		{
			this._handled = false;
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateDeferring:
				this._deferredWriter.WriteEndObject();
				this._handled = true;
				this._deferredTreeDepth--;
				if (this._deferredTreeDepth == 0)
				{
					this._deferredWriter.Close();
					this._deferredWriter = null;
					this._mode = DeferringMode.TemplateReady;
					return;
				}
				return;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"WriteEndObject"
				}));
			}
			throw new XamlInternalException(SR.Get("MissingCase", new object[]
			{
				this._mode.ToString(),
				"WriteEndObject"
			}));
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0001A708 File Offset: 0x00019508
		public override void WriteStartMember(XamlMember property)
		{
			this._handled = false;
			switch (this._mode)
			{
			case DeferringMode.Off:
				if (property.DeferringLoader != null)
				{
					this._mode = DeferringMode.TemplateStarting;
					return;
				}
				return;
			case DeferringMode.TemplateDeferring:
				this._deferredWriter.WriteStartMember(property);
				this._handled = true;
				return;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"WriteMember"
				}));
			}
			throw new XamlInternalException(SR.Get("MissingCase", new object[]
			{
				this._mode.ToString(),
				"WriteMember"
			}));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0001A7B8 File Offset: 0x000195B8
		public override void WriteEndMember()
		{
			this._handled = false;
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateDeferring:
				this._deferredWriter.WriteEndMember();
				this._handled = true;
				return;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"WriteEndMember"
				}));
			}
			throw new XamlInternalException(SR.Get("MissingCase", new object[]
			{
				this._mode.ToString(),
				"WriteEndMember"
			}));
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0001A850 File Offset: 0x00019650
		public override void WriteValue(object value)
		{
			this._handled = false;
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateStarting:
				if (value is XamlNodeList)
				{
					this._deferredList = (XamlNodeList)value;
					this._mode = DeferringMode.TemplateReady;
					this._handled = true;
					return;
				}
				this.StartDeferredList();
				this._mode = DeferringMode.TemplateDeferring;
				break;
			case DeferringMode.TemplateDeferring:
				break;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"WriteValue"
				}));
			default:
				throw new XamlInternalException(SR.Get("MissingCase", new object[]
				{
					this._mode.ToString(),
					"WriteValue"
				}));
			}
			this._deferredWriter.WriteValue(value);
			this._handled = true;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0001A918 File Offset: 0x00019718
		public override void WriteNamespace(NamespaceDeclaration namespaceDeclaration)
		{
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateStarting:
				this.StartDeferredList();
				this._mode = DeferringMode.TemplateDeferring;
				break;
			case DeferringMode.TemplateDeferring:
				break;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"WriteNamespace"
				}));
			default:
				throw new XamlInternalException(SR.Get("MissingCase", new object[]
				{
					this._mode.ToString(),
					"WriteNamespace"
				}));
			}
			this._deferredWriter.WriteNamespace(namespaceDeclaration);
			this._handled = true;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0001A9B8 File Offset: 0x000197B8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !base.IsDisposed && this._deferredWriter != null)
				{
					this._deferredWriter.Close();
					this._deferredWriter = null;
					this._deferredLineInfoConsumer = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0001AA0C File Offset: 0x0001980C
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._context.SchemaContext;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0001AA1C File Offset: 0x0001981C
		public void SetLineInfo(int lineNumber, int linePosition)
		{
			switch (this._mode)
			{
			case DeferringMode.Off:
				return;
			case DeferringMode.TemplateStarting:
				this.StartDeferredList();
				break;
			case DeferringMode.TemplateDeferring:
				break;
			case DeferringMode.TemplateReady:
				throw new XamlInternalException(SR.Get("TemplateNotCollected", new object[]
				{
					"SetLineInfo"
				}));
			default:
				throw new XamlInternalException(SR.Get("MissingCase", new object[]
				{
					this._mode.ToString(),
					"SetLineInfo"
				}));
			}
			if (this._deferredLineInfoConsumer != null)
			{
				this._deferredLineInfoConsumer.SetLineInfo(lineNumber, linePosition);
				return;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public bool ShouldProvideLineInfo
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0001AAB8 File Offset: 0x000198B8
		private void StartDeferredList()
		{
			if (this._deferredList == null)
			{
				this._deferredList = new XamlNodeList(this._context.SchemaContext);
				this._deferredWriter = this._deferredList.Writer;
				this._deferredLineInfoConsumer = (this._deferredWriter as IXamlLineInfoConsumer);
				this._deferredTreeDepth = 0;
			}
		}

		// Token: 0x04000166 RID: 358
		private DeferringMode _mode;

		// Token: 0x04000167 RID: 359
		private bool _handled;

		// Token: 0x04000168 RID: 360
		private ObjectWriterContext _context;

		// Token: 0x04000169 RID: 361
		private XamlNodeList _deferredList;

		// Token: 0x0400016A RID: 362
		private XamlWriter _deferredWriter;

		// Token: 0x0400016B RID: 363
		private IXamlLineInfoConsumer _deferredLineInfoConsumer;

		// Token: 0x0400016C RID: 364
		private int _deferredTreeDepth;
	}
}
