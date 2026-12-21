namespace FileManagerEncryption.Forms;

public sealed partial class PasswordChangeForm : Form
{
    public string OldPassword => txtOld.Text;
    public string NewPassword => txtNew.Text;
    public PasswordChangeForm() => InitializeComponent();
    private void Save_Click(object? sender,EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(txtOld.Text)||string.IsNullOrWhiteSpace(txtNew.Text)){MessageBox.Show("Bütün xanaları doldurun.");return;}
        if(txtNew.Text.Length<8){MessageBox.Show("Yeni parol ən azı 8 simvol olmalıdır.");return;}
        if(txtNew.Text!=txtConfirm.Text){MessageBox.Show("Yeni parollar uyğun gəlmir.");return;}
        DialogResult=DialogResult.OK;Close();
    }
}
