using SignalProcessing.Core;
using System;

namespace SignalGenerator.App
{
    internal class SingleChannelRangeAnalyzer
    {
        private float min;
        private float max;
        // Минимальное количество отсчётов для детекции
        private int minDuration;

        // Событие — когда нашли выход за диапазон, сообщаем об этом
        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        // minDurationSamples — минимальная длительность в отсчётах
        public SingleChannelRangeAnalyzer(float min, float max, int minDurationSamples)
        {
            this.min = min;
            this.max = max;
            this.minDuration = minDurationSamples;
        }

        public void Analyze(float[] data)
        {
            int i = 0;
            while (i < data.Length)
            {
                // Нашли выход за диапазон
                if (data[i] < min || data[i] > max)
                {
                    int start = i;
                    // Идём пока продолжается выход
                    while (i < data.Length && (data[i] < min || data[i] > max))
                        i++;
                    int end = i - 1;

                    // Генерируем событие только если длина >= minDuration
                    if (end - start + 1 >= minDuration)
                        OutOfRangeDetected?.Invoke(this,
                            new OutOfRangeEventArgs(start, end));
                }
                else
                {
                    i++;
                }
            }
        }
    }
}