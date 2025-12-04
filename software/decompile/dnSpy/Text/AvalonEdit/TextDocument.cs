using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D5 RID: 469
	internal sealed class TextDocument : ITextSource
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x00046E48 File Offset: 0x00045048
		public void VerifyAccess()
		{
			if (this.owner != null && Thread.CurrentThread != this.owner)
			{
				throw new InvalidOperationException("TextDocument can be accessed only from the thread that owns it.");
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00046E6C File Offset: 0x0004506C
		public void SetOwnerThread(Thread newOwner)
		{
			object obj = this.lockObject;
			lock (obj)
			{
				if (this.owner != null)
				{
					this.VerifyAccess();
				}
				this.owner = newOwner;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00046EBC File Offset: 0x000450BC
		public int LineCount
		{
			get
			{
				return this.lineTree.LineCount;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x00046EC9 File Offset: 0x000450C9
		public IList<DocumentLine> Lines
		{
			get
			{
				return this.lineTree;
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00046ED1 File Offset: 0x000450D1
		public DocumentLine GetLineByNumber(int lineNumber)
		{
			if (lineNumber < 1 || lineNumber > this.lineTree.LineCount)
			{
				throw new ArgumentOutOfRangeException("lineNumber");
			}
			return this.lineTree.GetByNumber(lineNumber);
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00046EFC File Offset: 0x000450FC
		public DocumentLine GetLineByOffset(int offset)
		{
			if (offset > this.rope.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			return this.lineTree.GetByOffset(offset);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00046F24 File Offset: 0x00045124
		public TextDocument(IEnumerable<char> initialText)
		{
			if (initialText == null)
			{
				throw new ArgumentNullException("initialText");
			}
			this.rope = new Rope<char>(initialText);
			this.lineTree = new DocumentLineTree(this);
			this.lineManager = new LineManager(this.lineTree, this);
			this.FireChangeEvents();
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00046F8C File Offset: 0x0004518C
		private void ThrowIfRangeInvalid(int offset, int length)
		{
			if (offset < 0 || offset > this.rope.Length)
			{
				throw new ArgumentOutOfRangeException("offset", offset, "0 <= offset <= " + this.rope.Length.ToString(CultureInfo.InvariantCulture));
			}
			if (length < 0 || offset + length > this.rope.Length)
			{
				throw new ArgumentOutOfRangeException("length", length, "0 <= length, offset(" + offset.ToString() + ")+length <= " + this.rope.Length.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00047031 File Offset: 0x00045231
		public string GetText(int offset, int length)
		{
			this.VerifyAccess();
			return this.rope.ToString(offset, length);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00047046 File Offset: 0x00045246
		public int IndexOfAny(char[] anyOf, int startIndex, int count)
		{
			return this.rope.IndexOfAny(anyOf, startIndex, count);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00047056 File Offset: 0x00045256
		public char GetCharAt(int offset)
		{
			return this.rope[offset];
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00047064 File Offset: 0x00045264
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.rope.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00047078 File Offset: 0x00045278
		public char[] ToCharArray(int startIndex, int length)
		{
			char[] array = new char[length];
			this.CopyTo(startIndex, array, 0, length);
			return array;
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00047098 File Offset: 0x00045298
		public string Text
		{
			get
			{
				this.VerifyAccess();
				string completeText = (this.cachedText != null) ? (this.cachedText.Target as string) : null;
				if (completeText == null)
				{
					completeText = this.rope.ToString();
					this.cachedText = new WeakReference(completeText);
				}
				return completeText;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x000470E3 File Offset: 0x000452E3
		public int TextLength
		{
			get
			{
				this.VerifyAccess();
				return this.rope.Length;
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x000470F8 File Offset: 0x000452F8
		public ITextSource CreateSnapshot()
		{
			object obj = this.lockObject;
			ITextSource result;
			lock (obj)
			{
				result = new RopeTextSource(this.rope);
			}
			return result;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00047140 File Offset: 0x00045340
		public void WriteTextTo(TextWriter writer)
		{
			this.VerifyAccess();
			this.rope.WriteTo(writer, 0, this.rope.Length);
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00047160 File Offset: 0x00045360
		public void WriteTextTo(TextWriter writer, int offset, int length)
		{
			this.VerifyAccess();
			this.rope.WriteTo(writer, offset, length);
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00047176 File Offset: 0x00045376
		public void BeginUpdate()
		{
			this.VerifyAccess();
			if (this.inDocumentChanging)
			{
				throw new InvalidOperationException("Cannot change document within another document change.");
			}
			this.beginUpdateCount++;
			int num = this.beginUpdateCount;
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x000471A8 File Offset: 0x000453A8
		public void EndUpdate()
		{
			this.VerifyAccess();
			if (this.inDocumentChanging)
			{
				throw new InvalidOperationException("Cannot end update within document change.");
			}
			if (this.beginUpdateCount == 0)
			{
				throw new InvalidOperationException("No update is active.");
			}
			if (this.beginUpdateCount == 1)
			{
				this.FireChangeEvents();
				this.beginUpdateCount = 0;
				return;
			}
			this.beginUpdateCount--;
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00047208 File Offset: 0x00045408
		internal void FireChangeEvents()
		{
			while (this.fireTextChanged)
			{
				this.fireTextChanged = false;
				int textLength = this.rope.Length;
				if (textLength != this.oldTextLength)
				{
					this.oldTextLength = textLength;
				}
				int lineCount = this.lineTree.LineCount;
				if (lineCount != this.oldLineCount)
				{
					this.oldLineCount = lineCount;
				}
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00047260 File Offset: 0x00045460
		public void Replace(int offset, int length, string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			StringTextSource textSource = new StringTextSource(text);
			this.BeginUpdate();
			try
			{
				this.inDocumentChanging = true;
				try
				{
					this.ThrowIfRangeInvalid(offset, length);
					this.DoReplace(offset, length, textSource);
				}
				finally
				{
					this.inDocumentChanging = false;
				}
			}
			finally
			{
				this.EndUpdate();
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x000472D0 File Offset: 0x000454D0
		private void DoReplace(int offset, int length, ITextSource newText)
		{
			if (length == 0 && newText.TextLength == 0)
			{
				return;
			}
			if (length == 0)
			{
				StringTextSource empty = StringTextSource.Empty;
			}
			else if (length < 100)
			{
				new StringTextSource(this.rope.ToString(offset, length));
			}
			else
			{
				new RopeTextSource(this.rope.GetRange(offset, length));
			}
			this.cachedText = null;
			this.fireTextChanged = true;
			object obj = this.lockObject;
			lock (obj)
			{
				if (offset == 0 && length == this.rope.Length)
				{
					this.rope.Clear();
					RopeTextSource newRopeTextSource = newText as RopeTextSource;
					if (newRopeTextSource != null)
					{
						this.rope.InsertRange(0, newRopeTextSource.GetRope());
					}
					else
					{
						this.rope.InsertText(0, newText.Text);
					}
					this.lineManager.Rebuild();
				}
				else
				{
					this.rope.RemoveRange(offset, length);
					this.lineManager.Remove(offset, length);
					RopeTextSource newRopeTextSource2 = newText as RopeTextSource;
					if (newRopeTextSource2 != null)
					{
						this.rope.InsertRange(offset, newRopeTextSource2.GetRope());
					}
					else
					{
						this.rope.InsertText(offset, newText.Text);
					}
					this.lineManager.Insert(offset, newText);
				}
			}
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0004740C File Offset: 0x0004560C
		[Conditional("DEBUG")]
		internal void DebugVerifyAccess()
		{
			this.VerifyAccess();
		}

		// Token: 0x040006B5 RID: 1717
		private readonly object lockObject = new object();

		// Token: 0x040006B6 RID: 1718
		private Thread owner = Thread.CurrentThread;

		// Token: 0x040006B7 RID: 1719
		private readonly Rope<char> rope;

		// Token: 0x040006B8 RID: 1720
		private readonly DocumentLineTree lineTree;

		// Token: 0x040006B9 RID: 1721
		private readonly LineManager lineManager;

		// Token: 0x040006BA RID: 1722
		private WeakReference cachedText;

		// Token: 0x040006BB RID: 1723
		private int beginUpdateCount;

		// Token: 0x040006BC RID: 1724
		private int oldTextLength;

		// Token: 0x040006BD RID: 1725
		private int oldLineCount;

		// Token: 0x040006BE RID: 1726
		private bool fireTextChanged;

		// Token: 0x040006BF RID: 1727
		internal bool inDocumentChanging;
	}
}
