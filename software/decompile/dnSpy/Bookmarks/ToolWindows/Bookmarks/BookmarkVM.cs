using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using dnSpy.Bookmarks.UI;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Controls.ToolWindows;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006ED RID: 1773
	internal sealed class BookmarkVM : ViewModelBase
	{
		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x000D5E64 File Offset: 0x000D4064
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x000D5E71 File Offset: 0x000D4071
		public bool IsEnabled
		{
			get
			{
				return this.settings.IsEnabled;
			}
			set
			{
				if (this.settings.IsEnabled == value)
				{
					return;
				}
				this.Bookmark.IsEnabled = value;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x000D5E8E File Offset: 0x000D408E
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x000D5E96 File Offset: 0x000D4096
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			set
			{
				if (this.isActive == value)
				{
					return;
				}
				this.isActive = value;
				base.OnPropertyChanged("NameObject");
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x000D5EB4 File Offset: 0x000D40B4
		public ImageReference ImageReference
		{
			get
			{
				return BookmarkImageUtilities.GetImage(this.bookmarkKind);
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x000D5EC1 File Offset: 0x000D40C1
		public IBookmarkContext Context { get; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x0600361A RID: 13850 RVA: 0x000D5EC9 File Offset: 0x000D40C9
		public Bookmark Bookmark { get; }

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x000D5ED1 File Offset: 0x000D40D1
		public object NameObject
		{
			get
			{
				return new FormatterObject<BookmarkVM>(this, PredefinedTextClassifierTags.BookmarksWindowName);
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x000D5EDE File Offset: 0x000D40DE
		public object LabelsObject
		{
			get
			{
				return new FormatterObject<BookmarkVM>(this, PredefinedTextClassifierTags.BookmarksWindowLabels);
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x0600361D RID: 13853 RVA: 0x000D5EEB File Offset: 0x000D40EB
		public object LocationObject
		{
			get
			{
				return new FormatterObject<BookmarkVM>(this, PredefinedTextClassifierTags.BookmarksWindowLocation);
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x0600361E RID: 13854 RVA: 0x000D5EF8 File Offset: 0x000D40F8
		public object ModuleObject
		{
			get
			{
				return new FormatterObject<BookmarkVM>(this, PredefinedTextClassifierTags.BookmarksWindowModule);
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600361F RID: 13855 RVA: 0x000D5F05 File Offset: 0x000D4105
		internal int Order { get; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x000D5F0D File Offset: 0x000D410D
		public IEditableValue NameEditableValue { get; }

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06003621 RID: 13857 RVA: 0x000D5F15 File Offset: 0x000D4115
		public IEditValueProvider NameEditValueProvider { get; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x000D5F1D File Offset: 0x000D411D
		public IEditableValue LabelsEditableValue { get; }

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06003623 RID: 13859 RVA: 0x000D5F25 File Offset: 0x000D4125
		public IEditValueProvider LabelsEditValueProvider { get; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06003624 RID: 13860 RVA: 0x000D5F2D File Offset: 0x000D412D
		internal BookmarkLocationFormatter BookmarkLocationFormatter { get; }

		// Token: 0x06003625 RID: 13861 RVA: 0x000D5F38 File Offset: 0x000D4138
		public BookmarkVM(Bookmark bookmark, BookmarkLocationFormatter bookmarkLocationFormatter, IBookmarkContext context, int order, IEditValueProvider nameEditValueProvider, IEditValueProvider labelsEditValueProvider)
		{
			if (bookmark == null)
			{
				throw new ArgumentNullException("bookmark");
			}
			this.Bookmark = bookmark;
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.Context = context;
			this.Order = order;
			if (nameEditValueProvider == null)
			{
				throw new ArgumentNullException("nameEditValueProvider");
			}
			this.NameEditValueProvider = nameEditValueProvider;
			this.NameEditableValue = new EditableValueImpl(() => this.Bookmark.Name, delegate(string s)
			{
				this.Bookmark.Name = (s ?? string.Empty);
			}, null, EditableValueOptions.None);
			if (labelsEditValueProvider == null)
			{
				throw new ArgumentNullException("labelsEditValueProvider");
			}
			this.LabelsEditValueProvider = labelsEditValueProvider;
			this.LabelsEditableValue = new EditableValueImpl(() => this.GetLabelsString(), delegate(string s)
			{
				this.Bookmark.Labels = BookmarkVM.CreateLabelsCollection(s);
			}, null, EditableValueOptions.None);
			if (bookmarkLocationFormatter == null)
			{
				throw new ArgumentNullException("bookmarkLocationFormatter");
			}
			this.BookmarkLocationFormatter = bookmarkLocationFormatter;
			this.settings = this.Bookmark.Settings;
			this.bookmarkKind = BookmarkImageUtilities.GetBookmarkKind(this.Bookmark);
			this.BookmarkLocationFormatter.PropertyChanged += this.BookmarkLocationFormatter_PropertyChanged;
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000D6048 File Offset: 0x000D4248
		internal static ReadOnlyCollection<string> CreateLabelsCollection(string s)
		{
			return new ReadOnlyCollection<string>((from a in (s ?? string.Empty).Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries)
			select a.Trim()).ToArray<string>());
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000D60A0 File Offset: 0x000D42A0
		internal string GetLabelsString()
		{
			this.Context.UIDispatcher.VerifyAccess();
			StringBuilderTextColorOutput output = new StringBuilderTextColorOutput();
			this.Context.Formatter.WriteLabels(output, this);
			return output.ToString();
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000D60DB File Offset: 0x000D42DB
		private void UI(Action callback)
		{
			this.Context.UIDispatcher.UI(callback);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000D60F0 File Offset: 0x000D42F0
		private void BookmarkLocationFormatter_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.UI(delegate
			{
				this.BookmarkLocationFormatter_PropertyChanged_UI(e.PropertyName);
			});
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x000D6124 File Offset: 0x000D4324
		private void BookmarkLocationFormatter_PropertyChanged_UI(string propertyName)
		{
			this.Context.UIDispatcher.VerifyAccess();
			if (propertyName == "LocationProperty")
			{
				base.OnPropertyChanged("LocationObject");
				return;
			}
			if (!(propertyName == "ModuleProperty"))
			{
				return;
			}
			base.OnPropertyChanged("ModuleObject");
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000D6173 File Offset: 0x000D4373
		internal void RefreshThemeFields_UI()
		{
			this.Context.UIDispatcher.VerifyAccess();
			base.OnPropertyChanged("NameObject");
			base.OnPropertyChanged("LabelsObject");
			base.OnPropertyChanged("LocationObject");
			base.OnPropertyChanged("ModuleObject");
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000D61B1 File Offset: 0x000D43B1
		internal void RefreshLocationColumn_UI()
		{
			this.Context.UIDispatcher.VerifyAccess();
			base.OnPropertyChanged("LocationObject");
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000D61D0 File Offset: 0x000D43D0
		internal void UpdateSettings_UI(BookmarkSettings newSettings)
		{
			this.Context.UIDispatcher.VerifyAccess();
			BookmarkSettings oldSettings = this.settings;
			this.settings = newSettings;
			if (oldSettings.IsEnabled != newSettings.IsEnabled)
			{
				base.OnPropertyChanged("IsEnabled");
			}
			BookmarkKind newBookmarkKind = BookmarkImageUtilities.GetBookmarkKind(this.Bookmark);
			if (newBookmarkKind != this.bookmarkKind)
			{
				this.bookmarkKind = newBookmarkKind;
				base.OnPropertyChanged("ImageReference");
			}
			if (oldSettings.Name != newSettings.Name)
			{
				base.OnPropertyChanged("NameObject");
			}
			if (!BookmarkVM.LabelsEquals(oldSettings.Labels, newSettings.Labels))
			{
				base.OnPropertyChanged("LabelsObject");
			}
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x000D6280 File Offset: 0x000D4480
		private static bool LabelsEquals(ReadOnlyCollection<string> a, ReadOnlyCollection<string> b)
		{
			if (a == null)
			{
				a = BookmarkVM.emptyLabels;
			}
			if (b == null)
			{
				b = BookmarkVM.emptyLabels;
			}
			if (a == b)
			{
				return true;
			}
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (!StringComparer.Ordinal.Equals(a[i], b[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x000D62E5 File Offset: 0x000D44E5
		internal void ClearEditingValueProperties()
		{
			this.Context.UIDispatcher.VerifyAccess();
			this.NameEditableValue.IsEditingValue = false;
			this.LabelsEditableValue.IsEditingValue = false;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x000D630F File Offset: 0x000D450F
		internal void Dispose()
		{
			this.Context.UIDispatcher.VerifyAccess();
			this.BookmarkLocationFormatter.PropertyChanged -= this.BookmarkLocationFormatter_PropertyChanged;
			this.BookmarkLocationFormatter.Dispose();
			this.ClearEditingValueProperties();
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x000D6349 File Offset: 0x000D4549
		internal bool IsEditingValues
		{
			get
			{
				this.Context.UIDispatcher.VerifyAccess();
				return this.NameEditableValue.IsEditingValue || this.LabelsEditableValue.IsEditingValue;
			}
		}

		// Token: 0x040014DE RID: 5342
		private bool isActive;

		// Token: 0x040014E6 RID: 5350
		private BookmarkSettings settings;

		// Token: 0x040014E7 RID: 5351
		private BookmarkKind bookmarkKind;

		// Token: 0x040014E9 RID: 5353
		private static readonly ReadOnlyCollection<string> emptyLabels = new ReadOnlyCollection<string>(Array.Empty<string>());
	}
}
