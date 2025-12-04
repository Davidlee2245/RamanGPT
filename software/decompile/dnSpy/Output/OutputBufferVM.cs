using System;
using System.Collections.Generic;
using System.Windows;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Output;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Output
{
	// Token: 0x02000245 RID: 581
	internal sealed class OutputBufferVM : ViewModelBase, IOutputTextPane, IOutputWriter, ITextColorWriter
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x000578D7 File Offset: 0x00055AD7
		public IInputElement FocusedElement
		{
			get
			{
				return this.logEditor.FocusedElement;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x000578E4 File Offset: 0x00055AE4
		public object TextEditorUIObject
		{
			get
			{
				return this.logEditor.UIObject;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x000578F1 File Offset: 0x00055AF1
		public double ZoomLevel
		{
			get
			{
				return this.logEditor.TextView.ZoomLevel;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x00057903 File Offset: 0x00055B03
		public Guid Guid { get; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x0005790B File Offset: 0x00055B0B
		public string Name { get; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x00057913 File Offset: 0x00055B13
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x0005791B File Offset: 0x00055B1B
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				if (this.index != value)
				{
					this.index = value;
					base.OnPropertyChanged("KeyboardShortcut");
				}
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x00057938 File Offset: 0x00055B38
		public string KeyboardShortcut
		{
			get
			{
				if (this.index >= 10)
				{
					return string.Empty;
				}
				if (this.index == 9)
				{
					return string.Empty;
				}
				return "(" + string.Format(dnSpy_Resources.ShortCutKeyCtrlDIGIT, (this.index + 1) % 10) + ")";
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x0005798E File Offset: 0x00055B8E
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x0005799B File Offset: 0x00055B9B
		public WordWrapStyles WordWrapStyle
		{
			get
			{
				return this.logEditor.WordWrapStyle;
			}
			set
			{
				this.logEditor.WordWrapStyle = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x000579A9 File Offset: 0x00055BA9
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x000579B6 File Offset: 0x00055BB6
		public bool ShowLineNumbers
		{
			get
			{
				return this.logEditor.ShowLineNumbers;
			}
			set
			{
				this.logEditor.ShowLineNumbers = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x000579C4 File Offset: 0x00055BC4
		private bool ShowTimestamps
		{
			get
			{
				return this.logEditor.TextView.Options.GetOptionValue<bool>(DefaultOutputOptions.ShowTimestampsId);
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x000579E0 File Offset: 0x00055BE0
		private string TimestampDateTimeFormat
		{
			get
			{
				return this.logEditor.TextView.Options.GetOptionValue<string>(DefaultOutputOptions.TimestampDateTimeFormatId);
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x000579FC File Offset: 0x00055BFC
		public OutputBufferVM(IEditorOperationsFactoryService editorOperationsFactoryService, Guid guid, string name, ILogEditor logEditor)
		{
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(logEditor.TextView);
			this.Guid = guid;
			this.Name = name;
			this.logEditor = logEditor;
			this.index = -1;
			this.needTimestamp = true;
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x00057A3C File Offset: 0x00055C3C
		public bool CanCopy
		{
			get
			{
				if (!this.logEditor.TextView.Selection.IsEmpty)
				{
					return true;
				}
				ITextSnapshotLine line = this.logEditor.TextView.Caret.Position.BufferPosition.GetContainingLine();
				return this.logEditor.TextView.Options.GetOptionValue<bool>(DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId) || !string.IsNullOrWhiteSpace(line.GetText());
			}
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00057AB4 File Offset: 0x00055CB4
		public void Copy()
		{
			this.editorOperations.CopySelection();
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00057AC2 File Offset: 0x00055CC2
		public void Clear()
		{
			this.logEditor.Clear();
			this.needTimestamp = true;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00057AD6 File Offset: 0x00055CD6
		public string GetText()
		{
			return this.logEditor.GetText();
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00057AE3 File Offset: 0x00055CE3
		public ICachedWriter CreateWriter()
		{
			return new CachedWriter(this);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00057AEB File Offset: 0x00055CEB
		public void Write(object color, string s)
		{
			this.WriteInternal(color, s);
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00057AF5 File Offset: 0x00055CF5
		public void Write(TextColor color, string s)
		{
			this.WriteInternal(color.Box(), s);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00057B04 File Offset: 0x00055D04
		public void WriteLine(TextColor color, string s)
		{
			this.WriteLine(color.Box(), s);
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00057B13 File Offset: 0x00055D13
		public void WriteLine(object color, string s)
		{
			this.WriteInternal(color, s);
			this.WriteInternal(BoxedTextColor.Text, Environment.NewLine);
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00057B30 File Offset: 0x00055D30
		public void Write(IEnumerable<ColorAndText> text)
		{
			foreach (ColorAndText t in text)
			{
				this.WriteInternal(t.Color, t.Text);
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00057B88 File Offset: 0x00055D88
		private void WriteInternal(object color, string text)
		{
			if (text == null)
			{
				return;
			}
			int so = 0;
			while (so < text.Length)
			{
				if (this.needTimestamp)
				{
					this.needTimestamp = false;
					if (this.ShowTimestamps)
					{
						string format = this.TimestampDateTimeFormat;
						if (!string.IsNullOrWhiteSpace(format))
						{
							this.logEditor.Write(DateTime.Now.ToString(format), BoxedTextColor.DebugLogTimestamp);
							this.logEditor.Write(" ", BoxedTextColor.Text);
						}
					}
				}
				int nlOffs = text.IndexOfAny(LineConstants.newLineChars, so);
				if (nlOffs < 0)
				{
					this.logEditor.Write((so == 0) ? text : text.Substring(so, text.Length - so), color);
					return;
				}
				int nlLen = (text[nlOffs] == '\r' && nlOffs + 1 < text.Length && text[nlOffs + 1] == '\n') ? 2 : 1;
				int soNext = nlOffs + nlLen;
				this.logEditor.Write(text.Substring(so, soNext - so), color);
				so = soNext;
				this.needTimestamp = true;
			}
		}

		// Token: 0x04000811 RID: 2065
		private int index;

		// Token: 0x04000812 RID: 2066
		private readonly ILogEditor logEditor;

		// Token: 0x04000813 RID: 2067
		private readonly IEditorOperations editorOperations;

		// Token: 0x04000814 RID: 2068
		private bool needTimestamp;
	}
}
