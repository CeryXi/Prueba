using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using CoreProxy;

namespace MysticAwakenModule.ComboFolder
{
	// Token: 0x0200000A RID: 10
	internal class Skills
	{
		// Token: 0x0600001D RID: 29 RVA: 0x000038E4 File Offset: 0x00001AE4
		public static void RapidStream()
		{
			if (!ConfigMysticAwaken.RapidStreamEnable)
			{
				return;
			}
			int num = 1;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			Combo.CastedSuccesed = false;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			int num2 = 0;
			for (;;)
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.MouseDownL();
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5)
				{
					break;
				}
				if (SkillState.CoolDowning(num))
				{
					goto Block_6;
				}
			}
			Input.FreeKeys();
			Input.KeyPress(Keys.F, 500);
			return;
			Block_6:
			Input.MouseUpL();
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.SHIFT);
			Util.SleepWithRandom((int)(300f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000039C0 File Offset: 0x00001BC0
		public static void TidalBurst()
		{
			if (!ConfigMysticAwaken.TidalBurstEnable)
			{
				return;
			}
			int num = 2;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			Combo.CastedSuccesed = false;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			int num2 = 0;
			for (;;)
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.MouseDownR();
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5)
				{
					break;
				}
				if (SkillState.CoolDowning(num))
				{
					goto Block_6;
				}
			}
			Input.FreeKeys();
			Input.KeyPress(Keys.F, 500);
			return;
			Block_6:
			Task task = Task.Delay(Util.GetRandomOffset((int)(1700f * GetterSetter.GetField<float>("SkillDelayScale", true))));
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while (!task.IsCompleted && Enemy.AimAtEnemy())
			{
				Thread.Sleep(200);
				if (stopwatch.ElapsedMilliseconds > 2000L)
				{
					break;
				}
			}
			stopwatch.Stop();
			Input.MouseUpR();
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.SHIFT);
			Combo.CastedSuccesed = true;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003ADC File Offset: 0x00001CDC
		public static bool SpeedBuff()
		{
			int num = 9;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			int num2 = 0;
			if (SkillState.CoolDowning(num))
			{
				return false;
			}
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.SPACE);
				Thread.Sleep(Util.GetRandomOffset(100));
				num2++;
				if (num2 > 5)
				{
					Input.FreeKeys();
					return false;
				}
			}
			Input.KeyUp(Keys.SPACE);
			if (ConfigMysticAwaken.BackDirection && ConfigMysticAwaken.SAfterSpace)
			{
				if (InternalModule.IsInternalReady() && InternalModule.IsInternalAimOn() && !Aim.ChecktargetMobBack())
				{
					Entity? entityCorrespondingFilter = InternalModule.GetEntityCorrespondingFilter(0);
					if (entityCorrespondingFilter != null)
					{
						Point point = InternalModule.ToBotCoords(new PointF(entityCorrespondingFilter.Value.x, entityCorrespondingFilter.Value.y));
						if (Util.GetDistance(LocalPlayer.MyPosition, point) <= 8.0)
						{
							Mouse.Rotate180();
							Point myPosition = LocalPlayer.MyPosition;
							Input.KeyDown(Keys.S);
							num2 = 0;
							while (myPosition.Equals(LocalPlayer.MyPosition) && num2 < 3)
							{
								num2++;
								Thread.Sleep(100);
							}
							if (num2 < 3)
							{
								Thread.Sleep(50);
							}
							Input.KeyUp(Keys.S);
							Combo.BackAttacktimer.Restart();
							Combo.sw.Restart();
							return true;
						}
					}
				}
			}
			else
			{
				Util.SleepWithRandom((int)(300f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			}
			return true;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003C48 File Offset: 0x00001E48
		public static void MagnusSkill()
		{
			if (!ConfigMysticAwaken.MagnusSkillEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 3;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			int num2 = 0;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			while (!SkillState.CoolDowning(num))
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyPress(Keys.Four, Util.GetRandomOffset(200));
				Util.SleepWithRandom(50);
				num2++;
				if (num2 > 5)
				{
					Input.FreeKeys();
					Skills.SwapToAwaken();
					Combo.CastedSuccesed = false;
					return;
				}
			}
			Util.SleepWithRandom((int)(1200f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Skills.SwapToAwaken();
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003D04 File Offset: 0x00001F04
		public static void GushingWaters()
		{
			if (!ConfigMysticAwaken.GushingWatersEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 7;
			int num2 = 0;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			while (!SkillState.CoolDowning(num))
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyPress(Keys.Five, Util.GetRandomOffset(100));
				Thread.Sleep(Util.GetRandomOffset(100));
				num2++;
				if (num2 > 7)
				{
					Combo.CastedSuccesed = false;
					Input.KeyPress(Keys.F, 500);
					return;
				}
			}
			Util.SleepWithRandom((int)(700f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003DC0 File Offset: 0x00001FC0
		public static void HurricaneSweep()
		{
			if (!ConfigMysticAwaken.HurricaneSweepEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 4;
			int num2 = 0;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				return;
			}
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			for (;;)
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyDown(Keys.F);
				Thread.Sleep(Util.GetRandomOffset(200));
				if (num2 > 5)
				{
					break;
				}
				num2++;
				if (SkillState.CoolDowning(num))
				{
					goto Block_7;
				}
			}
			Input.FreeKeys();
			return;
			Block_7:
			if (InternalModule.IsInternalAimOn() && InternalModule.IsInternalReady())
			{
				Enemy.AimAtEnemy();
			}
			Thread.Sleep(Util.GetRandomOffset((int)(500f * GetterSetter.GetField<float>("SkillDelayScale", true))));
			Input.KeyUp(Keys.F);
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003E98 File Offset: 0x00002098
		public static void SpiralTorpedo()
		{
			if (!ConfigMysticAwaken.SpiralTorpedoEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 5;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				return;
			}
			int num2 = 0;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			while (!SkillState.CoolDowning(num))
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyDown(Keys.W);
				Util.SleepWithRandom(50);
				Input.KeyDown(Keys.F);
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5)
				{
					Input.FreeKeys();
					Input.KeyPress(Keys.F, 500);
					return;
				}
			}
			Input.KeyUp(Keys.F);
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.W);
			Thread.Sleep(Util.GetRandomOffset((int)(500f * GetterSetter.GetField<float>("SkillDelayScale", true))));
			Mouse.Rotate180();
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003F90 File Offset: 0x00002190
		public static void EarthSplitter()
		{
			if (!ConfigMysticAwaken.EarthSplitterEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 6;
			int num2 = 0;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return;
			}
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			while (!SkillState.CoolDowning(num))
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.KeyDown(Keys.S);
				Thread.Sleep(Util.GetRandomOffset(50));
				Input.MouseDownR();
				Thread.Sleep(Util.GetRandomOffset(150));
				num2++;
				if (num2 > 6)
				{
					Input.FreeKeys();
					Input.KeyPress(Keys.F, 500);
					return;
				}
			}
			Input.MouseUpR();
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.S);
			Thread.Sleep((int)(700f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004080 File Offset: 0x00002280
		public static void WaveOrb()
		{
			if (!ConfigMysticAwaken.WaveOrbEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 10;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				return;
			}
			int num2 = 0;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			for (;;)
			{
				if (num2 > 1)
				{
					Enemy.AimAtEnemy();
				}
				Input.MouseDownL();
				Util.SleepWithRandom(50);
				Input.MouseDownR();
				Thread.Sleep(Util.GetRandomOffset(200));
				if (num2 > 5)
				{
					break;
				}
				num2++;
				if (SkillState.CoolDowning(num))
				{
					goto Block_7;
				}
			}
			Input.FreeKeys();
			Input.KeyPress(Keys.F, 500);
			return;
			Block_7:
			Input.MouseUpR();
			Util.SleepWithRandom(50);
			Input.MouseUpL();
			Util.SleepWithRandom((int)(1300f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000415C File Offset: 0x0000235C
		public static void SeaBurial()
		{
			if (!ConfigMysticAwaken.SeaBurialEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 8;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				return;
			}
			int num2 = 0;
			if ((!InternalModule.IsInternalAimOn() || !InternalModule.IsInternalReady()) && !Aim.CheckTargetСrosshair())
			{
				Enemy.AimAtEnemy();
				return;
			}
			if (!Skills.SpaceCaller)
			{
				Input.MouseDownR();
				Thread.Sleep(450);
				Enemy.AimAtEnemy();
			}
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.W);
				Util.SleepWithRandom(50);
				Input.MouseDownR();
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 7)
				{
					Input.FreeKeys();
					return;
				}
			}
			Input.MouseUpR();
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.W);
			Thread.Sleep(Util.GetRandomOffset((int)(1300f * GetterSetter.GetField<float>("SkillDelayScale", true))));
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004248 File Offset: 0x00002448
		public static void RisingDragon()
		{
			if (!ConfigMysticAwaken.RisingDragonEnable)
			{
				return;
			}
			bool flag = Util.IsBSRFull();
			Combo.CastedSuccesed = false;
			int num = 14;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return;
			}
			int num2 = 0;
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.KeyDown(Keys.Q);
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5)
				{
					Input.FreeKeys();
					Input.KeyPress(Keys.F, 500);
					return;
				}
			}
			Input.KeyUp(Keys.Q);
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.SHIFT);
			Util.SleepWithRandom((int)(800f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			if (flag && !Util.IsBSRFull())
			{
				Combo.LastBuf = DateTime.Now.AddMilliseconds((double)(60000 - ConfigMysticAwaken.SpaceEveryXSec));
			}
			if (!Aim.CheckTargetСrosshair() && !Enemy.AimAtEnemy())
			{
				return;
			}
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004354 File Offset: 0x00002554
		public static void DeathClout()
		{
			if (!ConfigMysticAwaken.DeathCloutEnable)
			{
				return;
			}
			Combo.CastedSuccesed = false;
			int num = 11;
			int num2 = 0;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return;
			}
			if ((!InternalModule.IsInternalReady() || !InternalModule.IsInternalAimOn()) && !Aim.CheckTargetСrosshair() && !Enemy.AimAtEnemy())
			{
				return;
			}
			if (!SkillState.CoolDowning(17))
			{
				if (!Skills.RabamZ() && !SkillState.CoolDowning(16) && !Skills.Twisted())
				{
					return;
				}
			}
			else if (!SkillState.CoolDowning(15))
			{
				if (!Skills.RabamX() && !SkillState.CoolDowning(16) && !Skills.Twisted())
				{
					return;
				}
			}
			else
			{
				if (SkillState.CoolDowning(16))
				{
					return;
				}
				if (!Skills.Twisted())
				{
					return;
				}
			}
			if (Enemy.AimAtEnemy())
			{
				while (!SkillState.CoolDowning(num))
				{
					if (num2 > 1)
					{
						Enemy.AimAtEnemy();
					}
					Input.KeyPress(Keys.Two, 100);
					Util.SleepWithRandom(100);
					num2++;
					if (num2 > 6 && !SkillState.CoolDowning(num))
					{
						Input.FreeKeys();
						return;
					}
				}
				if (Enemy.AimAtEnemy())
				{
					Input.MouseDownL();
					Thread.Sleep(Util.GetRandomOffset((int)(1000f * GetterSetter.GetField<float>("SkillDelayScale", true))));
					if (Enemy.AimAtEnemy())
					{
						Enemy.AimAtEnemy();
						Thread.Sleep(Util.GetRandomOffset((int)(1900f * GetterSetter.GetField<float>("SkillDelayScale", true))));
					}
				}
			}
			Input.MouseUpL();
			Skills.SwapToAwaken();
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000044B4 File Offset: 0x000026B4
		public static bool RabamX()
		{
			Combo.CastedSuccesed = false;
			int num = 15;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return false;
			}
			int num2 = 0;
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.KeyDown(Keys.X);
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5 && !SkillState.CoolDowning(num))
				{
					Input.FreeKeys();
					return false;
				}
			}
			Input.KeyUp(Keys.X);
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.SHIFT);
			Util.SleepWithRandom((int)(800f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
			return true;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004578 File Offset: 0x00002778
		public static bool RabamZ()
		{
			Combo.CastedSuccesed = false;
			int num = 17;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return false;
			}
			int num2 = 0;
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.KeyDown(Keys.Z);
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5 && !SkillState.CoolDowning(num))
				{
					Input.FreeKeys();
					return false;
				}
			}
			Input.KeyUp(Keys.Z);
			Util.SleepWithRandom(50);
			Input.KeyUp(Keys.SHIFT);
			Util.SleepWithRandom((int)(700f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
			return true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000463C File Offset: 0x0000283C
		public static bool Twisted()
		{
			Combo.CastedSuccesed = false;
			int num = 16;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			if (SkillState.CoolDowning(num))
			{
				Combo.CastedSuccesed = true;
				return false;
			}
			int num2 = 0;
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.Q);
				Thread.Sleep(Util.GetRandomOffset(200));
				num2++;
				if (num2 > 5 && !SkillState.CoolDowning(num))
				{
					Input.FreeKeys();
					return false;
				}
			}
			Input.KeyUp(Keys.Q);
			Util.SleepWithRandom((int)(1000f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Combo.CastedSuccesed = true;
			return true;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000046E0 File Offset: 0x000028E0
		private static void SwapToAwaken()
		{
			Enemy.AimAtEnemy();
			if (ConfigMysticAwaken.SeaBurialEnable && !SkillState.CoolDowning(8))
			{
				Skills.SpaceCaller = true;
				Skills.SeaBurial();
				Skills.SpaceCaller = false;
				if (Combo.CastedSuccesed)
				{
					return;
				}
			}
			if (ConfigMysticAwaken.GushingWatersEnable && !SkillState.CoolDowning(7))
			{
				Skills.GushingWaters();
				if (Combo.CastedSuccesed)
				{
					return;
				}
			}
			if (ConfigMysticAwaken.HurricaneSweepEnable && !SkillState.CoolDowning(4))
			{
				Skills.HurricaneSweep();
				if (Combo.CastedSuccesed)
				{
					return;
				}
			}
			if (ConfigMysticAwaken.SpiralTorpedoEnable && !SkillState.CoolDowning(5))
			{
				Skills.SpiralTorpedo();
				if (Combo.CastedSuccesed)
				{
					return;
				}
			}
			Input.KeyPress(Keys.F, 600);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004780 File Offset: 0x00002980
		public static void Buf()
		{
			if (!ConfigMysticAwaken.UseBSRSkill && Util.IsBSRFull())
			{
				int num = 0;
				do
				{
					Input.KeyPress(Keys.Z, Util.GetRandomOffset(200));
					Thread.Sleep(50);
					num++;
				}
				while (Util.IsBSRFull() && num < 10);
				if (!Util.IsBSRFull())
				{
					Combo.LastBuf = DateTime.Now.AddMilliseconds((double)(60000 - ConfigMysticAwaken.SpaceEveryXSec));
				}
			}
			int num2 = 12;
			Logger.WriteIfFull("Enter Skill " + num2.ToString(), false);
			if (SkillState.CoolDowning(num2))
			{
				return;
			}
			int num3 = 0;
			while (!SkillState.CoolDowning(num2) && num3 < 5)
			{
				num3++;
				Input.KeyDown(Keys.SHIFT);
				Input.KeyPress(Keys.E, Util.GetRandomOffset(200));
				Input.KeyUp(Keys.SHIFT);
			}
			if (SkillState.CoolDowning(num2))
			{
				Combo.LastBuf = DateTime.Now.AddMilliseconds((double)(30000 - ConfigMysticAwaken.SpaceEveryXSec));
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002159 File Offset: 0x00000359
		public static void Agr()
		{
			Skills.RisingDragon();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004874 File Offset: 0x00002A74
		public static void BlinkOnMoveL()
		{
			Input.KeyUp(Keys.W);
			if (!SkillState.CoolDowning(13))
			{
				Input.KeyDown(Keys.A);
				Input.KeyDown(Keys.SHIFT);
				Thread.Sleep(Util.GetRandomOffset(300));
				Input.KeyUp(Keys.SHIFT);
				Input.KeyUp(Keys.A);
				return;
			}
			Thread.Sleep(150);
			Input.KeyDown(Keys.A);
			Input.MouseDownR();
			Thread.Sleep(Util.GetRandomOffset(300));
			Input.MouseUpR();
			Input.KeyUp(Keys.A);
			Thread.Sleep(Util.GetRandomOffset(100));
			Input.KeyDown(Keys.W);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000491C File Offset: 0x00002B1C
		public static void BlinkOnMoveR()
		{
			Input.KeyUp(Keys.W);
			if (!SkillState.CoolDowning(13))
			{
				Input.KeyDown(Keys.D);
				Input.KeyDown(Keys.SHIFT);
				Thread.Sleep(Util.GetRandomOffset(300));
				Input.KeyUp(Keys.SHIFT);
				Input.KeyUp(Keys.D);
				return;
			}
			Thread.Sleep(150);
			Input.KeyDown(Keys.D);
			Input.MouseDownR();
			Thread.Sleep(Util.GetRandomOffset(300));
			Input.MouseUpR();
			Input.KeyUp(Keys.D);
			Thread.Sleep(Util.GetRandomOffset(100));
			Input.KeyDown(Keys.W);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000049C4 File Offset: 0x00002BC4
		public static void DanceBack()
		{
			Logger.WriteIfFull("Enter Skill Danceback", false);
			Combo.CastedSuccesed = false;
			int num = 18;
			Logger.WriteIfFull("Enter Skill " + num.ToString(), false);
			int num2 = 0;
			if (!SkillState.CoolDowning(num))
			{
				Mouse.Rotate180();
			}
			Util.SleepWithRandom(25);
			while (!SkillState.CoolDowning(num))
			{
				Input.KeyDown(Keys.SHIFT);
				Util.SleepWithRandom(50);
				Input.KeyDown(Keys.S);
				Util.SleepWithRandom(50);
				num2++;
				if (num2 > 10)
				{
					Input.FreeKeys();
					Skills.SwapToAwaken();
					return;
				}
			}
			Input.KeyUp(Keys.S);
			Util.SleepWithRandom((int)(50f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Input.KeyUp(Keys.SHIFT);
			Util.SleepWithRandom((int)(800f * GetterSetter.GetField<float>("SkillDelayScale", true)));
			Input.MouseClickL(150);
			Combo.CastedSuccesed = true;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002160 File Offset: 0x00000360
		private static void DanceL()
		{
			Input.KeyDown(Keys.A);
			Input.KeyDown(Keys.SHIFT);
			Thread.Sleep(Util.GetRandomOffset(300));
			Input.KeyUp(Keys.SHIFT);
			Input.KeyUp(Keys.A);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002199 File Offset: 0x00000399
		public static void DanceR()
		{
			Input.KeyDown(Keys.D);
			Input.KeyDown(Keys.SHIFT);
			Thread.Sleep(Util.GetRandomOffset(300));
			Input.KeyUp(Keys.SHIFT);
			Input.KeyUp(Keys.D);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004AA4 File Offset: 0x00002CA4
		public static void Dance()
		{
			Logger.WriteIfFull("Enter Skill Dance.", false);
			if (Combo.CastedSuccesed)
			{
				int num = 13;
				if (SkillState.CoolDowning(num))
				{
					return;
				}
				Mouse.Rotate90R();
				do
				{
					Skills.DanceL();
				}
				while (!SkillState.CoolDowning(num));
				Mouse.Rotate90R();
				Combo.CastedSuccesed = false;
			}
		}

		// Token: 0x0400003D RID: 61
		private static bool SpaceCaller;
	}
}
