using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000086 RID: 134
	[Export(typeof(ITextUndoHistoryRegistry))]
	internal sealed class TextUndoHistoryRegistry : ITextUndoHistoryRegistry
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x0001A451 File Offset: 0x00018651
		public void AttachHistory(object context, ITextUndoHistory history)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (history == null)
			{
				throw new ArgumentNullException("history");
			}
			if (!(context is IPropertyOwner))
			{
				throw new ArgumentException();
			}
			if (!(history is TextUndoHistory))
			{
				throw new ArgumentException();
			}
			throw new NotSupportedException();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001A490 File Offset: 0x00018690
		public ITextUndoHistory GetHistory(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IPropertyOwner propertyOwner = context as IPropertyOwner;
			if (propertyOwner == null)
			{
				throw new ArgumentException();
			}
			TextUndoHistory history;
			if (propertyOwner.Properties.TryGetProperty<TextUndoHistory>(TextUndoHistoryRegistry.textUndoHistoryKey, out history))
			{
				return history;
			}
			throw new ArgumentException();
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001A4D4 File Offset: 0x000186D4
		public ITextUndoHistory RegisterHistory(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IPropertyOwner propertyOwner = context as IPropertyOwner;
			if (propertyOwner == null)
			{
				throw new ArgumentException();
			}
			return propertyOwner.Properties.GetOrCreateSingletonProperty<TextUndoHistory>(TextUndoHistoryRegistry.textUndoHistoryKey, () => new TextUndoHistory(propertyOwner));
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001A530 File Offset: 0x00018730
		public void RemoveHistory(ITextUndoHistory history)
		{
			if (history == null)
			{
				throw new ArgumentException();
			}
			TextUndoHistory textUndoHistory = history as TextUndoHistory;
			if (textUndoHistory == null)
			{
				throw new ArgumentException();
			}
			textUndoHistory.PropertyOwner.Properties.RemoveProperty(TextUndoHistoryRegistry.textUndoHistoryKey);
			textUndoHistory.Dispose();
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001A565 File Offset: 0x00018765
		public bool TryGetHistory(object context, out ITextUndoHistory history)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IPropertyOwner propertyOwner = context as IPropertyOwner;
			if (propertyOwner == null)
			{
				throw new ArgumentException();
			}
			return propertyOwner.Properties.TryGetProperty<ITextUndoHistory>(TextUndoHistoryRegistry.textUndoHistoryKey, out history);
		}

		// Token: 0x040001AB RID: 427
		private static readonly object textUndoHistoryKey = typeof(ITextUndoHistory);
	}
}
