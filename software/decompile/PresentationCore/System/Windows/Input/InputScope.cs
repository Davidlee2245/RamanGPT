using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020004A6 RID: 1190
	[TypeConverter("System.Windows.Input.InputScopeConverter, PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	public class InputScope
	{
		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06003171 RID: 12657 RVA: 0x00130CF3 File Offset: 0x0012F2F3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public IList Names
		{
			get
			{
				return (IList)this._scopeNames;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x00130D00 File Offset: 0x0012F300
		// (set) Token: 0x06003173 RID: 12659 RVA: 0x00130D08 File Offset: 0x0012F308
		[DefaultValue(null)]
		public string SrgsMarkup
		{
			get
			{
				return this._srgsMarkup;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._srgsMarkup = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x00130D1F File Offset: 0x0012F31F
		// (set) Token: 0x06003175 RID: 12661 RVA: 0x00130D27 File Offset: 0x0012F327
		[DefaultValue(null)]
		public string RegularExpression
		{
			get
			{
				return this._regexString;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._regexString = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06003176 RID: 12662 RVA: 0x00130D3E File Offset: 0x0012F33E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public IList PhraseList
		{
			get
			{
				return (IList)this._phraseList;
			}
		}

		// Token: 0x04001FF9 RID: 8185
		private IList<InputScopeName> _scopeNames = new List<InputScopeName>();

		// Token: 0x04001FFA RID: 8186
		private IList<InputScopePhrase> _phraseList = new List<InputScopePhrase>();

		// Token: 0x04001FFB RID: 8187
		private string _regexString;

		// Token: 0x04001FFC RID: 8188
		private string _srgsMarkup;
	}
}
