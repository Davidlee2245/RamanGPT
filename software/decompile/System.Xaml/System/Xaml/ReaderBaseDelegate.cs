using System;

namespace System.Xaml
{
	// Token: 0x0200002B RID: 43
	internal abstract class ReaderBaseDelegate : XamlReader, IXamlLineInfo
	{
		// Token: 0x0600016A RID: 362 RVA: 0x0001F259 File Offset: 0x0001E059
		protected ReaderBaseDelegate(XamlSchemaContext schemaContext)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._schemaContext = schemaContext;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0001F277 File Offset: 0x0001E077
		public override XamlNodeType NodeType
		{
			get
			{
				return this._currentNode.NodeType;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0001F284 File Offset: 0x0001E084
		public override bool IsEof
		{
			get
			{
				return this._currentNode.IsEof;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0001F291 File Offset: 0x0001E091
		public override NamespaceDeclaration Namespace
		{
			get
			{
				return this._currentNode.NamespaceDeclaration;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0001F29E File Offset: 0x0001E09E
		public override XamlType Type
		{
			get
			{
				return this._currentNode.XamlType;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0001F2AB File Offset: 0x0001E0AB
		public override object Value
		{
			get
			{
				return this._currentNode.Value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0001F2B8 File Offset: 0x0001E0B8
		public override XamlMember Member
		{
			get
			{
				return this._currentNode.Member;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0001F2C5 File Offset: 0x0001E0C5
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._schemaContext;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0001F2CD File Offset: 0x0001E0CD
		// (set) Token: 0x06000173 RID: 371 RVA: 0x0001F2D5 File Offset: 0x0001E0D5
		public bool HasLineInfo
		{
			get
			{
				return this._hasLineInfo;
			}
			set
			{
				this._hasLineInfo = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0001F2DE File Offset: 0x0001E0DE
		public int LineNumber
		{
			get
			{
				if (this._currentLineInfo != null)
				{
					return this._currentLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0001F2F5 File Offset: 0x0001E0F5
		public int LinePosition
		{
			get
			{
				if (this._currentLineInfo != null)
				{
					return this._currentLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x040001B1 RID: 433
		protected XamlSchemaContext _schemaContext;

		// Token: 0x040001B2 RID: 434
		protected XamlNode _currentNode;

		// Token: 0x040001B3 RID: 435
		protected LineInfo _currentLineInfo;

		// Token: 0x040001B4 RID: 436
		protected bool _hasLineInfo;
	}
}
