using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System.Numerics;
using System.IO;
using Microsoft.Office.Core;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System.Linq.Expressions;
using System.Data;
using System.Windows.Forms;

namespace EntityDigest
{
    public partial class Form1 : Form
    {
        public DigestContext db = new DigestContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            db.Digest.Load();
            this.digestBindingSource.DataSource = db.Digest.Local.ToBindingList();
            db.ImageGallery.Load();
            this.bindingSource1.DataSource = db.ImageGallery.Local.ToBindingList();
            dataGridView1.Rows[0].Cells[0].Selected = true;
        }

        private void btnAddDigest_Click(object sender, EventArgs e)
        {
            Digest toAdd = new Digest();
            toAdd.DigestName = "MyDigest";
            db.Digest.Add(toAdd);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            dataGridView1.Refresh();
        }

        private void btnDelDigest_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                int id = 0;
                bool converted = Int32.TryParse(dataGridView1[0, index].Value.ToString(), out id);
                if (converted == false)
                    return;
                Digest toDel = db.Digest.Find(id);
                db.Digest.Remove(toDel);
                MessageBox.Show("Объект удален");
            }
            else
                MessageBox.Show("Нет выделеных ячеек!");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            base.OnClosing(e);

            this.db?.Dispose();
            this.db = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddSlide_Click(object sender, EventArgs e)
        {
            ImageGallery toAdd = new ImageGallery();
            toAdd.PictureName = "Слайд " + Guid.NewGuid().ToString();
            toAdd.IdDigest = (int)dataGridView1.CurrentRow.Cells[0].Value;
            openFileDialog1.Filter = "Файлы JPG| *.jpg";
            openFileDialog1.Title = "Выберете файл слайда";
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            toAdd.PictureBin = File.ReadAllBytes(openFileDialog1.FileName);
            db.ImageGallery.Add(toAdd);
            dataGridView2.Refresh();
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Файлы PowerPoint| *.pptx";
            openFileDialog1.Title= "Выберете файл дайджеста";
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;

            var app = new Microsoft.Office.Interop.PowerPoint.Application();
            var pres = app.Presentations.Open(openFileDialog1.FileName, 0, 0, 0);
            progressBar1.Maximum = pres.Slides.Count;
            progressBar1.Value = 0;
            progressBar1.Visible = true;
            
            for (int i = 1; i <= pres.Slides.Count; i++)
            {
                var slide = pres.Slides[i];
                string slideImagePath = Path.Combine("d:\\_\\", $"Slide{i}.jpg");
                slide.Export(slideImagePath, "JPG");
                progressBar1.Value = i;
                progressBar1.CreateGraphics().DrawString("Запись " + i.ToString() + " слайда...",new Font("Arial", 10, FontStyle.Bold),Brushes.Black,
           new PointF(progressBar1.Width / 2 - 30, progressBar1.Height / 2 - 7));

                if (i != 1)
                {
                    ImageGallery toAdd = new ImageGallery();
                    toAdd.PictureName = "Слайд "+Guid.NewGuid().ToString();
                    toAdd.IdDigest = (int)dataGridView1.CurrentRow.Cells[0].Value;
                    toAdd.PictureBin = File.ReadAllBytes(slideImagePath);
                    db.ImageGallery.Add(toAdd);
                }
            }
            progressBar1.Visible = false;
            pres.Close();
            app.Quit();
            dataGridView2.Refresh();
        }

        private void btnDelSlide_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                int index = dataGridView2.SelectedRows[0].Index;
                int id = 0;
                bool converted = Int32.TryParse(dataGridView2[0, index].Value.ToString(), out id);
                if (converted == false)
                    return;
                ImageGallery toDel = db.ImageGallery.Find(id);
                db.ImageGallery.Remove(toDel);
                MessageBox.Show("Объект удален");
            }
            else
                MessageBox.Show("Нет выделеных ячеек!");
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow tmp = dataGridView1.Rows[e.RowIndex];
                if (tmp != null)
                {
                    int tmp1 = (int)tmp.Cells[0].Value;
                    for (int i = 0; i < dataGridView2.Rows.Count; i++)
                    {
                        dataGridView2.CurrentCell = null;
                        if ((int)dataGridView2.Rows[i].Cells[3].Value != tmp1)
                            dataGridView2.Rows[i].Visible = false;
                        else
                            dataGridView2.Rows[i].Visible = true;
                    }

                    dataGridView2.Refresh();
                }
            }
            catch{ }
                 
        }

       
    }
}
