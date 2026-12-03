using SignalProcessing.Core;
using System.Collections.Generic;

namespace SignalGenerator.App
{
    internal class OnlineFilter
    {
        private int windowSize;
        // Буфер хранит предыдущие отсчёты между вызовами Filter
        private Queue<float> buffer;

        public OnlineFilter(int windowSize)
        {
            this.windowSize = windowSize;
            buffer = new Queue<float>();
        }

        // Принимает фрагмент сигнала, возвращает отфильтрованный фрагмент
        // y[i] = (data[i - windowSize + 1] + ... + data[i]) / windowSize
        // где i — номер отсчёта от начала всего сигнала
        public float[] Filter(float[] data)
        {
            float[] result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                buffer.Enqueue(data[i]);
                // В буфере держим не больше windowSize элементов
                if (buffer.Count > windowSize)
                    buffer.Dequeue();

                float sum = 0;
                foreach (float v in buffer)
                    sum += v;
                result[i] = sum / windowSize;
            }
            return result;
        }
    }
}