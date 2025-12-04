using System;
using dnSpy.Contracts.MVVM;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x02000282 RID: 642
	internal sealed class AskVM : ViewModelBase
	{
		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x0005CE68 File Offset: 0x0005B068
		public string LabelMessage
		{
			get
			{
				return this.labelMessage;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x0005CE70 File Offset: 0x0005B070
		// (set) Token: 0x06001720 RID: 5920 RVA: 0x0005CE78 File Offset: 0x0005B078
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (this.text != value)
				{
					this.text = value;
					base.OnPropertyChanged("Text");
					base.HasErrorUpdated();
				}
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x0005CEA0 File Offset: 0x0005B0A0
		public object Value
		{
			get
			{
				return this.converter(this.Text);
			}
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x0005CEB4 File Offset: 0x0005B0B4
		public AskVM(string labelMessage, Func<string, object> converter, Func<string, string> verifier)
		{
			this.labelMessage = labelMessage;
			if (converter == null)
			{
				throw new ArgumentNullException("converter");
			}
			this.converter = converter;
			if (verifier == null)
			{
				throw new ArgumentNullException("verifier");
			}
			this.verifier = verifier;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0005CF08 File Offset: 0x0005B108
		protected override string Verify(string columnName)
		{
			if (columnName == "Text")
			{
				try
				{
					string error = this.verifier(this.Text);
					if (!string.IsNullOrEmpty(error))
					{
						return error;
					}
					object value = this.Value;
					return string.Empty;
				}
				catch (Exception ex)
				{
					return string.Format(dnSpy_Resources.CantConvertInputToType, ex.Message);
				}
			}
			return string.Empty;
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x0005CF7C File Offset: 0x0005B17C
		public override bool HasError
		{
			get
			{
				return !string.IsNullOrEmpty(this.Verify("Text"));
			}
		}

		// Token: 0x040008B1 RID: 2225
		private readonly string labelMessage;

		// Token: 0x040008B2 RID: 2226
		private string text = string.Empty;

		// Token: 0x040008B3 RID: 2227
		private readonly Func<string, object> converter;

		// Token: 0x040008B4 RID: 2228
		private readonly Func<string, string> verifier;
	}
}
