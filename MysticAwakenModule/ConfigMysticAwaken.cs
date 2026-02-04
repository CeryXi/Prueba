using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace MysticAwakenModule
{
	// Token: 0x02000005 RID: 5
	public class ConfigMysticAwaken
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000023A8 File Offset: 0x000005A8
		[NullableContext(1)]
		public static void LoadCfg(string cfg)
		{
			if (!File.Exists(cfg))
			{
				MessageBox.Show("Config not found.");
				return;
			}
			string[] array = File.ReadAllLines(cfg);
			for (int i = 0; i < array.Length; i++)
			{
				MemberInfo[] member = typeof(ConfigMysticAwaken).GetMember(array[i].Split('=', StringSplitOptions.None)[0]);
				if (member != null && member.Length != 0)
				{
					if (((FieldInfo)member[0]).FieldType == typeof(int))
					{
						((FieldInfo)member[0]).SetValue(null, Convert.ToInt32(array[i].Split('=', StringSplitOptions.None)[1]));
					}
					else if (((FieldInfo)member[0]).FieldType == typeof(string))
					{
						((FieldInfo)member[0]).SetValue(null, array[i].Split('=', StringSplitOptions.None)[1]);
					}
					else if (((FieldInfo)member[0]).FieldType == typeof(long))
					{
						((FieldInfo)member[0]).SetValue(null, Convert.ToInt64(array[i].Split('=', StringSplitOptions.None)[1]));
					}
					else if (((FieldInfo)member[0]).FieldType == typeof(float))
					{
						((FieldInfo)member[0]).SetValue(null, Convert.ToSingle(array[i].Split('=', StringSplitOptions.None)[1]));
					}
					else if (((FieldInfo)member[0]).FieldType == typeof(bool))
					{
						((FieldInfo)member[0]).SetValue(null, (array[i].Split('=', StringSplitOptions.None)[1] == "true") > false);
					}
				}
			}
		}

		// Token: 0x04000006 RID: 6
		public static bool DamagePriority = true;

		// Token: 0x04000007 RID: 7
		public static bool ThirdBlink = false;

		// Token: 0x04000008 RID: 8
		public static bool RapidStreamEnable = true;

		// Token: 0x04000009 RID: 9
		public static bool TidalBurstEnable = true;

		// Token: 0x0400000A RID: 10
		public static bool DragonStrikeEnable = true;

		// Token: 0x0400000B RID: 11
		public static bool HurricaneSweepEnable = true;

		// Token: 0x0400000C RID: 12
		public static bool SpiralTorpedoEnable = true;

		// Token: 0x0400000D RID: 13
		public static bool EarthSplitterEnable = true;

		// Token: 0x0400000E RID: 14
		public static bool GushingWatersEnable = true;

		// Token: 0x0400000F RID: 15
		public static bool SeaBurialEnable = true;

		// Token: 0x04000010 RID: 16
		public static bool MagnusSkillEnable = true;

		// Token: 0x04000011 RID: 17
		public static bool WaveOrbEnable = true;

		// Token: 0x04000012 RID: 18
		public static bool RisingDragonEnable = true;

		// Token: 0x04000013 RID: 19
		public static bool DeathCloutEnable = true;

		// Token: 0x04000014 RID: 20
		public static bool SAfterSpace = false;

		// Token: 0x04000015 RID: 21
		public static bool UseTorpedoInsteadBlink = true;

		// Token: 0x04000016 RID: 22
		public static bool BackDirection = false;

		// Token: 0x04000017 RID: 23
		public static bool DanceBackEnable = true;

		// Token: 0x04000018 RID: 24
		public static bool SilentStepEnable = true;

		// Token: 0x04000019 RID: 25
		public static int SpaceEveryXSec = 15000;

		// Token: 0x0400001A RID: 26
		public static int BlinkEveryXSec = 0;

		// Token: 0x0400001B RID: 27
		public static bool UseBSRSkill = true;
	}
}
