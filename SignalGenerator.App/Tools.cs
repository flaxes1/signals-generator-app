using SignalProcessing.Core;
using System;
using System.Collections.Generic;

namespace SignalGenerator.App
{
    internal class Tools
    {
        public static SingleChannelSignal Line(float len, float freq, float k, float b)
        {
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / freq;
                y[i] = k * t + b;
            }
            return new SingleChannelSignal(y, freq);
        }

        public static SingleChannelSignal Sin(float len, float freq, float period, float phase, float scale)
        {
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            float diff = 1 / freq;
            for (int i = 0; i < count; i++)
            {
                float t = i * diff;
                y[i] = scale * (float)Math.Sin((t - phase) * 2 * Math.PI / period);
            }
            return new SingleChannelSignal(y, freq);
        }

        public static SingleChannelSignal Noise(float len, float freq, float R)
        {
            Random random = new Random();
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            for (int i = 0; i < count; i++)
            {
                y[i] = (float)(random.NextDouble() * 2 * R - R);
            }
            return new SingleChannelSignal(y, freq);
        }

        public static SingleChannelSignal Summ(List<SingleChannelSignal> signals)
        {
            float freq = signals[0].Frequency;
            int minLen = signals[0].Data.Length;
            for (int i = 1; i < signals.Count; i++)
                if (signals[i].Data.Length < minLen)
                    minLen = signals[i].Data.Length;

            float[] result = new float[minLen];
            for (int i = 0; i < minLen; i++)
            {
                float sum = 0;
                for (int j = 0; j < signals.Count; j++)
                    sum += signals[j].Data[i];
                result[i] = sum;
            }
            return new SingleChannelSignal(result, freq);
        }

        public static SingleChannelSignal Skley(List<SingleChannelSignal> signals)
        {
            float freq = signals[0].Frequency;
            int totalLen = 0;
            for (int i = 0; i < signals.Count; i++)
                totalLen += signals[i].Data.Length;

            float[] result = new float[totalLen];
            int pos = 0;
            for (int i = 0; i < signals.Count; i++)
            {
                Array.Copy(signals[i].Data, 0, result, pos, signals[i].Data.Length);
                pos += signals[i].Data.Length;
            }
            return new SingleChannelSignal(result, freq);
        }
    }
}