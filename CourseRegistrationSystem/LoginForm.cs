namespace CourseRegistrationSystem;
internal sealed class LoginForm : Form
{
    public LoginForm()
    {
        bool setup = Database.Count("Users") == 0;
        Text="University Management | Access"; StartPosition=FormStartPosition.CenterScreen; ClientSize=new Size(500,450); MinimumSize=new Size(480,480); BackColor=Theme.Paper; Font=new Font("Segoe UI",11); MaximizeBox=false;
        var panel=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, Padding=new Padding(40), BackColor=Color.White, AutoScroll=true };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); Controls.Add(panel);
        var user=Theme.Input(); var password=Theme.Input(); password.UseSystemPasswordChar=true; var confirm=Theme.Input(); confirm.UseSystemPasswordChar=true;
        var submit=Theme.Button(setup?"Create administrator":"Sign in",true); var status=Theme.Label(""); status.ForeColor=Color.Firebrick;
        panel.Controls.Add(Theme.Label("UNIVERSITY / MANAGEMENT",18,true)); panel.Controls.Add(Theme.Label(setup?"First launch: create your local administrator.":"Sign in to your local workspace."));
        panel.Controls.Add(Theme.Label("Username")); panel.Controls.Add(user); panel.Controls.Add(Theme.Label("Password")); panel.Controls.Add(password);
        if(setup){panel.Controls.Add(Theme.Label("Confirm password (at least 12 characters)"));panel.Controls.Add(confirm);}
        panel.Controls.Add(submit); panel.Controls.Add(status); AcceptButton=submit; panel.RowCount=panel.Controls.Count+1; for(int i=0;i<panel.Controls.Count;i++)panel.RowStyles.Add(new RowStyle(SizeType.AutoSize)); panel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        submit.Click += (_,_) => { try { var u=user.Text.Trim(); var p=password.Text; if(setup){ if(u.Length<3 || u.Length>64 || p.Length<12 || p.Length>256 || p!=confirm.Text) throw new InvalidOperationException("Check username and matching passwords."); Database.CreateAdmin(u,p); } else if(!Database.Authenticate(u,p)) throw new InvalidOperationException("Incorrect username or password."); DialogResult=DialogResult.OK; Close(); } catch(Exception ex){status.Text=ex.Message;} };
    }
}
