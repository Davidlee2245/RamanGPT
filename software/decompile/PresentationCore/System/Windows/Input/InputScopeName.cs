using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004B0 RID: 1200
	[ContentProperty("NameValue")]
	[TypeConverter("System.Windows.Input.InputScopeNameConverter, PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	public class InputScopeName : IAddChild
	{
		// Token: 0x06003192 RID: 12690 RVA: 0x00084533 File Offset: 0x00082B33
		public InputScopeName()
		{
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x00131091 File Offset: 0x0012F691
		public InputScopeName(InputScopeNameValue nameValue)
		{
			this._nameValue = nameValue;
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x00088FFD File Offset: 0x000875FD
		public void AddChild(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x00087B63 File Offset: 0x00086163
		public void AddText(string name)
		{
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06003196 RID: 12694 RVA: 0x001310A0 File Offset: 0x0012F6A0
		// (set) Token: 0x06003197 RID: 12695 RVA: 0x001310A8 File Offset: 0x0012F6A8
		public InputScopeNameValue NameValue
		{
			get
			{
				return this._nameValue;
			}
			set
			{
				if (!this.IsValidInputScopeNameValue(value))
				{
					throw new ArgumentException(SR.Get("InputScope_InvalidInputScopeName", new object[]
					{
						"value"
					}));
				}
				this._nameValue = value;
			}
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x001310D8 File Offset: 0x0012F6D8
		private bool IsValidInputScopeNameValue(InputScopeNameValue name)
		{
			switch (name)
			{
			case InputScopeNameValue.Xml:
			case InputScopeNameValue.Srgs:
			case InputScopeNameValue.RegularExpression:
			case InputScopeNameValue.PhraseList:
			case InputScopeNameValue.Default:
			case InputScopeNameValue.Url:
			case InputScopeNameValue.FullFilePath:
			case InputScopeNameValue.FileName:
			case InputScopeNameValue.EmailUserName:
			case InputScopeNameValue.EmailSmtpAddress:
			case InputScopeNameValue.LogOnName:
			case InputScopeNameValue.PersonalFullName:
			case InputScopeNameValue.PersonalNamePrefix:
			case InputScopeNameValue.PersonalGivenName:
			case InputScopeNameValue.PersonalMiddleName:
			case InputScopeNameValue.PersonalSurname:
			case InputScopeNameValue.PersonalNameSuffix:
			case InputScopeNameValue.PostalAddress:
			case InputScopeNameValue.PostalCode:
			case InputScopeNameValue.AddressStreet:
			case InputScopeNameValue.AddressStateOrProvince:
			case InputScopeNameValue.AddressCity:
			case InputScopeNameValue.AddressCountryName:
			case InputScopeNameValue.AddressCountryShortName:
			case InputScopeNameValue.CurrencyAmountAndSymbol:
			case InputScopeNameValue.CurrencyAmount:
			case InputScopeNameValue.Date:
			case InputScopeNameValue.DateMonth:
			case InputScopeNameValue.DateDay:
			case InputScopeNameValue.DateYear:
			case InputScopeNameValue.DateMonthName:
			case InputScopeNameValue.DateDayName:
			case InputScopeNameValue.Digits:
			case InputScopeNameValue.Number:
			case InputScopeNameValue.OneChar:
			case InputScopeNameValue.Password:
			case InputScopeNameValue.TelephoneNumber:
			case InputScopeNameValue.TelephoneCountryCode:
			case InputScopeNameValue.TelephoneAreaCode:
			case InputScopeNameValue.TelephoneLocalNumber:
			case InputScopeNameValue.Time:
			case InputScopeNameValue.TimeHour:
			case InputScopeNameValue.TimeMinorSec:
			case InputScopeNameValue.NumberFullWidth:
			case InputScopeNameValue.AlphanumericHalfWidth:
			case InputScopeNameValue.AlphanumericFullWidth:
			case InputScopeNameValue.CurrencyChinese:
			case InputScopeNameValue.Bopomofo:
			case InputScopeNameValue.Hiragana:
			case InputScopeNameValue.KatakanaHalfWidth:
			case InputScopeNameValue.KatakanaFullWidth:
			case InputScopeNameValue.Hanja:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x04002021 RID: 8225
		private InputScopeNameValue _nameValue;
	}
}
