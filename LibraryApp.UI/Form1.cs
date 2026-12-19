
using System;
using System.Windows.Forms;
using LibraryApp.Entities;
using LibraryApp.Business;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private LibraryService libraryService;

        public Form1()
        {
            InitializeComponent();

            libraryService = new LibraryService();

          
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;

         
            dgvBooks.CellClick += dgvBooks_CellClick;

           
            LoadBooks();
        }

        
        private void LoadBooks()
        {
            try
            {
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = libraryService.GetAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kitabları yükləyərkən xəta baş verdi: " + ex.Message
                );
            }
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtAuthorId.Text))
                {
                    MessageBox.Show("Kitabın adını və müəllif ID-ni daxil edin!");
                    return;
                }

                int authorId;
                int publishYear;
                int pageCount;

                if (!int.TryParse(txtAuthorId.Text, out authorId))
                {
                    MessageBox.Show("Müəllif ID düzgün daxil edilməyib!");
                    return;
                }

                int? year = null;
                int? pages = null;

                if (!string.IsNullOrWhiteSpace(txtPublishYear.Text))
                {
                    if (!int.TryParse(txtPublishYear.Text, out publishYear))
                    {
                        MessageBox.Show("Nəşr ilini düzgün daxil edin!");
                        return;
                    }

                    year = publishYear;
                }

                if (!string.IsNullOrWhiteSpace(txtPageCount.Text))
                {
                    if (!int.TryParse(txtPageCount.Text, out pageCount))
                    {
                        MessageBox.Show("Səhifə sayını düzgün daxil edin!");
                        return;
                    }

                    pages = pageCount;
                }

                Book book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    AuthorId = authorId,
                    PublishYear = year,
                    PageCount = pages
                };

                libraryService.AddBook(book);

                MessageBox.Show("Kitab uğurla əlavə edildi!");

                ClearFields();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Əlavə etmə zamanı xəta: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBooks.CurrentRow == null)
                {
                    MessageBox.Show("Yeniləmək üçün kitab seçin!");
                    return;
                }

                int bookId = Convert.ToInt32(
                    dgvBooks.CurrentRow.Cells["BookId"].Value
                );

                int authorId;

                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    !int.TryParse(txtAuthorId.Text, out authorId))
                {
                    MessageBox.Show("Kitabın adını və düzgün müəllif ID-ni daxil edin!");
                    return;
                }

                int publishYear;
                int pageCount;

                int? year = null;
                int? pages = null;

                if (!string.IsNullOrWhiteSpace(txtPublishYear.Text))
                {
                    if (!int.TryParse(txtPublishYear.Text, out publishYear))
                    {
                        MessageBox.Show("Nəşr ilini düzgün daxil edin!");
                        return;
                    }

                    year = publishYear;
                }

                if (!string.IsNullOrWhiteSpace(txtPageCount.Text))
                {
                    if (!int.TryParse(txtPageCount.Text, out pageCount))
                    {
                        MessageBox.Show("Səhifə sayını düzgün daxil edin!");
                        return;
                    }

                    pages = pageCount;
                }

                Book book = new Book
                {
                    BookId = bookId,
                    Title = txtTitle.Text.Trim(),
                    AuthorId = authorId,
                    PublishYear = year,
                    PageCount = pages
                };

                libraryService.UpdateBook(book);

                MessageBox.Show("Kitab məlumatları yeniləndi!");

                ClearFields();
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yeniləmə zamanı xəta: " + ex.Message);
            }
        }

      
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBooks.CurrentRow == null)
                {
                    MessageBox.Show("Silmək üçün kitab seçin!");
                    return;
                }

                int bookId = Convert.ToInt32(
                    dgvBooks.CurrentRow.Cells["BookId"].Value
                );

                DialogResult result = MessageBox.Show(
                    "Bu kitabı silmək istədiyinizə əminsiniz?",
                    "Təsdiq",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    libraryService.DeleteBook(bookId);

                    MessageBox.Show("Kitab silindi!");

                    ClearFields();
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Silmə zamanı xəta baş verdi. Kitab aktiv icarədə ola bilər.\n" + ex.Message
                );
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

       
        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

                txtTitle.Text = Convert.ToString(row.Cells["Title"].Value);
                txtAuthorId.Text = Convert.ToString(row.Cells["AuthorId"].Value);

                txtPublishYear.Text =
                    row.Cells["PublishYear"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(row.Cells["PublishYear"].Value);

                txtPageCount.Text =
                    row.Cells["PageCount"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(row.Cells["PageCount"].Value);
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthorId.Clear();
            txtPublishYear.Clear();
            txtPageCount.Clear();
        }
    }
}

