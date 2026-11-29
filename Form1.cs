using System.Speech.Synthesis;
using System.Speech.Recognition;
using Whisper.net;
using Whisper.net.Ggml;
using System.Runtime.InteropServices.Marshalling;
using NAudio.Wave;
using System.IO;

namespace SpeachApp
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US"));
        private bool isListening = false;
        private WaveInEvent waveIn;
        private WaveFileWriter waveWriter;
        private string tempAudioPath = "temp.wav";

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += SaveFile;
            synthesizer.SpeakCompleted += (s, e) =>
            {
                textStart.Enabled = true;
                ModelSelection.Enabled = true;
                richTextBox2.Enabled = true;
                progressBar1.Enabled = true;
            };
            foreach (InstalledVoice voice in synthesizer.GetInstalledVoices())
            {
                VoiceSelection.Items.Add(voice.VoiceInfo.Name);
            }
        }
        private void SaveFile(object s, EventArgs e)
        {
            if (e is KeyEventArgs keyEvent && keyEvent.KeyCode == Keys.S && keyEvent.Control)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save Text File";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using(StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.Write("Text to Speech : \n");
                        writer.Write(richTextBox1.Text);
                        writer.Write("\n\nSpeech to Text : \n");
                        writer.Write(richTextBox2.Text);
                    }
                    MessageBox.Show("Dosya başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private async void speechButton_Click(object sender, EventArgs e)
        {
            textStart.Enabled = false;
            ModelSelection.Enabled = false;
            richTextBox2.Enabled = false;
            progressBar1.Enabled = false;
            if(VoiceSelection.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir ses seçin.");
                return;
            }
            synthesizer.SelectVoice(VoiceSelection.SelectedItem?.ToString());
            synthesizer.Volume = Volume.Value * 10;
            synthesizer.SpeakAsync(richTextBox1.Text);
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            textStart.Enabled = true;
            ModelSelection.Enabled = true;
            richTextBox2.Enabled = true;
            progressBar1.Enabled = true;
            synthesizer.SpeakAsyncCancelAll();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private async Task DownloadModelWithProgressAsync(string modelFileName, string destinationPath, ProgressBar progressBar)
        {
            string modelUrl = $"https://huggingface.co/ggerganov/whisper.cpp/resolve/main/{modelFileName}";

            using HttpClient client = new HttpClient();

            // Sadece header bilgilerini alarak toplam dosya boyutunu öğreniyoruz
            using HttpResponseMessage response = await client.GetAsync(modelUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            long? totalBytes = response.Content.Headers.ContentLength;

            using Stream contentStream = await response.Content.ReadAsStreamAsync();
            using FileStream fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

            byte[] buffer = new byte[8192]; // 8 KB'lık parçalar halinde oku
            long totalReadBytes = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead);
                totalReadBytes += bytesRead;

                if (totalBytes.HasValue && totalBytes.Value > 0)
                {
                    // Yüzde hesaplama (0 - 100 arası)
                    int progressPercentage = (int)((totalReadBytes * 100) / totalBytes.Value);

                    // ProgressBar ve varsa durum etiketini güncelle
                    progressBar.Value = progressPercentage;
                    downloadBarText.Text = $"İndiriliyor... %{progressPercentage}";
                }
            }
        }
        private async Task ProcessAudio(WaveInEvent waveIn, string modelName)
        {
            // KAYDI DURDUR VE METNE ÇEVİR
            textStart.Enabled = false;
            textStart.Text = "Çevriliyor...";

            waveIn?.StopRecording();
            waveIn?.Dispose();
            waveIn = null;

            // Dosyanın tamamen kapanıp diske yazıldığından emin ol
            waveWriter?.Dispose();
            waveWriter = null;

            isListening = false;

            try
            {
                // Kaydedilen gecici_ses.wav dosyasını Whisper'a ver
                using var whisperFactory = WhisperFactory.FromPath(modelName);
                using var processor = whisperFactory.CreateBuilder()
                    .WithLanguage("tr")
                    .Build();

                using var fileStream = File.OpenRead(tempAudioPath);
                richTextBox2.Clear();

                await foreach (var result in processor.ProcessAsync(fileStream))
                {
                    richTextBox2.AppendText(result.Text + " ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Çeviri hatası: " + ex.Message);
            }
            finally
            {
                // İşlem bitince geçici ses dosyasını sil
                if (File.Exists(tempAudioPath))
                {
                    File.Delete(tempAudioPath);
                }

                textStart.Enabled = true;
                textStart.Text = "Start";
            }
        }


        private async void speechStart_Click(object sender, EventArgs e)
        {
            if (ModelSelection.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir model seçin.");
                return;
            }
            if (ModelSelection.SelectedIndex == 0)
            {
                speechButton.Enabled = false;
                clearButton.Enabled = false;
                stopButton.Enabled = false;
                Volume.Enabled = false;
                richTextBox1.Enabled = false;
                if (isListening == false)
                {
                    recognizer.LoadGrammar(new DictationGrammar());
                    recognizer.SetInputToDefaultAudioDevice();
                    recognizer.SpeechRecognized += (sender, e) =>
                    {
                        richTextBox2.Text = e.Result.Text;
                    };
                    recognizer.RecognizeAsync(RecognizeMode.Multiple);
                    isListening = true;
                    textStart.Text = "Stop";
                }
                if (isListening)
                {
                    recognizer.RecognizeAsyncStop();
                    isListening = false;
                    textStart.Text = "Start";
                }
            }
            if (ModelSelection.SelectedIndex == 1)
            {
                speechButton.Enabled = false;
                clearButton.Enabled = false;
                stopButton.Enabled = false;
                Volume.Enabled = false;
                richTextBox1.Enabled = false;
                // Model daha önce indirilmediyse indir
                if (!File.Exists("ggml-base.bin"))
                {
                    textStart.Enabled = false;
                    statusText.Text = "Status : Downloading Model";
                    await DownloadModelWithProgressAsync("ggml-base.bin", "ggml-base.bin", progressBar1).ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                        {
                            MessageBox.Show($"Model indirme hatası: {t.Exception?.GetBaseException().Message}");
                        }
                        else
                        {
                            MessageBox.Show("Model başarıyla indirildi.");
                            progressBar1.Value = 0;
                            downloadBarText.Text = "Progress";
                        }
                        speechButton.Enabled = true;
                    }, TaskScheduler.FromCurrentSynchronizationContext());

                    textStart.Enabled = true;
                    textStart.Text = "Start";
                }
                if (!isListening)
                {
                    statusText.Text = "Status : Listening";
                    // MİKROFON KAYDINI BAŞLAT
                    waveIn = new WaveInEvent();
                    waveIn.WaveFormat = new WaveFormat(16000, 16, 1);

                    waveWriter = new WaveFileWriter(tempAudioPath, waveIn.WaveFormat);

                    // Mikrofondan ses geldikçe dosyaya yaz
                    waveIn.DataAvailable += (s, args) =>
                    {
                        waveWriter?.Write(args.Buffer, 0, args.BytesRecorded);
                    };

                    waveIn.StartRecording();
                    isListening = true;
                    textStart.Text = "Stop";
                }
                else
                {
                    statusText.Text = "Status : Processing";
                    await ProcessAudio(waveIn, "ggml-base.bin");
                    statusText.Text = "Status : Idle";
                }
            }
            if (ModelSelection.SelectedIndex == 2)
            {
                // Model daha önce indirilmediyse indir
                if (!File.Exists("ggml-medium.bin"))
                {
                    statusText.Text = "Status : Downloading Model";
                    textStart.Enabled = false;
                    await DownloadModelWithProgressAsync("ggml-medium.bin", "ggml-medium.bin", progressBar1).ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                        {
                            MessageBox.Show($"Model indirme hatası: {t.Exception?.GetBaseException().Message}");
                        }
                        else
                        {
                            MessageBox.Show("Model başarıyla indirildi.");
                        }
                        speechButton.Enabled = true;
                    }, TaskScheduler.FromCurrentSynchronizationContext());
                    textStart.Enabled = true;
                    textStart.Text = "Start";
                }
                if (!isListening)
                {
                    statusText.Text = "Status : Listening";
                    // MİKROFON KAYDINI BAŞLAT
                    waveIn = new WaveInEvent();
                    waveIn.WaveFormat = new WaveFormat(16000, 16, 1);
                    waveWriter = new WaveFileWriter(tempAudioPath, waveIn.WaveFormat);
                    // Mikrofondan ses geldikçe dosyaya yaz
                    waveIn.DataAvailable += (s, args) =>
                    {
                        waveWriter?.Write(args.Buffer, 0, args.BytesRecorded);
                    };
                    waveIn.StartRecording();
                    isListening = true;
                    textStart.Text = "Stop";
                }
                else
                {
                    statusText.Text = "Status : Processing";
                    await ProcessAudio(waveIn, "ggml-medium.bin");
                    statusText.Text = "Status : Idle";
                }
            }
            speechButton.Enabled = true;
            clearButton.Enabled = true;
            stopButton.Enabled = true;
            Volume.Enabled = true;
            richTextBox1.Enabled = true;
        }

        private void clearButton2_Click(object sender, EventArgs e)
        {
            richTextBox2.Clear();
        }
    }
}
