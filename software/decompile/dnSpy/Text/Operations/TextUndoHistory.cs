using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000085 RID: 133
	internal sealed class TextUndoHistory : ITextUndoHistory, IPropertyOwner
	{
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00019F48 File Offset: 0x00018148
		public IPropertyOwner PropertyOwner { get; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00019F50 File Offset: 0x00018150
		public PropertyCollection Properties { get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00019F58 File Offset: 0x00018158
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00019F60 File Offset: 0x00018160
		public TextUndoHistoryState State { get; private set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00019F69 File Offset: 0x00018169
		public ITextUndoTransaction CurrentTransaction
		{
			get
			{
				return this.currentTransaction;
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060005A0 RID: 1440 RVA: 0x00019F74 File Offset: 0x00018174
		// (remove) Token: 0x060005A1 RID: 1441 RVA: 0x00019FAC File Offset: 0x000181AC
		public event EventHandler<TextUndoRedoEventArgs> UndoRedoHappened;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060005A2 RID: 1442 RVA: 0x00019FE4 File Offset: 0x000181E4
		// (remove) Token: 0x060005A3 RID: 1443 RVA: 0x0001A01C File Offset: 0x0001821C
		public event EventHandler<TextUndoTransactionCompletedEventArgs> UndoTransactionCompleted;

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001A051 File Offset: 0x00018251
		public bool CanRedo
		{
			get
			{
				return this.redoList.Count > 0;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001A061 File Offset: 0x00018261
		public bool CanUndo
		{
			get
			{
				return this.undoList.Count > 0;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001A071 File Offset: 0x00018271
		public ITextUndoTransaction LastRedoTransaction
		{
			get
			{
				return this.redoList.FirstOrDefault<TextUndoTransaction>();
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001A07E File Offset: 0x0001827E
		public ITextUndoTransaction LastUndoTransaction
		{
			get
			{
				return this.undoList.FirstOrDefault<TextUndoTransaction>();
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001A08B File Offset: 0x0001828B
		public string RedoDescription
		{
			get
			{
				ITextUndoTransaction lastRedoTransaction = this.LastRedoTransaction;
				if (lastRedoTransaction == null)
				{
					return null;
				}
				return lastRedoTransaction.Description;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001A09E File Offset: 0x0001829E
		public string UndoDescription
		{
			get
			{
				ITextUndoTransaction lastUndoTransaction = this.LastUndoTransaction;
				if (lastUndoTransaction == null)
				{
					return null;
				}
				return lastUndoTransaction.Description;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001A0B1 File Offset: 0x000182B1
		public IEnumerable<ITextUndoTransaction> RedoStack
		{
			get
			{
				return this.readOnlyRedoList;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001A0B9 File Offset: 0x000182B9
		public IEnumerable<ITextUndoTransaction> UndoStack
		{
			get
			{
				return this.readOnlyUndoList;
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001A0C4 File Offset: 0x000182C4
		public TextUndoHistory(IPropertyOwner propertyOwner)
		{
			this.State = TextUndoHistoryState.Idle;
			if (propertyOwner == null)
			{
				throw new ArgumentNullException("propertyOwner");
			}
			this.PropertyOwner = propertyOwner;
			this.Properties = new PropertyCollection();
			this.redoList = new List<TextUndoTransaction>();
			this.undoList = new List<TextUndoTransaction>();
			this.readOnlyRedoList = new ReadOnlyCollection<TextUndoTransaction>(this.redoList);
			this.readOnlyUndoList = new ReadOnlyCollection<TextUndoTransaction>(this.undoList);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001A137 File Offset: 0x00018337
		public void OnCompleted(TextUndoTransaction transaction)
		{
			if (this.currentTransaction != transaction)
			{
				throw new InvalidOperationException();
			}
			this.currentTransaction = null;
			this.undoList.Add(transaction);
			EventHandler<TextUndoTransactionCompletedEventArgs> undoTransactionCompleted = this.UndoTransactionCompleted;
			if (undoTransactionCompleted == null)
			{
				return;
			}
			undoTransactionCompleted(this, new TextUndoTransactionCompletedEventArgs(transaction, TextUndoTransactionCompletionResult.TransactionAdded));
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001A173 File Offset: 0x00018373
		public void OnCanceled(TextUndoTransaction transaction)
		{
			if (this.currentTransaction != transaction)
			{
				throw new InvalidOperationException();
			}
			this.currentTransaction = null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001A18C File Offset: 0x0001838C
		private void ClearUndo()
		{
			foreach (TextUndoTransaction textUndoTransaction in this.undoList)
			{
				textUndoTransaction.Invalidate();
			}
			this.undoList.Clear();
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001A1E8 File Offset: 0x000183E8
		private void ClearRedo()
		{
			foreach (TextUndoTransaction textUndoTransaction in this.redoList)
			{
				textUndoTransaction.Invalidate();
			}
			this.redoList.Clear();
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001A244 File Offset: 0x00018444
		public ITextUndoTransaction CreateTransaction(string description)
		{
			if (this.State != TextUndoHistoryState.Idle)
			{
				throw new InvalidOperationException();
			}
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			if (this.currentTransaction != null)
			{
				throw new InvalidOperationException();
			}
			this.ClearRedo();
			return this.currentTransaction = new TextUndoTransaction(this, this.undoList.LastOrDefault<TextUndoTransaction>(), description);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001A29C File Offset: 0x0001849C
		public void Redo(int count)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.currentTransaction != null)
			{
				throw new InvalidOperationException();
			}
			if (this.State != TextUndoHistoryState.Idle)
			{
				throw new InvalidOperationException();
			}
			if (count > this.redoList.Count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.State = TextUndoHistoryState.Redoing;
			for (int i = 0; i < count; i++)
			{
				TextUndoTransaction transaction = this.redoList[this.redoList.Count - 1];
				this.redoList.RemoveAt(this.redoList.Count - 1);
				this.undoList.Add(transaction);
				transaction.Do();
				EventHandler<TextUndoRedoEventArgs> undoRedoHappened = this.UndoRedoHappened;
				if (undoRedoHappened != null)
				{
					undoRedoHappened(this, new TextUndoRedoEventArgs(TextUndoHistoryState.Redoing, transaction));
				}
			}
			this.State = TextUndoHistoryState.Idle;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001A364 File Offset: 0x00018564
		public void Undo(int count)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.currentTransaction != null)
			{
				throw new InvalidOperationException();
			}
			if (this.State != TextUndoHistoryState.Idle)
			{
				throw new InvalidOperationException();
			}
			if (count > this.undoList.Count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.State = TextUndoHistoryState.Undoing;
			for (int i = 0; i < count; i++)
			{
				TextUndoTransaction transaction = this.undoList[this.undoList.Count - 1];
				this.undoList.RemoveAt(this.undoList.Count - 1);
				this.redoList.Add(transaction);
				transaction.Undo();
				EventHandler<TextUndoRedoEventArgs> undoRedoHappened = this.UndoRedoHappened;
				if (undoRedoHappened != null)
				{
					undoRedoHappened(this, new TextUndoRedoEventArgs(TextUndoHistoryState.Undoing, transaction));
				}
			}
			this.State = TextUndoHistoryState.Idle;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001A42B File Offset: 0x0001862B
		public void Dispose()
		{
			TextUndoTransaction textUndoTransaction = this.currentTransaction;
			if (textUndoTransaction != null)
			{
				textUndoTransaction.Invalidate();
			}
			this.currentTransaction = null;
			this.ClearRedo();
			this.ClearUndo();
		}

		// Token: 0x040001A6 RID: 422
		private readonly List<TextUndoTransaction> redoList;

		// Token: 0x040001A7 RID: 423
		private readonly List<TextUndoTransaction> undoList;

		// Token: 0x040001A8 RID: 424
		private readonly ReadOnlyCollection<TextUndoTransaction> readOnlyRedoList;

		// Token: 0x040001A9 RID: 425
		private readonly ReadOnlyCollection<TextUndoTransaction> readOnlyUndoList;

		// Token: 0x040001AA RID: 426
		private TextUndoTransaction currentTransaction;
	}
}
