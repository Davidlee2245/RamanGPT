using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Groups
{
	// Token: 0x0200009F RID: 159
	internal sealed class TextViewGroupOptionCollection
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0001B0F7 File Offset: 0x000192F7
		public List<TextViewGroupOption> Options { get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001B0FF File Offset: 0x000192FF
		public IContentType ContentType { get; }

		// Token: 0x06000607 RID: 1543 RVA: 0x0001B107 File Offset: 0x00019307
		public TextViewGroupOptionCollection(IContentType contentType)
		{
			this.Options = new List<TextViewGroupOption>();
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.ContentType = contentType;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001B130 File Offset: 0x00019330
		public void Add(TextViewGroupOption option)
		{
			this.Options.Add(option);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001B140 File Offset: 0x00019340
		public bool HasOption(string optionId)
		{
			using (List<TextViewGroupOption>.Enumerator enumerator = this.Options.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.OptionId == optionId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001B1A0 File Offset: 0x000193A0
		public object GetOptionValue(string optionId)
		{
			foreach (TextViewGroupOption option in this.Options)
			{
				if (option.OptionId == optionId)
				{
					return option.Value;
				}
			}
			throw new ArgumentException("Invalid optionId: " + optionId, "optionId");
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001B21C File Offset: 0x0001941C
		public void SetOptionValue(string optionId, object value)
		{
			foreach (TextViewGroupOption option in this.Options)
			{
				if (option.OptionId == optionId)
				{
					option.Value = value;
					return;
				}
			}
			throw new ArgumentException("Invalid optionId: " + optionId, "optionId");
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001B298 File Offset: 0x00019498
		public void InitializeOptions(IWpfTextView textView)
		{
			foreach (TextViewGroupOption option in this.Options)
			{
				try
				{
					textView.Options.SetOptionValue(option.OptionId, option.Value);
				}
				catch (ArgumentException)
				{
				}
			}
		}
	}
}
