using System;
using System.Runtime.CompilerServices;
using CoreProxy;
using MysticAwakenModule.ComboFolder;

namespace MysticAwakenModule
{
	// Token: 0x02000004 RID: 4
	[NullableContext(1)]
	[Nullable(0)]
	public class Program
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000235C File Offset: 0x0000055C
		public static void Main(string[] arg)
		{
			Combo.SkillsInfoList.Clear();
			Program.CfgPath = arg[0];
			ConfigMysticAwaken.LoadCfg(Program.CfgPath);
			Logger.InitStream();
			HookManager.AddInternalFunctionCallBack("Pre_MysticAwakenCombo", typeof(ComboTrampoline).GetMethod("ComboHook"));
		}

		// Token: 0x04000005 RID: 5
		internal static string CfgPath;
	}
}
