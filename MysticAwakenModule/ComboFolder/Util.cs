using System;
using System.Drawing;
using System.Threading;

namespace MysticAwakenModule.ComboFolder
{
	// Token: 0x0200000B RID: 11
	internal class Util
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000021D2 File Offset: 0x000003D2
		internal static void SleepWithRandom(int delay)
		{
			Thread.Sleep(Util.GetRandomOffset(delay));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000021DF File Offset: 0x000003DF
		internal static int GetRandomOffset(int src)
		{
			return new Random().Next(src - src / 12, src + src / 12);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004AEC File Offset: 0x00002CEC
		internal static double GetDistance(PointF first, PointF second)
		{
			return Math.Sqrt(Math.Pow((double)(second.X - first.X), 2.0) + Math.Pow((double)(second.Y - first.Y), 2.0));
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004B3C File Offset: 0x00002D3C
		internal static Point GetPointOnTheBack(Point p1, Point p2, float coef)
		{
			double num = (double)(p2.X - p1.X);
			double num2 = (double)(p2.Y - p1.Y);
			if (num == 0.0 && num2 == 0.0)
			{
				return p1;
			}
			double num3 = (double)p2.X + (double)coef * num;
			double num4 = (double)p2.Y + (double)coef * num2;
			return new Point((int)Math.Round(num3), (int)Math.Round(num4));
		}
	}
}
