using System;

namespace System.Windows
{
	// Token: 0x0200041E RID: 1054
	internal struct ClassHandlers
	{
		// Token: 0x06002CD6 RID: 11478 RVA: 0x00121AB7 File Offset: 0x001200B7
		public override bool Equals(object o)
		{
			return this.Equals((ClassHandlers)o);
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x00121AC5 File Offset: 0x001200C5
		public bool Equals(ClassHandlers classHandlers)
		{
			return classHandlers.RoutedEvent == this.RoutedEvent && classHandlers.Handlers == this.Handlers;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x00121AE5 File Offset: 0x001200E5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x00121AF7 File Offset: 0x001200F7
		public static bool operator ==(ClassHandlers classHandlers1, ClassHandlers classHandlers2)
		{
			return classHandlers1.Equals(classHandlers2);
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x00121B01 File Offset: 0x00120101
		public static bool operator !=(ClassHandlers classHandlers1, ClassHandlers classHandlers2)
		{
			return !classHandlers1.Equals(classHandlers2);
		}

		// Token: 0x04001E31 RID: 7729
		internal RoutedEvent RoutedEvent;

		// Token: 0x04001E32 RID: 7730
		internal RoutedEventHandlerInfoList Handlers;

		// Token: 0x04001E33 RID: 7731
		internal bool HasSelfHandlers;
	}
}
