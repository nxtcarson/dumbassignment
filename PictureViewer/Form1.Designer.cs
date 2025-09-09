namespace PictureViewer;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
    private System.Windows.Forms.PictureBox pictureBox;
    private System.Windows.Forms.CheckBox checkBoxStretch;
    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
    private System.Windows.Forms.Button buttonShow;
    private System.Windows.Forms.Button buttonClear;
    private System.Windows.Forms.Button buttonBgColor;
    private System.Windows.Forms.Button buttonClose;
    private System.Windows.Forms.OpenFileDialog openFileDialog;
    private System.Windows.Forms.ColorDialog colorDialog;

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
        this.components = new System.ComponentModel.Container();
        this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
        this.pictureBox = new System.Windows.Forms.PictureBox();
        this.checkBoxStretch = new System.Windows.Forms.CheckBox();
        this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonShow = new System.Windows.Forms.Button();
        this.buttonClear = new System.Windows.Forms.Button();
        this.buttonBgColor = new System.Windows.Forms.Button();
        this.buttonClose = new System.Windows.Forms.Button();
        this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
        this.colorDialog = new System.Windows.Forms.ColorDialog();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
        this.tableLayoutPanel.SuspendLayout();
        this.flowLayoutPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // tableLayoutPanel
        // 
        this.tableLayoutPanel.ColumnCount = 2;
        this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
        this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 85F));
        this.tableLayoutPanel.RowCount = 2;
        this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
        this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
        this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutPanel.Controls.Add(this.pictureBox, 0, 0);
        this.tableLayoutPanel.SetColumnSpan(this.pictureBox, 2);
        this.tableLayoutPanel.Controls.Add(this.checkBoxStretch, 0, 1);
        this.tableLayoutPanel.Controls.Add(this.flowLayoutPanel, 1, 1);
        // 
        // pictureBox
        // 
        this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
        // 
        // checkBoxStretch
        // 
        this.checkBoxStretch.AutoSize = true;
        this.checkBoxStretch.Text = "Stretch";
        this.checkBoxStretch.Dock = System.Windows.Forms.DockStyle.Fill;
        this.checkBoxStretch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // flowLayoutPanel
        // 
        this.flowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowLayoutPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowLayoutPanel.Controls.Add(this.buttonClose);
        this.flowLayoutPanel.Controls.Add(this.buttonBgColor);
        this.flowLayoutPanel.Controls.Add(this.buttonClear);
        this.flowLayoutPanel.Controls.Add(this.buttonShow);
        // 
        // buttonShow
        // 
        this.buttonShow.AutoSize = true;
        this.buttonShow.Text = "Show a picture";
        // 
        // buttonClear
        // 
        this.buttonClear.AutoSize = true;
        this.buttonClear.Text = "Clear the picture";
        // 
        // buttonBgColor
        // 
        this.buttonBgColor.AutoSize = true;
        this.buttonBgColor.Text = "Set the background color";
        // 
        // buttonClose
        // 
        this.buttonClose.AutoSize = true;
        this.buttonClose.Text = "Close";
        // 
        // openFileDialog
        // 
        this.openFileDialog.Filter = "JPEG Files|*.jpg;*.jpeg|PNG Files|*.png|BMP Files|*.bmp|All files|*.*";
        this.openFileDialog.Title = "Select a picture file";
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.tableLayoutPanel);
        this.MinimumSize = new System.Drawing.Size(500, 300);
        this.Name = "Form1";
        this.Text = "Picture Viewer";
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
        this.tableLayoutPanel.ResumeLayout(false);
        this.tableLayoutPanel.PerformLayout();
        this.flowLayoutPanel.ResumeLayout(false);
        this.flowLayoutPanel.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion
}
