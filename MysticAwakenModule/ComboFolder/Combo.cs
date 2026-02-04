using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CoreProxy;

namespace MysticAwakenModule.ComboFolder
{
	// Token: 0x02000007 RID: 7
	[NullableContext(1)]
	[Nullable(0)]
	internal class Combo
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002604 File Offset: 0x00000804
		public static void Init()
		{
			if (ConfigMysticAwaken.EarthSplitterEnable)
			{
				List<SkillInfo> skillsInfoList = Combo.SkillsInfoList;
				double num = 1.0;
				int num2 = 6;
				bool flag = false;
				Action action;
				if ((action = Combo.<>O.<0>__EarthSplitter) == null)
				{
					action = (Combo.<>O.<0>__EarthSplitter = new Action(Skills.EarthSplitter));
				}
				skillsInfoList.Add(new SkillInfo(num, num2, flag, action));
			}
			if (ConfigMysticAwaken.RapidStreamEnable)
			{
				List<SkillInfo> skillsInfoList2 = Combo.SkillsInfoList;
				double num3 = 2.0;
				int num4 = 1;
				bool flag2 = false;
				Action action2;
				if ((action2 = Combo.<>O.<1>__RapidStream) == null)
				{
					action2 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
				}
				skillsInfoList2.Add(new SkillInfo(num3, num4, flag2, action2));
			}
			if (ConfigMysticAwaken.WaveOrbEnable)
			{
				List<SkillInfo> skillsInfoList3 = Combo.SkillsInfoList;
				double num5 = 3.0;
				int num6 = 10;
				bool flag3 = true;
				Action action3;
				if ((action3 = Combo.<>O.<2>__WaveOrb) == null)
				{
					action3 = (Combo.<>O.<2>__WaveOrb = new Action(Skills.WaveOrb));
				}
				skillsInfoList3.Add(new SkillInfo(num5, num6, flag3, action3));
			}
			if (ConfigMysticAwaken.SeaBurialEnable)
			{
				List<SkillInfo> skillsInfoList4 = Combo.SkillsInfoList;
				double num7 = 4.0;
				int num8 = 8;
				bool flag4 = true;
				Action action4;
				if ((action4 = Combo.<>O.<3>__SeaBurial) == null)
				{
					action4 = (Combo.<>O.<3>__SeaBurial = new Action(Skills.SeaBurial));
				}
				skillsInfoList4.Add(new SkillInfo(num7, num8, flag4, action4));
			}
			if (ConfigMysticAwaken.RisingDragonEnable)
			{
				List<SkillInfo> skillsInfoList5 = Combo.SkillsInfoList;
				double num9 = 5.0;
				int num10 = 14;
				bool flag5 = true;
				Action action5;
				if ((action5 = Combo.<>O.<4>__RisingDragon) == null)
				{
					action5 = (Combo.<>O.<4>__RisingDragon = new Action(Skills.RisingDragon));
				}
				skillsInfoList5.Add(new SkillInfo(num9, num10, flag5, action5));
			}
			if (ConfigMysticAwaken.GushingWatersEnable)
			{
				List<SkillInfo> skillsInfoList6 = Combo.SkillsInfoList;
				double num11 = 6.0;
				int num12 = 7;
				bool flag6 = false;
				Action action6;
				if ((action6 = Combo.<>O.<5>__GushingWaters) == null)
				{
					action6 = (Combo.<>O.<5>__GushingWaters = new Action(Skills.GushingWaters));
				}
				skillsInfoList6.Add(new SkillInfo(num11, num12, flag6, action6));
			}
			if (ConfigMysticAwaken.TidalBurstEnable)
			{
				List<SkillInfo> skillsInfoList7 = Combo.SkillsInfoList;
				double num13 = 9.0;
				int num14 = 2;
				bool flag7 = false;
				Action action7;
				if ((action7 = Combo.<>O.<6>__TidalBurst) == null)
				{
					action7 = (Combo.<>O.<6>__TidalBurst = new Action(Skills.TidalBurst));
				}
				skillsInfoList7.Add(new SkillInfo(num13, num14, flag7, action7));
			}
			if (ConfigMysticAwaken.DeathCloutEnable)
			{
				List<SkillInfo> skillsInfoList8 = Combo.SkillsInfoList;
				double num15 = 8.0;
				int num16 = 11;
				bool flag8 = false;
				Action action8;
				if ((action8 = Combo.<>O.<7>__DeathClout) == null)
				{
					action8 = (Combo.<>O.<7>__DeathClout = new Action(Skills.DeathClout));
				}
				skillsInfoList8.Add(new SkillInfo(num15, num16, flag8, action8));
			}
			if (ConfigMysticAwaken.MagnusSkillEnable)
			{
				List<SkillInfo> skillsInfoList9 = Combo.SkillsInfoList;
				double num17 = 7.0;
				int num18 = 3;
				bool flag9 = false;
				Action action9;
				if ((action9 = Combo.<>O.<8>__MagnusSkill) == null)
				{
					action9 = (Combo.<>O.<8>__MagnusSkill = new Action(Skills.MagnusSkill));
				}
				skillsInfoList9.Add(new SkillInfo(num17, num18, flag9, action9));
			}
			if (ConfigMysticAwaken.HurricaneSweepEnable)
			{
				List<SkillInfo> skillsInfoList10 = Combo.SkillsInfoList;
				double num19 = 10.0;
				int num20 = 4;
				bool flag10 = false;
				Action action10;
				if ((action10 = Combo.<>O.<9>__HurricaneSweep) == null)
				{
					action10 = (Combo.<>O.<9>__HurricaneSweep = new Action(Skills.HurricaneSweep));
				}
				skillsInfoList10.Add(new SkillInfo(num19, num20, flag10, action10));
			}
			if (ConfigMysticAwaken.SpiralTorpedoEnable)
			{
				List<SkillInfo> skillsInfoList11 = Combo.SkillsInfoList;
				double num21 = 11.0;
				int num22 = 5;
				bool flag11 = false;
				Action action11;
				if ((action11 = Combo.<>O.<10>__SpiralTorpedo) == null)
				{
					action11 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
				}
				skillsInfoList11.Add(new SkillInfo(num21, num22, flag11, action11));
			}
			Combo.BackAttacktimer.Restart();
			Combo.SkillsInfoList = Combo.SkillsInfoList.OrderBy((SkillInfo x) => x.Damage).ToList<SkillInfo>();
			Combo.Last = Combo.SkillsInfoList[0];
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020BF File Offset: 0x000002BF
		private static bool CheckSkillCondition(int id)
		{
			if (id == 8)
			{
				return InternalModule.GetShards() >= 4;
			}
			if (id == 10)
			{
				return InternalModule.GetShards() >= 20;
			}
			return id != 11 || InternalModule.GetShards() >= 10;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028F8 File Offset: 0x00000AF8
		public static bool DoDamagePriorityCombo()
		{
			Skills.Buf();
			int num = 0;
			if (Combo.SkillsInfoList.Count == 0)
			{
				Combo.Init();
			}
			MoveInfo lastMovePoint = Moving.GetLastMovePoint();
			if (Combo.LastPoint.X != lastMovePoint.EndPoint.X || Combo.LastPoint.Y != lastMovePoint.EndPoint.Y)
			{
				Combo.LastPoint = Moving.GetLastMovePoint().EndPoint;
				Combo.sw.Restart();
				Combo.serachingtype = 0;
				for (int i = 0; i < Combo.SkillsInfoList.Count; i++)
				{
					Delegate callAction = Combo.SkillsInfoList[i].CallAction;
					Action action;
					if ((action = Combo.<>O.<1>__RapidStream) == null)
					{
						action = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
					}
					if (callAction == action)
					{
						Combo.SkillsInfoList[i].CastTime = DateTime.MinValue;
						break;
					}
				}
			}
			try
			{
				if (!Combo.sw.IsRunning)
				{
					Combo.sw.Restart();
				}
				for (int j = 0; j < 10; j++)
				{
					if (GetterSetter.GetField<int>("RecalcDist", true) != 0)
					{
						if (InternalModule.IsInternalReady() && InternalModule.IsInternalAimOn())
						{
							try
							{
								Entity? entity = (Program.CfgPath.Contains("Kzarki") ? InternalModule.GetEntityCorrespondingFilter(50) : InternalModule.GetEntityCorrespondingFilter(0));
								if (entity != null)
								{
									if (!InternalModule.IsPrio(entity.Value))
									{
										if (Moving.GetDistance(LocalPlayer.MyPosition, Moving.GetLastMovePoint().EndPoint) > (double)GetterSetter.GetField<int>("RecalcDist", true))
										{
											Moving.MoveToPoint(Moving.GetLastMovePoint(), true);
										}
									}
									else
									{
										Point point = InternalModule.ToBotCoords(new PointF(entity.Value.x, entity.Value.y));
										if (entity.Value.ID == 23261 && !Moving.GetLastMovePoint().EndPoint.Equals(Point.Empty))
										{
											point = Util.GetPointOnTheBack(Moving.GetLastMovePoint().EndPoint, point, 0.7f);
										}
										MoveInfo moveInfo = new MoveInfo(Moving.GetLastMovePoint().EndPoint, Moving.GetLastMovePoint().SideBlink, Moving.GetLastMovePoint().NeedKeyUp, Moving.GetLastMovePoint().PossibleDistance, Moving.GetLastMovePoint().NeedDirectBlink, Moving.GetLastMovePoint().ActionOnCantMove);
										Moving.MoveToPoint(new MoveInfo(point, Moving.GetLastMovePoint().SideBlink, true, 10, true, null), true);
										Moving.SetLastMovePoint(moveInfo);
									}
								}
								else if (Moving.GetDistance(LocalPlayer.MyPosition, Moving.GetLastMovePoint().EndPoint) > (double)GetterSetter.GetField<int>("RecalcDist", true))
								{
									Moving.MoveToPoint(Moving.GetLastMovePoint(), true);
								}
								goto IL_02B4;
							}
							catch (Exception ex)
							{
								Logger.WriteIfFull(ex.ToString(), false);
								goto IL_02B4;
							}
						}
						if (Moving.GetDistance(LocalPlayer.MyPosition, Moving.GetLastMovePoint().EndPoint) > (double)GetterSetter.GetField<int>("RecalcDist", true))
						{
							Moving.MoveToPoint(Moving.GetLastMovePoint(), true);
						}
					}
					IL_02B4:
					for (int k = 0; k < Combo.SkillsInfoList.Count; k++)
					{
						if (Combo.Last != null && (DateTime.Now - Combo.Last.CastTime).TotalMilliseconds <= 500.0 && (DateTime.Now - Combo.LastBuf).TotalMilliseconds > (double)ConfigMysticAwaken.SpaceEveryXSec && (InternalModule.GetShards() == 30 || (DateTime.Now - Combo.LastBuf).TotalMilliseconds > 18000.0) && Skills.SpeedBuff())
						{
							if (InternalModule.GetShards() == 30)
							{
								Combo.LastBuf = DateTime.Now;
							}
							if (ConfigMysticAwaken.SAfterSpace)
							{
								Combo.sw.Restart();
							}
						}
						if (!SkillState.CoolDowning(Combo.SkillsInfoList[k].Id))
						{
							if (!Enemy.AimAtEnemy())
							{
								num++;
								break;
							}
							if (Combo.Last != null)
							{
								Delegate callAction2 = Combo.Last.CallAction;
								Action action2;
								if ((action2 = Combo.<>O.<10>__SpiralTorpedo) == null)
								{
									action2 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
								}
								if (callAction2 == action2)
								{
									Delegate callAction3 = Combo.SkillsInfoList[k].CallAction;
									Action action3;
									if ((action3 = Combo.<>O.<0>__EarthSplitter) == null)
									{
										action3 = (Combo.<>O.<0>__EarthSplitter = new Action(Skills.EarthSplitter));
									}
									if (callAction3 == action3)
									{
										goto IL_0EB4;
									}
									Delegate callAction4 = Combo.SkillsInfoList[k].CallAction;
									Action action4;
									if ((action4 = Combo.<>O.<4>__RisingDragon) == null)
									{
										action4 = (Combo.<>O.<4>__RisingDragon = new Action(Skills.RisingDragon));
									}
									if (callAction4 == action4)
									{
										goto IL_0EB4;
									}
								}
							}
							Delegate callAction5 = Combo.SkillsInfoList[k].CallAction;
							Action action5;
							if ((action5 = Combo.<>O.<1>__RapidStream) == null)
							{
								action5 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
							}
							if ((!(callAction5 == action5) || (DateTime.Now - Combo.SkillsInfoList[k].CastTime).TotalSeconds >= 8.0) && Combo.CheckSkillCondition(Combo.SkillsInfoList[k].Id))
							{
								Delegate callAction6 = Combo.SkillsInfoList[k].CallAction;
								Action action6;
								if ((action6 = Combo.<>O.<10>__SpiralTorpedo) == null)
								{
									action6 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
								}
								if (!(callAction6 == action6) || !GetterSetter.GetField<bool>("TryBackAttack", true) || !InternalModule.IsInternalReady() || !InternalModule.IsInternalAimOn() || !Aim.ChecktargetMobBack())
								{
									Combo.SkillsInfoList[k].CallAction();
									Combo.SkillsInfoList[k].CastTime = DateTime.Now;
									Combo.Last = Combo.SkillsInfoList[k];
									num = 0;
									if (Combo.SkillsInfoList[k].Id == 5 && SkillState.CoolDowning(5))
									{
										Combo.sw.Restart();
									}
									else
									{
										if (GetterSetter.GetField<bool>("TryBackAttack", true) && InternalModule.IsInternalReady() && InternalModule.IsInternalAimOn())
										{
											if (Combo.BackAttacktimer.ElapsedMilliseconds < (long)GetterSetter.GetField<int>("CheckBackTimer", true))
											{
												break;
											}
											Entity? entityCorrespondingFilter = InternalModule.GetEntityCorrespondingFilter(0);
											bool flag = entityCorrespondingFilter != null && InternalModule.IsPrio(entityCorrespondingFilter.Value);
											if (!GetterSetter.GetField<bool>("CheckPrioOnly", true) || flag)
											{
												if (Aim.ChecktargetMobBack())
												{
													break;
												}
												if (Enemy.AimAtEnemy() && !SkillState.CoolDowning(5) && ConfigMysticAwaken.UseTorpedoInsteadBlink && ConfigMysticAwaken.SpiralTorpedoEnable)
												{
													Skills.SpiralTorpedo();
													if (Combo.CastedSuccesed && SkillState.CoolDowning(5))
													{
														Combo.Last = Combo.SkillsInfoList.Where(delegate(SkillInfo x)
														{
															Delegate callAction12 = x.CallAction;
															Action action12;
															if ((action12 = Combo.<>O.<10>__SpiralTorpedo) == null)
															{
																action12 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
															}
															return callAction12 == action12;
														}).First<SkillInfo>();
														for (int l = 0; l < Combo.SkillsInfoList.Count; l++)
														{
															Delegate callAction7 = Combo.SkillsInfoList[l].CallAction;
															Action action7;
															if ((action7 = Combo.<>O.<1>__RapidStream) == null)
															{
																action7 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
															}
															if (callAction7 == action7)
															{
																Combo.SkillsInfoList[l].CastTime = DateTime.MinValue;
																break;
															}
														}
														Combo.BackAttacktimer.Restart();
														Combo.sw.Restart();
														break;
													}
													Skills.Dance();
													if (!Combo.CastedSuccesed)
													{
														Combo.Last = null;
														Combo.BackAttacktimer.Restart();
														Combo.sw.Restart();
														break;
													}
												}
												else if (Enemy.AimAtEnemy() && ConfigMysticAwaken.DanceBackEnable && !SkillState.CoolDowning(18))
												{
													bool flag2 = !SkillState.CoolDowning(18);
													bool flag3 = InternalModule.GetShards() >= 10;
													if ((flag2 || flag3) && Combo.CanUseDanceBack())
													{
														Skills.DanceBack();
														if (Combo.CastedSuccesed && SkillState.CoolDowning(19))
														{
															Combo.MarkDanceBackUsed();
															Combo.BackAttacktimer.Restart();
															Combo.sw.Restart();
															break;
														}
													}
												}
												else if (Enemy.AimAtEnemy() && ConfigMysticAwaken.SilentStepEnable)
												{
													Skills.Dance();
													if (!Combo.CastedSuccesed)
													{
														Combo.Last = null;
														Combo.BackAttacktimer.Restart();
														Combo.sw.Restart();
														break;
													}
												}
											}
										}
										if (ConfigMysticAwaken.BlinkEveryXSec == 0)
										{
											if (j == 1 && GetterSetter.GetField<bool>("OnceBlink", true))
											{
												if (Enemy.AimAtEnemy() && !SkillState.CoolDowning(5) && ConfigMysticAwaken.UseTorpedoInsteadBlink && ConfigMysticAwaken.SpiralTorpedoEnable)
												{
													Skills.SpiralTorpedo();
													if (Combo.CastedSuccesed && SkillState.CoolDowning(5))
													{
														Combo.Last = Combo.SkillsInfoList.Where(delegate(SkillInfo x)
														{
															Delegate callAction13 = x.CallAction;
															Action action13;
															if ((action13 = Combo.<>O.<10>__SpiralTorpedo) == null)
															{
																action13 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
															}
															return callAction13 == action13;
														}).First<SkillInfo>();
														for (int m = 0; m < Combo.SkillsInfoList.Count; m++)
														{
															Delegate callAction8 = Combo.SkillsInfoList[m].CallAction;
															Action action8;
															if ((action8 = Combo.<>O.<1>__RapidStream) == null)
															{
																action8 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
															}
															if (callAction8 == action8)
															{
																Combo.SkillsInfoList[m].CastTime = DateTime.MinValue;
																break;
															}
														}
													}
													else
													{
														Combo.Last = null;
														Skills.Dance();
													}
												}
												else if (Enemy.AimAtEnemy() && ConfigMysticAwaken.DanceBackEnable && !SkillState.CoolDowning(18))
												{
													bool flag4 = !SkillState.CoolDowning(18);
													bool flag5 = InternalModule.GetShards() >= 10;
													if ((flag4 || flag5) && Combo.CanUseDanceBack())
													{
														Skills.DanceBack();
														if (Combo.CastedSuccesed && SkillState.CoolDowning(18))
														{
															Combo.MarkDanceBackUsed();
															Combo.BackAttacktimer.Restart();
															Combo.sw.Restart();
															break;
														}
													}
												}
												else if (Enemy.AimAtEnemy() && ConfigMysticAwaken.SilentStepEnable)
												{
													Combo.Last = null;
													Skills.Dance();
												}
											}
											if (j == 4)
											{
												if (!GetterSetter.GetField<bool>("TwiceBlink", true))
												{
													break;
												}
												if (Enemy.AimAtEnemy() && !SkillState.CoolDowning(5) && ConfigMysticAwaken.UseTorpedoInsteadBlink && ConfigMysticAwaken.SpiralTorpedoEnable)
												{
													Skills.SpiralTorpedo();
													if (Combo.CastedSuccesed && SkillState.CoolDowning(5))
													{
														Combo.Last = Combo.SkillsInfoList.Where(delegate(SkillInfo x)
														{
															Delegate callAction14 = x.CallAction;
															Action action14;
															if ((action14 = Combo.<>O.<10>__SpiralTorpedo) == null)
															{
																action14 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
															}
															return callAction14 == action14;
														}).First<SkillInfo>();
														for (int n = 0; n < Combo.SkillsInfoList.Count; n++)
														{
															Delegate callAction9 = Combo.SkillsInfoList[n].CallAction;
															Action action9;
															if ((action9 = Combo.<>O.<1>__RapidStream) == null)
															{
																action9 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
															}
															if (callAction9 == action9)
															{
																Combo.SkillsInfoList[n].CastTime = DateTime.MinValue;
																break;
															}
														}
														break;
													}
													if (Enemy.AimAtEnemy() && ConfigMysticAwaken.DanceBackEnable && !SkillState.CoolDowning(18))
													{
														bool flag6 = !SkillState.CoolDowning(18);
														bool flag7 = InternalModule.GetShards() >= 10;
														if ((!flag6 && !flag7) || !Combo.CanUseDanceBack())
														{
															break;
														}
														Skills.DanceBack();
														if (Combo.CastedSuccesed && SkillState.CoolDowning(18))
														{
															Combo.MarkDanceBackUsed();
															Combo.BackAttacktimer.Restart();
															Combo.sw.Restart();
															break;
														}
														break;
													}
													else
													{
														Combo.Last = null;
														Skills.Dance();
														if (!Combo.CastedSuccesed)
														{
															Combo.sw.Restart();
															Combo.BackAttacktimer.Restart();
															break;
														}
														break;
													}
												}
												else
												{
													if (!Enemy.AimAtEnemy() || !ConfigMysticAwaken.SilentStepEnable)
													{
														break;
													}
													Combo.Last = null;
													Skills.Dance();
													if (!Combo.CastedSuccesed)
													{
														Combo.sw.Restart();
														Combo.BackAttacktimer.Restart();
														break;
													}
													break;
												}
											}
											else
											{
												if (j != 7 || !ConfigMysticAwaken.ThirdBlink)
												{
													break;
												}
												if (Enemy.AimAtEnemy() && !SkillState.CoolDowning(5) && ConfigMysticAwaken.UseTorpedoInsteadBlink && ConfigMysticAwaken.SpiralTorpedoEnable)
												{
													Skills.SpiralTorpedo();
													if (Combo.CastedSuccesed && SkillState.CoolDowning(5))
													{
														Combo.Last = Combo.SkillsInfoList.Where(delegate(SkillInfo x)
														{
															Delegate callAction15 = x.CallAction;
															Action action15;
															if ((action15 = Combo.<>O.<10>__SpiralTorpedo) == null)
															{
																action15 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
															}
															return callAction15 == action15;
														}).First<SkillInfo>();
														for (int num2 = 0; num2 < Combo.SkillsInfoList.Count; num2++)
														{
															Delegate callAction10 = Combo.SkillsInfoList[num2].CallAction;
															Action action10;
															if ((action10 = Combo.<>O.<1>__RapidStream) == null)
															{
																action10 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
															}
															if (callAction10 == action10)
															{
																Combo.SkillsInfoList[num2].CastTime = DateTime.MinValue;
																break;
															}
														}
														break;
													}
													if (Enemy.AimAtEnemy() && ConfigMysticAwaken.DanceBackEnable && !SkillState.CoolDowning(18))
													{
														bool flag8 = !SkillState.CoolDowning(18);
														bool flag9 = InternalModule.GetShards() >= 10;
														if ((!flag8 && !flag9) || !Combo.CanUseDanceBack())
														{
															break;
														}
														Skills.DanceBack();
														if (Combo.CastedSuccesed && SkillState.CoolDowning(18))
														{
															Combo.MarkDanceBackUsed();
															Combo.sw.Restart();
															break;
														}
														break;
													}
													else
													{
														Combo.Last = null;
														Skills.Dance();
														if (!Combo.CastedSuccesed)
														{
															Combo.sw.Restart();
															break;
														}
														break;
													}
												}
												else
												{
													if (!Enemy.AimAtEnemy() || !ConfigMysticAwaken.SilentStepEnable)
													{
														break;
													}
													Combo.Last = null;
													Skills.Dance();
													if (!Combo.CastedSuccesed)
													{
														Combo.sw.Restart();
														break;
													}
													break;
												}
											}
										}
										else
										{
											if (Combo.sw.ElapsedMilliseconds < (long)ConfigMysticAwaken.BlinkEveryXSec)
											{
												break;
											}
											if (Enemy.AimAtEnemy() && !SkillState.CoolDowning(5) && ConfigMysticAwaken.UseTorpedoInsteadBlink && ConfigMysticAwaken.SpiralTorpedoEnable)
											{
												Skills.SpiralTorpedo();
												if (Combo.CastedSuccesed && SkillState.CoolDowning(5))
												{
													Combo.Last = Combo.SkillsInfoList.Where(delegate(SkillInfo x)
													{
														Delegate callAction16 = x.CallAction;
														Action action16;
														if ((action16 = Combo.<>O.<10>__SpiralTorpedo) == null)
														{
															action16 = (Combo.<>O.<10>__SpiralTorpedo = new Action(Skills.SpiralTorpedo));
														}
														return callAction16 == action16;
													}).First<SkillInfo>();
													for (int num3 = 0; num3 < Combo.SkillsInfoList.Count; num3++)
													{
														Delegate callAction11 = Combo.SkillsInfoList[num3].CallAction;
														Action action11;
														if ((action11 = Combo.<>O.<1>__RapidStream) == null)
														{
															action11 = (Combo.<>O.<1>__RapidStream = new Action(Skills.RapidStream));
														}
														if (callAction11 == action11)
														{
															Combo.SkillsInfoList[num3].CastTime = DateTime.MinValue;
															break;
														}
													}
												}
												else
												{
													Combo.Last = null;
													Skills.Dance();
													if (!Combo.CastedSuccesed)
													{
														Combo.sw.Restart();
														break;
													}
												}
												Combo.sw.Restart();
												break;
											}
											if (Enemy.AimAtEnemy() && ConfigMysticAwaken.DanceBackEnable && !SkillState.CoolDowning(18))
											{
												bool flag10 = !SkillState.CoolDowning(18);
												bool flag11 = InternalModule.GetShards() >= 10;
												if ((!flag10 && !flag11) || !Combo.CanUseDanceBack())
												{
													break;
												}
												Skills.DanceBack();
												if (Combo.CastedSuccesed && SkillState.CoolDowning(18))
												{
													Combo.MarkDanceBackUsed();
													Combo.sw.Restart();
													break;
												}
												break;
											}
											else
											{
												if (!Enemy.AimAtEnemy() || !ConfigMysticAwaken.SilentStepEnable)
												{
													break;
												}
												Combo.Last = null;
												Skills.Dance();
												if (!Combo.CastedSuccesed)
												{
													Combo.sw.Restart();
													break;
												}
												break;
											}
										}
									}
								}
							}
						}
						IL_0EB4:;
					}
					if (j == 0)
					{
						num = 0;
					}
					if (num == GetterSetter.GetField<int>("NoEnemyRounds", true))
					{
						return false;
					}
				}
			}
			catch (ThreadInterruptedException)
			{
				throw new ThreadInterruptedException();
			}
			catch (Exception ex2)
			{
				Logger.WriteIfFull(ex2.ToString(), false);
				if (ex2.ToString().Contains("escape"))
				{
					throw new ThreadInterruptedException();
				}
			}
			return true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000020F6 File Offset: 0x000002F6
		public static bool CanUseDanceBack()
		{
			return DateTime.Now - Combo.LastDanceBackTime >= Combo.DanceBackCooldown;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002111 File Offset: 0x00000311
		public static void MarkDanceBackUsed()
		{
			Combo.LastDanceBackTime = DateTime.Now;
		}

		// Token: 0x04000021 RID: 33
		public static bool CastedSuccesed = false;

		// Token: 0x04000022 RID: 34
		internal static DateTime LastBuf = DateTime.MinValue;

		// Token: 0x04000023 RID: 35
		private static DateTime LastDanceBackTime = DateTime.MinValue;

		// Token: 0x04000024 RID: 36
		private static readonly TimeSpan DanceBackCooldown = TimeSpan.FromSeconds(5.0);

		// Token: 0x04000025 RID: 37
		private static Point LastPoint = Point.Empty;

		// Token: 0x04000026 RID: 38
		private static int serachingtype = 1;

		// Token: 0x04000027 RID: 39
		[Nullable(2)]
		private static SkillInfo Last = null;

		// Token: 0x04000028 RID: 40
		public static List<SkillInfo> SkillsInfoList = new List<SkillInfo>();

		// Token: 0x04000029 RID: 41
		public static Stopwatch sw = new Stopwatch();

		// Token: 0x0400002A RID: 42
		public static Stopwatch BackAttacktimer = new Stopwatch();

		// Token: 0x02000008 RID: 8
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400002B RID: 43
			[Nullable(0)]
			public static Action <0>__EarthSplitter;

			// Token: 0x0400002C RID: 44
			[Nullable(0)]
			public static Action <1>__RapidStream;

			// Token: 0x0400002D RID: 45
			[Nullable(0)]
			public static Action <2>__WaveOrb;

			// Token: 0x0400002E RID: 46
			[Nullable(0)]
			public static Action <3>__SeaBurial;

			// Token: 0x0400002F RID: 47
			[Nullable(0)]
			public static Action <4>__RisingDragon;

			// Token: 0x04000030 RID: 48
			[Nullable(0)]
			public static Action <5>__GushingWaters;

			// Token: 0x04000031 RID: 49
			[Nullable(0)]
			public static Action <6>__TidalBurst;

			// Token: 0x04000032 RID: 50
			[Nullable(0)]
			public static Action <7>__DeathClout;

			// Token: 0x04000033 RID: 51
			[Nullable(0)]
			public static Action <8>__MagnusSkill;

			// Token: 0x04000034 RID: 52
			[Nullable(0)]
			public static Action <9>__HurricaneSweep;

			// Token: 0x04000035 RID: 53
			[Nullable(0)]
			public static Action <10>__SpiralTorpedo;
		}
	}
}
