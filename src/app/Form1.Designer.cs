namespace XandO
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            label1 = new Label();
            label2 = new Label();
            Timer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // button1
            // 
            button1.ForeColor = SystemColors.ControlDark;
            button1.Location = new Point(31, 51);
            button1.Name = "button1";
            button1.Size = new Size(153, 123);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += PlayerClickButton;
            // 
            // button2
            // 
            button2.ForeColor = SystemColors.ControlDark;
            button2.Location = new Point(203, 51);
            button2.Name = "button2";
            button2.Size = new Size(153, 123);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += PlayerClickButton;
            // 
            // button3
            // 
            button3.ForeColor = SystemColors.ControlDark;
            button3.Location = new Point(380, 51);
            button3.Name = "button3";
            button3.Size = new Size(153, 123);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += PlayerClickButton;
            // 
            // button4
            // 
            button4.ForeColor = SystemColors.ControlDark;
            button4.Location = new Point(31, 189);
            button4.Name = "button4";
            button4.Size = new Size(153, 123);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += PlayerClickButton;
            // 
            // button5
            // 
            button5.ForeColor = SystemColors.ControlDark;
            button5.Location = new Point(203, 189);
            button5.Name = "button5";
            button5.Size = new Size(153, 123);
            button5.TabIndex = 4;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += PlayerClickButton;
            // 
            // button6
            // 
            button6.ForeColor = SystemColors.ControlDark;
            button6.Location = new Point(380, 189);
            button6.Name = "button6";
            button6.Size = new Size(153, 123);
            button6.TabIndex = 5;
            button6.Text = "button6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += PlayerClickButton;
            // 
            // button7
            // 
            button7.ForeColor = SystemColors.ControlDark;
            button7.Location = new Point(31, 329);
            button7.Name = "button7";
            button7.Size = new Size(153, 123);
            button7.TabIndex = 6;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += PlayerClickButton;
            // 
            // button8
            // 
            button8.ForeColor = SystemColors.ControlDark;
            button8.Location = new Point(203, 329);
            button8.Name = "button8";
            button8.Size = new Size(153, 123);
            button8.TabIndex = 7;
            button8.Text = "button8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += PlayerClickButton;
            // 
            // button9
            // 
            button9.ForeColor = SystemColors.ControlDark;
            button9.Location = new Point(380, 329);
            button9.Name = "button9";
            button9.Size = new Size(153, 123);
            button9.TabIndex = 8;
            button9.Text = "button9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += PlayerClickButton;
            // 
            // button10
            // 
            button10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button10.ForeColor = Color.FromArgb(0, 192, 0);
            button10.Location = new Point(203, 474);
            button10.Name = "button10";
            button10.Size = new Size(169, 36);
            button10.TabIndex = 9;
            button10.Text = "Reset The Game";
            button10.UseVisualStyleBackColor = true;
            button10.Click += ResetGame;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Goldenrod;
            label1.Location = new Point(31, 21);
            label1.Name = "label1";
            label1.Size = new Size(39, 17);
            label1.TabIndex = 10;
            label1.Text = "You: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Red;
            label2.Location = new Point(409, 21);
            label2.Name = "label2";
            label2.Size = new Size(74, 17);
            label2.TabIndex = 11;
            label2.Text = "Computer:";
            // 
            // Timer
            // 
            Timer.Interval = 1000;
            Timer.Tick += CPUmove;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 525);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "X and O Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer Timer;
    }
}
