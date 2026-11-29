using System.Speech.Synthesis;
using System.Speech.Recognition;

namespace SpeachApp
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US"));
        private bool isListening = false;
        public Form1()
        {
            InitializeComponent();
        }

        private async void speechButton_Click(object sender, EventArgs e)
        {
            synthesizer.Volume = Volume.Value * 10;
            synthesizer.SpeakAsync(richTextBox1.Text);
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            synthesizer.SpeakAsyncCancelAll();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void speechStart_Click(object sender, EventArgs e)
        {
            if(isListening == false)
            {
                recognizer.LoadGrammar(new DictationGrammar());
                recognizer.SetInputToDefaultAudioDevice();
                recognizer.SpeechRecognized += (sender, e) =>
                {
                    richTextBox2.Text = e.Result.Text;
                };
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                isListening = true;
                speechButton.Text = "Stop";
            }
            if (isListening)
            {
                recognizer.RecognizeAsyncStop();
                isListening = false;
                speechButton.Text = "Start";
            }

        }
    }
}
