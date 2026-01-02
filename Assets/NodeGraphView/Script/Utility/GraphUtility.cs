using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace NodeGraphView
{
    public partial class GraphUtility
    {
        #region ID生成

        // 基准时间：2025年1月1日 0点 (UTC时间)
        private static readonly DateTime Epoch = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private const long Max16DigitValue = 9999999999999999; // 16位数字的最大值

        /// <summary>
        /// 生成一个从2025年1月1日 0点 (UTC时间)到现在的16位时间戳作为ID
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static long GenerateID()
        {
            // 获取当前UTC时间（高精度）
            DateTime now = DateTime.UtcNow;

            // 计算时间差（毫秒）
            TimeSpan diff = now - Epoch;
            long milliseconds = (long)diff.TotalMilliseconds;

            // 检查时间有效性
            if (milliseconds < 0)
            {
                throw new InvalidOperationException("当前时间不能早于2025年1月1日00:00:00 UTC");
            }

            // 确保ID不超过16位数
            if (milliseconds > Max16DigitValue)
            {
                // 达到上限后返回最大值（约3.17亿年）
                return Max16DigitValue;
            }

            return milliseconds;
        }
        #endregion
    }
}

