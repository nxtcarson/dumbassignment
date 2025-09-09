namespace PictureViewer;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        WireUpEvents();
    }

    private void WireUpEvents()
    {
        buttonShow.Click += OnButtonShowClick;
        buttonClear.Click += OnButtonClearClick;
        buttonBgColor.Click += OnButtonBgColorClick;
        buttonClose.Click += OnButtonCloseClick;
        checkBoxStretch.CheckedChanged += OnCheckBoxStretchCheckedChanged;
    }

    private void OnButtonShowClick(object? sender, EventArgs e)
    {
        DialogResult result = openFileDialog.ShowDialog();
        if (result == DialogResult.OK)
        {
            try
            {
                pictureBox.Load(openFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnButtonClearClick(object? sender, EventArgs e)
    {
        pictureBox.Image = null;
    }

    private void OnButtonBgColorClick(object? sender, EventArgs e)
    {
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            pictureBox.BackColor = colorDialog.Color;
        }
    }

    private void OnButtonCloseClick(object? sender, EventArgs e)
    {
        Close();
    }

    private void OnCheckBoxStretchCheckedChanged(object? sender, EventArgs e)
    {
        pictureBox.SizeMode = checkBoxStretch.Checked
            ? PictureBoxSizeMode.StretchImage
            : PictureBoxSizeMode.Normal;
    }
}
