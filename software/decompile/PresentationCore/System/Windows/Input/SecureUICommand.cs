using System;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020004FE RID: 1278
	[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	internal class SecureUICommand : RoutedUICommand, ISecureCommand, ICommand
	{
		// Token: 0x0600342B RID: 13355 RVA: 0x001386A8 File Offset: 0x00136CA8
		internal SecureUICommand(string name, Type ownerType, byte commandId) : base(name, ownerType, commandId)
		{
		}
	}
}
