using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace MysticAwakenModule
{
	// Token: 0x02000003 RID: 3
	[NullableContext(1)]
	[Nullable(0)]
	internal class Logger
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000021F8 File Offset: 0x000003F8
		internal static void InitStream()
		{
			try
			{
				Logger.Close();
				if (!Directory.Exists("Logs"))
				{
					Directory.CreateDirectory("Logs");
				}
				if (File.Exists("Logs\\CharModuleLog.txt"))
				{
					File.Delete("Logs\\CharModuleLog.txt");
				}
				Logger.Fs = File.Open("Logs\\CharModuleLog.txt", FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);
				Logger.Sw = new StreamWriter(Logger.Fs, Encoding.UTF8);
				Logger.Sw.AutoFlush = true;
				Logger.Sw.WriteLine("---Start Session---" + DateTime.Now.ToString("HH:mm:ss:fff"));
			}
			catch
			{
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000022A4 File Offset: 0x000004A4
		internal static void WriteIfFull(string t, bool IgnoreThread = false)
		{
			try
			{
				t = string.Concat(new string[]
				{
					t,
					" Thread: ",
					Thread.CurrentThread.ManagedThreadId.ToString(),
					" ",
					DateTime.Now.ToString("HH:mm:ss:fff")
				});
				if (!(Logger.prevstr == t))
				{
					Logger.prevstr = t;
					try
					{
						if (Logger.Fs != null && Logger.Sw != null && Logger.Fs.CanWrite)
						{
							Logger.Sw.WriteLine(t);
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000205F File Offset: 0x0000025F
		internal static void Close()
		{
			if (Logger.Fs != null)
			{
				Logger.Fs.Dispose();
				Logger.Fs = null;
			}
		}

		// Token: 0x04000001 RID: 1
		[Nullable(2)]
		private static FileStream Fs = null;

		// Token: 0x04000002 RID: 2
		[Nullable(2)]
		private static StreamWriter Sw = null;

		// Token: 0x04000003 RID: 3
		private static object locker = new object();

		// Token: 0x04000004 RID: 4
		private static string prevstr = "";
	}
}
