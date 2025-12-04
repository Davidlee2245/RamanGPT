using System;
using MS.Internal.Xaml.Context;

namespace System.Xaml
{
	// Token: 0x0200000A RID: 10
	internal class XamlSavedContext
	{
		// Token: 0x06000035 RID: 53 RVA: 0x0001A336 File Offset: 0x00019136
		public XamlSavedContext(SavedContextType savedContextType, ObjectWriterContext owContext, XamlContextStack<ObjectWriterFrame> stack)
		{
			this._savedContextType = savedContextType;
			this._context = owContext.SchemaContext;
			this._stack = stack;
			if (savedContextType == SavedContextType.Template)
			{
				stack.CurrentFrame.Instance = null;
			}
			this.BaseUri = owContext.BaseUri;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0001A373 File Offset: 0x00019173
		public SavedContextType SaveContextType
		{
			get
			{
				return this._savedContextType;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0001A37B File Offset: 0x0001917B
		public XamlContextStack<ObjectWriterFrame> Stack
		{
			get
			{
				return this._stack;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0001A383 File Offset: 0x00019183
		public XamlSchemaContext SchemaContext
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0001A38B File Offset: 0x0001918B
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0001A393 File Offset: 0x00019193
		public Uri BaseUri { get; private set; }

		// Token: 0x04000157 RID: 343
		private XamlSchemaContext _context;

		// Token: 0x04000158 RID: 344
		private XamlContextStack<ObjectWriterFrame> _stack;

		// Token: 0x04000159 RID: 345
		private SavedContextType _savedContextType;
	}
}
