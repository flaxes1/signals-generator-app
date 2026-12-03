using SignalProcessing.Core;
using System;

namespace SignalGenerator.App
{
    internal class OutOfRangeEventArgs : EventArgs
    {
        // Индекс начала фрагмента выхода
        public int StartIndex { get; }
        // Индекс конца фрагмента выхода
        public int EndIndex { get; }

        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}