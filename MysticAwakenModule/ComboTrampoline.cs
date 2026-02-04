using System;
using System.Runtime.CompilerServices;
using MysticAwakenModule.ComboFolder;

namespace MysticAwakenModule
{
	// Token: 0x02000002 RID: 2
	public class ComboTrampoline
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		[NullableContext(1)]
		public static bool ComboHook(object[] args, out object result)
		{
			result = Combo.DoDamagePriorityCombo();
			return false;
		}
	}
}
