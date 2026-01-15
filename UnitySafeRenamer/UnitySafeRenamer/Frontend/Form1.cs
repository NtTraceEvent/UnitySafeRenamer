using dnlib.DotNet;
using System.Diagnostics;
using UnitySafeRenamer.Backend;

namespace UnitySafeRenamer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bunifuLabel1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuLabel3_Click(object sender, EventArgs e)
        {
            Process.GetCurrentProcess().Kill();
        }

        private void bunifuLabel4_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void bunifuButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePathTextBox.Text = openFileDialog.FileName;
            }
            else
            {
                MessageBox.Show("No File Selected!");
            }
        }

        private void renameButton_Click(object sender, EventArgs e)
        {
            if (filePathTextBox.Text != null)
            {
                if (File.Exists(filePathTextBox.Text))
                {
                    ModuleDefMD moduleDef = ModuleDefMD.Load(filePathTextBox.Text);
                    string outputPath = string.Empty;
                    if (moduleDef != null)
                    {
                        Renamer.RenameMethods(moduleDef);
                        Renamer.RenameArgs(moduleDef);
                        Renamer.RenameClasses(moduleDef);
                        Renamer.RenameNamespaces(moduleDef);
                        Renamer.RenameFields(moduleDef);
                        WaterMark.AddWaterMark(moduleDef);
                        outputPath = filePathTextBox.Text.Insert(filePathTextBox.Text.Length - 4, "-Renamed");
                        moduleDef.Write(outputPath);
                    }
                }
                else
                {
                    MessageBox.Show($"File {filePathTextBox.Text} Does Not Exist!");
                }
            }
        }
    }
}
