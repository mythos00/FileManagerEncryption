namespace FileManagerEncryption.Forms;

partial class PasswordChangeForm
{
    private System.ComponentModel.IContainer? components=null;
    private Label lblTitle=null!,lblOld=null!,lblNew=null!,lblConfirm=null!;
    private TextBox txtOld=null!,txtNew=null!,txtConfirm=null!;
    private Button btnSave=null!,btnCancel=null!;
    protected override void Dispose(bool disposing){if(disposing)components?.Dispose();base.Dispose(disposing);}
    private void InitializeComponent()
    {
        components=new System.ComponentModel.Container();lblTitle=new Label();lblOld=new Label();lblNew=new Label();lblConfirm=new Label();txtOld=new TextBox();txtNew=new TextBox();txtConfirm=new TextBox();btnSave=new Button();btnCancel=new Button();SuspendLayout();
        Text="Parolun dəyişdirilməsi";ClientSize=new Size(460,330);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;BackColor=Color.FromArgb(245,248,252);Font=new Font("Segoe UI",9.5F);
        lblTitle.Text="HESAB TƏHLÜKƏSİZLİYİ";lblTitle.Font=new Font("Segoe UI",15,FontStyle.Bold);lblTitle.ForeColor=Color.FromArgb(25,55,85);lblTitle.Location=new Point(28,20);lblTitle.AutoSize=true;
        lblOld.Text="Köhnə parol";lblOld.Location=new Point(30,82);lblOld.AutoSize=true;txtOld.Location=new Point(170,77);txtOld.Size=new Size(250,28);txtOld.UseSystemPasswordChar=true;
        lblNew.Text="Yeni parol";lblNew.Location=new Point(30,132);lblNew.AutoSize=true;txtNew.Location=new Point(170,127);txtNew.Size=new Size(250,28);txtNew.UseSystemPasswordChar=true;
        lblConfirm.Text="Yeni parol (təkrar)";lblConfirm.Location=new Point(30,182);lblConfirm.AutoSize=true;txtConfirm.Location=new Point(170,177);txtConfirm.Size=new Size(250,28);txtConfirm.UseSystemPasswordChar=true;
        btnSave.Text="Yadda saxla";btnSave.Location=new Point(170,245);btnSave.Size=new Size(125,38);btnSave.BackColor=Color.FromArgb(38,105,160);btnSave.ForeColor=Color.White;btnSave.FlatStyle=FlatStyle.Flat;btnSave.Click+=Save_Click;
        btnCancel.Text="Ləğv et";btnCancel.Location=new Point(305,245);btnCancel.Size=new Size(115,38);btnCancel.DialogResult=DialogResult.Cancel;
        Controls.AddRange(new Control[]{lblTitle,lblOld,txtOld,lblNew,txtNew,lblConfirm,txtConfirm,btnSave,btnCancel});AcceptButton=btnSave;CancelButton=btnCancel;// Veb tətbiqi üslubunda forma görünüşü
        BackColor = Color.FromArgb(244, 247, 252);
        Font = new Font("Segoe UI", 9.5F);
foreach (Control c in Controls)
        {
            if (c is TextBox box)
            {
                box.Font = new Font("Segoe UI", 10F);
                box.BackColor = Color.White;
                box.ForeColor = Color.FromArgb(35, 49, 69);
                box.BorderStyle = BorderStyle.FixedSingle;
            }
            if (c is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Cursor = Cursors.Hand;
                button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }
        }
ResumeLayout(false);
    }
}
