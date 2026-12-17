namespace CourseRegistrationSystem;
internal static class Theme
{
    public static readonly Color Navy = Color.FromArgb(22, 38, 59), Teal = Color.FromArgb(0, 117, 124), Ink = Color.FromArgb(31, 48, 66), Paper = Color.FromArgb(241, 245, 249), Muted = Color.FromArgb(85, 103, 120);
    public static Label Label(string text, int size = 11, bool bold = false) => new() { Text = text, AutoSize = true, ForeColor = Ink, Font = new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular), Margin = new Padding(3,6,3,6) };
    public static Button Button(string text, bool primary = false) => new() { Text = text, AutoSize = true, MinimumSize = new Size(95,36), FlatStyle = FlatStyle.Flat, BackColor = primary?Teal:Color.White, ForeColor = primary?Color.White:Ink, Padding = new Padding(8,2,8,2), Cursor = Cursors.Hand, Margin = new Padding(3,6,3,6) };
    public static TextBox Input() => new() { Dock = DockStyle.Top, Font = new Font("Segoe UI",11), Margin = new Padding(3,3,3,9) };
    public static ComboBox Combo() => new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(3,3,3,9) };
    public static DataGridView Grid()
    {
        var g = new DataGridView { Dock=DockStyle.Fill, BackgroundColor=Color.White, BorderStyle=BorderStyle.None, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, RowHeadersVisible=false, MultiSelect=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells, EnableHeadersVisualStyles=false, GridColor=Paper };
        g.ColumnHeadersDefaultCellStyle.BackColor=Navy; g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White; g.ColumnHeadersDefaultCellStyle.Padding=new Padding(4); g.ColumnHeadersHeight=39;
        g.DefaultCellStyle.Padding=new Padding(4); g.DefaultCellStyle.ForeColor=Ink; g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(211,239,239); g.DefaultCellStyle.SelectionForeColor=Ink; g.AlternatingRowsDefaultCellStyle.BackColor=Paper;
        return g;
    }
}
