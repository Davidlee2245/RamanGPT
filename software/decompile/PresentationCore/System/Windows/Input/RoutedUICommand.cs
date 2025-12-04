using System;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020000C7 RID: 199
	[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	public class RoutedUICommand : RoutedCommand
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x0008F88F File Offset: 0x0008DE8F
		public RoutedUICommand()
		{
			this._text = string.Empty;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0008F8A2 File Offset: 0x0008DEA2
		public RoutedUICommand(string text, string name, Type ownerType) : this(text, name, ownerType, null)
		{
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0008F8AE File Offset: 0x0008DEAE
		public RoutedUICommand(string text, string name, Type ownerType, InputGestureCollection inputGestures) : base(name, ownerType, inputGestures)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this._text = text;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0008F8CF File Offset: 0x0008DECF
		internal RoutedUICommand(string name, Type ownerType, byte commandId) : base(name, ownerType, commandId)
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0008F8DA File Offset: 0x0008DEDA
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0008F8F6 File Offset: 0x0008DEF6
		public string Text
		{
			get
			{
				if (this._text == null)
				{
					this._text = this.GetText();
				}
				return this._text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._text = value;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0008F910 File Offset: 0x0008DF10
		private string GetText()
		{
			if (base.OwnerType == typeof(ApplicationCommands))
			{
				return ApplicationCommands.GetUIText(base.CommandId);
			}
			if (base.OwnerType == typeof(NavigationCommands))
			{
				return NavigationCommands.GetUIText(base.CommandId);
			}
			if (base.OwnerType == typeof(MediaCommands))
			{
				return MediaCommands.GetUIText(base.CommandId);
			}
			if (base.OwnerType == typeof(ComponentCommands))
			{
				return ComponentCommands.GetUIText(base.CommandId);
			}
			return null;
		}

		// Token: 0x040004C3 RID: 1219
		private string _text;
	}
}
