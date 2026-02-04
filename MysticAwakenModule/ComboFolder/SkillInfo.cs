using System;
using System.Runtime.CompilerServices;

namespace MysticAwakenModule.ComboFolder
{
	// Token: 0x02000006 RID: 6
	[NullableContext(1)]
	[Nullable(0)]
	internal class SkillInfo
	{
		// Token: 0x0600000D RID: 13 RVA: 0x0000209A File Offset: 0x0000029A
		public SkillInfo(double dmg, int id, bool spend, Action act)
		{
			this.Damage = dmg;
			this.Id = id;
			this.CallAction = act;
			this.SpendForce = spend;
		}

		// Token: 0x0400001C RID: 28
		public double Damage;

		// Token: 0x0400001D RID: 29
		public int Id;

		// Token: 0x0400001E RID: 30
		public Action CallAction;

		// Token: 0x0400001F RID: 31
		public bool SpendForce;

		// Token: 0x04000020 RID: 32
		public DateTime CastTime;
	}
}
