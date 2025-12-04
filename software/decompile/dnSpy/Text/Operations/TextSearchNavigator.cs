using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000080 RID: 128
	internal sealed class TextSearchNavigator : ITextSearchNavigator
	{
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00018AEC File Offset: 0x00016CEC
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00018AF4 File Offset: 0x00016CF4
		public string SearchTerm { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00018AFD File Offset: 0x00016CFD
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00018B05 File Offset: 0x00016D05
		public string ReplaceTerm { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00018B0E File Offset: 0x00016D0E
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00018B16 File Offset: 0x00016D16
		public FindOptions SearchOptions { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00018B1F File Offset: 0x00016D1F
		public SnapshotSpan? CurrentResult
		{
			get
			{
				return this.currentResult;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00018B28 File Offset: 0x00016D28
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00018B84 File Offset: 0x00016D84
		public SnapshotPoint? StartPoint
		{
			get
			{
				SnapshotPoint? snapshotPoint = this.startPoint;
				if (snapshotPoint != null)
				{
					this.startPoint = new SnapshotPoint?(this.startPoint.Value.TranslateTo(this.buffer.CurrentSnapshot, ((this.SearchOptions & FindOptions.SearchReverse) != FindOptions.None) ? PointTrackingMode.Negative : PointTrackingMode.Positive));
				}
				return this.startPoint;
			}
			set
			{
				if (value != null && value.Value.Snapshot.TextBuffer != this.buffer)
				{
					throw new ArgumentException();
				}
				this.startPoint = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00018BC3 File Offset: 0x00016DC3
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00018BCB File Offset: 0x00016DCB
		public ITrackingSpan SearchSpan
		{
			get
			{
				return this.searchSpan;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.TextBuffer != this.buffer)
				{
					throw new ArgumentException();
				}
				this.searchSpan = value;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00018BF6 File Offset: 0x00016DF6
		public TextSearchNavigator(ITextBuffer buffer, ITextSearchService2 textSearchService2)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			if (textSearchService2 == null)
			{
				throw new ArgumentNullException("textSearchService2");
			}
			this.textSearchService2 = textSearchService2;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00018C2A File Offset: 0x00016E2A
		private bool IsValidStartingPosition(SnapshotSpan range, SnapshotPoint startingPosition)
		{
			return range.Snapshot == startingPosition.Snapshot && range.Start <= startingPosition && startingPosition <= range.End;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00018C69 File Offset: 0x00016E69
		private bool FindFailed()
		{
			this.currentResult = null;
			return false;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00018C78 File Offset: 0x00016E78
		public bool Find()
		{
			if (this.SearchTerm == null)
			{
				throw new InvalidOperationException();
			}
			if (this.SearchTerm.Length == 0)
			{
				throw new InvalidOperationException();
			}
			SnapshotPoint startingPosition;
			if (this.CurrentResult != null)
			{
				if ((this.SearchOptions & FindOptions.SearchReverse) != FindOptions.None)
				{
					if (this.CurrentResult.Value.End.Position > 0)
					{
						startingPosition = this.CurrentResult.Value.End - 1;
					}
					else
					{
						if ((this.SearchOptions & FindOptions.Wrap) == FindOptions.None)
						{
							return this.FindFailed();
						}
						startingPosition = new SnapshotPoint(this.CurrentResult.Value.Snapshot, this.CurrentResult.Value.Snapshot.Length);
					}
				}
				else if (this.CurrentResult.Value.Start.Position != this.CurrentResult.Value.Snapshot.Length)
				{
					startingPosition = this.CurrentResult.Value.Start + 1;
				}
				else
				{
					if ((this.SearchOptions & FindOptions.Wrap) == FindOptions.None)
					{
						return this.FindFailed();
					}
					startingPosition = new SnapshotPoint(this.CurrentResult.Value.Snapshot, 0);
				}
			}
			else if (this.StartPoint != null)
			{
				startingPosition = this.StartPoint.Value;
			}
			else
			{
				startingPosition = new SnapshotPoint(this.buffer.CurrentSnapshot, 0);
			}
			startingPosition = startingPosition.TranslateTo(this.buffer.CurrentSnapshot, ((this.SearchOptions & FindOptions.SearchReverse) != FindOptions.None) ? PointTrackingMode.Negative : PointTrackingMode.Positive);
			ITrackingSpan trackingSpan = this.searchSpan;
			SnapshotSpan spanToUse = (trackingSpan != null) ? trackingSpan.GetSpan(this.buffer.CurrentSnapshot) : new SnapshotSpan(this.buffer.CurrentSnapshot, 0, this.buffer.CurrentSnapshot.Length);
			if (!this.IsValidStartingPosition(spanToUse, startingPosition))
			{
				return this.FindFailed();
			}
			using (IEnumerator<SnapshotSpan> enumerator = this.textSearchService2.FindAll(spanToUse, startingPosition, this.SearchTerm, this.SearchOptions).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					SnapshotSpan result = enumerator.Current;
					this.currentResult = new SnapshotSpan?(result);
					return true;
				}
			}
			return this.FindFailed();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00018EFC File Offset: 0x000170FC
		public bool Replace()
		{
			if (this.SearchTerm == null)
			{
				throw new InvalidOperationException();
			}
			if (this.SearchTerm.Length == 0)
			{
				throw new InvalidOperationException();
			}
			if (this.CurrentResult == null)
			{
				throw new InvalidOperationException();
			}
			if (this.ReplaceTerm == null)
			{
				throw new InvalidOperationException();
			}
			ITrackingSpan trackingSpan = this.searchSpan;
			SnapshotSpan spanToUse = (trackingSpan != null) ? trackingSpan.GetSpan(this.CurrentResult.Value.Snapshot) : new SnapshotSpan(this.CurrentResult.Value.Snapshot, 0, this.CurrentResult.Value.Snapshot.Length);
			SnapshotSpan searchRange;
			if ((this.SearchOptions & FindOptions.SearchReverse) != FindOptions.None)
			{
				if (spanToUse.Start > this.CurrentResult.Value.End)
				{
					return false;
				}
				searchRange = new SnapshotSpan(spanToUse.Start, this.CurrentResult.Value.End);
			}
			else
			{
				if (this.CurrentResult.Value.Start > spanToUse.End)
				{
					return false;
				}
				searchRange = new SnapshotSpan(this.CurrentResult.Value.Start, spanToUse.End);
			}
			string expandedReplacePattern;
			SnapshotSpan? span = this.textSearchService2.FindForReplace(searchRange, this.SearchTerm, this.ReplaceTerm, this.SearchOptions, out expandedReplacePattern);
			if (span == null)
			{
				return false;
			}
			bool result;
			using (ITextEdit ed = this.buffer.CreateEdit())
			{
				if (!ed.Replace(span.Value.TranslateTo(this.buffer.CurrentSnapshot, SpanTrackingMode.EdgeInclusive).Span, expandedReplacePattern))
				{
					result = false;
				}
				else
				{
					ed.Apply();
					result = !ed.Canceled;
				}
			}
			return result;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00019100 File Offset: 0x00017300
		public void ClearCurrentResult()
		{
			this.currentResult = null;
		}

		// Token: 0x04000192 RID: 402
		private SnapshotSpan? currentResult;

		// Token: 0x04000193 RID: 403
		private SnapshotPoint? startPoint;

		// Token: 0x04000194 RID: 404
		private ITrackingSpan searchSpan;

		// Token: 0x04000195 RID: 405
		private readonly ITextBuffer buffer;

		// Token: 0x04000196 RID: 406
		private readonly ITextSearchService2 textSearchService2;
	}
}
