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
            speechStart = new Button();
            richTextBox2 = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)Volume).BeginInit();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(151, 33);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(552, 162);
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
            label2.Location = new Point(301, 9);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 6;
            label2.Text = "Text to Speech";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(301, 210);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 7;
            label3.Text = "Speech to Text";
            // 
            // speechStart
            // 
            speechStart.Location = new Point(35, 239);
            speechStart.Name = "speechStart";
            speechStart.Size = new Size(75, 23);
            speechStart.TabIndex = 8;
            speechStart.Text = "Start";
            speechStart.UseVisualStyleBackColor = true;
            speechStart.Click += speechStart_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(151, 228);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(552, 130);
            richTextBox2.TabIndex = 9;
            richTextBox2.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(715, 383);
            Controls.Add(richTextBox2);
            Controls.Add(speechStart);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(clearButton);
            Controls.Add(stopButton);
            Controls.Add(label1);
            Controls.Add(Volume);
            Controls.Add(speechButton);
            Controls.Add(richTextBox1);
            Name = "Form1";
            Text = "Form1";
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
        private Button speechStart;
        private RichTextBox richTextBox2;
    }
}
