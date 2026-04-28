using System;
using System.Collections.Generic;
using System.Threading;

namespace EB
{
	// Token: 0x02000093 RID: 147
	public class ThreadPool
	{
		// Token: 0x060004F9 RID: 1273 RVA: 0x0001899C File Offset: 0x00016B9C
		public ThreadPool(int maxThreads)
		{
			this._maxThreads = maxThreads;
			this._queue = new Queue<ThreadPool.AsyncTask>(16);
			this._event = new AutoResetEvent(false);
			this.Start();
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000189D8 File Offset: 0x00016BD8
		public ThreadPool.AsyncTask Queue(Action<object> action, object state)
		{
			ThreadPool.AsyncTask asyncTask = new ThreadPool.AsyncTask();
			asyncTask.action = action;
			asyncTask.state = state;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				this._queue.Enqueue(asyncTask);
			}
			this.Wakeup();
			return asyncTask;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00018A44 File Offset: 0x00016C44
		public void Wait()
		{
			while (this.JoinForOne())
			{
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00018A58 File Offset: 0x00016C58
		private bool JoinForOne()
		{
			ThreadPool.AsyncTask asyncTask = null;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				if (this._queue.Count > 0)
				{
					asyncTask = this._queue.Dequeue();
				}
			}
			if (asyncTask == null)
			{
				return false;
			}
			try
			{
				asyncTask.action(asyncTask.state);
			}
			catch (Exception ex)
			{
				asyncTask.exception = ex;
			}
			asyncTask.done = true;
			return true;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00018B04 File Offset: 0x00016D04
		private void _Thread()
		{
			try
			{
				Thread.CurrentThread.Name = "threadpool";
			}
			catch
			{
			}
			while (this._running)
			{
				if (!this.JoinForOne())
				{
					this._event.WaitOne();
				}
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00018B70 File Offset: 0x00016D70
		private void Start()
		{
			if (!this._running)
			{
				this._running = true;
				for (int i = 0; i < this._maxThreads; i++)
				{
					Thread thread = new Thread(new ThreadStart(this._Thread), 262144);
					thread.Start();
				}
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00018BC4 File Offset: 0x00016DC4
		private void Wakeup()
		{
			try
			{
				this._event.Set();
			}
			catch
			{
			}
		}

		// Token: 0x040002C4 RID: 708
		private readonly int _maxThreads;

		// Token: 0x040002C5 RID: 709
		private Queue<ThreadPool.AsyncTask> _queue;

		// Token: 0x040002C6 RID: 710
		private AutoResetEvent _event;

		// Token: 0x040002C7 RID: 711
		private bool _running;

		// Token: 0x02000094 RID: 148
		public class AsyncTask
		{
			// Token: 0x040002C8 RID: 712
			public Exception exception;

			// Token: 0x040002C9 RID: 713
			public bool done;

			// Token: 0x040002CA RID: 714
			public Action<object> action;

			// Token: 0x040002CB RID: 715
			public object state;
		}
	}
}
