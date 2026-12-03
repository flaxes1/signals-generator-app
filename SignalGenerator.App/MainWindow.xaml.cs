using SignalProcessing.Core;
using Microsoft.Win32;
using System;
using ScottPlot;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace SignalGenerator.App
{
    public partial class MainWindow : Window
    {
        private List<SingleChannelSignal> signalList = new List<SingleChannelSignal>();
        // Храним границы выходов за диапазон для сохранения/загрузки
        private List<(int start, int end)> outOfRangeMarkers = new List<(int, int)>();

        public MainWindow()
        {
            InitializeComponent();
            SignalTypeComboBox.ItemsSource = Enum.GetValues(typeof(SignalType));
            SignalTypeComboBox.SelectedItem = SignalType.Sine;
        }

        private static float ReadNumber(TextBox field)
        {
            float value;
            string text = field.Text.Trim().Replace(',', '.');
            if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentException("Введите конечное число в поле " + field.Name);
            return value;
        }

        private static void RunAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException
                || ex is IOException || ex is UnauthorizedAccessException || ex is OverflowException)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода или обработки");
            }
        }

        private void RedrawSignals()
        {
            outOfRangeMarkers.Clear();
            WpfPlot1.Plot.Clear();
            foreach (var signal in signalList)
                WpfPlot1.Plot.Add.ScatterLine(signal.TimeTick, signal.Data);
            WpfPlot1.Plot.Axes.AutoScale();
            WpfPlot1.Refresh();
        }

        private void Button_Resample(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    throw new ArgumentException("Нет сигналов.");
                var result = Resampler.Resample(signalList[signalList.Count - 1], ReadNumber(newFrequencyTextBox));
                signalList[signalList.Count - 1] = result;
                RedrawSignals();
            });
        }

        private void addSignal(SingleChannelSignal signal)
        {
            signalList.Add(signal);
            RedrawSignals();
        }

        private void SignalTypeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SinePanel == null || SignalTypeComboBox.SelectedItem == null)
                return;
            var type = (SignalType)SignalTypeComboBox.SelectedItem;
            SinePanel.Visibility = type == SignalType.Sine ? Visibility.Visible : Visibility.Collapsed;
            LinePanel.Visibility = type == SignalType.Line ? Visibility.Visible : Visibility.Collapsed;
            NoisePanel.Visibility = type == SignalType.Noise ? Visibility.Visible : Visibility.Collapsed;
            SquarePanel.Visibility = type == SignalType.Square ? Visibility.Visible : Visibility.Collapsed;
            TrianglePanel.Visibility = type == SignalType.Triangle ? Visibility.Visible : Visibility.Collapsed;
            ExponentialPanel.Visibility = type == SignalType.Exponential ? Visibility.Visible : Visibility.Collapsed;
        }

        private GeneratorParameters ReadParameters(SignalType type)
        {
            switch (type)
            {
                case SignalType.Sine:
                    return new SineParameters { Period = ReadNumber(SinePeriodTextBox), Phase = ReadNumber(SinePhaseTextBox), Amplitude = ReadNumber(SineAmplitudeTextBox) };
                case SignalType.Line:
                    return new LineParameters { K = ReadNumber(LineKTextBox), B = ReadNumber(LineBTextBox) };
                case SignalType.Noise:
                    return new NoiseParameters { Range = ReadNumber(NoiseRangeTextBox) };
                case SignalType.Square:
                    return new SquareParameters { Period = ReadNumber(SquarePeriodTextBox), Phase = ReadNumber(SquarePhaseTextBox), Amplitude = ReadNumber(SquareAmplitudeTextBox), DutyCycle = ReadNumber(SquareDutyCycleTextBox) };
                case SignalType.Triangle:
                    return new TriangleParameters { Period = ReadNumber(TrianglePeriodTextBox), Phase = ReadNumber(TrianglePhaseTextBox), Amplitude = ReadNumber(TriangleAmplitudeTextBox) };
                case SignalType.Exponential:
                    return new ExponentialParameters { InitialValue = ReadNumber(ExponentialInitialValueTextBox), TimeConstant = ReadNumber(ExponentialTimeConstantTextBox) };
                default:
                    throw new ArgumentException("Выберите тип сигнала.");
            }
        }

        private void GenerateClick(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (SignalTypeComboBox.SelectedItem == null)
                    throw new ArgumentException("Выберите тип сигнала.");
                var parameters = ReadParameters((SignalType)SignalTypeComboBox.SelectedItem);
                var generator = SignalGeneratorFactory.Create(parameters);
                var sampling = new SamplingParameters(ReadNumber(freq_textBox), ReadNumber(len_textBox));
                addSignal(generator.Generate(sampling));
            });
        }

        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    return;
                signalList.RemoveAt(signalList.Count - 1);
                RedrawSignals();

            });
        }

        private void Button_Sum(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                addSignal(SignalOperations.Sum(signalList));

            });
        }

        private void Button_Skley(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                addSignal(SignalOperations.Concat(signalList));

            });
        }

        private void Button_Clear(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                signalList.Clear();
                outOfRangeMarkers.Clear();
                WpfPlot1.Plot.Clear();
                WpfPlot1.Refresh();

            });
        }

        private void Button_Load(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                OpenFileDialog myDialog = new OpenFileDialog();
                myDialog.Filter = "csv-файл(*.csv)|*.csv";
                myDialog.CheckFileExists = true;
                myDialog.Multiselect = false;
                if (myDialog.ShowDialog() == true)
                    addSignal(SingleChannelSignalReader.Read(myDialog.FileName));

            });
        }

        private void Button_Save(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    return;
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "csv-файл (*.csv)|*.csv";
                saveFileDialog.FileName = "MySignal";
                saveFileDialog.DefaultExt = "csv";
                if (saveFileDialog.ShowDialog() == true)
                    SingleChannelSignalWriter.Write(signalList[signalList.Count - 1], saveFileDialog.FileName);

            });
        }

        // Офлайн фильтрация последнего сигнала
        private void Button_FilterOffline(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    return;

                float freq = signalList[signalList.Count - 1].Frequency;
                float windowSec = ReadNumber(window_textBox);
                // Окно в отсчётах, округляем до нечётного
                int windowSize = (int)(windowSec * freq + 0.5);
                if (windowSize % 2 == 0)
                    windowSize++;

                float[] filtered = OfflineFilter.Filter(signalList[signalList.Count - 1].Data, windowSize);
                addSignal(new SingleChannelSignal(filtered, freq));

            });
        }

        // Онлайн фильтрация последнего сигнала фрагментами по 7 отсчётов
        private void Button_FilterOnline(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    return;

                float freq = signalList[signalList.Count - 1].Frequency;
                float windowSec = ReadNumber(window_textBox);
                int windowSize = (int)(windowSec * freq + 0.5);
                if (windowSize % 2 == 0)
                    windowSize++;

                float[] data = signalList[signalList.Count - 1].Data;
                OnlineFilter onlineFilter = new OnlineFilter(windowSize);

                int chunkSize = 7; // фрагменты по 7 отсчётов, как в задании
                List<float> result = new List<float>();

                for (int i = 0; i < data.Length; i += chunkSize)
                {
                    int actualSize = Math.Min(chunkSize, data.Length - i);
                    float[] chunk = new float[actualSize];
                    for (int j = 0; j < actualSize; j++)
                        chunk[j] = data[i + j];
                    result.AddRange(onlineFilter.Filter(chunk));
                }

                addSignal(new SingleChannelSignal(result.ToArray(), freq));

            });
        }

        // Анализ последнего сигнала на выходы за диапазон
        private void Button_Analyze(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                    return;

                float freq = signalList[signalList.Count - 1].Frequency;
                float min = ReadNumber(min_textBox);
                float max = ReadNumber(max_textBox);

                // Минимальная длительность — 1 отсчёт (можно сделать полем)
                int minDuration = 1;

                outOfRangeMarkers.Clear();

                var analyzer = new SingleChannelRangeAnalyzer(min, max, minDuration);

                // Подписываемся на событие
                analyzer.OutOfRangeDetected += (s, args) =>
                {
                    outOfRangeMarkers.Add((args.StartIndex, args.EndIndex));

                    // Рисуем вертикальные маркеры на границах фрагмента
                    float tStart = args.StartIndex / freq;
                    float tEnd = args.EndIndex / freq;
                    WpfPlot1.Plot.Add.VerticalLine(tStart, 2, ScottPlot.Color.FromHex("#FF0000"));
                    WpfPlot1.Plot.Add.VerticalLine(tEnd, 2, ScottPlot.Color.FromHex("#FF0000"));
                };

                analyzer.Analyze(signalList[signalList.Count - 1].Data);
                WpfPlot1.Plot.Axes.AutoScale();
                WpfPlot1.Refresh();

                MessageBox.Show($"Найдено выходов за диапазон: {outOfRangeMarkers.Count}", "Анализ");

            });
        }

        private void freq_textBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void Button_SaveMarkers(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (outOfRangeMarkers.Count == 0)
                {
                    MessageBox.Show("Нет разметки для сохранения.", "Сохранение");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "csv-файл (*.csv)|*.csv";
                saveFileDialog.FileName = "Markers";
                saveFileDialog.DefaultExt = "csv";

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        foreach (var marker in outOfRangeMarkers)
                            writer.WriteLine($"{marker.start};{marker.end}");
                    }
                }

            });
        }

        private void Button_LoadMarkers(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                if (signalList.Count == 0)
                {
                    MessageBox.Show("Сначала загрузите сигнал.", "Загрузка");
                    return;
                }

                OpenFileDialog myDialog = new OpenFileDialog();
                myDialog.Filter = "csv-файл(*.csv)|*.csv";
                myDialog.CheckFileExists = true;
                myDialog.Multiselect = false;

                if (myDialog.ShowDialog() == true)
                {
                    outOfRangeMarkers.Clear();
                    float freq = signalList[signalList.Count - 1].Frequency;

                    using (StreamReader reader = new StreamReader(myDialog.FileName))
                    {
                        while (true)
                        {
                            string line = reader.ReadLine();
                            if (line == null)
                                break;

                            string[] parts = line.Split(';');
                            int start = int.Parse(parts[0]);
                            int end = int.Parse(parts[1]);

                            outOfRangeMarkers.Add((start, end));

                            // Рисуем маркеры на графике
                            float tStart = start / freq;
                            float tEnd = end / freq;
                            WpfPlot1.Plot.Add.VerticalLine(tStart, 2, ScottPlot.Color.FromHex("#FF0000"));
                            WpfPlot1.Plot.Add.VerticalLine(tEnd, 2, ScottPlot.Color.FromHex("#FF0000"));
                        }
                    }

                    WpfPlot1.Plot.Axes.AutoScale();
                    WpfPlot1.Refresh();
                    MessageBox.Show($"Загружено разметок: {outOfRangeMarkers.Count}", "Загрузка");
                }

            });
        }
    }
}

