using System;

namespace System.Windows
{
	// Token: 0x0200044B RID: 1099
	internal struct RouteItem
	{
		// Token: 0x06002ED7 RID: 11991 RVA: 0x00128F23 File Offset: 0x00127523
		internal RouteItem(object target, RoutedEventHandlerInfo routedEventHandlerInfo)
		{
			this._target = target;
			this._routedEventHandlerInfo = routedEventHandlerInfo;
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x00128F33 File Offset: 0x00127533
		internal object Target
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x00128F3B File Offset: 0x0012753B
		internal void InvokeHandler(RoutedEventArgs routedEventArgs)
		{
			this._routedEventHandlerInfo.InvokeHandler(this._target, routedEventArgs);
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x00128F4F File Offset: 0x0012754F
		public override bool Equals(object o)
		{
			return this.Equals((RouteItem)o);
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x00128F5D File Offset: 0x0012755D
		public bool Equals(RouteItem routeItem)
		{
			return routeItem._target == this._target && routeItem._routedEventHandlerInfo == this._routedEventHandlerInfo;
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x00128F80 File Offset: 0x00127580
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x00128F92 File Offset: 0x00127592
		public static bool operator ==(RouteItem routeItem1, RouteItem routeItem2)
		{
			return routeItem1.Equals(routeItem2);
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x00128F9C File Offset: 0x0012759C
		public static bool operator !=(RouteItem routeItem1, RouteItem routeItem2)
		{
			return !routeItem1.Equals(routeItem2);
		}

		// Token: 0x04001EE6 RID: 7910
		private object _target;

		// Token: 0x04001EE7 RID: 7911
		private RoutedEventHandlerInfo _routedEventHandlerInfo;
	}
}
