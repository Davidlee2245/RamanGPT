using System;

namespace System.Windows.Ink
{
	// Token: 0x0200034A RID: 842
	public class DrawingAttributesReplacedEventArgs : EventArgs
	{
		// Token: 0x060023DC RID: 9180 RVA: 0x000FD61E File Offset: 0x000FBC1E
		public DrawingAttributesReplacedEventArgs(DrawingAttributes newDrawingAttributes, DrawingAttributes previousDrawingAttributes)
		{
			if (newDrawingAttributes == null)
			{
				throw new ArgumentNullException("newDrawingAttributes");
			}
			if (previousDrawingAttributes == null)
			{
				throw new ArgumentNullException("previousDrawingAttributes");
			}
			this._newDrawingAttributes = newDrawingAttributes;
			this._previousDrawingAttributes = previousDrawingAttributes;
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x000FD65C File Offset: 0x000FBC5C
		public DrawingAttributes NewDrawingAttributes
		{
			get
			{
				return this._newDrawingAttributes;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x000FD664 File Offset: 0x000FBC64
		public DrawingAttributes PreviousDrawingAttributes
		{
			get
			{
				return this._previousDrawingAttributes;
			}
		}

		// Token: 0x040016C3 RID: 5827
		private DrawingAttributes _newDrawingAttributes;

		// Token: 0x040016C4 RID: 5828
		private DrawingAttributes _previousDrawingAttributes;
	}
}
