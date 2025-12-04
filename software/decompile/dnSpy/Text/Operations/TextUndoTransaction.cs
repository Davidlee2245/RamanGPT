using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000088 RID: 136
	internal sealed class TextUndoTransaction : ITextUndoTransaction, IDisposable
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001A7A4 File Offset: 0x000189A4
		public bool CanRedo
		{
			get
			{
				return this.State == UndoTransactionState.Undone;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001A7AF File Offset: 0x000189AF
		public bool CanUndo
		{
			get
			{
				return this.State == UndoTransactionState.Completed;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001A7BA File Offset: 0x000189BA
		public ITextUndoHistory History
		{
			get
			{
				return this.history;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001A7C2 File Offset: 0x000189C2
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001A7CA File Offset: 0x000189CA
		public IMergeTextUndoTransactionPolicy MergePolicy { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001A7D3 File Offset: 0x000189D3
		public ITextUndoTransaction Parent { get; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001A7DB File Offset: 0x000189DB
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001A7E3 File Offset: 0x000189E3
		public UndoTransactionState State { get; private set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001A7EC File Offset: 0x000189EC
		public IList<ITextUndoPrimitive> UndoPrimitives
		{
			get
			{
				return this.readOnlyUndoPrimitives;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001A7F4 File Offset: 0x000189F4
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001A7FC File Offset: 0x000189FC
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.description = value;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001A814 File Offset: 0x00018A14
		public TextUndoTransaction(TextUndoHistory history, ITextUndoTransaction parent, string description)
		{
			if (history == null)
			{
				throw new ArgumentNullException("history");
			}
			this.history = history;
			this.Parent = parent;
			this.undoPrimitives = new List<ITextUndoPrimitive>();
			this.readOnlyUndoPrimitives = new ReadOnlyCollection<ITextUndoPrimitive>(this.undoPrimitives);
			this.State = UndoTransactionState.Open;
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			this.description = description;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001A87D File Offset: 0x00018A7D
		public void AddUndo(ITextUndoPrimitive undo)
		{
			if (undo == null)
			{
				throw new ArgumentNullException("undo");
			}
			if (this.State != UndoTransactionState.Open)
			{
				throw new InvalidOperationException();
			}
			this.undoPrimitives.Add(undo);
			undo.Parent = this;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001A8AE File Offset: 0x00018AAE
		public void Cancel()
		{
			if (this.State != UndoTransactionState.Open)
			{
				throw new InvalidOperationException();
			}
			this.State = UndoTransactionState.Canceled;
			this.history.OnCanceled(this);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001A8D1 File Offset: 0x00018AD1
		public void Complete()
		{
			if (this.State != UndoTransactionState.Open)
			{
				throw new InvalidOperationException();
			}
			this.State = UndoTransactionState.Completed;
			this.history.OnCompleted(this);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001A8F4 File Offset: 0x00018AF4
		public void Do()
		{
			if (this.State != UndoTransactionState.Undone)
			{
				throw new InvalidOperationException();
			}
			this.State = UndoTransactionState.Redoing;
			foreach (ITextUndoPrimitive textUndoPrimitive in this.undoPrimitives)
			{
				textUndoPrimitive.Do();
			}
			this.State = UndoTransactionState.Completed;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001A964 File Offset: 0x00018B64
		public void Undo()
		{
			if (this.State != UndoTransactionState.Completed)
			{
				throw new InvalidOperationException();
			}
			this.State = UndoTransactionState.Undoing;
			for (int i = this.undoPrimitives.Count - 1; i >= 0; i--)
			{
				this.undoPrimitives[i].Undo();
			}
			this.State = UndoTransactionState.Undone;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001A9B7 File Offset: 0x00018BB7
		public void Invalidate()
		{
			this.State = UndoTransactionState.Invalid;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001A9C0 File Offset: 0x00018BC0
		public void Dispose()
		{
			if (this.State != UndoTransactionState.Completed && this.State != UndoTransactionState.Canceled)
			{
				this.Cancel();
			}
		}

		// Token: 0x040001B4 RID: 436
		private string description;

		// Token: 0x040001B5 RID: 437
		private readonly TextUndoHistory history;

		// Token: 0x040001B6 RID: 438
		private readonly List<ITextUndoPrimitive> undoPrimitives;

		// Token: 0x040001B7 RID: 439
		private readonly ReadOnlyCollection<ITextUndoPrimitive> readOnlyUndoPrimitives;
	}
}
