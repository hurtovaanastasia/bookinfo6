namespace bookinfo6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxBook;
        private System.Windows.Forms.TextBox textBoxTitle;
        private System.Windows.Forms.TextBox textBoxAuthor;
        private System.Windows.Forms.NumericUpDown numericUpDownYear;
        private System.Windows.Forms.Button buttonShowInfo;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelAuthor;
        private System.Windows.Forms.Label labelYear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxBook = new System.Windows.Forms.ListBox();
            this.textBoxTitle = new System.Windows.Forms.TextBox();
            this.textBoxAuthor = new System.Windows.Forms.TextBox();
            this.numericUpDownYear = new System.Windows.Forms.NumericUpDown();
            this.buttonShowInfo = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelAuthor = new System.Windows.Forms.Label();
            this.labelYear = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYear)).BeginInit();
            this.SuspendLayout();
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(12, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(55, 16);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Название:";
            this.textBoxTitle.Location = new System.Drawing.Point(12, 31);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(300, 22);
            this.textBoxTitle.TabIndex = 1;
            this.textBoxTitle.Text = "Мастер и Маргарита";
            this.labelAuthor.AutoSize = true;
            this.labelAuthor.Location = new System.Drawing.Point(12, 60);
            this.labelAuthor.Name = "labelAuthor";
            this.labelAuthor.Size = new System.Drawing.Size(45, 16);
            this.labelAuthor.TabIndex = 2;
            this.labelAuthor.Text = "Автор:";
            this.textBoxAuthor.Location = new System.Drawing.Point(12, 79);
            this.textBoxAuthor.Name = "textBoxAuthor";
            this.textBoxAuthor.Size = new System.Drawing.Size(300, 22);
            this.textBoxAuthor.TabIndex = 3;
            this.textBoxAuthor.Text = "Михаил Булгаков";
            this.labelYear.AutoSize = true;
            this.labelYear.Location = new System.Drawing.Point(12, 108);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(33, 16);
            this.labelYear.TabIndex = 4;
            this.labelYear.Text = "Год:";
            this.numericUpDownYear.Location = new System.Drawing.Point(12, 127);
            this.numericUpDownYear.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            this.numericUpDownYear.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numericUpDownYear.Name = "numericUpDownYear";
            this.numericUpDownYear.Size = new System.Drawing.Size(300, 22);
            this.numericUpDownYear.TabIndex = 5;
            this.numericUpDownYear.Value = new decimal(new int[] { 1967, 0, 0, 0 });
            this.buttonShowInfo.Location = new System.Drawing.Point(12, 165);
            this.buttonShowInfo.Name = "buttonShowInfo";
            this.buttonShowInfo.Size = new System.Drawing.Size(300, 40);
            this.buttonShowInfo.TabIndex = 6;
            this.buttonShowInfo.Text = "Показать информацию о книге";
            this.buttonShowInfo.UseVisualStyleBackColor = true;
            this.buttonShowInfo.Click += new System.EventHandler(this.buttonShowInfo_Click);
            this.listBoxBook.FormattingEnabled = true;
            this.listBoxBook.ItemHeight = 16;
            this.listBoxBook.Location = new System.Drawing.Point(330, 12);
            this.listBoxBook.Name = "listBoxBook";
            this.listBoxBook.Size = new System.Drawing.Size(360, 196);
            this.listBoxBook.TabIndex = 7;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(702, 221);
            this.Controls.Add(this.listBoxBook);
            this.Controls.Add(this.buttonShowInfo);
            this.Controls.Add(this.numericUpDownYear);
            this.Controls.Add(this.labelYear);
            this.Controls.Add(this.textBoxAuthor);
            this.Controls.Add(this.labelAuthor);
            this.Controls.Add(this.textBoxTitle);
            this.Controls.Add(this.labelTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYear)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}