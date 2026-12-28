using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using UiBeam.Finder.CSharp;

namespace UiBeam.Finder.Gui
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly string? _appName = VersionInfo.AppName;
        private readonly string? _appVersion = VersionInfo.AppVersion;

        private char[][] TextCharMatrix { get; set; }

        private (int, int)[][] UiBeamsList { get; set; }

        private enum ViewMode
        {
            Live,
            Archive
        };

        public MainWindow()
        {
            InitializeComponent();

            this.Title = $"{_appName}";
            OutputStatusBlock.Text = "";

            this.TextCharMatrix = [];
            this.UiBeamsList = [];
        }

        /// <summary>
        /// 指定された行、列の文字が、ういビームの文字座標のどれかに引っかかるかを調べます。
        /// </summary>
        /// <param name="line"></param>
        /// <param name="column"></param>
        /// <param name="uibeamsList"></param>
        /// <returns></returns>
        private bool IsUiBeam(int line, int column, (int, int)[][] uibeamsList)
        {
            foreach (var uibeam in uibeamsList)
            {
                var coordinates = (line, column);
                if (uibeam.Contains(coordinates))
                {
                    return true;
                }
            }
            return false;
        }

        private void PutFinderResult(char[][] matrix, (int, int)[][] uibeamList, ViewMode mode)
        {
            this.TextCharMatrix = matrix;
            this.UiBeamsList = uibeamList;

            if (mode == ViewMode.Archive) InputBox.Clear();

            if (uibeamList.Length > 0)
            {
                OutputBlock.Text = "";

                int lineIndex = 0;
                foreach (var line in matrix)
                {
                    for (int columnIndex = 0; columnIndex < line.Length; columnIndex++)
                    {
                        if (IsUiBeam(lineIndex, columnIndex, uibeamList))
                        {
                            var run = new Run()
                            {
                                Text = line[columnIndex].ToString(),
                                Foreground = System.Windows.Media.Brushes.Red
                            };
                            OutputBlock.Inlines.Add(run);
                        }
                        else
                        {
                            var run = new Run()
                            {
                                Text = line[columnIndex].ToString(),
                                Foreground = System.Windows.Media.Brushes.Black
                            };
                            OutputBlock.Inlines.Add(run);
                        }

                        if (mode == ViewMode.Archive)
                        {
                            InputBox.Text += line[columnIndex].ToString();
                        }
                    }

                    var newLineRun = new Run()
                    {
                        Text = Environment.NewLine,
                    };
                    OutputBlock.Inlines.Add(newLineRun);

                    if (mode == ViewMode.Archive)
                    {
                        InputBox.Text += Environment.NewLine;
                    }
                    lineIndex++;
                }

                var count = uibeamList.Length;
                OutputStatusBlock.Text = "";
                var status1 = new Run()
                {
                    Text = mode == ViewMode.Live ? $"[SUCCESS] " : "[ARCHIVED]",
                    Foreground = mode == ViewMode.Live ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Orange
                };
                var status2 = new Run()
                {
                    Text = mode == ViewMode.Live ? $"{count} 件のういビームが発見されました!" : $"過去の結果を表示しています。検出件数: {count}",
                    Foreground = System.Windows.Media.Brushes.Black
                };
                OutputStatusBlock.Inlines.Add(status1);
                OutputStatusBlock.Inlines.Add(status2);
            }
            else
            {
                var status1 = new Run()
                {
                    Text = $"[NONE] ",
                    Foreground = System.Windows.Media.Brushes.Orange
                };
                var status2 = new Run()
                {
                    Text = mode == ViewMode.Live ? "ういビーム検出器はういビームを発見できませんでした。" : "過去の結果を表示しています。ういビームは検出されていませんでした。",
                    Foreground = System.Windows.Media.Brushes.Black
                };
                OutputBlock.Text = "";
                OutputStatusBlock.Text = "";
                OutputStatusBlock.Inlines.Add(status1);
                OutputStatusBlock.Inlines.Add(status2);
            }
        }

        private void CloseMenuItemClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void OpenTextFileMenuItemClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new();
            openFileDialog.Filter = "テキストファイル|*.txt|すべてのファイル|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                var filePath = openFileDialog.FileName;
                if (File.Exists(filePath))
                {
                    try
                    {
                        var content = File.ReadAllText(filePath, Encoding.UTF8);
                        InputBox.Text = content;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, $"ファイル '{filePath}' を開けませんでした。\n{ex.Message}", "エラー",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void StartFinderMenuItemClick(object sender, RoutedEventArgs e)
        {
            if (InputBox.Text.Length > 0)
            {
                var content = InputBox.Text;
                var matrix = TextMatrix.ToCharMatrix(content);
                var uibeamList = UiBeamFinder.Start(matrix);

                PutFinderResult(matrix, uibeamList, ViewMode.Live);
            }
            else
            {
                MessageBox.Show(this, "ういビームを探索したい文章を入力してください。", "ういビームを探索",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }

        private void AboutMenuItemClick(object sender, RoutedEventArgs e)
        {
            var info = $"{_appName}\r\n" +
                $"バージョン: {_appVersion}\r\n" +
                $"{VersionInfo.Copyright}\r\n" +
                $"ランタイム: {VersionInfo.DotNetVersion}\r\n";
            MessageBox.Show(this, info, "バージョン情報",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SaveFileMenuItemClick(object sender, RoutedEventArgs e)
        {
            if (this.TextCharMatrix.Length == 0)
            {
                MessageBox.Show(this, "ういビームの探索結果がありません。", "探索結果の保存",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            SaveFileDialog saveFileDialog = new()
            {
                Filter = "ういビーム検出器スナップショット|*.uibfr"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = saveFileDialog.FileName;
                    var finderResult = new FinderResult()
                    {
                        TextCharacterMatrix = this.TextCharMatrix,
                        UiBeamsList = this.UiBeamsList,
                    };

                    FinderResultSnapshotStore.Save(filePath, finderResult);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "エラー",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportToMdMenuItemClick(object sender, RoutedEventArgs e)
        {
            if (this.TextCharMatrix.Length == 0)
            {
                MessageBox.Show(this, "ういビームの探索結果がありません。", "探索結果のエクスポート",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            SaveFileDialog saveFileDialog = new()
            {
                Filter = "Markdown ファイル|*.md"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var filePath = saveFileDialog.FileName;
                    var finderResult = new FinderResult()
                    {
                        TextCharacterMatrix = this.TextCharMatrix,
                        UiBeamsList = this.UiBeamsList,
                    };

                    FinderResultReportGenerator.Generate(filePath, finderResult);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "エラー",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void OpenFileMenuItemClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new()
            {
                Filter = "ういビーム検出器スナップショット|*.uibfr"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var finderResult = FinderResultSnapshotStore.Read(openFileDialog.FileName);
                    PutFinderResult(finderResult.TextCharacterMatrix, finderResult.UiBeamsList, ViewMode.Archive);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "エラー",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}