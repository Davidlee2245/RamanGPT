using System;
using System.ComponentModel;
using System.Windows.Threading;
using MS.Internal;

namespace System.Windows.Data
{
	// Token: 0x02000194 RID: 404
	public abstract class DataSourceProvider : INotifyPropertyChanged, ISupportInitialize
	{
		// Token: 0x06000FC9 RID: 4041 RVA: 0x00058189 File Offset: 0x00056789
		protected DataSourceProvider()
		{
			this._dispatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x000581A3 File Offset: 0x000567A3
		public void InitialLoad()
		{
			if (!this.IsInitialLoadEnabled || this._initialLoadCalled)
			{
				return;
			}
			this._initialLoadCalled = true;
			this.BeginQuery();
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x000581C3 File Offset: 0x000567C3
		public void Refresh()
		{
			this._initialLoadCalled = true;
			this.BeginQuery();
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x000581D2 File Offset: 0x000567D2
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x000581DA File Offset: 0x000567DA
		[DefaultValue(true)]
		public bool IsInitialLoadEnabled
		{
			get
			{
				return this._isInitialLoadEnabled;
			}
			set
			{
				this._isInitialLoadEnabled = value;
				this.OnPropertyChanged(new PropertyChangedEventArgs("IsInitialLoadEnabled"));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000581F3 File Offset: 0x000567F3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000FCF RID: 4047 RVA: 0x000581FC File Offset: 0x000567FC
		// (remove) Token: 0x06000FD0 RID: 4048 RVA: 0x00058234 File Offset: 0x00056834
		public event EventHandler DataChanged;

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00058269 File Offset: 0x00056869
		public Exception Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00058271 File Offset: 0x00056871
		public virtual IDisposable DeferRefresh()
		{
			this._deferLevel++;
			return new DataSourceProvider.DeferHelper(this);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00058287 File Offset: 0x00056887
		void ISupportInitialize.BeginInit()
		{
			this.BeginInit();
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0005828F File Offset: 0x0005688F
		void ISupportInitialize.EndInit()
		{
			this.EndInit();
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000FD5 RID: 4053 RVA: 0x00058297 File Offset: 0x00056897
		// (remove) Token: 0x06000FD6 RID: 4054 RVA: 0x000582A0 File Offset: 0x000568A0
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add
			{
				this.PropertyChanged += value;
			}
			remove
			{
				this.PropertyChanged -= value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x000582A9 File Offset: 0x000568A9
		protected bool IsRefreshDeferred
		{
			get
			{
				return this._deferLevel > 0 || (!this.IsInitialLoadEnabled && !this._initialLoadCalled);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x000582C9 File Offset: 0x000568C9
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x000582D1 File Offset: 0x000568D1
		protected Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
			set
			{
				if (this._dispatcher != value)
				{
					this._dispatcher = value;
				}
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002771B File Offset: 0x00025D1B
		protected virtual void BeginQuery()
		{
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x000582E3 File Offset: 0x000568E3
		protected void OnQueryFinished(object newData)
		{
			this.OnQueryFinished(newData, null, null, null);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x000582F0 File Offset: 0x000568F0
		protected virtual void OnQueryFinished(object newData, Exception error, DispatcherOperationCallback completionWork, object callbackArguments)
		{
			Invariant.Assert(this.Dispatcher != null);
			if (this.Dispatcher.CheckAccess())
			{
				this.UpdateWithNewResult(error, newData, completionWork, callbackArguments);
				return;
			}
			this.Dispatcher.BeginInvoke(DispatcherPriority.Normal, DataSourceProvider.UpdateWithNewResultCallback, new object[]
			{
				this,
				error,
				newData,
				completionWork,
				callbackArguments
			});
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000FDD RID: 4061 RVA: 0x00058354 File Offset: 0x00056954
		// (remove) Token: 0x06000FDE RID: 4062 RVA: 0x0005838C File Offset: 0x0005698C
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000FDF RID: 4063 RVA: 0x000583C1 File Offset: 0x000569C1
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, e);
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x000583D8 File Offset: 0x000569D8
		protected virtual void BeginInit()
		{
			this._deferLevel++;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x000583E8 File Offset: 0x000569E8
		protected virtual void EndInit()
		{
			this.EndDefer();
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x000583F0 File Offset: 0x000569F0
		private void EndDefer()
		{
			this._deferLevel--;
			if (this._deferLevel == 0)
			{
				this.Refresh();
			}
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00058410 File Offset: 0x00056A10
		private static object UpdateWithNewResult(object arg)
		{
			object[] array = (object[])arg;
			Invariant.Assert(array.Length == 5);
			DataSourceProvider dataSourceProvider = (DataSourceProvider)array[0];
			Exception error = (Exception)array[1];
			object newData = array[2];
			DispatcherOperationCallback completionWork = (DispatcherOperationCallback)array[3];
			object callbackArgs = array[4];
			dataSourceProvider.UpdateWithNewResult(error, newData, completionWork, callbackArgs);
			return null;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00058460 File Offset: 0x00056A60
		private void UpdateWithNewResult(Exception error, object newData, DispatcherOperationCallback completionWork, object callbackArgs)
		{
			bool flag = this._error != error;
			this._error = error;
			if (error != null)
			{
				newData = null;
				this._initialLoadCalled = false;
			}
			this._data = newData;
			if (completionWork != null)
			{
				completionWork(callbackArgs);
			}
			this.OnPropertyChanged(new PropertyChangedEventArgs("Data"));
			if (this.DataChanged != null)
			{
				this.DataChanged(this, EventArgs.Empty);
			}
			if (flag)
			{
				this.OnPropertyChanged(new PropertyChangedEventArgs("Error"));
			}
		}

		// Token: 0x040012BA RID: 4794
		private bool _isInitialLoadEnabled = true;

		// Token: 0x040012BB RID: 4795
		private bool _initialLoadCalled;

		// Token: 0x040012BC RID: 4796
		private int _deferLevel;

		// Token: 0x040012BD RID: 4797
		private object _data;

		// Token: 0x040012BE RID: 4798
		private Exception _error;

		// Token: 0x040012BF RID: 4799
		private Dispatcher _dispatcher;

		// Token: 0x040012C0 RID: 4800
		private static readonly DispatcherOperationCallback UpdateWithNewResultCallback = new DispatcherOperationCallback(DataSourceProvider.UpdateWithNewResult);

		// Token: 0x02000328 RID: 808
		private class DeferHelper : IDisposable
		{
			// Token: 0x0600170A RID: 5898 RVA: 0x000623A5 File Offset: 0x000609A5
			public DeferHelper(DataSourceProvider provider)
			{
				this._provider = provider;
			}

			// Token: 0x0600170B RID: 5899 RVA: 0x000623B4 File Offset: 0x000609B4
			public void Dispose()
			{
				GC.SuppressFinalize(this);
				if (this._provider != null)
				{
					this._provider.EndDefer();
					this._provider = null;
				}
			}

			// Token: 0x04001A53 RID: 6739
			private DataSourceProvider _provider;
		}
	}
}
