using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Groups
{
	// Token: 0x020000A0 RID: 160
	internal sealed class TextViewOptionsGroup : ITextViewOptionsGroup
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001B30C File Offset: 0x0001950C
		IEnumerable<IWpfTextView> ITextViewOptionsGroup.TextViews
		{
			get
			{
				return this.textViews.ToArray();
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600060E RID: 1550 RVA: 0x0001B31C File Offset: 0x0001951C
		// (remove) Token: 0x0600060F RID: 1551 RVA: 0x0001B354 File Offset: 0x00019554
		public event EventHandler<TextViewOptionChangedEventArgs> TextViewOptionChanged;

		// Token: 0x06000610 RID: 1552 RVA: 0x0001B38C File Offset: 0x0001958C
		public TextViewOptionsGroup(string groupName, IContentTypeRegistryService contentTypeRegistryService, ContentTypeOptionDefinition[] defaultOptions, OptionsStorage optionsStorage)
		{
			if (defaultOptions == null)
			{
				throw new ArgumentNullException("defaultOptions");
			}
			if (optionsStorage == null)
			{
				throw new ArgumentNullException("optionsStorage");
			}
			if (contentTypeRegistryService == null)
			{
				throw new ArgumentNullException("contentTypeRegistryService");
			}
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textViews = new List<IWpfTextView>();
			this.toOptions = new Dictionary<IContentType, TextViewGroupOptionCollection>();
			if (groupName == null)
			{
				throw new ArgumentNullException("groupName");
			}
			this.groupName = groupName;
			foreach (ContentTypeOptionDefinition option in defaultOptions)
			{
				if (option.Name != null)
				{
					IContentType ct = (option.ContentType == null) ? null : contentTypeRegistryService.GetContentType(option.ContentType);
					if (ct != null)
					{
						TextViewGroupOptionCollection coll;
						if (!this.toOptions.TryGetValue(ct, out coll))
						{
							this.toOptions.Add(ct, coll = new TextViewGroupOptionCollection(ct));
						}
						coll.Add(new TextViewGroupOption(this, option));
					}
				}
			}
			foreach (TextViewGroupOptionCollection coll2 in this.toOptions.Values)
			{
				optionsStorage.InitializeOptions(groupName, coll2);
			}
			this.optionsStorage = optionsStorage;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001B4CC File Offset: 0x000196CC
		private TextViewGroupOptionCollection GetCollection(string contentType)
		{
			return this.GetCollection(this.contentTypeRegistryService.GetContentType(contentType));
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001B4E0 File Offset: 0x000196E0
		private TextViewGroupOptionCollection GetCollection(IContentType contentType)
		{
			if (contentType == null)
			{
				contentType = this.contentTypeRegistryService.GetContentType("any");
			}
			if (contentType == null)
			{
				return this.ErrorCollection;
			}
			TextViewGroupOptionCollection coll;
			if (this.toOptions.TryGetValue(contentType, out coll))
			{
				return coll;
			}
			List<IContentType> contentTypes = new List<IContentType>();
			TextViewOptionsGroup.GetContentTypes(contentType, contentTypes);
			foreach (IContentType ct in contentTypes)
			{
				if (this.toOptions.TryGetValue(ct, out coll))
				{
					break;
				}
			}
			if (coll == null)
			{
				coll = this.ErrorCollection;
			}
			this.toOptions.Add(contentType, coll);
			return coll;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001B590 File Offset: 0x00019790
		private static void GetContentTypes(IContentType contentType, List<IContentType> list)
		{
			if (contentType == null)
			{
				return;
			}
			list.AddRange(contentType.BaseTypes);
			foreach (IContentType contentType2 in contentType.BaseTypes)
			{
				TextViewOptionsGroup.GetContentTypes(contentType2, list);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0001B5EC File Offset: 0x000197EC
		private TextViewGroupOptionCollection ErrorCollection
		{
			get
			{
				TextViewGroupOptionCollection result;
				if ((result = this.errorCollection) == null)
				{
					result = (this.errorCollection = new TextViewGroupOptionCollection(this.contentTypeRegistryService.UnknownContentType));
				}
				return result;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001B61C File Offset: 0x0001981C
		public bool HasOption<T>(string contentType, EditorOptionKey<T> option)
		{
			return this.HasOption(contentType, option.Name);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001B62C File Offset: 0x0001982C
		public bool HasOption(string contentType, string optionId)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetCollection(contentType).HasOption(optionId);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001B657 File Offset: 0x00019857
		public T GetOptionValue<T>(string contentType, EditorOptionKey<T> option)
		{
			return (T)((object)this.GetOptionValue(contentType, option.Name));
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001B66C File Offset: 0x0001986C
		public object GetOptionValue(string contentType, string optionId)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetCollection(contentType).GetOptionValue(optionId);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001B697 File Offset: 0x00019897
		public void SetOptionValue<T>(string contentType, EditorOptionKey<T> option, T value)
		{
			this.SetOptionValue(contentType, option.Name, value);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001B6AD File Offset: 0x000198AD
		public void SetOptionValue(string contentType, string optionId, object value)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			this.GetCollection(contentType).SetOptionValue(optionId, value);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001B6D9 File Offset: 0x000198D9
		internal void TextViewCreated(IWpfTextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (textView.IsClosed)
			{
				return;
			}
			this.textViews.Add(textView);
			new TextViewOptionsGroup.TextViewListener(this, textView);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001B708 File Offset: 0x00019908
		public void OptionChanged(TextViewGroupOption option)
		{
			if (this.optionsStorage == null)
			{
				return;
			}
			if (this.writeOptionHash.Contains(option))
			{
				return;
			}
			try
			{
				this.writeOptionHash.Add(option);
				this.optionsStorage.Write(this.groupName, option);
				foreach (IWpfTextView textView in this.textViews.ToArray())
				{
					TextViewGroupOptionCollection coll = this.GetCollection(textView.TextDataModel.ContentType);
					if (StringComparer.OrdinalIgnoreCase.Equals(option.Definition.ContentType, coll.ContentType.TypeName))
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
				EventHandler<TextViewOptionChangedEventArgs> textViewOptionChanged = this.TextViewOptionChanged;
				if (textViewOptionChanged != null)
				{
					textViewOptionChanged(this, new TextViewOptionChangedEventArgs(option.Definition.ContentType, option.Definition.Name));
				}
			}
			finally
			{
				this.writeOptionHash.Remove(option);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001B818 File Offset: 0x00019A18
		private void OptionChanged(IWpfTextView textView, EditorOptionChangedEventArgs e)
		{
			TextViewGroupOptionCollection coll = this.GetCollection(textView.TextDataModel.ContentType);
			if (!coll.HasOption(e.OptionId))
			{
				return;
			}
			coll.SetOptionValue(e.OptionId, textView.Options.GetOptionValue(e.OptionId));
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001B864 File Offset: 0x00019A64
		private void InitializeOptions(IWpfTextView textView, IContentType beforeContentType, IContentType afterContentType, bool force)
		{
			TextViewGroupOptionCollection oldColl = this.GetCollection(beforeContentType);
			TextViewGroupOptionCollection newColl = this.GetCollection(afterContentType);
			if (!force && oldColl == newColl)
			{
				return;
			}
			newColl.InitializeOptions(textView);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001B891 File Offset: 0x00019A91
		private void Closed(IWpfTextView textView)
		{
			this.textViews.Remove(textView);
		}

		// Token: 0x040001CB RID: 459
		private readonly List<IWpfTextView> textViews;

		// Token: 0x040001CC RID: 460
		private readonly Dictionary<IContentType, TextViewGroupOptionCollection> toOptions;

		// Token: 0x040001CD RID: 461
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040001CE RID: 462
		private readonly OptionsStorage optionsStorage;

		// Token: 0x040001CF RID: 463
		private readonly string groupName;

		// Token: 0x040001D0 RID: 464
		private TextViewGroupOptionCollection errorCollection;

		// Token: 0x040001D1 RID: 465
		private readonly HashSet<TextViewGroupOption> writeOptionHash = new HashSet<TextViewGroupOption>();

		// Token: 0x020007B3 RID: 1971
		private sealed class TextViewListener
		{
			// Token: 0x06003AF8 RID: 15096 RVA: 0x000E480C File Offset: 0x000E2A0C
			public TextViewListener(TextViewOptionsGroup owner, IWpfTextView textView)
			{
				this.owner = owner;
				this.textView = textView;
				textView.Closed += this.TextView_Closed;
				textView.Options.OptionChanged += this.Options_OptionChanged;
				textView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
				owner.InitializeOptions(textView, null, textView.TextDataModel.ContentType, true);
			}

			// Token: 0x06003AF9 RID: 15097 RVA: 0x000E4881 File Offset: 0x000E2A81
			private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
			{
				if (this.textView.IsClosed)
				{
					return;
				}
				this.owner.OptionChanged(this.textView, e);
			}

			// Token: 0x06003AFA RID: 15098 RVA: 0x000E48A3 File Offset: 0x000E2AA3
			private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
			{
				if (this.textView.IsClosed)
				{
					return;
				}
				this.owner.InitializeOptions(this.textView, e.BeforeContentType, e.AfterContentType, false);
			}

			// Token: 0x06003AFB RID: 15099 RVA: 0x000E48D4 File Offset: 0x000E2AD4
			private void TextView_Closed(object sender, EventArgs e)
			{
				this.textView.Closed -= this.TextView_Closed;
				this.textView.Options.OptionChanged -= this.Options_OptionChanged;
				this.textView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
				this.owner.Closed(this.textView);
			}

			// Token: 0x040017D0 RID: 6096
			private readonly TextViewOptionsGroup owner;

			// Token: 0x040017D1 RID: 6097
			private readonly IWpfTextView textView;
		}
	}
}
