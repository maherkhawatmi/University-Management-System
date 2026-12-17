using System.Data;

namespace CourseRegistrationSystem;
internal sealed class MainForm : Form
{
    public bool SignOut { get; private set; }
    private readonly TabControl tabs = new() { Dock=DockStyle.Fill, Padding=new Point(20,10) };
    private readonly Label status = Theme.Label("Ready");
    private readonly Label studentCount=Theme.Label("0",32,true), courseCount=Theme.Label("0",32,true), regCount=Theme.Label("0",32,true);
    private readonly DataGridView recent=Theme.Grid();
    private readonly List<Action> reloads=new();
    public MainForm()
    {
        Text="University Management System"; StartPosition=FormStartPosition.CenterScreen; ClientSize=new Size(1200,760); MinimumSize=new Size(980,680); BackColor=Theme.Paper; Font=new Font("Segoe UI",10); ForeColor=Theme.Ink;
        var root=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=3, Padding=new Padding(16), BackColor=Theme.Paper };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute,76)); root.RowStyles.Add(new RowStyle(SizeType.Percent,100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute,32)); Controls.Add(root);
        var header=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, BackColor=Theme.Navy, Padding=new Padding(18,8,18,8) }; header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title=Theme.Label("UNIVERSITY MANAGEMENT  /  Academic workspace",19,true); title.ForeColor=Color.White; title.Anchor=AnchorStyles.Left; header.Controls.Add(title,0,0);
        var logout=Theme.Button("Sign out"); logout.Anchor=AnchorStyles.Right; logout.Click+=(_,_)=>{SignOut=true;Close();};header.Controls.Add(logout,1,0);
        root.Controls.Add(header,0,0);root.Controls.Add(tabs,0,1);root.Controls.Add(status,0,2);
        BuildDashboard(); BuildStudents(); BuildCourses(); BuildRegistrations();
        tabs.SelectedIndexChanged+=(_,_)=>Run(()=>{ if(tabs.SelectedIndex==0) RefreshDashboard(); else reloads[tabs.SelectedIndex-1](); });
        RefreshDashboard();
    }
    private void Run(Action a){try{a();status.ForeColor=Theme.Muted;}catch(Exception ex){status.Text=ex.Message;status.ForeColor=Color.Firebrick;MessageBox.Show(this,ex.Message,"Check your input",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
    private void Done(string msg){status.Text=msg;RefreshDashboard();}
    private static string Required(TextBox t,string label,int max=120){var s=t.Text.Trim();if(s.Length==0||s.Length>max)throw new InvalidOperationException($"Enter {label} (1–{max} characters).");return s;}
    private static int Number(TextBox t,string label,int min,int max){if(!int.TryParse(t.Text.Trim(),out int n)||n<min||n>max)throw new InvalidOperationException($"{label} must be between {min} and {max}.");return n;}
    private static long Selected(DataGridView grid,string key){if(grid.SelectedRows.Count==0)throw new InvalidOperationException("Select a record first.");return Convert.ToInt64(grid.SelectedRows[0].Cells[key].Value);}
    private static string Cell(DataGridView grid,string key)=>Convert.ToString(grid.SelectedRows[0].Cells[key].Value)??"";
    private bool Confirm(string message)=>MessageBox.Show(this,message,"Confirm deletion",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes;
    private static void Bind(DataGridView g,DataTable t){g.DataSource=t;g.ClearSelection();g.CurrentCell=null;}
    private TabPage Tab(string name){var p=new TabPage(name){BackColor=Theme.Paper,Padding=new Padding(14)};tabs.TabPages.Add(p);return p;}
    private void BuildDashboard()
    {
        var p=Tab("Overview");var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4};layout.RowStyles.Add(new RowStyle(SizeType.Absolute,52));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,125));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));p.Controls.Add(layout);
        layout.Controls.Add(Theme.Label("Academic overview",22,true),0,0);
        var cards=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3};for(int i=0;i<3;i++)cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/3));
        void Card(string title,Label value,int col){var box=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=Color.White,Padding=new Padding(18),Margin=new Padding(4)};box.Controls.Add(Theme.Label(title,12,true));box.Controls.Add(value);cards.Controls.Add(box,col,0);}
        Card("STUDENTS",studentCount,0);Card("COURSES",courseCount,1);Card("REGISTRATIONS",regCount,2);layout.Controls.Add(cards,0,1);layout.Controls.Add(Theme.Label("Recent registrations",15,true),0,2);layout.Controls.Add(recent,0,3);
    }
    private void RefreshDashboard(){studentCount.Text=Database.Count("Students").ToString();courseCount.Text=Database.Count("Courses").ToString();regCount.Text=Database.Count("Registrations").ToString();Bind(recent,Database.Query("SELECT s.Name AS Student,c.Code AS Course,r.Semester,r.Grade,r.RegistrationDate AS Date FROM Registrations r JOIN Students s ON s.StudentID=r.StudentID JOIN Courses c ON c.CourseID=r.CourseID ORDER BY r.RegistrationID DESC LIMIT 10"));}
    private (TableLayoutPanel editor,TextBox search,DataGridView grid,FlowLayoutPanel actions) Workspace(string name,string subtitle)
    {
        var p=Tab(name);var outer=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};outer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,315));outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));outer.RowStyles.Add(new RowStyle(SizeType.Absolute,52));outer.RowStyles.Add(new RowStyle(SizeType.Percent,100));p.Controls.Add(outer);
        var title=Theme.Label(subtitle,20,true);outer.Controls.Add(title,0,0);outer.SetColumnSpan(title,2);
        var editor=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,BackColor=Color.White,Padding=new Padding(12),AutoScroll=true,Margin=new Padding(0,0,12,0)};editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));outer.Controls.Add(editor,0,1);
        var right=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Color.White,Padding=new Padding(12)};right.RowStyles.Add(new RowStyle(SizeType.Absolute,36));right.RowStyles.Add(new RowStyle(SizeType.Absolute,39));right.RowStyles.Add(new RowStyle(SizeType.Percent,100));outer.Controls.Add(right,1,1);
        right.Controls.Add(Theme.Label("Search records",11,true),0,0);var search=Theme.Input();search.PlaceholderText="Type to filter...";right.Controls.Add(search,0,1);var grid=Theme.Grid();right.Controls.Add(grid,0,2);
        var actions=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Top,WrapContents=true,Margin=new Padding(0,8,0,0)};return(editor,search,grid,actions);
    }
    private static void FitEditor(TableLayoutPanel p){p.RowCount=p.Controls.Count+1;for(int i=0;i<p.Controls.Count;i++)p.RowStyles.Add(new RowStyle(SizeType.AutoSize));p.RowStyles.Add(new RowStyle(SizeType.Percent,100));}
    private static void Field(TableLayoutPanel p,string label,Control c){p.Controls.Add(Theme.Label(label,10,true));p.Controls.Add(c);}
    private void ActionButton(FlowLayoutPanel p,string label,Action a,bool primary=false){var b=Theme.Button(label,primary);b.Click+=(_,_)=>Run(a);p.Controls.Add(b);}
    private void BuildStudents()
    {
        var (e,s,g,a)=Workspace("Students","Student management");var name=Theme.Input();var age=Theme.Input();var dep=Theme.Input();Field(e,"Full name",name);Field(e,"Age",age);Field(e,"Department",dep);e.Controls.Add(a); FitEditor(e);
        void Reload()=>Bind(g,Database.Query("SELECT StudentID,Name,Age,Department FROM Students WHERE Name LIKE @q OR Department LIKE @q ORDER BY Name",("@q","%"+s.Text.Trim()+"%")));
        void Clear(){name.Clear();age.Clear();dep.Clear();g.ClearSelection();g.CurrentCell=null;}
        void Save(bool update){var n=Required(name,"name");var x=Number(age,"Age",16,100);var d=Required(dep,"department");if(update)Database.Execute("UPDATE Students SET Name=@n,Age=@a,Department=@d WHERE StudentID=@id",("@n",n),("@a",x),("@d",d),("@id",Selected(g,"StudentID")));else Database.Execute("INSERT INTO Students(Name,Age,Department) VALUES(@n,@a,@d)",("@n",n),("@a",x),("@d",d));Reload();Clear();Done(update?"Student updated.":"Student added.");}
        ActionButton(a,"Add",()=>Save(false),true);ActionButton(a,"Update",()=>Save(true));ActionButton(a,"Delete",()=>{long id=Selected(g,"StudentID");if(!Confirm("Delete selected student? Remove their registrations first."))return;Database.Execute("DELETE FROM Students WHERE StudentID=@id",("@id",id));Reload();Clear();Done("Student deleted.");});ActionButton(a,"Clear",Clear);
        g.CellClick+=(_,args)=>{if(args.RowIndex>=0&&g.SelectedRows.Count>0){name.Text=Cell(g,"Name");age.Text=Cell(g,"Age");dep.Text=Cell(g,"Department");}};s.TextChanged+=(_,_)=>Run(Reload);reloads.Add(Reload);Reload();
    }
    private void BuildCourses()
    {
        var (e,s,g,a)=Workspace("Courses","Course catalog");var title=Theme.Input();var code=Theme.Input();var credits=Theme.Input();Field(e,"Course title",title);Field(e,"Course code",code);Field(e,"Credit hours",credits);e.Controls.Add(a); FitEditor(e);
        void Reload()=>Bind(g,Database.Query("SELECT CourseID,Title,Code,Credits FROM Courses WHERE Title LIKE @q OR Code LIKE @q ORDER BY Code",("@q","%"+s.Text.Trim()+"%")));
        void Clear(){title.Clear();code.Clear();credits.Clear();g.ClearSelection();g.CurrentCell=null;}
        void Save(bool update){var t=Required(title,"course title");var c=Required(code,"course code",30);var x=Number(credits,"Credits",1,30);if(update)Database.Execute("UPDATE Courses SET Title=@t,Code=@c,Credits=@x WHERE CourseID=@id",("@t",t),("@c",c),("@x",x),("@id",Selected(g,"CourseID")));else Database.Execute("INSERT INTO Courses(Title,Code,Credits) VALUES(@t,@c,@x)",("@t",t),("@c",c),("@x",x));Reload();Clear();Done(update?"Course updated.":"Course added.");}
        ActionButton(a,"Add",()=>Save(false),true);ActionButton(a,"Update",()=>Save(true));ActionButton(a,"Delete",()=>{long id=Selected(g,"CourseID");if(!Confirm("Delete selected course? Remove its registrations first."))return;Database.Execute("DELETE FROM Courses WHERE CourseID=@id",("@id",id));Reload();Clear();Done("Course deleted.");});ActionButton(a,"Clear",Clear);
        g.CellClick+=(_,args)=>{if(args.RowIndex>=0&&g.SelectedRows.Count>0){title.Text=Cell(g,"Title");code.Text=Cell(g,"Code");credits.Text=Cell(g,"Credits");}};s.TextChanged+=(_,_)=>Run(Reload);reloads.Add(Reload);Reload();
    }
    private void BuildRegistrations()
    {
        var (e,s,g,a)=Workspace("Registrations","Course enrollment");var student=Theme.Combo();var course=Theme.Combo();var semester=Theme.Input();semester.PlaceholderText="2026 Fall";var grade=Theme.Input();grade.PlaceholderText="Optional: 0–100";Field(e,"Student",student);Field(e,"Course",course);Field(e,"Semester",semester);Field(e,"Grade",grade);e.Controls.Add(a); FitEditor(e);
        void ReloadGrid(){Bind(g,Database.Query("SELECT r.RegistrationID,r.StudentID,r.CourseID,s.Name AS Student,c.Code AS Course,r.Semester,r.Grade,r.RegistrationDate AS Date FROM Registrations r JOIN Students s ON s.StudentID=r.StudentID JOIN Courses c ON c.CourseID=r.CourseID WHERE s.Name LIKE @q OR c.Code LIKE @q OR r.Semester LIKE @q ORDER BY r.RegistrationID DESC",("@q","%"+s.Text.Trim()+"%")));g.Columns["StudentID"].Visible=false;g.Columns["CourseID"].Visible=false;}
        void Reload(){student.DisplayMember="Display";student.ValueMember="StudentID";student.DataSource=Database.Query("SELECT StudentID,Name || ' (#' || StudentID || ')' AS Display FROM Students ORDER BY Name");student.SelectedIndex=-1;course.DisplayMember="Display";course.ValueMember="CourseID";course.DataSource=Database.Query("SELECT CourseID,Code || ' - ' || Title AS Display FROM Courses ORDER BY Code");course.SelectedIndex=-1;ReloadGrid();}
        void Clear(){student.SelectedIndex=-1;course.SelectedIndex=-1;semester.Clear();grade.Clear();g.ClearSelection();g.CurrentCell=null;}
        void Save(bool update){if(student.SelectedIndex<0||course.SelectedIndex<0)throw new InvalidOperationException("Select a student and a course.");long sid=Convert.ToInt64(student.SelectedValue),cid=Convert.ToInt64(course.SelectedValue);var term=Required(semester,"semester",40);object? score=string.IsNullOrWhiteSpace(grade.Text)?null:Number(grade,"Grade",0,100);if(update)Database.Execute("UPDATE Registrations SET StudentID=@s,CourseID=@c,Semester=@t,Grade=@g WHERE RegistrationID=@id",("@s",sid),("@c",cid),("@t",term),("@g",score),("@id",Selected(g,"RegistrationID")));else Database.Execute("INSERT INTO Registrations(StudentID,CourseID,Semester,Grade,RegistrationDate) VALUES(@s,@c,@t,@g,@d)",("@s",sid),("@c",cid),("@t",term),("@g",score),("@d",DateTime.Now.ToString("yyyy-MM-dd")));ReloadGrid();Clear();Done(update?"Registration updated.":"Student enrolled.");}
        ActionButton(a,"Enroll",()=>Save(false),true);ActionButton(a,"Update",()=>Save(true));ActionButton(a,"Delete",()=>{long id=Selected(g,"RegistrationID");if(!Confirm("Delete selected registration?"))return;Database.Execute("DELETE FROM Registrations WHERE RegistrationID=@id",("@id",id));ReloadGrid();Clear();Done("Registration deleted.");});ActionButton(a,"Clear",Clear);
        g.CellClick+=(_,args)=>{if(args.RowIndex>=0&&g.SelectedRows.Count>0){student.SelectedValue=g.SelectedRows[0].Cells["StudentID"].Value;course.SelectedValue=g.SelectedRows[0].Cells["CourseID"].Value;semester.Text=Cell(g,"Semester");grade.Text=Cell(g,"Grade");}};s.TextChanged+=(_,_)=>Run(ReloadGrid);reloads.Add(Reload);Reload();
    }
}
