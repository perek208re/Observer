namespace Observer
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.lTeach = new System.Windows.Forms.Label();
            this.lJourn = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pbCourse = new System.Windows.Forms.PictureBox();
            this.pbJournal = new System.Windows.Forms.PictureBox();
            this.pbTeacher = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbCourse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbJournal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTeacher)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(421, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Proccesing...";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lTeach
            // 
            this.lTeach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lTeach.BackColor = System.Drawing.Color.Transparent;
            this.lTeach.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lTeach.Location = new System.Drawing.Point(142, 483);
            this.lTeach.Name = "lTeach";
            this.lTeach.Size = new System.Drawing.Size(150, 23);
            this.lTeach.TabIndex = 4;
            this.lTeach.Text = "label2";
            this.lTeach.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lJourn
            // 
            this.lJourn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lJourn.BackColor = System.Drawing.Color.Transparent;
            this.lJourn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lJourn.Location = new System.Drawing.Point(677, 483);
            this.lJourn.Name = "lJourn";
            this.lJourn.Size = new System.Drawing.Size(150, 23);
            this.lJourn.TabIndex = 5;
            this.lJourn.Text = "label3";
            this.lJourn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pbCourse
            // 
            this.pbCourse.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pbCourse.BackColor = System.Drawing.Color.Transparent;
            this.pbCourse.Image = global::Observer.Properties.Resources._4762311;
            this.pbCourse.Location = new System.Drawing.Point(421, 12);
            this.pbCourse.Name = "pbCourse";
            this.pbCourse.Size = new System.Drawing.Size(150, 150);
            this.pbCourse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCourse.TabIndex = 2;
            this.pbCourse.TabStop = false;
            this.pbCourse.Paint += new System.Windows.Forms.PaintEventHandler(this.pbCourse_Paint);
            // 
            // pbJournal
            // 
            this.pbJournal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pbJournal.BackColor = System.Drawing.Color.Transparent;
            this.pbJournal.Image = global::Observer.Properties.Resources.journal;
            this.pbJournal.Location = new System.Drawing.Point(666, 330);
            this.pbJournal.Name = "pbJournal";
            this.pbJournal.Size = new System.Drawing.Size(150, 150);
            this.pbJournal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbJournal.TabIndex = 1;
            this.pbJournal.TabStop = false;
            // 
            // pbTeacher
            // 
            this.pbTeacher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pbTeacher.BackColor = System.Drawing.Color.Transparent;
            this.pbTeacher.Image = global::Observer.Properties.Resources.teacher;
            this.pbTeacher.Location = new System.Drawing.Point(166, 330);
            this.pbTeacher.Name = "pbTeacher";
            this.pbTeacher.Size = new System.Drawing.Size(150, 150);
            this.pbTeacher.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTeacher.TabIndex = 0;
            this.pbTeacher.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::Observer.Properties.Resources.istockphoto_522279843_612x612;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.lJourn);
            this.Controls.Add(this.lTeach);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbCourse);
            this.Controls.Add(this.pbJournal);
            this.Controls.Add(this.pbTeacher);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form1";
            this.Text = "Observer";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.pbCourse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbJournal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTeacher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbTeacher;
        private System.Windows.Forms.PictureBox pbJournal;
        private System.Windows.Forms.PictureBox pbCourse;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lTeach;
        private System.Windows.Forms.Label lJourn;
        private System.Windows.Forms.Timer timer1;
    }
}

