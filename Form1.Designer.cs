namespace SpeachApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            richTextBox1 = new RichTextBox();
            speechButton = new Button();
            Volume = new TrackBar();
            label1 = new Label();
            stopButton = new Button();
            clearButton = new Button();
            label2 = new Label();
            label3 = new Label();
            textStart = new Button();
            richTextBox2 = new RichTextBox();
            ModelSelection = new ComboBox();
            label4 = new Label();
            downloadBarText = new Label();
            progressBar1 = new ProgressBar();
            clearButton2 = new Button();
            statusText = new Label();
            VoiceSelection = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)Volume).BeginInit();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(151, 33);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(552, 232);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // speechButton
            // 
            speechButton.Location = new Point(35, 33);
            speechButton.Name = "speechButton";
            speechButton.Size = new Size(75, 23);
            speechButton.TabIndex = 1;
            speechButton.Text = "Speech";
            speechButton.UseVisualStyleBackColor = true;
            speechButton.Click += speechButton_Click;
            // 
            // Volume
            // 
            Volume.Location = new Point(21, 150);
            Volume.Name = "Volume";
            Volume.Size = new Size(89, 45);
            Volume.TabIndex = 2;
            Volume.Value = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 132);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 3;
            label1.Text = "Volume";
            // 
            // stopButton
            // 
            stopButton.Location = new Point(35, 62);
            stopButton.Name = "stopButton";
            stopButton.Size = new Size(75, 23);
            stopButton.TabIndex = 4;
            stopButton.Text = "Stop";
            stopButton.UseVisualStyleBackColor = true;
            stopButton.Click += stopButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(35, 91);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(75, 23);
            clearButton.TabIndex = 5;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(389, 9);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 6;
            label2.Text = "Text to Speech";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(389, 279);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 7;
            label3.Text = "Speech to Text";
            // 
            // textStart
            // 
            textStart.Location = new Point(35, 305);
            textStart.Name = "textStart";
            textStart.Size = new Size(75, 23);
            textStart.TabIndex = 8;
            textStart.Text = "Start";
            textStart.UseVisualStyleBackColor = true;
            textStart.Click += speechStart_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(151, 304);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(552, 130);
            richTextBox2.TabIndex = 9;
            richTextBox2.Text = "";
            // 
            // ModelSelection
            // 
            ModelSelection.FormattingEnabled = true;
            ModelSelection.Items.AddRange(new object[] { "Microsoft", "ggml-base", "ggml-medium" });
            ModelSelection.Location = new Point(12, 391);
            ModelSelection.Name = "ModelSelection";
            ModelSelection.Size = new Size(121, 23);
            ModelSelection.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 373);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 11;
            label4.Text = "Model";
            // 
            // downloadBarText
            // 
            downloadBarText.AutoSize = true;
            downloadBarText.Location = new Point(398, 440);
            downloadBarText.Name = "downloadBarText";
            downloadBarText.Size = new Size(52, 15);
            downloadBarText.TabIndex = 12;
            downloadBarText.Text = "Progress";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(151, 465);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(552, 23);
            progressBar1.TabIndex = 13;
            // 
            // clearButton2
            // 
            clearButton2.Location = new Point(35, 334);
            clearButton2.Name = "clearButton2";
            clearButton2.Size = new Size(75, 23);
            clearButton2.TabIndex = 14;
            clearButton2.Text = "Clear";
            clearButton2.UseVisualStyleBackColor = true;
            clearButton2.Click += clearButton2_Click;
            // 
            // statusText
            // 
            statusText.AutoSize = true;
            statusText.Location = new Point(35, 469);
            statusText.Name = "statusText";
            statusText.Size = new Size(67, 15);
            statusText.TabIndex = 15;
            statusText.Text = "Status : Idle";
            // 
            // VoiceSelection
            // 
            VoiceSelection.FormattingEnabled = true;
            VoiceSelection.Location = new Point(12, 220);
            VoiceSelection.Name = "VoiceSelection";
            VoiceSelection.Size = new Size(121, 23);
            VoiceSelection.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 198);
            label5.Name = "label5";
            label5.Size = new Size(35, 15);
            label5.TabIndex = 17;
            label5.Text = "Voice";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(715, 512);
            Controls.Add(label5);
            Controls.Add(VoiceSelection);
            Controls.Add(statusText);
            Controls.Add(clearButton2);
            Controls.Add(progressBar1);
            Controls.Add(downloadBarText);
            Controls.Add(label4);
            Controls.Add(ModelSelection);
            Controls.Add(richTextBox2);
            Controls.Add(textStart);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(clearButton);
            Controls.Add(stopButton);
            Controls.Add(label1);
            Controls.Add(Volume);
            Controls.Add(speechButton);
            Controls.Add(richTextBox1);
            Name = "Form1";
            Text = "Speech";
            ((System.ComponentModel.ISupportInitialize)Volume).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private Button speechButton;
        private TrackBar Volume;
        private Label label1;
        private Button stopButton;
        private Button clearButton;
        private Label label2;
        private Label label3;
        private Button textStart;
        private RichTextBox richTextBox2;
        private ComboBox ModelSelection;
        private Label label4;
        private Label downloadBarText;
        private ProgressBar progressBar1;
        private Button clearButton2;
        private Label statusText;
        private ComboBox VoiceSelection;
        private Label label5;
    }
}
